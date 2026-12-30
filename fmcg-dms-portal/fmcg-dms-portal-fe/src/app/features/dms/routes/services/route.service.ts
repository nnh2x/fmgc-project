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

  list(query: { page?: number; pageSize?: number; search?: string | null; distributorId?: string | null } = {}): Observable<PagedResult<Route>> {
    let params = new HttpParams()
      .set('page', String(query.page ?? 1))
      .set('pageSize', String(query.pageSize ?? 20));
    if (query.search) params = params.set('search', query.search);
    if (query.distributorId) params = params.set('distributorId', query.distributorId);
    return this.http.get<ApiResponse<PagedResult<Route>>>(this.base, { params }).pipe(map((r) => r.data!));
  }

  create(body: CreateRouteRequest): Observable<Route> {
    return this.http.post<ApiResponse<Route>>(this.base, body).pipe(map((r) => r.data!));
  }
}
