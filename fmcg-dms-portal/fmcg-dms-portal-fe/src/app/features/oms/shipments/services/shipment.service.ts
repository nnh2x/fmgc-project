import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable, map } from 'rxjs';
import { ApiResponse, PagedResult } from '../../../../core/models/api-response.model';
import { environment } from '../../../../../environments/environment';
import { CreateShipmentRequest, Shipment } from '../models/shipment.model';

@Injectable({ providedIn: 'root' })
export class ShipmentService {
  private readonly http = inject(HttpClient);
  private readonly base = `${environment.apiBaseUrl}/oms/shipments`;

  list(query: { page?: number; pageSize?: number } = {}): Observable<PagedResult<Shipment>> {
    const params = new HttpParams()
      .set('page', String(query.page ?? 1))
      .set('pageSize', String(query.pageSize ?? 20));
    return this.http.get<ApiResponse<PagedResult<Shipment>>>(this.base, { params }).pipe(map((r) => r.data!));
  }

  create(body: CreateShipmentRequest): Observable<Shipment> {
    return this.http.post<ApiResponse<Shipment>>(this.base, body).pipe(map((r) => r.data!));
  }

  updateStatus(id: string, status: string, podNote?: string | null): Observable<Shipment> {
    return this.http
      .post<ApiResponse<Shipment>>(`${this.base}/${id}/status`, { status, podNote: podNote ?? null })
      .pipe(map((r) => r.data!));
  }
}
