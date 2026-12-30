import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable, map } from 'rxjs';
import { ApiResponse, PagedResult } from '../../../../core/models/api-response.model';
import { environment } from '../../../../../environments/environment';
import { CreateExecutionRequest, Execution } from '../models/execution.model';

@Injectable({ providedIn: 'root' })
export class ExecutionService {
  private readonly http = inject(HttpClient);
  private readonly base = `${environment.apiBaseUrl}/trade/executions`;

  list(query: { page?: number; pageSize?: number } = {}): Observable<PagedResult<Execution>> {
    const params = new HttpParams()
      .set('page', String(query.page ?? 1))
      .set('pageSize', String(query.pageSize ?? 20));
    return this.http.get<ApiResponse<PagedResult<Execution>>>(this.base, { params }).pipe(map((r) => r.data!));
  }

  create(body: CreateExecutionRequest): Observable<Execution> {
    return this.http.post<ApiResponse<Execution>>(this.base, body).pipe(map((r) => r.data!));
  }

  submit(id: string, body: { complianceScore?: number; notes?: string } = {}): Observable<Execution> {
    return this.http.post<ApiResponse<Execution>>(`${this.base}/${id}/submit`, body).pipe(map((r) => r.data!));
  }
}
