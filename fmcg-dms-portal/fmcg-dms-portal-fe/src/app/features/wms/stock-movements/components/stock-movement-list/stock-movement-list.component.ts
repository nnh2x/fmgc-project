import { AfterViewInit, ChangeDetectionStrategy, Component, OnInit, inject, signal } from '@angular/core';
import {
  BaseButtonComponent,
  BaseTableColumn,
  BaseTableComponent,
  PageContainerComponent,
  PageHeaderComponent,
} from '@shared/components';
import { StockMovementStore } from '../../store/stock-movement.store';
import { StockMovement } from '../../models/stock-movement.model';

@Component({
  selector: 'app-stock-movement-list',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [BaseTableComponent, BaseButtonComponent, PageContainerComponent, PageHeaderComponent],
  templateUrl: './stock-movement-list.component.html',
})
export class StockMovementListComponent implements OnInit, AfterViewInit {
  readonly store = inject(StockMovementStore);
  readonly columns = signal<BaseTableColumn<StockMovement>[]>([]);

  ngOnInit(): void {
    this.store.load();
  }

  ngAfterViewInit(): void {
    this.columns.set([
      { key: 'movementType', title: 'Type', dataIndex: 'movementType', width: 120 },
      { key: 'sku', title: 'SKU', dataIndex: 'sku', width: 100 },
      { key: 'quantity', title: 'Qty', dataIndex: 'quantity', width: 80 },
      { key: 'reference', title: 'Ref', dataIndex: 'reference', width: 140 },
      { key: 'reason', title: 'Reason', dataIndex: 'reason', width: 160 },
      { key: 'warehouseId', title: 'WH', dataIndex: 'warehouseId', width: 220 },
      { key: 'createdAtUtc', title: 'At', dataIndex: 'createdAtUtc', width: 180 },
    ]);
  }
}
