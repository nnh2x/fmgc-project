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
  lookupDistributorId: string | null;
}

export const CreditLimitStore = signalStore(
  { providedIn: 'root' },
  withState<State>({
    items: [], total: 0, page: 1, pageSize: 20, loading: false, error: null, lookupDistributorId: null,
  }),
  withComputed((s) => ({ isEmpty: computed(() => !s.loading() && s.items().length === 0) })),
  withMethods((store, api = inject(CreditLimitService), message = inject(NzMessageService)) => ({
    load: rxMethod<void>(
      pipe(
        tap(() => patchState(store, { loading: true })),
        switchMap(() => {
          const id = store.lookupDistributorId();
          if (!id) {
            patchState(store, { loading: false });
            return of(null);
          }
          return api.get(id).pipe(
            tap((row) => {
              const items = row ? [row] : [];
              patchState(store, { items, total: items.length, loading: false });
            }),
            catchError((err) => {
              message.error(err?.error?.message ?? 'Load credit failed');
              patchState(store, { loading: false, items: [] });
              return of(null);
            }),
          );
        }),
      ),
    ),
    setLookup(distributorId: string) {
      patchState(store, { lookupDistributorId: distributorId });
      this.load();
    },
    create: rxMethod<CreateCreditLimitRequest>(
      pipe(
        switchMap((body) =>
          api.create(body).pipe(
            tap((row) => {
              message.success('Đã lưu credit');
              patchState(store, {
                items: [row],
                total: 1,
                lookupDistributorId: String((body as any).distributorId),
              });
            }),
            catchError((err) => {
              message.error(err?.error?.message ?? 'Save failed');
              return of(null);
            }),
          ),
        ),
      ),
    ),
  })),
);
