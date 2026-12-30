import { Injectable, computed, inject, signal } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { firstValueFrom } from 'rxjs';
import { ApiResponse, PagedResult } from '../models/api-response.model';
import { environment } from '../../../environments/environment';
import { BaseSelectOption } from '../../shared/components/base-select/base-select.types';

export interface RelOption {
  id: string;
  label: string;
  code?: string;
  name?: string;
  /** Parent FK for cascading selects (outlet → distributor) */
  distributorId?: string;
}

/**
 * Master lookup: resolve FK UUID → label, and options for dropdowns.
 */
@Injectable({ providedIn: 'root' })
export class RelationLookupService {
  private readonly http = inject(HttpClient);
  private loaded = false;
  private loading: Promise<void> | null = null;

  readonly tick = signal(0);

  readonly distributors = signal<RelOption[]>([]);
  readonly outlets = signal<RelOption[]>([]);
  readonly omsWarehouses = signal<RelOption[]>([]);
  readonly wmsWarehouses = signal<RelOption[]>([]);
  readonly campaigns = signal<RelOption[]>([]);
  readonly orders = signal<RelOption[]>([]);
  readonly users = signal<RelOption[]>([]);

  private distMap = new Map<string, string>();
  private outletMap = new Map<string, string>();
  private omsWhMap = new Map<string, string>();
  private wmsWhMap = new Map<string, string>();
  private campMap = new Map<string, string>();
  private orderMap = new Map<string, string>();
  private userMap = new Map<string, string>();

  /** Select options (stable for app-base-select) */
  readonly distributorOptions = computed<BaseSelectOption[]>(() =>
    this.distributors().map((o) => ({ label: o.label, value: o.id })),
  );
  readonly outletOptions = computed<BaseSelectOption[]>(() =>
    this.outlets().map((o) => ({ label: o.label, value: o.id })),
  );
  readonly omsWarehouseOptions = computed<BaseSelectOption[]>(() =>
    this.omsWarehouses().map((o) => ({ label: o.label, value: o.id })),
  );
  readonly wmsWarehouseOptions = computed<BaseSelectOption[]>(() =>
    this.wmsWarehouses().map((o) => ({ label: o.label, value: o.id })),
  );
  /** OMS + WMS combined (tagged) */
  readonly warehouseOptions = computed<BaseSelectOption[]>(() => [
    ...this.omsWarehouses().map((o) => ({ label: `[OMS] ${o.label}`, value: o.id, group: 'OMS' })),
    ...this.wmsWarehouses().map((o) => ({ label: `[WMS] ${o.label}`, value: o.id, group: 'WMS' })),
  ]);
  readonly campaignOptions = computed<BaseSelectOption[]>(() =>
    this.campaigns().map((o) => ({ label: o.label, value: o.id })),
  );
  readonly orderOptions = computed<BaseSelectOption[]>(() =>
    this.orders().map((o) => ({ label: o.label, value: o.id })),
  );
  readonly userOptions = computed<BaseSelectOption[]>(() =>
    this.users().map((o) => ({ label: o.label, value: o.id })),
  );

  /** Outlets filtered by distributor (cascade). Empty distributor → all. */
  outletOptionsFor(distributorId?: string | null): BaseSelectOption[] {
    this.tick();
    const all = this.outlets();
    const filtered =
      distributorId && String(distributorId).trim()
        ? all.filter((o) => o.distributorId === String(distributorId))
        : all;
    return filtered.map((o) => ({ label: o.label, value: o.id }));
  }

  async ensureLoaded(force = false): Promise<void> {
    if (this.loaded && !force) return;
    if (this.loading && !force) return this.loading;
    this.loading = this.reload();
    await this.loading;
    this.loading = null;
  }

  private async reload(): Promise<void> {
    const base = environment.apiBaseUrl;
    const page = (path: string, pageSize = 200) => {
      const params = new HttpParams().set('page', '1').set('pageSize', String(pageSize));
      return firstValueFrom(
        this.http.get<ApiResponse<PagedResult<any> | any[]>>(`${base}${path}`, { params }),
      )
        .then((r) => {
          const d = r?.data;
          if (Array.isArray(d)) return d;
          return d?.items ?? [];
        })
        .catch(() => [] as any[]);
    };
    const list = (path: string) =>
      firstValueFrom(this.http.get<ApiResponse<any[]>>(`${base}${path}`))
        .then((r) => r?.data ?? [])
        .catch(() => [] as any[]);

    const [dists, outs, omsWh, wmsWh, camps, ords, usrs] = await Promise.all([
      page('/dms/distributors'),
      page('/dms/outlets'),
      list('/oms/warehouses'),
      list('/wms/warehouses'),
      page('/trade/campaigns').then((x) => (x.length ? x : page('/tms/campaigns'))),
      page('/oms/orders'),
      page('/users', 100),
    ]);

    const toOpt = (id: any, code: any, name: any, distributorId?: any): RelOption | null => {
      if (!id) return null;
      const c = (code ?? '').toString().trim();
      const n = (name ?? '').toString().trim();
      const label = c && n ? `${c} — ${n}` : c || n || String(id).slice(0, 8);
      return {
        id: String(id),
        label,
        code: c || undefined,
        name: n || undefined,
        distributorId: distributorId ? String(distributorId) : undefined,
      };
    };

    const dOpts = dists.map((x: any) => toOpt(x.id, x.code, x.name)).filter(Boolean) as RelOption[];
    const oOpts = outs
      .map((x: any) => toOpt(x.id, x.code, x.name, x.distributorId))
      .filter(Boolean) as RelOption[];
    const owOpts = (Array.isArray(omsWh) ? omsWh : [])
      .map((x: any) => toOpt(x.id, x.code, x.name))
      .filter(Boolean) as RelOption[];
    const wwOpts = (Array.isArray(wmsWh) ? wmsWh : [])
      .map((x: any) => toOpt(x.id, x.code, x.name))
      .filter(Boolean) as RelOption[];
    const cOpts = camps.map((x: any) => toOpt(x.id, x.code, x.name)).filter(Boolean) as RelOption[];
    const ordOpts = ords
      .map((x: any) => {
        const id = x.id;
        if (!id) return null;
        const num = x.orderNumber || '';
        const cust = x.customerName || '';
        const label = num && cust ? `${num} — ${cust}` : num || cust || String(id).slice(0, 8);
        return { id: String(id), label, code: num, name: cust } as RelOption;
      })
      .filter(Boolean) as RelOption[];

    const uOpts = usrs
      .map((x: any) => {
        const id = x.id || x.userId;
        if (!id) return null;
        const email = x.email || '';
        const name =
          x.displayName ||
          [x.firstName, x.lastName].filter(Boolean).join(' ') ||
          x.username ||
          '';
        const label = name && email ? `${name} — ${email}` : name || email || String(id).slice(0, 8);
        return { id: String(id), label, code: email, name } as RelOption;
      })
      .filter(Boolean) as RelOption[];

    this.distributors.set(dOpts);
    this.outlets.set(oOpts);
    this.omsWarehouses.set(owOpts);
    this.wmsWarehouses.set(wwOpts);
    this.campaigns.set(cOpts);
    this.orders.set(ordOpts);
    this.users.set(uOpts);

    this.distMap = new Map(dOpts.map((o) => [o.id, o.label]));
    this.outletMap = new Map(oOpts.map((o) => [o.id, o.label]));
    this.omsWhMap = new Map(owOpts.map((o) => [o.id, o.label]));
    this.wmsWhMap = new Map(wwOpts.map((o) => [o.id, o.label]));
    this.campMap = new Map(cOpts.map((o) => [o.id, o.label]));
    this.orderMap = new Map(ordOpts.map((o) => [o.id, o.label]));
    this.userMap = new Map(uOpts.map((o) => [o.id, o.label]));
    this.loaded = true;
    this.tick.update((n) => n + 1);
  }

  label(
    id: string | null | undefined,
    joined?: string | null,
    kind: 'distributor' | 'outlet' | 'omsWh' | 'wmsWh' | 'campaign' | 'order' | 'user' = 'distributor',
  ): string {
    this.tick();
    if (joined && String(joined).trim()) return String(joined).trim();
    if (!id) return '—';
    const key = String(id);
    const map =
      kind === 'distributor'
        ? this.distMap
        : kind === 'outlet'
          ? this.outletMap
          : kind === 'omsWh'
            ? this.omsWhMap
            : kind === 'wmsWh'
              ? this.wmsWhMap
              : kind === 'campaign'
                ? this.campMap
                : kind === 'order'
                  ? this.orderMap
                  : this.userMap;
    if (map?.has(key)) return map.get(key)!;
    return key.length > 12 ? `${key.slice(0, 8)}…` : key;
  }

  distributor(id?: string | null, joined?: string | null): string {
    return this.label(id, joined, 'distributor');
  }
  outlet(id?: string | null, joined?: string | null): string {
    return this.label(id, joined, 'outlet');
  }
  omsWh(id?: string | null, joined?: string | null): string {
    return this.label(id, joined, 'omsWh');
  }
  wmsWh(id?: string | null, joined?: string | null): string {
    return this.label(id, joined, 'wmsWh');
  }
  warehouse(id?: string | null, joined?: string | null): string {
    if (joined && String(joined).trim()) return String(joined).trim();
    if (!id) return '—';
    return this.omsWhMap.get(String(id)) || this.wmsWhMap.get(String(id)) || this.label(id, null, 'wmsWh');
  }
  campaign(id?: string | null, joined?: string | null): string {
    return this.label(id, joined, 'campaign');
  }
  order(id?: string | null, joined?: string | null): string {
    return this.label(id, joined, 'order');
  }
  user(id?: string | null, joined?: string | null): string {
    return this.label(id, joined, 'user');
  }
}
