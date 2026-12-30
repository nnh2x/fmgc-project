import { ChangeDetectionStrategy, Component, OnInit, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { HttpClient } from '@angular/common/http';
import { map } from 'rxjs';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzMessageService } from 'ng-zorro-antd/message';
import { ApiResponse } from '../../../core/models/api-response.model';
import { environment } from '../../../../environments/environment';
import {
  BaseButtonComponent, BaseDrawerComponent, BaseTableColumn, BaseTableComponent,
  PageContainerComponent, PageHeaderComponent,
} from '@shared/components';

interface Link { id: string; omsWarehouseId: string; wmsWarehouseId: string }

@Component({
  selector: 'app-warehouse-link',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    ReactiveFormsModule, NzFormModule, NzInputModule,
    BaseButtonComponent, BaseDrawerComponent, BaseTableComponent, PageContainerComponent, PageHeaderComponent,
  ],
  templateUrl: './warehouse-link.component.html',
})
export class WarehouseLinkComponent implements OnInit {
  private readonly http = inject(HttpClient);
  private readonly fb = inject(FormBuilder);
  private readonly message = inject(NzMessageService);
  readonly items = signal<Link[]>([]);
  readonly loading = signal(false);
  readonly drawerOpen = signal(false);
  readonly columns = signal<BaseTableColumn<Link>[]>([
    { key: 'omsWarehouseId', title: 'OMS WH', dataIndex: 'omsWarehouseId' },
    { key: 'wmsWarehouseId', title: 'WMS WH', dataIndex: 'wmsWarehouseId' },
  ]);
  readonly form = this.fb.nonNullable.group({
    omsWarehouseId: ['', Validators.required],
    wmsWarehouseId: ['', Validators.required],
  });
  ngOnInit(): void { this.load(); }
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
