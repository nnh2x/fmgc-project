import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable, map } from 'rxjs';
import { ApiResponse, PagedResult } from '../../../../core/models/api-response.model';
import { environment } from '../../../../../environments/environment';
import { CreateOrderRequest, Order } from '../models/order.model';

export interface OrderHistory { status: string; note?: string; actorUserId?: string; createdAtUtc: string }
export interface OrderDetail { order: Order; history: OrderHistory[] }

@Injectable({ providedIn: 'root' })
export class OrderService {
  private readonly http = inject(HttpClient);
  private readonly base = `${environment.apiBaseUrl}/oms/orders`;
  private readonly oms = `${environment.apiBaseUrl}/oms`;

  list(query: { page?: number; pageSize?: number; status?: string | null } = {}): Observable<PagedResult<Order>> {
    let params = new HttpParams()
      .set('page', String(query.page ?? 1))
      .set('pageSize', String(query.pageSize ?? 20));
    if (query.status) params = params.set('status', query.status);
    return this.http.get<ApiResponse<PagedResult<Order>>>(this.base, { params }).pipe(map((r) => r.data!));
  }

  get(id: string): Observable<Order> {
    return this.http.get<ApiResponse<Order>>(`${this.base}/${id}`).pipe(map((r) => r.data!));
  }

  detail(id: string): Observable<OrderDetail> {
    return this.http.get<ApiResponse<OrderDetail>>(`${this.base}/${id}/detail`).pipe(map((r) => r.data!));
  }

  create(body: CreateOrderRequest): Observable<Order> {
    return this.http.post<ApiResponse<Order>>(this.base, body).pipe(map((r) => r.data!));
  }

  submit(id: string): Observable<Order> {
    return this.http.post<ApiResponse<Order>>(`${this.base}/${id}/submit`, {}).pipe(map((r) => r.data!));
  }

  confirm(id: string): Observable<Order> {
    return this.http.post<ApiResponse<Order>>(`${this.base}/${id}/confirm`, {}).pipe(map((r) => r.data!));
  }

  allocate(id: string, warehouseId: string): Observable<Order> {
    return this.http.post<ApiResponse<Order>>(`${this.base}/${id}/allocate`, { warehouseId }).pipe(map((r) => r.data!));
  }

  cancel(id: string): Observable<Order> {
    return this.http.post<ApiResponse<Order>>(`${this.base}/${id}/cancel`, {}).pipe(map((r) => r.data!));
  }

  hold(id: string, reason: string): Observable<Order> {
    return this.http.post<ApiResponse<Order>>(`${this.base}/${id}/hold`, { reason }).pipe(map((r) => r.data!));
  }

  unhold(id: string): Observable<Order> {
    return this.http.post<ApiResponse<Order>>(`${this.base}/${id}/unhold`, {}).pipe(map((r) => r.data!));
  }

  applyPromo(id: string, promotionCode: string): Observable<Order> {
    return this.http.post<ApiResponse<Order>>(`${this.base}/${id}/apply-promo`, { promotionCode }).pipe(map((r) => r.data!));
  }

  listWarehouses(): Observable<{ id: string; code: string; name: string }[]> {
    return this.http.get<ApiResponse<{ id: string; code: string; name: string }[]>>(`${this.oms}/warehouses`).pipe(map((r) => r.data ?? []));
  }
}
