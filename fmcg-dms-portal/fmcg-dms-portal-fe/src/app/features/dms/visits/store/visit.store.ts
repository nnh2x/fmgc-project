import { computed, inject } from '@angular/core';
import { patchState, signalStore, withComputed, withMethods, withState } from '@ngrx/signals';
import { rxMethod } from '@ngrx/signals/rxjs-interop';
import { catchError, of, pipe, switchMap, tap } from 'rxjs';
import { NzMessageService } from 'ng-zorro-antd/message';
import { VisitService } from '../services/visit.service';
import { CreateVisitRequest, Visit } from '../models/visit.model';

interface State {
  items: Visit[];
  total: number;
  page: number;
  pageSize: number;
  search: string | null;
  loading: boolean;
}

export const VisitStore = signalStore(
  { providedIn: 'root' },
  withState<State>({ items: [], total: 0, page: 1, pageSize: 20, search: null, loading: false }),
  withComputed((store) => ({
    isEmpty: computed(() => !store.loading() && store.items().length === 0),
  })),
  withMethods((store, api = inject(VisitService), message = inject(NzMessageService)) => {
    const reload = () =>
      api.list({ page: store.page(), pageSize: store.pageSize(), search: store.search() }).pipe(
        tap((page) => patchState(store, { items: page.items, total: page.totalCount, loading: false })),
        catchError(() => {
          patchState(store, { loading: false });
          return of(null);
        }),
      );

    const act = (fn: (id: string) => any, ok: string) =>
      rxMethod<string>(
        pipe(
          switchMap((id) =>
            fn(id).pipe(
              tap(() => message.success(ok)),
              switchMap(() => reload()),
              catchError((err) => {
                message.error(err?.error?.message ?? 'Failed');
                return of(null);
              }),
            ),
          ),
        ),
      );

    return {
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
              }),
            ),
          ),
        ),
      ),
      create: rxMethod<CreateVisitRequest>(
        pipe(
          switchMap((body) =>
            api.create(body).pipe(
              tap(() => message.success('Đã tạo visit')),
              switchMap(() => reload()),
              catchError((err) => {
                message.error(err?.error?.message ?? 'Create failed');
                return of(null);
              }),
            ),
          ),
        ),
      ),
      checkIn: act((id) => api.checkIn(id), 'Check-in OK'),
      checkInWithGeo: rxMethod<{ id: string; lat?: number; lng?: number }>(
        pipe(
          switchMap(({ id, lat, lng }) =>
            api.checkIn(id, lat, lng).pipe(
              tap(() => message.success('Check-in OK (GPS)')),
              switchMap(() => reload()),
              catchError((err) => {
                message.error(err?.error?.message ?? 'Failed');
                return of(null);
              }),
            ),
          ),
        ),
      ),
      complete: act((id) => api.complete(id), 'Hoàn thành visit'),
      cancel: act((id) => api.cancel(id), 'Đã hủy visit'),
    };
  }),
);
