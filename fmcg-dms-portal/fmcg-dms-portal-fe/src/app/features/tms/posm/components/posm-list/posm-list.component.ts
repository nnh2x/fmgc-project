import {
  AfterViewInit, ChangeDetectionStrategy, Component, OnInit,
  TemplateRef, inject, signal, viewChild,
} from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzInputNumberModule } from 'ng-zorro-antd/input-number';
import {
  BaseButtonComponent, BaseDrawerComponent, BaseTableColumn, BaseTableComponent,
  PageContainerComponent, PageHeaderComponent,
} from '@shared/components';
import { PosmStore } from '../../store/posm.store';
import { Posm } from '../../models/posm.model';

@Component({
  selector: 'app-posm-list',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    ReactiveFormsModule, NzFormModule, NzInputModule, NzInputNumberModule,
    BaseTableComponent, BaseButtonComponent, BaseDrawerComponent,
    PageContainerComponent, PageHeaderComponent,
  ],
  templateUrl: './posm-list.component.html',
})
export class PosmListComponent implements OnInit, AfterViewInit {
  readonly store = inject(PosmStore);
  private readonly fb = inject(FormBuilder);
  readonly drawerOpen = signal(false);
  private readonly actionTpl = viewChild.required<TemplateRef<{ row: Posm }>>('actionTpl');

  readonly columns = signal<BaseTableColumn<Posm>[]>([]);

  readonly form = this.fb.nonNullable.group({
    code: ['', Validators.required],
    name: ['', Validators.required],
    type: ['DISPLAY'],
    unitCost: [100000, Validators.required],
    onHandQty: [0, Validators.required],
  });

  ngOnInit(): void { this.store.load(); }

  ngAfterViewInit(): void {
    this.columns.set([
      { key: 'code', title: 'Mã', dataIndex: 'code', width: 120 },
      { key: 'name', title: 'Tên', dataIndex: 'name' },
      { key: 'type', title: 'Loại', dataIndex: 'type', width: 120 },
      { key: 'unitCost', title: 'Đơn giá', dataIndex: 'unitCost', width: 120 },
      { key: 'onHandQty', title: 'Tồn', dataIndex: 'onHandQty', width: 100 },
      {
        key: 'actions', title: 'Thao tác', width: 120, align: 'center', hideable: false, fixed: 'right',
        cellTemplate: this.actionTpl() as never,
      },
    ]);
  }

  openCreate(): void {
    this.form.reset({ code: '', name: '', type: 'DISPLAY', unitCost: 100000, onHandQty: 0 });
    this.drawerOpen.set(true);
  }

  submit(): void {
    if (this.form.invalid) { this.form.markAllAsTouched(); return; }
    const v = this.form.getRawValue();
    this.store.create({
      code: v.code,
      name: v.name,
      type: v.type || null,
      unitCost: Number(v.unitCost),
      onHandQty: Number(v.onHandQty),
    });
    this.drawerOpen.set(false);
  }

  adjust(row: Posm): void {
    const raw = prompt('Delta tồn POSM (+/-):', '0');
    if (raw == null) return;
    const delta = Number(raw);
    if (!delta) return;
    this.store.adjust({ id: row.id, delta });
  }
}
