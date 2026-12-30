import { ChangeDetectionStrategy, Component, OnInit, inject, signal } from '@angular/core';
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
export class OrderExceptionListComponent implements OnInit {
  readonly store = inject(OrderExceptionStore);
  private readonly fb = inject(FormBuilder);

  readonly drawerOpen = signal(false);

  readonly columns = signal<BaseTableColumn<OrderException>[]>([
    { key: 'type', title: 'Type', dataIndex: 'type', width: 100 },
    { key: 'title', title: 'Title', dataIndex: 'title' },
    { key: 'status', title: 'Status', dataIndex: 'status', width: 120 },
    { key: 'priority', title: 'Priority', dataIndex: 'priority', width: 100 },
    { key: 'orderId', title: 'Order Id', dataIndex: 'orderId', width: 220 }
  ]);

  readonly form = this.fb.nonNullable.group({
    orderId: ['', [Validators.required]],
    type: ['STOCK', [Validators.required]],
    title: ['', [Validators.required]],
    description: [''],
    priority: [3]
  });

  ngOnInit(): void {
    this.store.load();
  }

  openCreate(): void {
    this.form.reset();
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
      priority: Number(v.priority ?? 3),
    } as never);
    this.drawerOpen.set(false);
  }
}
