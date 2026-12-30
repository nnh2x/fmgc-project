import { ChangeDetectionStrategy, Component, OnInit, inject, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { map } from 'rxjs';
import { ApiResponse } from '../../../core/models/api-response.model';
import { environment } from '../../../../environments/environment';
import { PageContainerComponent, PageHeaderComponent, BaseButtonComponent } from '@shared/components';
import { CommonModule } from '@angular/common';

interface Dash {
  warehouseCount: number;
  draftGr: number;
  pendingTransfer: number;
  lowStockSku: number;
  totalOnHand: number;
}

@Component({
  selector: 'app-wms-dashboard',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [CommonModule, PageContainerComponent, PageHeaderComponent, BaseButtonComponent],
  template: `
    <app-page-container>
      <app-page-header title="WMS Dashboard" description="Ops overview" [breadcrumbs]="[{ label: 'WMS' }, { label: 'Dashboard' }]">
        <div actions><app-base-button type="default" icon="reload" (click)="load()">Refresh</app-base-button></div>
      </app-page-header>
      <div style="display:grid;grid-template-columns:repeat(auto-fit,minmax(180px,1fr));gap:12px">
        @for (c of cards(); track c.label) {
          <div style="background:#fff;border:1px solid #eee;border-radius:12px;padding:16px">
            <div style="color:#888;font-size:12px">{{ c.label }}</div>
            <div style="font-size:28px;font-weight:700;margin-top:8px">{{ c.value }}</div>
          </div>
        }
      </div>
    </app-page-container>
  `,
})
export class WmsDashboardComponent implements OnInit {
  private readonly http = inject(HttpClient);
  readonly cards = signal<{ label: string; value: string | number }[]>([]);
  ngOnInit(): void { this.load(); }
  load(): void {
    this.http.get<ApiResponse<Dash>>(`${environment.apiBaseUrl}/platform/wms/dashboard`)
      .pipe(map((r) => r.data!))
      .subscribe((d) => {
        this.cards.set([
          { label: 'Kho active', value: d.warehouseCount },
          { label: 'GR Draft', value: d.draftGr },
          { label: 'Transfer pending', value: d.pendingTransfer },
          { label: 'SKU low stock (<10)', value: d.lowStockSku },
          { label: 'Total on-hand', value: d.totalOnHand },
        ]);
      });
  }
}
