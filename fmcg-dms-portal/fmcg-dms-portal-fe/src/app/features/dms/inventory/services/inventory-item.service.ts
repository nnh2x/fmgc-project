import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable, map } from 'rxjs';
import { ApiResponse, PagedResult } from '../../../../core/models/api-response.model';
import { environment } from '../../../../../environments/environment';
import { CreateInventoryItemRequest, InventoryItem } from '../models/inventory-item.model';

@Injectable({ providedIn: 'root' })
export class InventoryItemService {
  private readonly http = inject(HttpClient);
  private readonly base = `${environment.apiBaseUrl}/dms/inventory`;

  list(query: { page?: number; pageSize?: number; search?: string | null; distributorId?: string | null } = {}): Observable<PagedResult<InventoryItem>> {
    let params = new HttpParams()
      .set('page', String(query.page ?? 1))
      .set('pageSize', String(query.pageSize ?? 20));
    if (query.search) params = params.set('search', query.search);
    if (query.distributorId) params = params.set('distributorId', query.distributorId);
    return this.http.get<ApiResponse<PagedResult<InventoryItem>>>(this.base, { params }).pipe(map((r) => r.data!));
  }

  create(body: CreateInventoryItemRequest): Observable<InventoryItem> {
    return this.http.post<ApiResponse<InventoryItem>>(this.base, body).pipe(map((r) => r.data!));
  }

  adjust(id: string, delta: number): Observable<InventoryItem> {
    return this.http.post<ApiResponse<InventoryItem>>(`${this.base}/${id}/adjust`, { delta }).pipe(map((r) => r.data!));
  }
}
