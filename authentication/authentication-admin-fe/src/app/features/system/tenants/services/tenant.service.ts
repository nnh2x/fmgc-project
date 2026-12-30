import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable, map } from 'rxjs';
import { ApiResponse, PagedResult } from '../../../../core/models/api-response.model';
import { CreateTenantRequest, Tenant, TenantMember } from '../models/tenant.model';

@Injectable({ providedIn: 'root' })
export class TenantService {
  private readonly http = inject(HttpClient);
  private readonly base = '/tenants';

  list(query: { page?: number; pageSize?: number; search?: string | null } = {}): Observable<PagedResult<Tenant>> {
    let params = new HttpParams()
      .set('page', String(query.page ?? 1))
      .set('pageSize', String(query.pageSize ?? 20));
    if (query.search) params = params.set('search', query.search);
    return this.http
      .get<ApiResponse<PagedResult<Tenant>>>(this.base, { params, withCredentials: true })
      .pipe(map((r) => r.data!));
  }

  create(body: CreateTenantRequest): Observable<Tenant> {
    return this.http
      .post<ApiResponse<Tenant>>(this.base, body, { withCredentials: true })
      .pipe(map((r) => r.data!));
  }

  members(tenantId: string): Observable<TenantMember[]> {
    return this.http
      .get<ApiResponse<TenantMember[]>>(`${this.base}/${tenantId}/members`, { withCredentials: true })
      .pipe(map((r) => r.data ?? []));
  }
}
