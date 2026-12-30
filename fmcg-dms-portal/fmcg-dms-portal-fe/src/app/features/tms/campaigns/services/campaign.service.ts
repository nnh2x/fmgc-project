import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable, map } from 'rxjs';
import { ApiResponse, PagedResult } from '../../../../core/models/api-response.model';
import { environment } from '../../../../../environments/environment';
import { CreateCampaignRequest, Campaign } from '../models/campaign.model';

@Injectable({ providedIn: 'root' })
export class CampaignService {
  private readonly http = inject(HttpClient);
  private readonly base = `${environment.apiBaseUrl}/trade/campaigns`;

  list(query: { page?: number; pageSize?: number } = {}): Observable<PagedResult<Campaign>> {
    const params = new HttpParams()
      .set('page', String(query.page ?? 1))
      .set('pageSize', String(query.pageSize ?? 20));
    return this.http.get<ApiResponse<PagedResult<Campaign>>>(this.base, { params }).pipe(map((r) => r.data!));
  }

  create(body: CreateCampaignRequest): Observable<Campaign> {
    return this.http.post<ApiResponse<Campaign>>(this.base, body).pipe(map((r) => r.data!));
  }

  submit(id: string): Observable<Campaign> {
    return this.http.post<ApiResponse<Campaign>>(`${this.base}/${id}/submit`, {}).pipe(map((r) => r.data!));
  }

  approve(id: string): Observable<Campaign> {
    return this.http.post<ApiResponse<Campaign>>(`${this.base}/${id}/approve`, {}).pipe(map((r) => r.data!));
  }

  publish(id: string): Observable<Campaign> {
    return this.http.post<ApiResponse<Campaign>>(`${this.base}/${id}/publish`, {}).pipe(map((r) => r.data!));
  }
}
