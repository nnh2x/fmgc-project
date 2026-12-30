import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable, map } from 'rxjs';
import { ApiResponse, PagedResult } from '../../../../core/models/api-response.model';
import { environment } from '../../../../../environments/environment';
import { CreateOmsReturnRequest, OmsReturn } from '../models/oms-return.model';

@Injectable({ providedIn: 'root' })
export class OmsReturnService {
  private readonly http = inject(HttpClient);
  private readonly base = `${environment.apiBaseUrl}/oms/returns`;

  list(query: { page?: number; pageSize?: number } = {}): Observable<PagedResult<OmsReturn>> {
    const params = new HttpParams()
      .set('page', String(query.page ?? 1))
      .set('pageSize', String(query.pageSize ?? 20));
    return this.http
      .get<ApiResponse<PagedResult<OmsReturn>>>(this.base, { params })
      .pipe(map((r) => r.data!));
  }

  create(body: CreateOmsReturnRequest): Observable<OmsReturn> {
    return this.http.post<ApiResponse<OmsReturn>>(this.base, body).pipe(map((r) => r.data!));
  }

  approve(id: string): Observable<OmsReturn> {
    return this.http.post<ApiResponse<OmsReturn>>(`${this.base}/${id}/approve`, {}).pipe(map((r) => r.data!));
  }

  refund(id: string, body: Record<string, unknown> = {}): Observable<OmsReturn> {
    return this.http.post<ApiResponse<OmsReturn>>(`${this.base}/${id}/refund`, body).pipe(map((r) => r.data!));
  }
}
