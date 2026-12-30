import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable, map } from 'rxjs';
import { ApiResponse, PagedResult } from '../../../../core/models/api-response.model';
import { environment } from '../../../../../environments/environment';
import { CreatePromotionRequest, Promotion } from '../models/promotion.model';

@Injectable({ providedIn: 'root' })
export class PromotionService {
  private readonly http = inject(HttpClient);
  private readonly base = `${environment.apiBaseUrl}/trade/promotions`;

  list(query: { page?: number; pageSize?: number } = {}): Observable<PagedResult<Promotion>> {
    const params = new HttpParams()
      .set('page', String(query.page ?? 1))
      .set('pageSize', String(query.pageSize ?? 20));
    return this.http.get<ApiResponse<PagedResult<Promotion>>>(this.base, { params }).pipe(map((r) => r.data!));
  }

  create(body: CreatePromotionRequest): Observable<Promotion> {
    return this.http.post<ApiResponse<Promotion>>(this.base, body).pipe(map((r) => r.data!));
  }

  activate(id: string): Observable<Promotion> {
    return this.http.post<ApiResponse<Promotion>>(`${this.base}/${id}/activate`, {}).pipe(map((r) => r.data!));
  }
}
