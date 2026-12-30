import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable, map } from 'rxjs';
import { ApiResponse, PagedResult } from '../../../../core/models/api-response.model';
import { environment } from '../../../../../environments/environment';
import { CreateGoodsReceiptRequest, GoodsReceipt } from '../models/goods-receipt.model';

@Injectable({ providedIn: 'root' })
export class GoodsReceiptService {
  private readonly http = inject(HttpClient);
  private readonly base = `${environment.apiBaseUrl}/wms/goods-receipts`;

  list(query: { page?: number; pageSize?: number } = {}): Observable<PagedResult<GoodsReceipt>> {
    const params = new HttpParams()
      .set('page', String(query.page ?? 1))
      .set('pageSize', String(query.pageSize ?? 20));
    return this.http
      .get<ApiResponse<PagedResult<GoodsReceipt>>>(this.base, { params })
      .pipe(map((r) => r.data!));
  }

  create(body: CreateGoodsReceiptRequest): Observable<GoodsReceipt> {
    return this.http.post<ApiResponse<GoodsReceipt>>(this.base, body).pipe(map((r) => r.data!));
  }

  confirm(id: string): Observable<GoodsReceipt> {
    return this.http.post<ApiResponse<GoodsReceipt>>(`${this.base}/${id}/confirm`, {}).pipe(map((r) => r.data!));
  }
}
