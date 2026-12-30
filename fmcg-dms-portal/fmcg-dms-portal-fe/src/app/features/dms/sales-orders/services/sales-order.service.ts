import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable, map } from 'rxjs';
import { ApiResponse, PagedResult } from '../../../../core/models/api-response.model';
import { environment } from '../../../../../environments/environment';
import { CreateSalesOrderRequest, SalesOrder } from '../models/sales-order.model';

@Injectable({ providedIn: 'root' })
export class SalesOrderService {
  private readonly http = inject(HttpClient);
  private readonly base = `${environment.apiBaseUrl}/dms/sales-orders`;

  list(query: { page?: number; pageSize?: number; search?: string | null; distributorId?: string | null } = {}): Observable<PagedResult<SalesOrder>> {
    let params = new HttpParams()
      .set('page', String(query.page ?? 1))
      .set('pageSize', String(query.pageSize ?? 20));
    if (query.search) params = params.set('search', query.search);
    if (query.distributorId) params = params.set('distributorId', query.distributorId);
    return this.http.get<ApiResponse<PagedResult<SalesOrder>>>(this.base, { params }).pipe(map((r) => r.data!));
  }

  create(body: CreateSalesOrderRequest): Observable<SalesOrder> {
    const payload = {
      ...body,
      lines: (body as any)['lines'] ?? [
        { sku: 'SKU-DEMO', productName: 'Demo product', quantity: 1, unitPrice: 10000 },
      ],
    };
    return this.http.post<ApiResponse<SalesOrder>>(this.base, payload).pipe(map((r) => r.data!));
  }

  submit(id: string): Observable<SalesOrder> {
    return this.http.post<ApiResponse<SalesOrder>>(`${this.base}/${id}/submit`, {}).pipe(map((r) => r.data!));
  }

  approve(id: string): Observable<SalesOrder> {
    return this.http.post<ApiResponse<SalesOrder>>(`${this.base}/${id}/approve`, {}).pipe(map((r) => r.data!));
  }

  cancel(id: string): Observable<SalesOrder> {
    return this.http.post<ApiResponse<SalesOrder>>(`${this.base}/${id}/cancel`, {}).pipe(map((r) => r.data!));
  }

  pushToOms(id: string): Observable<unknown> {
    return this.http.post(`${this.base}/${id}/push-to-oms`, {});
  }
}
