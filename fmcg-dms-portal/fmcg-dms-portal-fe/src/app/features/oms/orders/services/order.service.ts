import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable, map } from 'rxjs';
import { ApiResponse, PagedResult } from '../../../../core/models/api-response.model';
import { environment } from '../../../../../environments/environment';
import { CreateOrderRequest, Order } from '../models/order.model';

@Injectable({ providedIn: 'root' })
export class OrderService {
  private readonly http = inject(HttpClient);
  private readonly base = `${environment.apiBaseUrl}/oms/orders`;

  list(query: { page?: number; pageSize?: number } = {}): Observable<PagedResult<Order>> {
    const params = new HttpParams()
      .set('page', String(query.page ?? 1))
      .set('pageSize', String(query.pageSize ?? 20));
    return this.http
      .get<ApiResponse<PagedResult<Order>>>(this.base, { params })
      .pipe(map((r) => r.data!));
  }

  create(body: CreateOrderRequest): Observable<Order> {
    return this.http.post<ApiResponse<Order>>(this.base, body).pipe(map((r) => r.data!));
  }
}
