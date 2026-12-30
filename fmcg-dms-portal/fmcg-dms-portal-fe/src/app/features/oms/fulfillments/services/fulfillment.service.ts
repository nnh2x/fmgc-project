import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable, map } from 'rxjs';
import { ApiResponse, PagedResult } from '../../../../core/models/api-response.model';
import { environment } from '../../../../../environments/environment';
import { CreateFulfillmentRequest, Fulfillment } from '../models/fulfillment.model';

@Injectable({ providedIn: 'root' })
export class FulfillmentService {
  private readonly http = inject(HttpClient);
  private readonly base = `${environment.apiBaseUrl}/oms/fulfillments`;

  list(query: { page?: number; pageSize?: number } = {}): Observable<PagedResult<Fulfillment>> {
    const params = new HttpParams()
      .set('page', String(query.page ?? 1))
      .set('pageSize', String(query.pageSize ?? 20));
    return this.http
      .get<ApiResponse<PagedResult<Fulfillment>>>(this.base, { params })
      .pipe(map((r) => r.data!));
  }

  create(body: CreateFulfillmentRequest): Observable<Fulfillment> {
    return this.http.post<ApiResponse<Fulfillment>>(this.base, body).pipe(map((r) => r.data!));
  }

  startPicking(id: string): Observable<Fulfillment> {
    return this.http.post<ApiResponse<Fulfillment>>(`${this.base}/${id}/start-picking`, {}).pipe(map((r) => r.data!));
  }

  completePicking(id: string): Observable<Fulfillment> {
    return this.http.post<ApiResponse<Fulfillment>>(`${this.base}/${id}/complete-picking`, {}).pipe(map((r) => r.data!));
  }

  startPacking(id: string): Observable<Fulfillment> {
    return this.http.post<ApiResponse<Fulfillment>>(`${this.base}/${id}/start-packing`, {}).pipe(map((r) => r.data!));
  }

  completePacking(id: string): Observable<Fulfillment> {
    return this.http.post<ApiResponse<Fulfillment>>(`${this.base}/${id}/complete-packing`, {}).pipe(map((r) => r.data!));
  }
}
