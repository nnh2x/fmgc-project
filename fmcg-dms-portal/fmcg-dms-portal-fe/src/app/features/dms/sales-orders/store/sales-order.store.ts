import { computed, inject } from '@angular/core';
import { patchState, signalStore, withComputed, withMethods, withState } from '@ngrx/signals';
import { rxMethod } from '@ngrx/signals/rxjs-interop';
import { catchError, of, pipe, switchMap, tap } from 'rxjs';
import { NzMessageService } from 'ng-zorro-antd/message';
import { SalesOrderService } from '../services/sales-order.service';
import { CreateSalesOrderRequest, SalesOrder } from '../models/sales-order.model';

interface State {
  items: SalesOrder[];
  total: number;
  page: number;
  pageSize: number;
  search: string | null;
  loading: boolean;
}

export const SalesOrderStore = signalStore(
  { providedIn: 'root' },
  withState<State>({ items: [], total: 0, page: 1, pageSize: 20, search: null, loading: false }),
  withComputed((store) => ({
    isEmpty: computed(() => !store.loading() && store.items().length === 0),
  })),
  withMethods((store, api = inject(SalesOrderService), message = inject(NzMessageService)) => {
    const reload = () =>
      api.list({ page: store.page(), pageSize: store.pageSize(), search: store.search() }).pipe(
        tap((page) => patchState(store, { items: page.items, total: page.totalCount, loading: false })),
        catchError(() => {
          patchState(store, { loading: false });
          return of(null);
        }),
      );

    const act = (fn: (id: string) => any, ok: string) =>
      rxMethod<string>(
        pipe(
          switchMap((id) =>
            fn(id).pipe(
              tap(() => message.success(ok)),
              switchMap(() => reload()),
              catchError((err) => {
                message.error(err?.error?.message ?? 'Failed');
                return of(null);
              }),
            ),
          ),
        ),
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
      create: rxMethod<CreateSalesOrderRequest>(
        pipe(
          switchMap((body) =>
            api.create(body).pipe(
              tap(() => message.success('Đã tạo đơn field')),
              switchMap(() => reload()),
              catchError((err) => {
                message.error(err?.error?.message ?? 'Create failed');
                return of(null);
              }),
            ),
          ),
        ),
      ),
      submit: act((id) => api.submit(id), 'Đã submit'),
      approve: act((id) => api.approve(id), 'Đã duyệt'),
      cancel: act((id) => api.cancel(id), 'Đã hủy'),
      pushToOms: rxMethod<string>(
        pipe(
          switchMap((id) =>
            api.pushToOms(id).pipe(
              tap(() => message.success('Đã đẩy sang OMS')),
              switchMap(() => reload()),
              catchError((err) => {
                message.error(err?.error?.message ?? 'Push OMS failed');
                return of(null);
              }),
            ),
          ),
        ),
      ),
    };
  }),
);
