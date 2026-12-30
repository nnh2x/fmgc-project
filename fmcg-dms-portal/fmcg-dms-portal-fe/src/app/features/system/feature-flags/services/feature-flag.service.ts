import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, map } from 'rxjs';
import { ApiResponse, PagedResult } from '../../../../core/models/api-response.model';
import { environment } from '../../../../../environments/environment';
import { CreateFeatureFlagRequest, FeatureFlag } from '../models/feature-flag.model';

@Injectable({ providedIn: 'root' })
export class FeatureFlagService {
  private readonly http = inject(HttpClient);
  private readonly base = `${environment.apiBaseUrl}/platform/feature-flags`;

  list(_q: { page?: number; pageSize?: number } = {}): Observable<PagedResult<FeatureFlag>> {
    return this.http.get<ApiResponse<FeatureFlag[]>>(this.base).pipe(
      map((r) => {
        const items = r.data ?? [];
        return { items, page: 1, pageSize: items.length || 20, totalCount: items.length, totalPages: 1, hasNext: false, hasPrevious: false };
      }),
    );
  }

  create(body: CreateFeatureFlagRequest): Observable<FeatureFlag> {
    return this.http.post<ApiResponse<FeatureFlag>>(this.base, body).pipe(map((r) => r.data!));
  }
}
