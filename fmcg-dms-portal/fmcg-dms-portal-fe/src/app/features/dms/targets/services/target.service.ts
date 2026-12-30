import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable, map } from 'rxjs';
import { ApiResponse, PagedResult } from '../../../../core/models/api-response.model';
import { environment } from '../../../../../environments/environment';
import { CreateSalesTargetRequest, SalesTarget } from '../models/target.model';

@Injectable({ providedIn: 'root' })
export class SalesTargetService {
  private readonly http = inject(HttpClient);
  private readonly base = `${environment.apiBaseUrl}/dms/targets`;

  list(query: { page?: number; pageSize?: number } = {}): Observable<PagedResult<SalesTarget>> {
    const params = new HttpParams()
      .set('page', String(query.page ?? 1))
      .set('pageSize', String(query.pageSize ?? 20));
    return this.http.get<ApiResponse<PagedResult<SalesTarget>>>(this.base, { params }).pipe(map((r) => r.data!));
  }

  create(body: CreateSalesTargetRequest): Observable<SalesTarget> {
    return this.http.post<ApiResponse<SalesTarget>>(this.base, body).pipe(map((r) => r.data!));
  }

  setActual(id: string, body: Record<string, unknown> = {}): Observable<SalesTarget> {
    return this.http.post<ApiResponse<SalesTarget>>(`${this.base}/${id}/actual`, body).pipe(map((r) => r.data!));
  }
}
