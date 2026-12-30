import { computed, inject } from '@angular/core';
import { patchState, signalStore, withComputed, withMethods, withState } from '@ngrx/signals';
import { rxMethod } from '@ngrx/signals/rxjs-interop';
import { catchError, of, pipe, switchMap, tap } from 'rxjs';
import { NzMessageService } from 'ng-zorro-antd/message';
import { FeatureFlagService } from '../services/feature-flag.service';
import { CreateFeatureFlagRequest, FeatureFlag } from '../models/feature-flag.model';

export const FeatureFlagStore = signalStore(
  { providedIn: 'root' },
  withState({ items: [] as FeatureFlag[], total: 0, page: 1, pageSize: 20, loading: false }),
  withComputed(s => ({ isEmpty: computed(() => !s.loading() && s.items().length === 0) })),
  withMethods((store, api = inject(FeatureFlagService), message = inject(NzMessageService)) => ({
    load: rxMethod<void>(pipe(
      tap(() => patchState(store, { loading: true })),
      switchMap(() => api.list({ page: store.page(), pageSize: store.pageSize() }).pipe(
        tap(page => patchState(store, { items: page.items, total: page.totalCount, loading: false })),
        catchError(err => { message.error(err?.error?.message ?? 'Load fail'); patchState(store, { loading: false }); return of(null); }),
      )),
    )),
    create: rxMethod<CreateFeatureFlagRequest>(pipe(
      switchMap(body => api.create(body).pipe(
        tap(() => message.success('Đã lưu')),
        switchMap(() => api.list({ page: store.page(), pageSize: store.pageSize() }).pipe(
          tap(page => patchState(store, { items: page.items, total: page.totalCount })), catchError(() => of(null)))),
        catchError(err => { message.error(err?.error?.message ?? 'Create fail'); return of(null); }),
      )),
    )),
  })),
);
