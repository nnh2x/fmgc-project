import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable, map } from 'rxjs';
import { ApiResponse, PagedResult } from '../../../../core/models/api-response.model';
import { environment } from '../../../../../environments/environment';
import { CreateCycleCountRequest, CycleCount } from '../models/cycle-count.model';

@Injectable({ providedIn: 'root' })
export class CycleCountService {
  private readonly http = inject(HttpClient);
  private readonly base = `${environment.apiBaseUrl}/platform/wms/cycle-counts`;
  list(q: { page?: number; pageSize?: number } = {}): Observable<PagedResult<CycleCount>> {
    const params = new HttpParams().set('page', String(q.page ?? 1)).set('pageSize', String(q.pageSize ?? 20));
    return this.http.get<ApiResponse<PagedResult<CycleCount>>>(this.base, { params }).pipe(map(r => r.data!));
  }
  create(body: CreateCycleCountRequest): Observable<CycleCount> {
    return this.http.post<ApiResponse<CycleCount>>(this.base, body).pipe(map(r => r.data!));
  }

  enterCount(id: string, body: Record<string, unknown> = {}): Observable<CycleCount> {
    return this.http.post<ApiResponse<CycleCount>>(`${this.base}/${id}/count`, body).pipe(map(r => r.data!));
  }

  post(id: string): Observable<CycleCount> {
    return this.http.post<ApiResponse<CycleCount>>(`${this.base}/${id}/post`, {}).pipe(map(r => r.data!));
  }
}
