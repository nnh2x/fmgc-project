import { computed, inject } from '@angular/core';
import { patchState, signalStore, withComputed, withMethods, withState } from '@ngrx/signals';
import { rxMethod } from '@ngrx/signals/rxjs-interop';
import { catchError, of, pipe, switchMap, tap } from 'rxjs';
import { NzMessageService } from 'ng-zorro-antd/message';
import { FulfillmentService } from '../services/fulfillment.service';
import { CreateFulfillmentRequest, Fulfillment } from '../models/fulfillment.model';

interface State {
  items: Fulfillment[];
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

export const FulfillmentStore = signalStore(
  { providedIn: 'root' },
  withState(initial),
  withComputed((s) => ({
    isEmpty: computed(() => !s.loading() && s.items().length === 0),
  })),
  withMethods((store, api = inject(FulfillmentService), message = inject(NzMessageService)) => ({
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
    create: rxMethod<CreateFulfillmentRequest>(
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

    startPicking: rxMethod<string>(
      pipe(
        switchMap((id) =>
          api.startPicking(id).pipe(
            tap(() => message.success('Bắt đầu pick thành công')),
            switchMap(() =>
              api.list({ page: store.page(), pageSize: store.pageSize() }).pipe(
                tap((page) => patchState(store, { items: page.items, total: page.totalCount })),
                catchError(() => of(null)),
              ),
            ),
            catchError((err) => {
              message.error(err?.error?.message ?? 'Bắt đầu pick thất bại');
              return of(null);
            }),
          ),
        ),
      ),
    ),

    completePicking: rxMethod<string>(
      pipe(
        switchMap((id) =>
          api.completePicking(id).pipe(
            tap(() => message.success('Xong pick thành công')),
            switchMap(() =>
              api.list({ page: store.page(), pageSize: store.pageSize() }).pipe(
                tap((page) => patchState(store, { items: page.items, total: page.totalCount })),
                catchError(() => of(null)),
              ),
            ),
            catchError((err) => {
              message.error(err?.error?.message ?? 'Xong pick thất bại');
              return of(null);
            }),
          ),
        ),
      ),
    ),

    startPacking: rxMethod<string>(
      pipe(
        switchMap((id) =>
          api.startPacking(id).pipe(
            tap(() => message.success('Bắt đầu pack thành công')),
            switchMap(() =>
              api.list({ page: store.page(), pageSize: store.pageSize() }).pipe(
                tap((page) => patchState(store, { items: page.items, total: page.totalCount })),
                catchError(() => of(null)),
              ),
            ),
            catchError((err) => {
              message.error(err?.error?.message ?? 'Bắt đầu pack thất bại');
              return of(null);
            }),
          ),
        ),
      ),
    ),

    completePacking: rxMethod<string>(
      pipe(
        switchMap((id) =>
          api.completePacking(id).pipe(
            tap(() => message.success('Xong pack thành công')),
            switchMap(() =>
              api.list({ page: store.page(), pageSize: store.pageSize() }).pipe(
                tap((page) => patchState(store, { items: page.items, total: page.totalCount })),
                catchError(() => of(null)),
              ),
            ),
            catchError((err) => {
              message.error(err?.error?.message ?? 'Xong pack thất bại');
              return of(null);
            }),
          ),
        ),
      ),
    ),
  })),
);
