import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable, map } from 'rxjs';
import { ApiResponse, PagedResult } from '../../../../core/models/api-response.model';
import { environment } from '../../../../../environments/environment';
import { CreateWmsWarehouseRequest, WmsWarehouse } from '../models/warehouse.model';

@Injectable({ providedIn: 'root' })
export class WmsWarehouseService {
  private readonly http = inject(HttpClient);
  private readonly base = `${environment.apiBaseUrl}/wms/warehouses`;

  list(_query: { page?: number; pageSize?: number } = {}): Observable<PagedResult<WmsWarehouse>> {
    return this.http.get<ApiResponse<WmsWarehouse[]>>(this.base).pipe(
      map((r) => {
        const items = r.data ?? [];
        const totalCount = items.length;
        const pageSize = totalCount || 20;
        return {
          items,
          page: 1,
          pageSize,
          totalCount,
          totalPages: 1,
          hasNext: false,
          hasPrevious: false,
        };
      }),
    );
  }

  create(body: CreateWmsWarehouseRequest): Observable<WmsWarehouse> {
    return this.http.post<ApiResponse<WmsWarehouse>>(this.base, body).pipe(map((r) => r.data!));
  }
}
