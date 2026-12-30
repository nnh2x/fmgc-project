import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable, map } from 'rxjs';
import { ApiResponse, PagedResult } from '../../../../core/models/api-response.model';
import { environment } from '../../../../../environments/environment';
import { CreateTradeBudgetRequest, TradeBudget } from '../models/budget.model';

@Injectable({ providedIn: 'root' })
export class TradeBudgetService {
  private readonly http = inject(HttpClient);
  private readonly base = `${environment.apiBaseUrl}/trade/budgets`;

  list(query: { page?: number; pageSize?: number } = {}): Observable<PagedResult<TradeBudget>> {
    const params = new HttpParams()
      .set('page', String(query.page ?? 1))
      .set('pageSize', String(query.pageSize ?? 20));
    return this.http.get<ApiResponse<PagedResult<TradeBudget>>>(this.base, { params }).pipe(map((r) => r.data!));
  }

  create(body: CreateTradeBudgetRequest): Observable<TradeBudget> {
    return this.http.post<ApiResponse<TradeBudget>>(this.base, body).pipe(map((r) => r.data!));
  }

  commit(id: string, amount: number): Observable<TradeBudget> {
    return this.http.post<ApiResponse<TradeBudget>>(`${this.base}/${id}/commit`, { amount }).pipe(map((r) => r.data!));
  }

  postActual(id: string, amount: number): Observable<TradeBudget> {
    return this.http.post<ApiResponse<TradeBudget>>(`${this.base}/${id}/actual`, { amount }).pipe(map((r) => r.data!));
  }
}
