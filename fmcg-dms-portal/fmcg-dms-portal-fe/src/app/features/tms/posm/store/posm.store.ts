import { computed, inject } from '@angular/core';
import { patchState, signalStore, withComputed, withMethods, withState } from '@ngrx/signals';
import { rxMethod } from '@ngrx/signals/rxjs-interop';
import { catchError, of, pipe, switchMap, tap } from 'rxjs';
import { NzMessageService } from 'ng-zorro-antd/message';
import { PosmService } from '../services/posm.service';
import { CreatePosmRequest, Posm } from '../models/posm.model';

export const PosmStore = signalStore(
  { providedIn: 'root' },
  withState({ items: [] as Posm[], total: 0, page: 1, pageSize: 20, loading: false }),
  withComputed((s) => ({ isEmpty: computed(() => !s.loading() && s.items().length === 0) })),
  withMethods((store, api = inject(PosmService), message = inject(NzMessageService)) => {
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
      create: rxMethod<CreatePosmRequest>(pipe(
        switchMap((body) => api.create(body).pipe(
          tap(() => message.success('Đã tạo POSM')),
          switchMap(() => reload()),
          catchError((err) => { message.error(err?.error?.message ?? 'Create failed'); return of(null); }),
        )),
      )),
      adjust: rxMethod<{ id: string; delta: number }>(pipe(
        switchMap(({ id, delta }) => api.adjust(id, delta).pipe(
          tap(() => message.success('Đã adjust POSM')),
          switchMap(() => reload()),
          catchError((err) => { message.error(err?.error?.message ?? 'Adjust failed'); return of(null); }),
        )),
      )),
    };
  }),
);
