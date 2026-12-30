import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable, map } from 'rxjs';
import { ApiResponse, PagedResult } from '../../../../core/models/api-response.model';
import { environment } from '../../../../../environments/environment';
import { StockMovement } from '../models/stock-movement.model';

@Injectable({ providedIn: 'root' })
export class StockMovementService {
  private readonly http = inject(HttpClient);
  private readonly base = `${environment.apiBaseUrl}/platform/wms/stock-movements`;

  list(q: { page?: number; pageSize?: number } = {}): Observable<PagedResult<StockMovement>> {
    const params = new HttpParams()
      .set('page', String(q.page ?? 1))
      .set('pageSize', String(q.pageSize ?? 20));
    return this.http
      .get<ApiResponse<PagedResult<StockMovement>>>(this.base, { params })
      .pipe(map((r) => r.data!));
  }
}
