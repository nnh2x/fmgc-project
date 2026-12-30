import { computed, inject } from '@angular/core';
import { patchState, signalStore, withComputed, withMethods, withState } from '@ngrx/signals';
import { rxMethod } from '@ngrx/signals/rxjs-interop';
import { catchError, of, pipe, switchMap, tap } from 'rxjs';
import { NzMessageService } from 'ng-zorro-antd/message';
import { CycleCountService } from '../services/cycle-count.service';
import { CreateCycleCountRequest, CycleCount } from '../models/cycle-count.model';

export const CycleCountStore = signalStore(
  { providedIn: 'root' },
  withState({ items: [] as CycleCount[], total: 0, page: 1, pageSize: 20, loading: false }),
  withComputed(s => ({ isEmpty: computed(() => !s.loading() && s.items().length === 0) })),
  withMethods((store, api = inject(CycleCountService), message = inject(NzMessageService)) => ({
    load: rxMethod<void>(pipe(
      tap(() => patchState(store, { loading: true })),
      switchMap(() => api.list({ page: store.page(), pageSize: store.pageSize() }).pipe(
        tap(page => patchState(store, { items: page.items, total: page.totalCount, loading: false })),
        catchError(err => { message.error(err?.error?.message ?? 'Load fail'); patchState(store, { loading: false }); return of(null); }),
      )),
    )),
    create: rxMethod<CreateCycleCountRequest>(pipe(
      switchMap(body => api.create(body).pipe(
        tap(() => message.success('Đã lưu')),
        switchMap(() => api.list({ page: store.page(), pageSize: store.pageSize() }).pipe(
          tap(page => patchState(store, { items: page.items, total: page.totalCount })), catchError(() => of(null)))),
        catchError(err => { message.error(err?.error?.message ?? 'Create fail'); return of(null); }),
      )),
    )),

    enterCount: rxMethod<{ id: string; body?: Record<string, unknown> }>(pipe(
      switchMap(({ id, body }) => api.enterCount(id, body ?? {}).pipe(
        tap(() => message.success('Nhập count')),
        switchMap(() => api.list({ page: store.page(), pageSize: store.pageSize() }).pipe(
          tap(page => patchState(store, { items: page.items, total: page.totalCount })), catchError(() => of(null)))),
        catchError(err => { message.error(err?.error?.message ?? 'Fail'); return of(null); }),
      )),
    )),

    post: rxMethod<string>(pipe(
      switchMap(id => api.post(id).pipe(
        tap(() => message.success('Post variance')),
        switchMap(() => api.list({ page: store.page(), pageSize: store.pageSize() }).pipe(
          tap(page => patchState(store, { items: page.items, total: page.totalCount })), catchError(() => of(null)))),
        catchError(err => { message.error(err?.error?.message ?? 'Fail'); return of(null); }),
      )),
    )),
  })),
);
