import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable, map } from 'rxjs';
import { ApiResponse, PagedResult } from '../../../../core/models/api-response.model';
import { environment } from '../../../../../environments/environment';
import { CreateOrderExceptionRequest, OrderException } from '../models/exception.model';

@Injectable({ providedIn: 'root' })
export class OrderExceptionService {
  private readonly http = inject(HttpClient);
  private readonly base = `${environment.apiBaseUrl}/oms/exceptions`;

  list(query: { page?: number; pageSize?: number; status?: string | null } = {}): Observable<PagedResult<OrderException>> {
    let params = new HttpParams()
      .set('page', String(query.page ?? 1))
      .set('pageSize', String(query.pageSize ?? 20));
    if (query.status) params = params.set('status', query.status);
    return this.http.get<ApiResponse<PagedResult<OrderException>>>(this.base, { params }).pipe(map((r) => r.data!));
  }

  create(body: CreateOrderExceptionRequest): Observable<OrderException> {
    return this.http.post<ApiResponse<OrderException>>(this.base, body).pipe(map((r) => r.data!));
  }

  resolve(id: string): Observable<OrderException> {
    return this.http.post<ApiResponse<OrderException>>(`${this.base}/${id}/resolve`, {}).pipe(map((r) => r.data!));
  }
}
