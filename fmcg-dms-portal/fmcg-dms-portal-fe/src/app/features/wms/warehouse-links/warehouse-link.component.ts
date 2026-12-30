import { ChangeDetectionStrategy, Component, OnInit, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { HttpClient } from '@angular/common/http';
import { map } from 'rxjs';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzMessageService } from 'ng-zorro-antd/message';
import { ApiResponse } from '../../../core/models/api-response.model';
import { environment } from '../../../../environments/environment';
import { RelationLookupService } from '../../../core/services/relation-lookup.service';
import {
  BaseButtonComponent, BaseDrawerComponent, BaseTableColumn, BaseTableComponent,
  PageContainerComponent, PageHeaderComponent,
  BaseSelectComponent,
  EntityDetailDrawerComponent,
} from '@shared/components';

interface Link { id: string; omsWarehouseId: string; wmsWarehouseId: string }

@Component({
  selector: 'app-warehouse-link',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    ReactiveFormsModule, NzFormModule, NzInputModule,
    BaseButtonComponent, BaseDrawerComponent, BaseTableComponent, PageContainerComponent, PageHeaderComponent,
    BaseSelectComponent,
    EntityDetailDrawerComponent,
  ],
  templateUrl: './warehouse-link.component.html',
})
export class WarehouseLinkComponent implements OnInit {
  private readonly http = inject(HttpClient);
  readonly rel = inject(RelationLookupService);

  readonly detailOpen = signal(false);
  readonly detailRow = signal<Record<string, unknown> | null>(null);
  detailTitle(): string {
    const r = this.detailRow();
    if (!r) return 'Chi tiết';
    const keys = ['orderNumber', 'fulfillmentNumber', 'shipmentNumber', 'returnNumber', 'claimNumber', 'documentNo', 'code', 'name', 'title', 'flagKey'];
    for (const k of keys) {
      if (r[k]) return `Chi tiết — ${r[k]}`;
    }
    return 'Chi tiết';
  }
  openDetail(row: unknown): void {
    void this.rel?.ensureLoaded?.();
    this.detailRow.set((row || {}) as Record<string, unknown>);
    this.detailOpen.set(true);
  }

  private readonly fb = inject(FormBuilder);
  private readonly message = inject(NzMessageService);
  readonly items = signal<Link[]>([]);
  readonly loading = signal(false);
  readonly drawerOpen = signal(false);
  readonly columns = signal<BaseTableColumn<Link>[]>([
    { key: 'omsWarehouseId', title: 'OMS WH', width: 200, render: (r: any) => this.rel.omsWh(r.omsWarehouseId, r.omsWarehouseName) },
    { key: 'wmsWarehouseId', title: 'WMS WH', width: 200, render: (r: any) => this.rel.wmsWh(r.wmsWarehouseId, r.wmsWarehouseName) },
  ]);
  readonly form = this.fb.nonNullable.group({
    omsWarehouseId: ['', Validators.required],
    wmsWarehouseId: ['', Validators.required],
  });
  ngOnInit(): void {
    void this.rel.ensureLoaded().then(() => this.columns.update((c) => c.map((x) => ({ ...x }))));
    this.load();
  }
  load(): void {
    this.loading.set(true);
    this.http.get<ApiResponse<Link[]>>(`${environment.apiBaseUrl}/platform/warehouse-links`)
      .subscribe({
        next: (r) => { this.items.set(r.data ?? []); this.loading.set(false); },
        error: () => this.loading.set(false),
      });
  }
  openCreate(): void { this.form.reset(); this.drawerOpen.set(true); }
  submit(): void {
    if (this.form.invalid) return;
    this.http.post(`${environment.apiBaseUrl}/platform/warehouse-links`, this.form.getRawValue())
      .subscribe({
        next: () => { this.message.success('Đã link OMS↔WMS'); this.drawerOpen.set(false); this.load(); },
        error: (e) => this.message.error(e?.error?.message ?? 'Fail'),
      });
  }
}
