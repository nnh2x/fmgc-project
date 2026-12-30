import { computed, inject } from '@angular/core';
import { patchState, signalStore, withComputed, withMethods, withState } from '@ngrx/signals';
import { rxMethod } from '@ngrx/signals/rxjs-interop';
import { catchError, of, pipe, switchMap, tap } from 'rxjs';
import { NzMessageService } from 'ng-zorro-antd/message';
import { ExecutionService } from '../services/execution.service';
import { CreateExecutionRequest, Execution } from '../models/execution.model';

export const ExecutionStore = signalStore(
  { providedIn: 'root' },
  withState({ items: [] as Execution[], total: 0, page: 1, pageSize: 20, loading: false, error: null as string | null }),
  withComputed((s) => ({ isEmpty: computed(() => !s.loading() && s.items().length === 0) })),
  withMethods((store, api = inject(ExecutionService), message = inject(NzMessageService)) => ({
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
    create: rxMethod<CreateExecutionRequest>(
      pipe(
        switchMap((body) =>
          api.create(body).pipe(
            tap(() => message.success('Đã tạo task')),
            switchMap(() =>
              api.list({ page: store.page(), pageSize: store.pageSize() }).pipe(
                tap((page) => patchState(store, { items: page.items, total: page.totalCount })),
                catchError(() => of(null)),
              ),
            ),
            catchError((err) => {
              message.error(err?.error?.message ?? 'Create failed');
              return of(null);
            }),
          ),
        ),
      ),
    ),
    submit: rxMethod<{ id: string; body?: { complianceScore?: number; notes?: string } }>(
      pipe(
        switchMap(({ id, body }) =>
          api.submit(id, body ?? { complianceScore: 80 }).pipe(
            tap(() => message.success('Đã submit execution')),
            switchMap(() =>
              api.list({ page: store.page(), pageSize: store.pageSize() }).pipe(
                tap((page) => patchState(store, { items: page.items, total: page.totalCount })),
                catchError(() => of(null)),
              ),
            ),
            catchError((err) => {
              message.error(err?.error?.message ?? 'Submit failed');
              return of(null);
            }),
          ),
        ),
      ),
    ),
  })),
);
