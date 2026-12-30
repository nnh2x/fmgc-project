import { computed, inject } from '@angular/core';
import { patchState, signalStore, withComputed, withMethods, withState } from '@ngrx/signals';
import { rxMethod } from '@ngrx/signals/rxjs-interop';
import { catchError, of, pipe, switchMap, tap } from 'rxjs';
import { NzMessageService } from 'ng-zorro-antd/message';
import { SessionService } from '../services/session.service';
import { SessionItem } from '../models/session.model';

export const SessionStore = signalStore(
  { providedIn: 'root' },
  withState({ items: [] as SessionItem[], loading: false }),
  withComputed((s) => ({ isEmpty: computed(() => !s.loading() && s.items().length === 0) })),
  withMethods((store, api = inject(SessionService), message = inject(NzMessageService)) => ({
    load: rxMethod<void>(
      pipe(
        tap(() => patchState(store, { loading: true })),
        switchMap(() =>
          api.list().pipe(
            tap((items) => patchState(store, { items, loading: false })),
            catchError((err) => {
              message.error(err?.error?.message ?? 'Không tải được sessions');
              patchState(store, { loading: false });
              return of(null);
            }),
          ),
        ),
      ),
    ),
    revoke: rxMethod<string>(
      pipe(
        switchMap((id) =>
          api.revoke(id).pipe(
            tap(() => message.success('Đã thu hồi session')),
            switchMap(() =>
              api.list().pipe(
                tap((items) => patchState(store, { items })),
                catchError(() => of(null)),
              ),
            ),
            catchError((err) => {
              message.error(err?.error?.message ?? 'Revoke failed');
              return of(null);
            }),
          ),
        ),
      ),
    ),
  })),
);
