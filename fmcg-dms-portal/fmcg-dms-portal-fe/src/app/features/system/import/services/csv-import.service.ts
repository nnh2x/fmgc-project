import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, map, of } from 'rxjs';
import { ApiResponse, PagedResult } from '../../../../core/models/api-response.model';
import { environment } from '../../../../../environments/environment';

export interface ImportResult {
  id?: string;
  success: number;
  failed: number;
  errors?: string[];
}

@Injectable({ providedIn: 'root' })
export class CsvImportService {
  private readonly http = inject(HttpClient);
  private readonly base = `${environment.apiBaseUrl}/platform/import`;

  list(_q = {}): Observable<PagedResult<ImportResult>> {
    return of({ items: [], page: 1, pageSize: 20, totalCount: 0, totalPages: 0, hasNext: false, hasPrevious: false });
  }

  importOutlets(csv: string): Observable<ImportResult> {
    return this.http.post<ApiResponse<ImportResult>>(`${this.base}/outlets`, { csv }).pipe(map((r) => r.data!));
  }

  importDistributors(csv: string): Observable<ImportResult> {
    return this.http.post<ApiResponse<ImportResult>>(`${this.base}/distributors`, { csv }).pipe(map((r) => r.data!));
  }
}
