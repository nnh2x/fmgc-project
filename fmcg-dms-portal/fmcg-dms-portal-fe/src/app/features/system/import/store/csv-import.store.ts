import { inject } from '@angular/core';
import { patchState, signalStore, withMethods, withState } from '@ngrx/signals';
import { rxMethod } from '@ngrx/signals/rxjs-interop';
import { catchError, of, pipe, switchMap, tap } from 'rxjs';
import { NzMessageService } from 'ng-zorro-antd/message';
import { CsvImportService, ImportResult } from '../services/csv-import.service';

export const CsvImportStore = signalStore(
  { providedIn: 'root' },
  withState({ items: [] as ImportResult[], loading: false, last: null as ImportResult | null }),
  withMethods((store, api = inject(CsvImportService), message = inject(NzMessageService)) => ({
    load: rxMethod<void>(pipe(tap(() => undefined))),
    importOutlets: rxMethod<string>(pipe(
      tap(() => patchState(store, { loading: true })),
      switchMap((csv) => api.importOutlets(csv).pipe(
        tap((r) => {
          message.success(`Outlet import OK=${r.success} Fail=${r.failed}`);
          patchState(store, { last: r, items: [r], loading: false });
        }),
        catchError((err) => { message.error(err?.error?.message ?? 'Import fail'); patchState(store, { loading: false }); return of(null); }),
      )),
    )),
    importDistributors: rxMethod<string>(pipe(
      tap(() => patchState(store, { loading: true })),
      switchMap((csv) => api.importDistributors(csv).pipe(
        tap((r) => {
          message.success(`NPP import OK=${r.success} Fail=${r.failed}`);
          patchState(store, { last: r, items: [r], loading: false });
        }),
        catchError((err) => { message.error(err?.error?.message ?? 'Import fail'); patchState(store, { loading: false }); return of(null); }),
      )),
    )),
  })),
);
