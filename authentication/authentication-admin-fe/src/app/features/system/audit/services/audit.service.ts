import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable, map } from 'rxjs';
import { ApiResponse, PagedResult } from '../../../../core/models/api-response.model';
import { AuthStore } from '../../../auth/store/auth.store';

export interface AuditLogItem {
  id: string;
  action: string;
  entityType: string;
  entityId?: string | null;
  tenantId?: string | null;
  userId?: string | null;
  occurredAtUtc: string;
  ipAddress?: string | null;
  newValuesJson?: string | null;
}

@Injectable({ providedIn: 'root' })
export class AuditService {
  private readonly http = inject(HttpClient);
  private readonly authStore = inject(AuthStore);

  list(query: {
    page?: number;
    pageSize?: number;
    action?: string | null;
  } = {}): Observable<PagedResult<AuditLogItem>> {
    let params = new HttpParams()
      .set('page', String(query.page ?? 1))
      .set('pageSize', String(query.pageSize ?? 20));

    const tenantId = this.authStore.selectedTenantId() || this.authStore.user()?.tenantId;
    if (tenantId) params = params.set('tenantId', tenantId);
    if (query.action?.trim()) params = params.set('action', query.action.trim());

    return this.http
      .get<ApiResponse<PagedResult<AuditLogItem>>>('/audit-logs', {
        params,
        withCredentials: true,
      })
      .pipe(
        map((res) => {
          if (!res.success || !res.data) {
            throw new Error(res.message || 'Không tải được audit logs');
          }
          return res.data;
        })
      );
  }
}
