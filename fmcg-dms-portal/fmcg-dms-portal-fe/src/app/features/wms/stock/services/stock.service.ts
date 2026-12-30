import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable, map } from 'rxjs';
import { ApiResponse, PagedResult } from '../../../../core/models/api-response.model';
import { environment } from '../../../../../environments/environment';
import { UpsertStockRequest, Stock } from '../models/stock.model';

@Injectable({ providedIn: 'root' })
export class StockService {
  private readonly http = inject(HttpClient);
  private readonly base = `${environment.apiBaseUrl}/wms/stock`;

  list(query: { page?: number; pageSize?: number } = {}): Observable<PagedResult<Stock>> {
    const params = new HttpParams()
      .set('page', String(query.page ?? 1))
      .set('pageSize', String(query.pageSize ?? 20));
    return this.http
      .get<ApiResponse<PagedResult<Stock>>>(this.base, { params })
      .pipe(map((r) => r.data!));
  }

  create(body: UpsertStockRequest): Observable<Stock> {
    return this.http.post<ApiResponse<Stock>>(this.base, body).pipe(map((r) => r.data!));
  }
}
