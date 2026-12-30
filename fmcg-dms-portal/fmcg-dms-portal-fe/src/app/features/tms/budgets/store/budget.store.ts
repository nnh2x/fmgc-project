import { computed, inject } from '@angular/core';
import { patchState, signalStore, withComputed, withMethods, withState } from '@ngrx/signals';
import { rxMethod } from '@ngrx/signals/rxjs-interop';
import { catchError, of, pipe, switchMap, tap } from 'rxjs';
import { NzMessageService } from 'ng-zorro-antd/message';
import { TradeBudgetService } from '../services/budget.service';
import { CreateTradeBudgetRequest, TradeBudget } from '../models/budget.model';

export const TradeBudgetStore = signalStore(
  { providedIn: 'root' },
  withState({ items: [] as TradeBudget[], total: 0, page: 1, pageSize: 20, loading: false, error: null as string | null }),
  withComputed((s) => ({ isEmpty: computed(() => !s.loading() && s.items().length === 0) })),
  withMethods((store, api = inject(TradeBudgetService), message = inject(NzMessageService)) => {
    const reload = () =>
      api.list({ page: store.page(), pageSize: store.pageSize() }).pipe(
        tap((page) => patchState(store, { items: page.items, total: page.totalCount, loading: false })),
        catchError(() => { patchState(store, { loading: false }); return of(null); }),
      );
    return {
      load: rxMethod<void>(pipe(
        tap(() => patchState(store, { loading: true })),
        switchMap(() => api.list({ page: store.page(), pageSize: store.pageSize() }).pipe(
          tap((page) => patchState(store, { items: page.items, total: page.totalCount, loading: false })),
          catchError((err) => { message.error(err?.error?.message ?? 'Load failed'); patchState(store, { loading: false }); return of(null); }),
        )),
      )),
      create: rxMethod<CreateTradeBudgetRequest>(pipe(
        switchMap((body) => api.create(body).pipe(
          tap(() => message.success('Đã tạo ngân sách')),
          switchMap(() => reload()),
          catchError((err) => { message.error(err?.error?.message ?? 'Create failed'); return of(null); }),
        )),
      )),
      commit: rxMethod<{ id: string; amount: number }>(pipe(
        switchMap(({ id, amount }) => api.commit(id, amount).pipe(
          tap(() => message.success('Đã commit ngân sách')),
          switchMap(() => reload()),
          catchError((err) => { message.error(err?.error?.message ?? 'Commit failed'); return of(null); }),
        )),
      )),
      postActual: rxMethod<{ id: string; amount: number }>(pipe(
        switchMap(({ id, amount }) => api.postActual(id, amount).pipe(
          tap(() => message.success('Đã ghi actual')),
          switchMap(() => reload()),
          catchError((err) => { message.error(err?.error?.message ?? 'Actual failed'); return of(null); }),
        )),
      )),
    };
  }),
);
