import { computed, inject } from '@angular/core';
import { patchState, signalStore, withComputed, withMethods, withState } from '@ngrx/signals';
import { rxMethod } from '@ngrx/signals/rxjs-interop';
import { catchError, of, pipe, switchMap, tap } from 'rxjs';
import { NzMessageService } from 'ng-zorro-antd/message';
import { StockMovementService } from '../services/stock-movement.service';
import { StockMovement } from '../models/stock-movement.model';

export const StockMovementStore = signalStore(
  { providedIn: 'root' },
  withState({ items: [] as StockMovement[], total: 0, page: 1, pageSize: 20, loading: false }),
  withComputed((s) => ({ isEmpty: computed(() => !s.loading() && s.items().length === 0) })),
  withMethods((store, api = inject(StockMovementService), message = inject(NzMessageService)) => ({
    load: rxMethod<void>(
      pipe(
        tap(() => patchState(store, { loading: true })),
        switchMap(() =>
          api.list({ page: store.page(), pageSize: store.pageSize() }).pipe(
            tap((page) =>
              patchState(store, { items: page.items, total: page.totalCount, loading: false }),
            ),
            catchError((err) => {
              message.error(err?.error?.message ?? 'Load fail');
              patchState(store, { loading: false });
              return of(null);
            }),
          ),
        ),
      ),
    ),
  })),
);
