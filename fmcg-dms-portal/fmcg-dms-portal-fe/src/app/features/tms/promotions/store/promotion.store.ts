import { computed, inject } from '@angular/core';
import { patchState, signalStore, withComputed, withMethods, withState } from '@ngrx/signals';
import { rxMethod } from '@ngrx/signals/rxjs-interop';
import { catchError, of, pipe, switchMap, tap } from 'rxjs';
import { NzMessageService } from 'ng-zorro-antd/message';
import { PromotionService } from '../services/promotion.service';
import { CreatePromotionRequest, Promotion } from '../models/promotion.model';

interface State {
  items: Promotion[];
  total: number;
  page: number;
  pageSize: number;
  loading: boolean;
  error: string | null;
}

export const PromotionStore = signalStore(
  { providedIn: 'root' },
  withState<State>({ items: [], total: 0, page: 1, pageSize: 20, loading: false, error: null }),
  withComputed((s) => ({ isEmpty: computed(() => !s.loading() && s.items().length === 0) })),
  withMethods((store, api = inject(PromotionService), message = inject(NzMessageService)) => {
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
      create: rxMethod<CreatePromotionRequest>(
        pipe(
          switchMap((body) =>
            api.create(body).pipe(
              tap(() => message.success('Đã tạo promo')),
              switchMap(() => reload()),
              catchError((err) => {
                message.error(err?.error?.message ?? 'Create failed');
                return of(null);
              }),
            ),
          ),
        ),
      ),
      activate: rxMethod<string>(
        pipe(
          switchMap((id) =>
            api.activate(id).pipe(
              tap(() => message.success('Đã activate')),
              switchMap(() => reload()),
              catchError((err) => {
                message.error(err?.error?.message ?? 'Activate failed');
                return of(null);
              }),
            ),
          ),
        ),
      ),
    };
  }),
);
