import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable, map, of } from 'rxjs';
import { ApiResponse, PagedResult } from '../../../../core/models/api-response.model';
import { environment } from '../../../../../environments/environment';
import { CreateUserScopeRequest, UserScope } from '../models/scope.model';

@Injectable({ providedIn: 'root' })
export class UserScopeService {
  private readonly http = inject(HttpClient);
  private readonly base = `${environment.apiBaseUrl}/dms/scopes`;

  listForUser(userId: string, query: { page?: number; pageSize?: number } = {}): Observable<PagedResult<UserScope>> {
    const params = new HttpParams()
      .set('page', String(query.page ?? 1))
      .set('pageSize', String(query.pageSize ?? 20));
    return this.http
      .get<ApiResponse<PagedResult<UserScope>>>(`${this.base}/users/${userId}`, { params })
      .pipe(map((r) => r.data!));
  }

  list(_q: { page?: number; pageSize?: number } = {}): Observable<PagedResult<UserScope>> {
    return of({ items: [], page: 1, pageSize: 20, totalCount: 0, totalPages: 0, hasNext: false, hasPrevious: false });
  }

  create(body: CreateUserScopeRequest): Observable<UserScope> {
    return this.http.post<ApiResponse<UserScope>>(this.base, body).pipe(map((r) => r.data!));
  }

  deactivate(id: string): Observable<unknown> {
    return this.http.post(`${this.base}/${id}/deactivate`, {}).pipe(map((r) => r));
  }
}
