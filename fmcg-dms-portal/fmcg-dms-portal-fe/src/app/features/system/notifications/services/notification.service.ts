import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable, map } from 'rxjs';
import { ApiResponse, PagedResult } from '../../../../core/models/api-response.model';
import { environment } from '../../../../../environments/environment';
import { CreateAppNotificationRequest, AppNotification } from '../models/notification.model';

@Injectable({ providedIn: 'root' })
export class AppNotificationService {
  private readonly http = inject(HttpClient);
  private readonly base = `${environment.apiBaseUrl}/platform/notifications`;

  list(q: { page?: number; pageSize?: number } = {}): Observable<PagedResult<AppNotification>> {
    const params = new HttpParams().set('page', String(q.page ?? 1)).set('pageSize', String(q.pageSize ?? 20));
    return this.http.get<ApiResponse<PagedResult<AppNotification>>>(this.base, { params }).pipe(map((r) => r.data!));
  }

  create(body: CreateAppNotificationRequest): Observable<AppNotification> {
    return this.http.post<ApiResponse<AppNotification>>(this.base, body).pipe(map((r) => r.data!));
  }

  markRead(id: string): Observable<unknown> {
    return this.http.post(`${this.base}/${id}/read`, {});
  }

  unreadCount(): Observable<number> {
    return this.http.get<ApiResponse<{ count: number }>>(`${this.base}/unread-count`).pipe(map((r) => r.data?.count ?? 0));
  }
}
