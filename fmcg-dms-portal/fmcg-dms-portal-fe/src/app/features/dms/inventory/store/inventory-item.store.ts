import { computed, inject } from '@angular/core';
import { patchState, signalStore, withComputed, withMethods, withState } from '@ngrx/signals';
import { rxMethod } from '@ngrx/signals/rxjs-interop';
import { catchError, of, pipe, switchMap, tap } from 'rxjs';
import { NzMessageService } from 'ng-zorro-antd/message';
import { InventoryItemService } from '../services/inventory-item.service';
import { CreateInventoryItemRequest, InventoryItem } from '../models/inventory-item.model';

interface State {
  items: InventoryItem[];
  total: number;
  page: number;
  pageSize: number;
  search: string | null;
  loading: boolean;
}

export const InventoryItemStore = signalStore(
  { providedIn: 'root' },
  withState<State>({ items: [], total: 0, page: 1, pageSize: 20, search: null, loading: false }),
  withComputed((store) => ({
    isEmpty: computed(() => !store.loading() && store.items().length === 0),
  })),
  withMethods((store, api = inject(InventoryItemService), message = inject(NzMessageService)) => ({
    load: rxMethod<void>(
      pipe(
        tap(() => patchState(store, { loading: true })),
        switchMap(() =>
          api.list({ page: store.page(), pageSize: store.pageSize(), search: store.search() }).pipe(
            tap((page) => patchState(store, { items: page.items, total: page.totalCount, loading: false })),
            catchError((err) => {
              message.error(err?.error?.message ?? 'Load failed');
              patchState(store, { loading: false });
              return of(null);
            })
          )
        )
      )
    ),
    create: rxMethod<CreateInventoryItemRequest>(
      pipe(
        switchMap((body) =>
          api.create(body).pipe(
            tap(() => message.success('Created')),
            switchMap(() =>
              api.list({ page: store.page(), pageSize: store.pageSize(), search: store.search() }).pipe(
                tap((page) => patchState(store, { items: page.items, total: page.totalCount })),
                catchError(() => of(null))
              )
            ),
            catchError((err) => {
              message.error(err?.error?.message ?? 'Create failed');
              return of(null);
            })
          )
        )
      )
    ),
  }))
);
