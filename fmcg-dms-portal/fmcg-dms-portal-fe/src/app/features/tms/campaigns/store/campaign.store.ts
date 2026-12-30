import { computed, inject } from '@angular/core';
import { patchState, signalStore, withComputed, withMethods, withState } from '@ngrx/signals';
import { rxMethod } from '@ngrx/signals/rxjs-interop';
import { catchError, of, pipe, switchMap, tap } from 'rxjs';
import { NzMessageService } from 'ng-zorro-antd/message';
import { CampaignService } from '../services/campaign.service';
import { CreateCampaignRequest, Campaign } from '../models/campaign.model';

interface State {
  items: Campaign[];
  total: number;
  page: number;
  pageSize: number;
  loading: boolean;
  error: string | null;
}

export const CampaignStore = signalStore(
  { providedIn: 'root' },
  withState<State>({ items: [], total: 0, page: 1, pageSize: 20, loading: false, error: null }),
  withComputed((s) => ({ isEmpty: computed(() => !s.loading() && s.items().length === 0) })),
  withMethods((store, api = inject(CampaignService), message = inject(NzMessageService)) => {
    const reload = () =>
      api.list({ page: store.page(), pageSize: store.pageSize() }).pipe(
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
          tap(() => patchState(store, { loading: true, error: null })),
          switchMap(() =>
            api.list({ page: store.page(), pageSize: store.pageSize() }).pipe(
              tap((page) => patchState(store, { items: page.items, total: page.totalCount, loading: false })),
              catchError((err) => {
                const msg = err?.error?.message ?? 'Load failed';
                patchState(store, { loading: false, error: msg });
                message.error(msg);
                return of(null);
              }),
            ),
          ),
        ),
      ),
      setPage(page: number) {
        patchState(store, { page });
        this.load();
      },
      create: rxMethod<CreateCampaignRequest>(
        pipe(
          tap(() => patchState(store, { loading: true })),
          switchMap((body) =>
            api.create(body).pipe(
              tap(() => message.success('Đã tạo campaign')),
              switchMap(() => reload()),
              catchError((err) => {
                message.error(err?.error?.message ?? 'Create failed');
                patchState(store, { loading: false });
                return of(null);
              }),
            ),
          ),
        ),
      ),
      submit: act((id) => api.submit(id), 'Đã submit'),
      approve: act((id) => api.approve(id), 'Đã duyệt'),
      publish: act((id) => api.publish(id), 'Đã publish (Active)'),
    };
  }),
);
