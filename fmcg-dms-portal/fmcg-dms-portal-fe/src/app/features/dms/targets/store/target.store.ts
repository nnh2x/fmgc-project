import { computed, inject } from '@angular/core';
import { patchState, signalStore, withComputed, withMethods, withState } from '@ngrx/signals';
import { rxMethod } from '@ngrx/signals/rxjs-interop';
import { catchError, of, pipe, switchMap, tap } from 'rxjs';
import { NzMessageService } from 'ng-zorro-antd/message';
import { SalesTargetService } from '../services/target.service';
import { CreateSalesTargetRequest, SalesTarget } from '../models/target.model';

interface State {
  items: SalesTarget[];
  total: number;
  page: number;
  pageSize: number;
  loading: boolean;
  error: string | null;
}

export const SalesTargetStore = signalStore(
  { providedIn: 'root' },
  withState<State>({ items: [], total: 0, page: 1, pageSize: 20, loading: false, error: null }),
  withComputed((s) => ({ isEmpty: computed(() => !s.loading() && s.items().length === 0) })),
  withMethods((store, api = inject(SalesTargetService), message = inject(NzMessageService)) => ({
    load: rxMethod<void>(
      pipe(
        tap(() => patchState(store, { loading: true, error: null })),
        switchMap(() =>
          api.list({ page: store.page(), pageSize: store.pageSize() }).pipe(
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
    create: rxMethod<CreateSalesTargetRequest>(
      pipe(
        switchMap((body) =>
          api.create(body).pipe(
            tap(() => message.success('Đã lưu')),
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

    setActual: rxMethod<{ id: string; body?: Record<string, unknown> }>(
      pipe(
        switchMap(({ id, body }) =>
          api.setActual(id, body ?? {}).pipe(
            tap(() => message.success('Set actual OK')),
            switchMap(() =>
              api.list({ page: store.page(), pageSize: store.pageSize() }).pipe(
                tap((page) => patchState(store, { items: page.items, total: page.totalCount })),
                catchError(() => of(null)),
              ),
            ),
            catchError((err) => {
              message.error(err?.error?.message ?? 'Set actual failed');
              return of(null);
            }),
          ),
        ),
      ),
    ),
  })),
);
