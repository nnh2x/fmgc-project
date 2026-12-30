import { computed, inject } from '@angular/core';
import { patchState, signalStore, withComputed, withMethods, withState } from '@ngrx/signals';
import { rxMethod } from '@ngrx/signals/rxjs-interop';
import { catchError, of, pipe, switchMap, tap } from 'rxjs';
import { NzMessageService } from 'ng-zorro-antd/message';
import { ShipmentService } from '../services/shipment.service';
import { CreateShipmentRequest, Shipment } from '../models/shipment.model';

interface State {
  items: Shipment[];
  total: number;
  page: number;
  pageSize: number;
  loading: boolean;
  error: string | null;
}

export const ShipmentStore = signalStore(
  { providedIn: 'root' },
  withState<State>({ items: [], total: 0, page: 1, pageSize: 20, loading: false, error: null }),
  withComputed((s) => ({ isEmpty: computed(() => !s.loading() && s.items().length === 0) })),
  withMethods((store, api = inject(ShipmentService), message = inject(NzMessageService)) => {
    const reload = () =>
      api.list({ page: store.page(), pageSize: store.pageSize() }).pipe(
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
      create: rxMethod<CreateShipmentRequest>(
        pipe(
          switchMap((body) =>
            api.create(body).pipe(
              tap(() => message.success('Đã tạo vận đơn')),
              switchMap(() => reload()),
              catchError((err) => {
                message.error(err?.error?.message ?? 'Create failed');
                return of(null);
              }),
            ),
          ),
        ),
      ),
      updateStatus: rxMethod<{ id: string; status: string; podNote?: string | null }>(
        pipe(
          switchMap(({ id, status, podNote }) =>
            api.updateStatus(id, status, podNote).pipe(
              tap(() => message.success(`Status → ${status}`)),
              switchMap(() => reload()),
              catchError((err) => {
                message.error(err?.error?.message ?? 'Update status failed');
                return of(null);
              }),
            ),
          ),
        ),
      ),
    };
  }),
);
