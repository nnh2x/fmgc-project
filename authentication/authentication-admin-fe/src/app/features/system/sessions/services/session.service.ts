import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, map } from 'rxjs';
import { ApiResponse } from '../../../../core/models/api-response.model';
import { SessionItem } from '../models/session.model';

@Injectable({ providedIn: 'root' })
export class SessionService {
  private readonly http = inject(HttpClient);

  list(): Observable<SessionItem[]> {
    return this.http
      .get<ApiResponse<SessionItem[]>>('/sessions', { withCredentials: true })
      .pipe(map((r) => r.data ?? []));
  }

  revoke(id: string): Observable<void> {
    return this.http
      .delete<ApiResponse<unknown>>(`/sessions/${id}`, { withCredentials: true })
      .pipe(map(() => void 0));
  }
}
