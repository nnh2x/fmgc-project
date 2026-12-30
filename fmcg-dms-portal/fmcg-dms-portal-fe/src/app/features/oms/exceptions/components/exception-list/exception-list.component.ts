import {
  AfterViewInit,
  ChangeDetectionStrategy,
  Component,
  OnInit,
  TemplateRef,
  inject,
  signal,
  viewChild,
} from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzInputNumberModule } from 'ng-zorro-antd/input-number';
import {
  BaseButtonComponent,
  BaseDrawerComponent,
  BaseTableColumn,
  BaseTableComponent,
  PageContainerComponent,
  PageHeaderComponent,
} from '@shared/components';
import { OrderExceptionStore } from '../../store/exception.store';
import { OrderException } from '../../models/exception.model';

@Component({
  selector: 'app-exception-list',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    ReactiveFormsModule,
    NzFormModule,
    NzInputModule,
    NzInputNumberModule,
    BaseTableComponent,
    BaseButtonComponent,
    BaseDrawerComponent,
    PageContainerComponent,
    PageHeaderComponent,
  ],
  templateUrl: './exception-list.component.html',
})
export class ExceptionListComponent implements OnInit, AfterViewInit {
  readonly store = inject(OrderExceptionStore);
  private readonly fb = inject(FormBuilder);
  readonly drawerOpen = signal(false);
  private readonly actionTpl = viewChild<TemplateRef<{ row: OrderException }>>('actionTpl');

  readonly columns = signal<BaseTableColumn<OrderException>[]>([
    { key: 'title', title: 'Title', dataIndex: 'title' },
    { key: 'type', title: 'Type', dataIndex: 'type', width: 120 },
    { key: 'status', title: 'Status', dataIndex: 'status', width: 120 },
    { key: 'priority', title: 'Priority', dataIndex: 'priority', width: 90 },
    { key: 'orderId', title: 'Order Id', dataIndex: 'orderId', width: 220 },
  ]);

  readonly form = this.fb.nonNullable.group({
    orderId: ['', [Validators.required]],
    type: ['DELIVERY', [Validators.required]],
    title: ['', [Validators.required]],
    description: [''],
    priority: [3, [Validators.required]],
  });

  ngOnInit(): void {
    this.store.load();
  }

  ngAfterViewInit(): void {
    const tpl = this.actionTpl();
    if (!tpl) return;
    this.columns.update((cols) => [
      ...cols.filter((c) => c.key !== 'actions'),
      {
        key: 'actions',
        title: 'Thao tác',
        width: 140,
        align: 'center',
        hideable: false,
        fixed: 'right',
        cellTemplate: tpl as never,
      },
    ]);
  }

  openCreate(): void {
    this.form.reset({ orderId: '', type: 'DELIVERY', title: '', description: '', priority: 3 });
    this.drawerOpen.set(true);
  }

  submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }
    const v = this.form.getRawValue();
    this.store.create({
      orderId: v.orderId,
      type: v.type,
      title: v.title,
      description: v.description || null,
      priority: Number(v.priority),
    } as never);
    this.drawerOpen.set(false);
  }
}
