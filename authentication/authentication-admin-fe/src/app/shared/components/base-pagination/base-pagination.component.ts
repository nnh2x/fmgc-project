import { Component, ChangeDetectionStrategy, input, output, model } from '@angular/core';
import { CommonModule } from '@angular/common';
import { NzPaginationModule } from 'ng-zorro-antd/pagination';
import { BaseTablePageEvent } from '../base-table/base-table.types';

@Component({
  selector: 'app-base-pagination',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [CommonModule, NzPaginationModule],
  template: `
    <nz-pagination
      [nzPageIndex]="pageIndex()"
      [nzPageSize]="pageSize()"
      [nzTotal]="total()"
      [nzShowSizeChanger]="showSizeChanger()"
      [nzPageSizeOptions]="pageSizeOptions()"
      [nzSize]="size()"
      (nzPageIndexChange)="onPageIndex($event)"
      (nzPageSizeChange)="onPageSize($event)"
    />
  `,
  styles: `:host { display: flex; justify-content: flex-end; }`,
})
export class BasePaginationComponent {
  readonly pageIndex = model(1);
  readonly pageSize = model(10);
  readonly total = input(0);
  readonly showSizeChanger = input(true);
  readonly showTotal = input(true);
  readonly size = input<'default' | 'small'>('default');
  readonly pageSizeOptions = input([10, 20, 50, 100]);

  readonly pageChange = output<BaseTablePageEvent>();

  onPageIndex(pageIndex: number): void {
    this.pageIndex.set(pageIndex);
    this.pageChange.emit({ pageIndex, pageSize: this.pageSize() });
  }

  onPageSize(pageSize: number): void {
    this.pageSize.set(pageSize);
    this.pageIndex.set(1);
    this.pageChange.emit({ pageIndex: 1, pageSize });
  }
}
