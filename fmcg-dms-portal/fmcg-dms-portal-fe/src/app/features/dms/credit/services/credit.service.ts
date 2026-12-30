import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, map, of } from 'rxjs';
import { ApiResponse, PagedResult } from '../../../../core/models/api-response.model';
import { environment } from '../../../../../environments/environment';
import { CreateCreditLimitRequest, CreditLimit } from '../models/credit.model';

@Injectable({ providedIn: 'root' })
export class CreditLimitService {
  private readonly http = inject(HttpClient);
  private readonly base = `${environment.apiBaseUrl}/dms/credit`;

  /** No global list API — keep last upserted rows in-memory via store create reload pattern using get. */
  list(_q: { page?: number; pageSize?: number } = {}): Observable<PagedResult<CreditLimit>> {
    return of({ items: [], page: 1, pageSize: 20, totalCount: 0, totalPages: 0, hasNext: false, hasPrevious: false });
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
