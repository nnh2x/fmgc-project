import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable, catchError, forkJoin, map, of } from 'rxjs';
import { ApiResponse, PagedResult } from '../../../../core/models/api-response.model';
import { AuthStore } from '../../../auth/store/auth.store';
import { environment } from '../../../../../environments/environment';

export interface AuditLogItem {
  id: string;
  action: string;
  entityType: string;
  entityId?: string | null;
  tenantId?: string | null;
  userId?: string | null;
  occurredAtUtc: string;
  ipAddress?: string | null;
  source?: string;
}

@Injectable({ providedIn: 'root' })
export class AuditService {
  private readonly http = inject(HttpClient);
  private readonly authStore = inject(AuthStore);

  list(query: { page?: number; pageSize?: number; action?: string | null } = {}): Observable<PagedResult<AuditLogItem>> {
    const page = query.page ?? 1;
    const pageSize = query.pageSize ?? 20;

    const auth$ = this.listAuth(query).pipe(catchError(() => of([] as AuditLogItem[])));
    const portal$ = this.listPortal(query).pipe(catchError(() => of([] as AuditLogItem[])));

    return forkJoin([auth$, portal$]).pipe(
      map(([a, p]) => {
        const merged = [...a, ...p].sort(
          (x, y) => new Date(y.occurredAtUtc).getTime() - new Date(x.occurredAtUtc).getTime(),
        );
        const start = (page - 1) * pageSize;
        const items = merged.slice(start, start + pageSize);
        return {
          items,
          page,
          pageSize,
          totalCount: merged.length,
          totalPages: Math.ceil(merged.length / pageSize) || 1,
          hasNext: start + pageSize < merged.length,
          hasPrevious: page > 1,
        };
      }),
    );
  }

  private listAuth(query: { action?: string | null }): Observable<AuditLogItem[]> {
    let params = new HttpParams().set('page', '1').set('pageSize', '50');
    const tenantId = this.authStore.selectedTenantId() || this.authStore.user()?.tenantId;
    if (tenantId) params = params.set('tenantId', tenantId);
    if (query.action?.trim()) params = params.set('action', query.action.trim());
    return this.http
      .get<ApiResponse<PagedResult<AuditLogItem>>>('/audit-logs', { params, withCredentials: true })
      .pipe(
        map((res) =>
          (res.data?.items ?? []).map((x) => ({
            ...x,
            source: 'AUTH',
            entityType: x.entityType || (x as any).resourceType,
            occurredAtUtc: x.occurredAtUtc || (x as any).createdAtUtc,
          })),
        ),
      );
  }

  private listPortal(query: { action?: string | null }): Observable<AuditLogItem[]> {
    let params = new HttpParams().set('page', '1').set('pageSize', '50');
    if (query.action?.trim()) params = params.set('action', query.action.trim());
    return this.http
      .get<ApiResponse<PagedResult<any>>>(`${environment.apiBaseUrl}/dms/audit-logs`, { params })
      .pipe(
        map((res) =>
          (res.data?.items ?? []).map((x: any) => ({
            id: x.id,
            action: x.action,
            entityType: x.resourceType || x.entityType || '—',
            entityId: x.resourceId || x.entityId,
            userId: x.actorUserId || x.userId,
            occurredAtUtc: x.createdAtUtc || x.occurredAtUtc,
            source: 'PORTAL',
          })),
        ),
      );
  }
}
