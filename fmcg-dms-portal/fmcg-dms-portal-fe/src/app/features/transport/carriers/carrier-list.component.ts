import { ChangeDetectionStrategy, Component, OnInit, inject, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { map } from 'rxjs';
import {
  BaseButtonComponent,
  BaseTableColumn,
  BaseTableComponent,
  PageContainerComponent,
  PageHeaderComponent,
} from '@shared/components';
import { ApiResponse } from '../../../core/models/api-response.model';
import { environment } from '../../../../environments/environment';

interface Carrier {
  code: string;
  name: string;
  active: boolean;
}

@Component({
  selector: 'app-carrier-list',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [BaseTableComponent, BaseButtonComponent, PageContainerComponent, PageHeaderComponent],
  template: `
    <app-page-container>
      <app-page-header
        title="Hãng vận chuyển"
        description="Danh mục carrier — TMS Transport"
        [breadcrumbs]="[{ label: 'TMS (Vận tải)' }, { label: 'Carriers' }]"
      >
        <div actions>
          <app-base-button type="default" icon="reload" (click)="load()">Refresh</app-base-button>
        </div>
      </app-page-header>
      <app-base-table [columns]="columns()" [data]="items()" [loading]="loading()" [autoHeight]="true" />
    </app-page-container>
  `,
})
export class CarrierListComponent implements OnInit {
  private readonly http = inject(HttpClient);
  readonly items = signal<Carrier[]>([]);
  readonly loading = signal(false);
  readonly columns = signal<BaseTableColumn<Carrier>[]>([
    { key: 'code', title: 'Code', dataIndex: 'code', width: 100 },
    { key: 'name', title: 'Tên', dataIndex: 'name' },
    { key: 'active', title: 'Active', width: 90, render: (r) => (r.active ? 'Yes' : 'No') },
  ]);

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.loading.set(true);
    this.http
      .get<ApiResponse<Carrier[]>>(`${environment.apiBaseUrl}/transport/carriers`)
      .pipe(map((r) => r.data ?? []))
      .subscribe({
        next: (list) => {
          this.items.set(list);
          this.loading.set(false);
        },
        error: () => this.loading.set(false),
      });
  }
}
