import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable, map } from 'rxjs';
import { ApiResponse, PagedResult } from '../../../../core/models/api-response.model';
import { environment } from '../../../../../environments/environment';
import { CreateDmsReturnRequest, DmsReturn } from '../models/dms-return.model';

@Injectable({ providedIn: 'root' })
export class DmsReturnService {
  private readonly http = inject(HttpClient);
  private readonly base = `${environment.apiBaseUrl}/dms/returns`;

  list(query: { page?: number; pageSize?: number } = {}): Observable<PagedResult<DmsReturn>> {
    const params = new HttpParams()
      .set('page', String(query.page ?? 1))
      .set('pageSize', String(query.pageSize ?? 20));
    return this.http.get<ApiResponse<PagedResult<DmsReturn>>>(this.base, { params }).pipe(map((r) => r.data!));
  }

  create(body: CreateDmsReturnRequest): Observable<DmsReturn> {
    return this.http.post<ApiResponse<DmsReturn>>(this.base, body).pipe(map((r) => r.data!));
  }

  submit(id: string): Observable<DmsReturn> {
    return this.http.post<ApiResponse<DmsReturn>>(`${this.base}/${id}/submit`, {}).pipe(map((r) => r.data!));
  }

  approve(id: string): Observable<DmsReturn> {
    return this.http.post<ApiResponse<DmsReturn>>(`${this.base}/${id}/approve`, {}).pipe(map((r) => r.data!));
  }
}
