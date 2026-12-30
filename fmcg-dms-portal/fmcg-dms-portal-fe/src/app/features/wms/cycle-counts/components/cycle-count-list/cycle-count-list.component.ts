import { AfterViewInit, ChangeDetectionStrategy, Component, OnInit, TemplateRef, inject, signal, viewChild } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzInputNumberModule } from 'ng-zorro-antd/input-number';
import { BaseButtonComponent, BaseDrawerComponent, BaseTableColumn, BaseTableComponent, PageContainerComponent, PageHeaderComponent } from '@shared/components';
import { CycleCountStore } from '../../store/cycle-count.store';
import { CycleCount } from '../../models/cycle-count.model';

@Component({
  selector: 'app-cycle-count-list',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [ReactiveFormsModule, NzFormModule, NzInputModule, NzInputNumberModule, BaseTableComponent, BaseButtonComponent, BaseDrawerComponent, PageContainerComponent, PageHeaderComponent],
  templateUrl: './cycle-count-list.component.html',
})
export class CycleCountListComponent implements OnInit, AfterViewInit {
  readonly store = inject(CycleCountStore);
  private readonly fb = inject(FormBuilder);
  readonly drawerOpen = signal(false);
  private readonly actionTpl = viewChild.required<TemplateRef<{ row: CycleCount }>>('actionTpl');
  readonly columns = signal<BaseTableColumn<CycleCount>[]>([]);
  readonly form = this.fb.nonNullable.group({
    warehouseId: ['', Validators.required],
    documentNo: ['', Validators.required],
    sku: ['SKU-001', Validators.required]
  });
  ngOnInit(): void { this.store.load(); }
  ngAfterViewInit(): void {
    this.columns.set([
      { key: 'documentNo', title: 'Doc', dataIndex: 'documentNo', width: 120 },
      { key: 'sku', title: 'SKU', dataIndex: 'sku', width: 100 },
      { key: 'systemQty', title: 'System', dataIndex: 'systemQty', width: 90 },
      { key: 'countedQty', title: 'Counted', dataIndex: 'countedQty', width: 90 },
      { key: 'status', title: 'Status', dataIndex: 'status', width: 90 },
      { key: 'warehouseId', title: 'WH', dataIndex: 'warehouseId', width: 200 },
      { key: 'actions', title: 'Thao tác', width: 220, align: 'center', hideable: false, fixed: 'right', cellTemplate: this.actionTpl() as never },
    ]);
  }
  openCreate(): void { this.form.reset(); this.drawerOpen.set(true); }
  submit(): void {
    if (this.form.invalid) { this.form.markAllAsTouched(); return; }
    const v = this.form.getRawValue();
    this.store.create({
      warehouseId: v.warehouseId,
      documentNo: v.documentNo,
      sku: v.sku
    } as never);
    this.drawerOpen.set(false);
  }

  doCount(row: CycleCount): void {
    const raw = prompt('Counted qty:', '0');
    if (raw == null) return;
    this.store.enterCount({ id: row.id, body: { countedQty: Number(raw) } });
  }
}
