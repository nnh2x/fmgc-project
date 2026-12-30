import { computed, inject } from '@angular/core';
import { patchState, signalStore, withComputed, withMethods, withState } from '@ngrx/signals';
import { rxMethod } from '@ngrx/signals/rxjs-interop';
import { catchError, of, pipe, switchMap, tap } from 'rxjs';
import { NzMessageService } from 'ng-zorro-antd/message';
import { TenantService } from '../services/tenant.service';
import { CreateTenantRequest, Tenant, TenantMember } from '../models/tenant.model';

export const TenantStore = signalStore(
  { providedIn: 'root' },
  withState({
    items: [] as Tenant[],
    total: 0,
    page: 1,
    pageSize: 20,
    loading: false,
    members: [] as TenantMember[],
    membersLoading: false,
  }),
  withComputed((s) => ({ isEmpty: computed(() => !s.loading() && s.items().length === 0) })),
  withMethods((store, api = inject(TenantService), message = inject(NzMessageService)) => ({
    load: rxMethod<void>(
      pipe(
        tap(() => patchState(store, { loading: true })),
        switchMap(() =>
          api.list({ page: store.page(), pageSize: store.pageSize() }).pipe(
            tap((page) =>
              patchState(store, { items: page.items, total: page.totalCount, loading: false }),
            ),
            catchError((err) => {
              message.error(err?.error?.message ?? 'Load tenants failed');
              patchState(store, { loading: false });
              return of(null);
            }),
          ),
        ),
      ),
    ),
    create: rxMethod<CreateTenantRequest>(
      pipe(
        switchMap((body) =>
          api.create(body).pipe(
            tap(() => message.success('Đã tạo tenant')),
            switchMap(() =>
              api.list({ page: store.page(), pageSize: store.pageSize() }).pipe(
                tap((page) => patchState(store, { items: page.items, total: page.totalCount })),
                catchError(() => of(null)),
              ),
            ),
            catchError((err) => {
              message.error(err?.error?.message ?? 'Create failed');
              return of(null);
            }),
          ),
        ),
      ),
    ),
    loadMembers: rxMethod<string>(
      pipe(
        tap(() => patchState(store, { membersLoading: true })),
        switchMap((id) =>
          api.members(id).pipe(
            tap((members) => patchState(store, { members, membersLoading: false })),
            catchError((err) => {
              message.error(err?.error?.message ?? 'Load members failed');
              patchState(store, { membersLoading: false, members: [] });
              return of(null);
            }),
          ),
        ),
      ),
    ),
  })),
);
