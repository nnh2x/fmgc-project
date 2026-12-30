import { computed, inject } from '@angular/core';
import { Router } from '@angular/router';
import {
  signalStore,
  withState,
  withComputed,
  withMethods,
  withHooks,
  patchState,
} from '@ngrx/signals';
import { rxMethod } from '@ngrx/signals/rxjs-interop';
import { pipe, switchMap, tap, catchError, of } from 'rxjs';
import { map } from 'rxjs/operators';
import { HttpErrorResponse } from '@angular/common/http';

import { AuthService } from '../services/auth.service';
import { LoginRequest, TenantSummary, User } from '../models/auth.model';
import { environment } from '../../../../environments/environment';
import { StorageService } from '../../../core/services/storage.service';
import { NotifyService } from '../../../core/services/notify.service';

interface AuthState {
  user: User | null;
  token: string | null;
  loading: boolean;
  error: string | null;
  isAuthenticated: boolean;
  tenants: TenantSummary[];
  selectedTenantId: string | null;
  requiresMfa: boolean;
  mfaToken: string | null;
}

const initialState: AuthState = {
  user: null,
  token: null,
  loading: false,
  error: null,
  isAuthenticated: false,
  tenants: [],
  selectedTenantId: null,
  requiresMfa: false,
  mfaToken: null,
};

function extractErrorMessage(err: unknown): string {
  if (err instanceof HttpErrorResponse) {
    const body = err.error as { message?: string } | null;
    return body?.message || err.message || 'Đăng nhập thất bại';
  }
  if (err instanceof Error) return err.message;
  return 'Đăng nhập thất bại';
}

export const AuthStore = signalStore(
  { providedIn: 'root' },
  withState(initialState),
  withComputed((store) => ({
    username: computed(() => store.user()?.username ?? null),
    displayName: computed(
      () => store.user()?.displayName || store.user()?.email || store.user()?.username || null
    ),
    permissions: computed(() => store.user()?.permissions ?? []),
  })),
  withMethods(
    (
      store,
      authService = inject(AuthService),
      router = inject(Router),
      storage = inject(StorageService),
      notify = inject(NotifyService)
    ) => {
      const completeLogin = (result: {
        user: User;
        token: string;
        tenants: TenantSummary[];
        selectedTenantId: string | null;
      }) => {
        storage.setItem('token', result.token);
        storage.setItem('user', result.user);
        storage.setItem('tenants', result.tenants);
        if (result.selectedTenantId) {
          storage.setItem('selectedTenantId', result.selectedTenantId);
        }
        patchState(store, {
          user: result.user,
          token: result.token,
          tenants: result.tenants,
          selectedTenantId: result.selectedTenantId,
          loading: false,
          isAuthenticated: true,
          error: null,
          requiresMfa: false,
          mfaToken: null,
        });
        void router.navigateByUrl(environment.baseHomePath);
      };

      return {
        hydrateFromStorage(): void {
          const token = storage.getItem<string>('token');
          const user = storage.getItem<User>('user');
          const tenants = storage.getItem<TenantSummary[]>('tenants') ?? [];
          const selectedTenantId = storage.getItem<string>('selectedTenantId');
          if (token && user) {
            patchState(store, {
              token,
              user,
              tenants,
              selectedTenantId,
              isAuthenticated: true,
            });
          }
        },

        login: rxMethod<LoginRequest>(
          pipe(
            tap(() => patchState(store, { loading: true, error: null, requiresMfa: false, mfaToken: null })),
            switchMap((payload) =>
              authService.login(payload).pipe(
                tap((result) => {
                  if (result.requiresMfa) {
                    patchState(store, {
                      loading: false,
                      requiresMfa: true,
                      mfaToken: result.mfaToken,
                      error: null,
                      isAuthenticated: false,
                    });
                    notify.info('Nhập mã MFA để tiếp tục');
                    return;
                  }
                  completeLogin(result);
                }),
                catchError((err: unknown) => {
                  patchState(store, {
                    loading: false,
                    error: extractErrorMessage(err),
                    isAuthenticated: false,
                    requiresMfa: false,
                    mfaToken: null,
                  });
                  return of(null);
                }),
                map(() => void 0)
              )
            )
          )
        ),

        verifyMfa: rxMethod<{ code: string; rememberDevice?: boolean }>(
          pipe(
            tap(() => patchState(store, { loading: true, error: null })),
            switchMap(({ code, rememberDevice }) => {
              const token = store.mfaToken();
              if (!token) {
                patchState(store, { loading: false, error: 'Thiếu MFA token — đăng nhập lại' });
                return of(null);
              }
              return authService.verifyMfa(token, code, !!rememberDevice).pipe(
                tap((result) => {
                  if (result.requiresMfa) {
                    patchState(store, { loading: false, error: 'MFA chưa hoàn tất' });
                    return;
                  }
                  completeLogin(result);
                }),
                catchError((err: unknown) => {
                  patchState(store, {
                    loading: false,
                    error: extractErrorMessage(err),
                  });
                  return of(null);
                }),
                map(() => void 0)
              );
            })
          )
        ),

        cancelMfa(): void {
          patchState(store, { requiresMfa: false, mfaToken: null, error: null, loading: false });
        },

        logout(): void {
          authService.logout().subscribe({
            error: () => void 0,
            complete: () => void 0,
          });
          storage.removeItem('token');
          storage.removeItem('user');
          storage.removeItem('tenants');
          storage.removeItem('selectedTenantId');
          patchState(store, {
            user: null,
            token: null,
            tenants: [],
            selectedTenantId: null,
            loading: false,
            error: null,
            isAuthenticated: false,
            requiresMfa: false,
            mfaToken: null,
          });
          void router.navigateByUrl(environment.loginPath);
        },

        hasPermission(code: string): boolean {
          const perms = store.user()?.permissions ?? [];
          if (perms.includes('AUTHENTICATION.ADMIN.FULL')) return true;
          return perms.includes(code);
        },
      };
    }
  ),
  withHooks({
    onInit(store) {
      store.hydrateFromStorage();
    },
  })
);

export type AuthStoreInstance = InstanceType<typeof AuthStore>;
