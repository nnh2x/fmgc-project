import { computed, inject } from '@angular/core';
import { patchState, signalStore, withComputed, withMethods, withState } from '@ngrx/signals';
import { rxMethod } from '@ngrx/signals/rxjs-interop';
import { catchError, of, pipe, switchMap, tap } from 'rxjs';
import { NzMessageService } from 'ng-zorro-antd/message';
import { CreditLimitService } from '../services/credit.service';
import { CreateCreditLimitRequest, CreditLimit } from '../models/credit.model';

interface State {
  items: CreditLimit[];
  total: number;
  page: number;
  pageSize: number;
  loading: boolean;
  error: string | null;
  filterDistributorId: string | null;
}

export const CreditLimitStore = signalStore(
  { providedIn: 'root' },
  withState<State>({
    items: [],
    total: 0,
    page: 1,
    pageSize: 50,
    loading: false,
    error: null,
    filterDistributorId: null,
  }),
  withComputed((s) => ({
    isEmpty: computed(() => !s.loading() && s.items().length === 0),
  })),
  withMethods((store, api = inject(CreditLimitService), message = inject(NzMessageService)) => ({
    load: rxMethod<void>(
      pipe(
        tap(() => patchState(store, { loading: true, error: null })),
        switchMap(() =>
          api
            .list({
              page: store.page(),
              pageSize: store.pageSize(),
              distributorId: store.filterDistributorId(),
            })
            .pipe(
              tap((page) =>
                patchState(store, {
                  items: page.items ?? [],
                  total: page.totalCount ?? page.items?.length ?? 0,
                  loading: false,
                }),
              ),
              catchError((err) => {
                message.error(err?.error?.message ?? 'Không tải được hạn mức công nợ');
                patchState(store, { loading: false, items: [], total: 0, error: 'load_failed' });
                return of(null);
              }),
            ),
        ),
      ),
    ),
    setFilter(distributorId: string | null) {
      patchState(store, { filterDistributorId: distributorId || null, page: 1 });
      this.load();
    },
    create: rxMethod<CreateCreditLimitRequest>(
      pipe(
        switchMap((body) =>
          api.create(body).pipe(
            tap(() => {
              message.success('Đã lưu hạn mức công nợ');
              patchState(store, {
                filterDistributorId: String((body as { distributorId?: string }).distributorId ?? store.filterDistributorId()),
              });
            }),
            switchMap(() =>
              api
                .list({
                  page: 1,
                  pageSize: store.pageSize(),
                  distributorId: store.filterDistributorId(),
                })
                .pipe(
                  tap((page) =>
                    patchState(store, {
                      items: page.items ?? [],
                      total: page.totalCount ?? 0,
                      page: 1,
                    }),
                  ),
                  catchError(() => of(null)),
                ),
            ),
            catchError((err) => {
              message.error(err?.error?.message ?? 'Lưu thất bại');
              return of(null);
            }),
          ),
        ),
      ),
    ),
  })),
);
