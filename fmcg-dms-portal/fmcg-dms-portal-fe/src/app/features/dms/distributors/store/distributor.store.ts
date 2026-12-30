import { computed, inject } from '@angular/core';
import { patchState, signalStore, withComputed, withMethods, withState } from '@ngrx/signals';
import { rxMethod } from '@ngrx/signals/rxjs-interop';
import { pipe, switchMap, tap, catchError, of } from 'rxjs';
import { DistributorService } from '../services/distributor.service';
import { CreateDistributorRequest, Distributor } from '../models/distributor.model';
import { NzMessageService } from 'ng-zorro-antd/message';

interface State {
  items: Distributor[];
  total: number;
  page: number;
  pageSize: number;
  search: string | null;
  loading: boolean;
  error: string | null;
}

const initial: State = {
  items: [],
  total: 0,
  page: 1,
  pageSize: 20,
  search: null,
  loading: false,
  error: null,
};

export const DistributorStore = signalStore(
  { providedIn: 'root' },
  withState(initial),
  withComputed((store) => ({
    isEmpty: computed(() => !store.loading() && store.items().length === 0),
  })),
  withMethods((store, api = inject(DistributorService), message = inject(NzMessageService)) => ({
    load: rxMethod<void>(
      pipe(
        tap(() => patchState(store, { loading: true, error: null })),
        switchMap(() =>
          api.list({ page: store.page(), pageSize: store.pageSize(), search: store.search() }).pipe(
            tap((page) =>
              patchState(store, {
                items: page.items,
                total: page.totalCount,
                loading: false,
              })
            ),
            catchError((err) => {
              const msg = err?.error?.message ?? 'Không tải được danh sách NPP';
              patchState(store, { loading: false, error: msg });
              message.error(msg);
              return of(null);
            })
          )
        )
      )
    ),
    setSearch(search: string | null) {
      patchState(store, { search, page: 1 });
      this.load();
    },
    setPage(page: number) {
      patchState(store, { page });
      this.load();
    },
    create: rxMethod<CreateDistributorRequest>(
      pipe(
        tap(() => patchState(store, { loading: true })),
        switchMap((body) =>
          api.create(body).pipe(
            tap(() => {
              message.success('Đã tạo nhà phân phối');
              patchState(store, { loading: false });
              // reload
            }),
            switchMap(() =>
              api.list({ page: store.page(), pageSize: store.pageSize(), search: store.search() }).pipe(
                tap((page) =>
                  patchState(store, {
                    items: page.items,
                    total: page.totalCount,
                    loading: false,
                  })
                ),
                catchError((err) => {
                  message.error(err?.error?.message ?? 'Tạo thất bại');
                  patchState(store, { loading: false });
                  return of(null);
                })
              )
            ),
            catchError((err) => {
              message.error(err?.error?.message ?? 'Tạo thất bại');
              patchState(store, { loading: false });
              return of(null);
            })
          )
        )
      )
    ),
  }))
);
