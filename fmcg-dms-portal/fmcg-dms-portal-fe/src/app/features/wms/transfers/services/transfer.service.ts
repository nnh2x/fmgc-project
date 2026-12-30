import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable, map } from 'rxjs';
import { ApiResponse, PagedResult } from '../../../../core/models/api-response.model';
import { environment } from '../../../../../environments/environment';
import { CreateTransferRequest, Transfer } from '../models/transfer.model';

@Injectable({ providedIn: 'root' })
export class TransferService {
  private readonly http = inject(HttpClient);
  private readonly base = `${environment.apiBaseUrl}/wms/transfers`;

  list(query: { page?: number; pageSize?: number } = {}): Observable<PagedResult<Transfer>> {
    const params = new HttpParams()
      .set('page', String(query.page ?? 1))
      .set('pageSize', String(query.pageSize ?? 20));
    return this.http
      .get<ApiResponse<PagedResult<Transfer>>>(this.base, { params })
      .pipe(map((r) => r.data!));
  }

  create(body: CreateTransferRequest): Observable<Transfer> {
    return this.http.post<ApiResponse<Transfer>>(this.base, body).pipe(map((r) => r.data!));
  }

  approve(id: string): Observable<Transfer> {
    return this.http.post<ApiResponse<Transfer>>(`${this.base}/${id}/approve`, {}).pipe(map((r) => r.data!));
  }
}
