import { computed, inject } from '@angular/core';
import { patchState, signalStore, withComputed, withMethods, withState } from '@ngrx/signals';
import { rxMethod } from '@ngrx/signals/rxjs-interop';
import { catchError, of, pipe, switchMap, tap } from 'rxjs';
import { NzMessageService } from 'ng-zorro-antd/message';
import { AppNotificationService } from '../services/notification.service';
import { CreateAppNotificationRequest, AppNotification } from '../models/notification.model';

export const AppNotificationStore = signalStore(
  { providedIn: 'root' },
  withState({ items: [] as AppNotification[], total: 0, page: 1, pageSize: 20, loading: false, unread: 0 }),
  withComputed((s) => ({ isEmpty: computed(() => !s.loading() && s.items().length === 0) })),
  withMethods((store, api = inject(AppNotificationService), message = inject(NzMessageService)) => ({
    load: rxMethod<void>(pipe(
      tap(() => patchState(store, { loading: true })),
      switchMap(() => api.list({ page: store.page(), pageSize: store.pageSize() }).pipe(
        tap((page) => patchState(store, { items: page.items, total: page.totalCount, loading: false })),
        catchError((err) => { message.error(err?.error?.message ?? 'Load fail'); patchState(store, { loading: false }); return of(null); }),
      )),
    )),
    loadUnread: rxMethod<void>(pipe(
      switchMap(() => api.unreadCount().pipe(
        tap((unread) => patchState(store, { unread })),
        catchError(() => of(null)),
      )),
    )),
    create: rxMethod<CreateAppNotificationRequest>(pipe(
      switchMap((body) => api.create(body).pipe(
        tap(() => message.success('Đã tạo thông báo')),
        switchMap(() => api.list({ page: store.page(), pageSize: store.pageSize() }).pipe(
          tap((page) => patchState(store, { items: page.items, total: page.totalCount })),
          catchError(() => of(null)),
        )),
        catchError((err) => { message.error(err?.error?.message ?? 'Fail'); return of(null); }),
      )),
    )),
    markRead: rxMethod<string>(pipe(
      switchMap((id) => api.markRead(id).pipe(
        tap(() => message.success('Đã đọc')),
        switchMap(() => api.list({ page: store.page(), pageSize: store.pageSize() }).pipe(
          tap((page) => patchState(store, { items: page.items, total: page.totalCount })),
          catchError(() => of(null)),
        )),
        catchError((err) => { message.error(err?.error?.message ?? 'Fail'); return of(null); }),
      )),
    )),
  })),
);
