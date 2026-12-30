import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable, map } from 'rxjs';
import { ApiResponse, PagedResult } from '../../../../core/models/api-response.model';
import { environment } from '../../../../../environments/environment';
import { CreateClaimRequest, Claim } from '../models/claim.model';

@Injectable({ providedIn: 'root' })
export class ClaimService {
  private readonly http = inject(HttpClient);
  private readonly base = `${environment.apiBaseUrl}/trade/claims`;

  list(query: { page?: number; pageSize?: number } = {}): Observable<PagedResult<Claim>> {
    const params = new HttpParams()
      .set('page', String(query.page ?? 1))
      .set('pageSize', String(query.pageSize ?? 20));
    return this.http
      .get<ApiResponse<PagedResult<Claim>>>(this.base, { params })
      .pipe(map((r) => r.data!));
  }

  create(body: CreateClaimRequest): Observable<Claim> {
    return this.http.post<ApiResponse<Claim>>(this.base, body).pipe(map((r) => r.data!));
  }

  submit(id: string): Observable<Claim> {
    return this.http.post<ApiResponse<Claim>>(`${this.base}/${id}/submit`, {}).pipe(map((r) => r.data!));
  }

  approve(id: string): Observable<Claim> {
    return this.http.post<ApiResponse<Claim>>(`${this.base}/${id}/approve`, {}).pipe(map((r) => r.data!));
  }
}
