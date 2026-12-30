import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable, map } from 'rxjs';
import { ApiResponse, PagedResult } from '../../../../core/models/api-response.model';
import { environment } from '../../../../../environments/environment';
import { CreateOutletRequest, Outlet } from '../models/outlet.model';

export interface UpdateOutletRequest {
  name: string;
  phone?: string | null;
  address?: string | null;
  regionCode?: string | null;
  areaCode?: string | null;
  latitude?: number | null;
  longitude?: number | null;
}

@Injectable({ providedIn: 'root' })
export class OutletService {
  private readonly http = inject(HttpClient);
  private readonly base = `${environment.apiBaseUrl}/dms/outlets`;

  list(query: { page?: number; pageSize?: number; search?: string | null; distributorId?: string | null } = {}): Observable<PagedResult<Outlet>> {
    let params = new HttpParams()
      .set('page', String(query.page ?? 1))
      .set('pageSize', String(query.pageSize ?? 20));
    if (query.search) params = params.set('search', query.search);
    if (query.distributorId) params = params.set('distributorId', query.distributorId);
    return this.http.get<ApiResponse<PagedResult<Outlet>>>(this.base, { params }).pipe(map((r) => r.data!));
  }

  create(body: CreateOutletRequest): Observable<Outlet> {
    return this.http.post<ApiResponse<Outlet>>(this.base, body).pipe(map((r) => r.data!));
  }

  update(id: string, body: UpdateOutletRequest): Observable<Outlet> {
    return this.http.patch<ApiResponse<Outlet>>(`${this.base}/${id}`, body).pipe(map((r) => r.data!));
  }
}
