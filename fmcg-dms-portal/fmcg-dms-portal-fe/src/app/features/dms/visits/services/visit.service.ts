import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable, map } from 'rxjs';
import { ApiResponse, PagedResult } from '../../../../core/models/api-response.model';
import { environment } from '../../../../../environments/environment';
import { CreateVisitRequest, Visit } from '../models/visit.model';

@Injectable({ providedIn: 'root' })
export class VisitService {
  private readonly http = inject(HttpClient);
  private readonly base = `${environment.apiBaseUrl}/dms/visits`;

  list(query: { page?: number; pageSize?: number; search?: string | null; distributorId?: string | null } = {}): Observable<PagedResult<Visit>> {
    let params = new HttpParams()
      .set('page', String(query.page ?? 1))
      .set('pageSize', String(query.pageSize ?? 20));
    if (query.search) params = params.set('search', query.search);
    if (query.distributorId) params = params.set('distributorId', query.distributorId);
    return this.http.get<ApiResponse<PagedResult<Visit>>>(this.base, { params }).pipe(map((r) => r.data!));
  }

  create(body: CreateVisitRequest): Observable<Visit> {
    return this.http.post<ApiResponse<Visit>>(this.base, body).pipe(map((r) => r.data!));
  }

  checkIn(id: string, latitude?: number | null, longitude?: number | null): Observable<Visit> {
    return this.http
      .post<ApiResponse<Visit>>(`${this.base}/${id}/check-in`, {
        latitude: latitude ?? null,
        longitude: longitude ?? null,
      })
      .pipe(map((r) => r.data!));
  }

  complete(id: string, notes?: string | null): Observable<Visit> {
    return this.http
      .post<ApiResponse<Visit>>(`${this.base}/${id}/complete`, { notes: notes ?? null })
      .pipe(map((r) => r.data!));
  }

  cancel(id: string): Observable<Visit> {
    return this.http.post<ApiResponse<Visit>>(`${this.base}/${id}/cancel`, {}).pipe(map((r) => r.data!));
  }
}
