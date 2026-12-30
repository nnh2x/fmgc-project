import { computed, inject } from '@angular/core';
import { patchState, signalStore, withComputed, withMethods, withState } from '@ngrx/signals';
import { rxMethod } from '@ngrx/signals/rxjs-interop';
import { catchError, of, pipe, switchMap, tap } from 'rxjs';
import { NzMessageService } from 'ng-zorro-antd/message';
import { UserScopeService } from '../services/scope.service';
import { CreateUserScopeRequest, UserScope } from '../models/scope.model';

interface State {
  items: UserScope[];
  total: number;
  page: number;
  pageSize: number;
  loading: boolean;
  error: string | null;
  userId: string | null;
}

export const UserScopeStore = signalStore(
  { providedIn: 'root' },
  withState<State>({ items: [], total: 0, page: 1, pageSize: 20, loading: false, error: null, userId: null }),
  withComputed((s) => ({ isEmpty: computed(() => !s.loading() && s.items().length === 0) })),
  withMethods((store, api = inject(UserScopeService), message = inject(NzMessageService)) => ({
    load: rxMethod<void>(
      pipe(
        tap(() => patchState(store, { loading: true })),
        switchMap(() => {
          const uid = store.userId();
          if (!uid) {
            patchState(store, { loading: false, items: [], total: 0 });
            return of(null);
          }
          return api.listForUser(uid, { page: store.page(), pageSize: store.pageSize() }).pipe(
            tap((page) => patchState(store, { items: page.items, total: page.totalCount, loading: false })),
            catchError((err) => {
              message.error(err?.error?.message ?? 'Load scopes failed');
              patchState(store, { loading: false });
              return of(null);
            }),
          );
        }),
      ),
    ),
    setUser(userId: string) {
      patchState(store, { userId, page: 1 });
      this.load();
    },
    create: rxMethod<CreateUserScopeRequest>(
      pipe(
        switchMap((body) =>
          api.create(body).pipe(
            tap(() => message.success('Đã gán scope')),
            tap(() => {
              const uid = String((body as any).userId || store.userId());
              if (uid) patchState(store, { userId: uid });
            }),
            switchMap(() => {
              const uid = store.userId();
              if (!uid) return of(null);
              return api.listForUser(uid).pipe(
                tap((page) => patchState(store, { items: page.items, total: page.totalCount })),
                catchError(() => of(null)),
              );
            }),
            catchError((err) => {
              message.error(err?.error?.message ?? 'Assign failed');
              return of(null);
            }),
          ),
        ),
      ),
    ),
    deactivate: rxMethod<string>(
      pipe(
        switchMap((id) =>
          api.deactivate(id).pipe(
            tap(() => message.success('Đã deactivate')),
            switchMap(() => {
              const uid = store.userId();
              if (!uid) return of(null);
              return api.listForUser(uid).pipe(
                tap((page) => patchState(store, { items: page.items, total: page.totalCount })),
                catchError(() => of(null)),
              );
            }),
            catchError((err) => {
              message.error(err?.error?.message ?? 'Deactivate failed');
              return of(null);
            }),
          ),
        ),
      ),
    ),
  })),
);
