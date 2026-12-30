import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable, map } from 'rxjs';
import { ApiResponse, PagedResult } from '../../../../core/models/api-response.model';
import { environment } from '../../../../../environments/environment';
import { CreateWhLocationRequest, WhLocation } from '../models/location.model';

@Injectable({ providedIn: 'root' })
export class WhLocationService {
  private readonly http = inject(HttpClient);
  private readonly base = `${environment.apiBaseUrl}/wms/locations`;

  list(query: { page?: number; pageSize?: number } = {}): Observable<PagedResult<WhLocation>> {
    const params = new HttpParams()
      .set('page', String(query.page ?? 1))
      .set('pageSize', String(query.pageSize ?? 20));
    return this.http.get<ApiResponse<PagedResult<WhLocation>>>(this.base, { params }).pipe(map((r) => r.data!));
  }

  create(body: CreateWhLocationRequest): Observable<WhLocation> {
    return this.http.post<ApiResponse<WhLocation>>(this.base, body).pipe(map((r) => r.data!));
  }
}
