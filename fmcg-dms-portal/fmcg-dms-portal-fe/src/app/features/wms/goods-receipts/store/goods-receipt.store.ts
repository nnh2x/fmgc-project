import { computed, inject } from '@angular/core';
import { patchState, signalStore, withComputed, withMethods, withState } from '@ngrx/signals';
import { rxMethod } from '@ngrx/signals/rxjs-interop';
import { catchError, of, pipe, switchMap, tap } from 'rxjs';
import { NzMessageService } from 'ng-zorro-antd/message';
import { GoodsReceiptService } from '../services/goods-receipt.service';
import { CreateGoodsReceiptRequest, GoodsReceipt } from '../models/goods-receipt.model';

interface State {
  items: GoodsReceipt[];
  total: number;
  page: number;
  pageSize: number;
  loading: boolean;
  error: string | null;
}

const initial: State = {
  items: [],
  total: 0,
  page: 1,
  pageSize: 20,
  loading: false,
  error: null,
};

export const GoodsReceiptStore = signalStore(
  { providedIn: 'root' },
  withState(initial),
  withComputed((s) => ({
    isEmpty: computed(() => !s.loading() && s.items().length === 0),
  })),
  withMethods((store, api = inject(GoodsReceiptService), message = inject(NzMessageService)) => ({
    load: rxMethod<void>(
      pipe(
        tap(() => patchState(store, { loading: true, error: null })),
        switchMap(() =>
          api.list({ page: store.page(), pageSize: store.pageSize() }).pipe(
            tap((page) =>
              patchState(store, {
                items: page.items,
                total: page.totalCount,
                loading: false,
              }),
            ),
            catchError((err) => {
              const msg = err?.error?.message ?? 'Load failed';
              patchState(store, { loading: false, error: msg });
              message.error(msg);
              return of(null);
            }),
          ),
        ),
      ),
    ),
    setPage(page: number) {
      patchState(store, { page });
      this.load();
    },
    create: rxMethod<CreateGoodsReceiptRequest>(
      pipe(
        tap(() => patchState(store, { loading: true })),
        switchMap((body) =>
          api.create(body).pipe(
            tap(() => message.success('Đã lưu')),
            switchMap(() =>
              api.list({ page: store.page(), pageSize: store.pageSize() }).pipe(
                tap((page) =>
                  patchState(store, {
                    items: page.items,
                    total: page.totalCount,
                    loading: false,
                  }),
                ),
                catchError((err) => {
                  message.error(err?.error?.message ?? 'Reload failed');
                  patchState(store, { loading: false });
                  return of(null);
                }),
              ),
            ),
            catchError((err) => {
              message.error(err?.error?.message ?? 'Create failed');
              patchState(store, { loading: false });
              return of(null);
            }),
          ),
        ),
      ),
    ),

    confirm: rxMethod<string>(
      pipe(
        switchMap((id) =>
          api.confirm(id).pipe(
            tap(() => message.success('Confirm nhập thành công')),
            switchMap(() =>
              api.list({ page: store.page(), pageSize: store.pageSize() }).pipe(
                tap((page) => patchState(store, { items: page.items, total: page.totalCount })),
                catchError(() => of(null)),
              ),
            ),
            catchError((err) => {
              message.error(err?.error?.message ?? 'Confirm nhập thất bại');
              return of(null);
            }),
          ),
        ),
      ),
    ),
  })),
);
