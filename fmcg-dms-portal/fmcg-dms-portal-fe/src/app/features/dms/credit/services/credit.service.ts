import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable, map } from 'rxjs';
import { ApiResponse, PagedResult } from '../../../../core/models/api-response.model';
import { environment } from '../../../../../environments/environment';
import { CreateCreditLimitRequest, CreditLimit } from '../models/credit.model';

@Injectable({ providedIn: 'root' })
export class CreditLimitService {
  private readonly http = inject(HttpClient);
  private readonly base = `${environment.apiBaseUrl}/dms/credit`;

  list(query: { page?: number; pageSize?: number; distributorId?: string | null } = {}): Observable<PagedResult<CreditLimit>> {
    let params = new HttpParams()
      .set('page', String(query.page ?? 1))
      .set('pageSize', String(query.pageSize ?? 50));
    if (query.distributorId) params = params.set('distributorId', query.distributorId);
    return this.http
      .get<ApiResponse<PagedResult<CreditLimit>>>(this.base, { params })
      .pipe(map((r) => r.data!));
  }

  get(distributorId: string): Observable<CreditLimit | null> {
    return this.http
      .get<ApiResponse<CreditLimit | null>>(`${this.base}/${distributorId}`)
      .pipe(map((r) => r.data ?? null));
  }

  create(body: CreateCreditLimitRequest): Observable<CreditLimit> {
    return this.http.post<ApiResponse<CreditLimit>>(this.base, body).pipe(map((r) => r.data!));
  }
}
