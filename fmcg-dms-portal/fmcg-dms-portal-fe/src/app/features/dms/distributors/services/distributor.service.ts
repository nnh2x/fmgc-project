import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable, map } from 'rxjs';
import { ApiResponse, PagedResult } from '../../../../core/models/api-response.model';
import { environment } from '../../../../../environments/environment';
import { CreateDistributorRequest, Distributor } from '../models/distributor.model';

export interface UpdateDistributorRequest {
  name: string;
  taxCode?: string | null;
  phone?: string | null;
  email?: string | null;
  address?: string | null;
  regionCode?: string | null;
}

@Injectable({ providedIn: 'root' })
export class DistributorService {
  private readonly http = inject(HttpClient);
  private readonly base = `${environment.apiBaseUrl}/dms/distributors`;

  list(query: { page?: number; pageSize?: number; search?: string | null } = {}): Observable<PagedResult<Distributor>> {
    let params = new HttpParams()
      .set('page', String(query.page ?? 1))
      .set('pageSize', String(query.pageSize ?? 20));
    if (query.search) params = params.set('search', query.search);
    return this.http.get<ApiResponse<PagedResult<Distributor>>>(this.base, { params }).pipe(map((r) => r.data!));
  }

  create(body: CreateDistributorRequest): Observable<Distributor> {
    return this.http.post<ApiResponse<Distributor>>(this.base, body).pipe(map((r) => r.data!));
  }

  update(id: string, body: UpdateDistributorRequest): Observable<Distributor> {
    return this.http.patch<ApiResponse<Distributor>>(`${this.base}/${id}`, body).pipe(map((r) => r.data!));
  }
}
