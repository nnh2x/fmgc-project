import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable, map } from 'rxjs';
import { ApiResponse, PagedResult } from '../../../../core/models/api-response.model';
import { environment } from '../../../../../environments/environment';
import { CreateRouteRequest, Route } from '../models/route.model';

@Injectable({ providedIn: 'root' })
export class RouteService {
  private readonly http = inject(HttpClient);
  private readonly base = `${environment.apiBaseUrl}/dms/routes`;

  list(query: { page?: number; pageSize?: number; distributorId?: string | null } = {}): Observable<PagedResult<Route>> {
    let params = new HttpParams()
      .set('page', String(query.page ?? 1))
      .set('pageSize', String(query.pageSize ?? 20));
    if (query.distributorId) params = params.set('distributorId', query.distributorId);
    return this.http.get<ApiResponse<PagedResult<Route>>>(this.base, { params }).pipe(map((r) => r.data!));
  }

  create(body: CreateRouteRequest): Observable<Route> {
    return this.http.post<ApiResponse<Route>>(this.base, body).pipe(map((r) => r.data!));
  }

  update(id: string, body: Record<string, unknown>): Observable<Route> {
    return this.http.patch<ApiResponse<Route>>(`${this.base}/${id}`, body).pipe(map((r) => r.data!));
  }
}
