import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable, map } from 'rxjs';
import { ApiResponse, PagedResult } from '../../../../core/models/api-response.model';
import { environment } from '../../../../../environments/environment';
import { CreateSellTxnRequest, SellTxn } from '../models/sell-txn.model';

@Injectable({ providedIn: 'root' })
export class SellTxnService {
  private readonly http = inject(HttpClient);
  private readonly base = `${environment.apiBaseUrl}/dms/sell-transactions`;

  list(query: { page?: number; pageSize?: number } = {}): Observable<PagedResult<SellTxn>> {
    const params = new HttpParams()
      .set('page', String(query.page ?? 1))
      .set('pageSize', String(query.pageSize ?? 20));
    return this.http.get<ApiResponse<PagedResult<SellTxn>>>(this.base, { params }).pipe(map((r) => r.data!));
  }

  create(body: CreateSellTxnRequest): Observable<SellTxn> {
    return this.http.post<ApiResponse<SellTxn>>(this.base, body).pipe(map((r) => r.data!));
  }
}
