import { computed, inject } from '@angular/core';
import { patchState, signalStore, withComputed, withMethods, withState } from '@ngrx/signals';
import { rxMethod } from '@ngrx/signals/rxjs-interop';
import { catchError, of, pipe, switchMap, tap } from 'rxjs';
import { NzMessageService } from 'ng-zorro-antd/message';
import { OutletService, UpdateOutletRequest } from '../services/outlet.service';
import { CreateOutletRequest, Outlet } from '../models/outlet.model';

export const OutletStore = signalStore(
  { providedIn: 'root' },
  withState({
    items: [] as Outlet[], total: 0, page: 1, pageSize: 20, search: null as string | null, loading: false,
  }),
  withComputed((s) => ({ isEmpty: computed(() => !s.loading() && s.items().length === 0) })),
  withMethods((store, api = inject(OutletService), message = inject(NzMessageService)) => {
    const reload = () =>
      api.list({ page: store.page(), pageSize: store.pageSize(), search: store.search() }).pipe(
        tap((page) => patchState(store, { items: page.items, total: page.totalCount, loading: false })),
        catchError(() => {
          patchState(store, { loading: false });
          return of(null);
        }),
      );
    return {
      load: rxMethod<void>(
        pipe(
          tap(() => patchState(store, { loading: true })),
          switchMap(() =>
            api.list({ page: store.page(), pageSize: store.pageSize(), search: store.search() }).pipe(
              tap((page) => patchState(store, { items: page.items, total: page.totalCount, loading: false })),
              catchError((err) => {
                message.error(err?.error?.message ?? 'Load failed');
                patchState(store, { loading: false });
                return of(null);
              }),
            ),
          ),
        ),
      ),
      create: rxMethod<CreateOutletRequest>(
        pipe(
          switchMap((body) =>
            api.create(body).pipe(
              tap(() => message.success('Đã tạo outlet')),
              switchMap(() => reload()),
              catchError((err) => {
                message.error(err?.error?.message ?? 'Create failed');
                return of(null);
              }),
            ),
          ),
        ),
      ),
      update: rxMethod<{ id: string; body: UpdateOutletRequest }>(
        pipe(
          switchMap(({ id, body }) =>
            api.update(id, body).pipe(
              tap(() => message.success('Đã cập nhật outlet')),
              switchMap(() => reload()),
              catchError((err) => {
                message.error(err?.error?.message ?? 'Update failed');
                return of(null);
              }),
            ),
          ),
        ),
      ),
    };
  }),
);
