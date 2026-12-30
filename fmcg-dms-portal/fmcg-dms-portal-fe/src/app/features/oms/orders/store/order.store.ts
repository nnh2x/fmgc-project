import { computed, inject } from '@angular/core';
import { patchState, signalStore, withComputed, withMethods, withState } from '@ngrx/signals';
import { rxMethod } from '@ngrx/signals/rxjs-interop';
import { catchError, of, pipe, switchMap, tap } from 'rxjs';
import { NzMessageService } from 'ng-zorro-antd/message';
import { OrderDetail, OrderHistory, OrderService } from '../services/order.service';
import { CreateOrderRequest, Order } from '../models/order.model';

export const OrderStore = signalStore(
  { providedIn: 'root' },
  withState({
    items: [] as Order[],
    total: 0,
    page: 1,
    pageSize: 20,
    loading: false,
    error: null as string | null,
    warehouses: [] as { id: string; code: string; name: string }[],
    detail: null as OrderDetail | null,
  }),
  withComputed((s) => ({ isEmpty: computed(() => !s.loading() && s.items().length === 0) })),
  withMethods((store, api = inject(OrderService), message = inject(NzMessageService)) => {
    const reload = () =>
      api.list({ page: store.page(), pageSize: store.pageSize() }).pipe(
        tap((page) => patchState(store, { items: page.items, total: page.totalCount, loading: false })),
        catchError(() => { patchState(store, { loading: false }); return of(null); }),
      );
    const act = (fn: (id: string) => any, ok: string) =>
      rxMethod<string>(pipe(
        switchMap((id) => fn(id).pipe(
          tap(() => message.success(ok)),
          switchMap(() => reload()),
          catchError((err) => { message.error(err?.error?.message ?? 'Fail'); return of(null); }),
        )),
      ));
    return {
      load: rxMethod<void>(pipe(
        tap(() => patchState(store, { loading: true, error: null })),
        switchMap(() => api.list({ page: store.page(), pageSize: store.pageSize() }).pipe(
          tap((page) => patchState(store, { items: page.items, total: page.totalCount, loading: false })),
          catchError((err) => {
            const msg = err?.error?.message ?? 'Load failed';
            patchState(store, { loading: false, error: msg });
            message.error(msg);
            return of(null);
          }),
        )),
      )),
      loadWarehouses: rxMethod<void>(pipe(
        switchMap(() => api.listWarehouses().pipe(
          tap((warehouses) => patchState(store, { warehouses })),
          catchError(() => of(null)),
        )),
      )),
      loadDetail: rxMethod<string>(pipe(
        switchMap((id) => api.detail(id).pipe(
          tap((detail) => patchState(store, { detail })),
          catchError((err) => { message.error(err?.error?.message ?? 'Detail fail'); return of(null); }),
        )),
      )),
      setPage(page: number) { patchState(store, { page }); this.load(); },
      create: rxMethod<CreateOrderRequest>(pipe(
        switchMap((body) => api.create(body).pipe(
          tap(() => message.success('Đã tạo đơn')),
          switchMap(() => reload()),
          catchError((err) => { message.error(err?.error?.message ?? 'Create failed'); return of(null); }),
        )),
      )),
      submit: act((id) => api.submit(id), 'Đã submit'),
      confirm: act((id) => api.confirm(id), 'Đã confirm'),
      cancel: act((id) => api.cancel(id), 'Đã hủy'),
      unhold: act((id) => api.unhold(id), 'Đã unhold'),
      allocate: rxMethod<{ id: string; warehouseId: string }>(pipe(
        switchMap(({ id, warehouseId }) => api.allocate(id, warehouseId).pipe(
          tap(() => message.success('Đã allocate')),
          switchMap(() => reload()),
          catchError((err) => { message.error(err?.error?.message ?? 'Allocate failed'); return of(null); }),
        )),
      )),
      hold: rxMethod<{ id: string; reason: string }>(pipe(
        switchMap(({ id, reason }) => api.hold(id, reason).pipe(
          tap(() => message.success('Đã hold')),
          switchMap(() => reload()),
          catchError((err) => { message.error(err?.error?.message ?? 'Hold failed'); return of(null); }),
        )),
      )),
      applyPromo: rxMethod<{ id: string; promotionCode: string }>(pipe(
        switchMap(({ id, promotionCode }) => api.applyPromo(id, promotionCode).pipe(
          tap(() => message.success('Đã apply promo')),
          switchMap(() => reload()),
          catchError((err) => { message.error(err?.error?.message ?? 'Promo failed'); return of(null); }),
        )),
      )),
    };
  }),
);
