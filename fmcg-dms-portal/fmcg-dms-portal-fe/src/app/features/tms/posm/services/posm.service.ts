import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable, map } from 'rxjs';
import { ApiResponse, PagedResult } from '../../../../core/models/api-response.model';
import { environment } from '../../../../../environments/environment';
import { CreatePosmRequest, Posm } from '../models/posm.model';

@Injectable({ providedIn: 'root' })
export class PosmService {
  private readonly http = inject(HttpClient);
  private readonly base = `${environment.apiBaseUrl}/trade/posm`;

  list(query: { page?: number; pageSize?: number } = {}): Observable<PagedResult<Posm>> {
    const params = new HttpParams()
      .set('page', String(query.page ?? 1))
      .set('pageSize', String(query.pageSize ?? 20));
    return this.http.get<ApiResponse<PagedResult<Posm>>>(this.base, { params }).pipe(map((r) => r.data!));
  }

  create(body: CreatePosmRequest): Observable<Posm> {
    return this.http.post<ApiResponse<Posm>>(this.base, body).pipe(map((r) => r.data!));
  }

  adjust(id: string, delta: number): Observable<Posm> {
    return this.http.post<ApiResponse<Posm>>(`${this.base}/${id}/adjust`, { delta }).pipe(map((r) => r.data!));
  }
}
