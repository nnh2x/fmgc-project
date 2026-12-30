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
import { WhLocationStore } from '../../store/location.store';
import { WhLocation } from '../../models/location.model';

@Component({
  selector: 'app-location-list',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    ReactiveFormsModule, NzFormModule, NzInputModule, NzInputNumberModule,
    BaseTableComponent, BaseButtonComponent, BaseDrawerComponent,
    PageContainerComponent, PageHeaderComponent,
  ],
  templateUrl: './location-list.component.html',
})
export class WhLocationListComponent implements OnInit, AfterViewInit {
  readonly store = inject(WhLocationStore);
  private readonly fb = inject(FormBuilder);
  readonly drawerOpen = signal(false);
  private readonly actionTpl = viewChild<TemplateRef<{ row: WhLocation }>>('actionTpl');

  readonly columns = signal<BaseTableColumn<WhLocation>[]>([
    { key: 'code', title: 'Code', dataIndex: 'code', width: 120 },
    { key: 'type', title: 'Type', dataIndex: 'type', width: 120 },
    { key: 'warehouseId', title: 'Warehouse', dataIndex: 'warehouseId', width: 220 }
  ]);

  readonly form = this.fb.nonNullable.group({
    warehouseId: ['', [Validators.required]],
    code: ['', [Validators.required]],
    type: ['STORAGE']
  });

  ngOnInit(): void { this.store.load(); }

  ngAfterViewInit(): void {
    const tpl = this.actionTpl();
    if (!tpl) return;
    this.columns.update((cols) => [
      ...cols.filter((c) => c.key !== 'actions'),
      {
        key: 'actions', title: 'Thao tác', width: 240, align: 'center',
        hideable: false, fixed: 'right', cellTemplate: tpl as never,
      },
    ]);
  }

  openCreate(): void {
    this.form.reset();
    this.drawerOpen.set(true);
  }

  submit(): void {
    if (this.form.invalid) { this.form.markAllAsTouched(); return; }
    const v = this.form.getRawValue();
    this.store.create({
      warehouseId: v.warehouseId,
      code: v.code,
      type: v.type || null
    } as never);
    this.drawerOpen.set(false);
  }
}
