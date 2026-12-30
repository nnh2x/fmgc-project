import { ChangeDetectionStrategy, Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzInputNumberModule } from 'ng-zorro-antd/input-number';
import {
  BaseButtonComponent, BaseTableColumn, BaseTableComponent, PageContainerComponent, PageHeaderComponent,
  EntityDetailDrawerComponent,
} from '@shared/components';
import { CsvImportStore } from '../../store/csv-import.store';
import { ImportResult } from '../../services/csv-import.service';
import { JsonPipe } from '@angular/common';
import { RelationLookupService } from '../../../../../core/services/relation-lookup.service';

@Component({
  selector: 'app-csv-import-list',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    ReactiveFormsModule, NzFormModule, NzInputModule, NzInputNumberModule, JsonPipe,
    BaseTableComponent, BaseButtonComponent, PageContainerComponent, PageHeaderComponent,
    EntityDetailDrawerComponent,
  ],
  templateUrl: './csv-import-list.component.html',
})
export class CsvImportListComponent {
  readonly store = inject(CsvImportStore);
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
  readonly columns = signal<BaseTableColumn<ImportResult>[]>([
    { key: 'success', title: 'OK', dataIndex: 'success', width: 80 },
    { key: 'failed', title: 'Fail', dataIndex: 'failed', width: 80 },
    { key: 'errors', title: 'Errors', render: (r) => (r.errors || []).join(' | ') },
  ]);
  readonly form = this.fb.nonNullable.group({
    csv: ['code,name,regionCode\nDIST-02,Demo 2,HN', Validators.required],
  });
  importDist(): void {
    if (this.form.invalid) return;
    this.store.importDistributors(this.form.getRawValue().csv.replace(/\\n/g, '\n'));
  }
  importOut(): void {
    if (this.form.invalid) return;
    this.store.importOutlets(this.form.getRawValue().csv.replace(/\\n/g, '\n'));
  }
}
