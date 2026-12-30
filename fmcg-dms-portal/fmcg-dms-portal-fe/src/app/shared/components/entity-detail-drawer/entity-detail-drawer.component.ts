import { ChangeDetectionStrategy, Component, computed, inject, input, model } from '@angular/core';
import { CommonModule, JsonPipe } from '@angular/common';
import { BaseDrawerComponent } from '../base-drawer/base-drawer.component';
import { RelationLookupService } from '../../../core/services/relation-lookup.service';

export interface DetailField {
  key: string;
  label: string;
  value: string;
  raw?: unknown;
  isJson?: boolean;
}

const LABEL_MAP: Record<string, string> = {
  id: 'ID',
  code: 'Mã',
  name: 'Tên',
  status: 'Trạng thái',
  orderNumber: 'Số đơn',
  fulfillmentNumber: 'Số phiếu soạn',
  shipmentNumber: 'Số vận đơn',
  returnNumber: 'Số phiếu trả',
  claimNumber: 'Số claim',
  documentNo: 'Chứng từ',
  customerName: 'Khách hàng',
  channel: 'Kênh',
  shippingAddress: 'Địa chỉ giao',
  total: 'Tổng',
  totalAmount: 'Tổng tiền',
  subtotal: 'Tạm tính',
  discount: 'Chiết khấu',
  tax: 'Thuế',
  shippingFee: 'Phí ship',
  currency: 'Tiền tệ',
  quantity: 'Số lượng',
  onHand: 'Tồn',
  onHandQty: 'Tồn',
  reserved: 'Reserved',
  reservedQty: 'Reserved',
  available: 'Available',
  availableQty: 'Available',
  unitPrice: 'Đơn giá',
  unitCost: 'Đơn giá',
  amount: 'Số tiền',
  sku: 'SKU',
  productName: 'Sản phẩm',
  reason: 'Lý do',
  notes: 'Ghi chú',
  note: 'Ghi chú',
  phone: 'SĐT',
  email: 'Email',
  address: 'Địa chỉ',
  taxCode: 'MST',
  regionCode: 'Vùng',
  areaCode: 'Khu vực',
  brand: 'Brand',
  budget: 'Budget',
  spent: 'Spent',
  period: 'Kỳ',
  category: 'Hạng mục',
  metric: 'Metric',
  targetValue: 'Target',
  actualValue: 'Actual',
  achievementRate: '% đạt',
  limitAmount: 'Hạn mức',
  outstandingAmount: 'Dư nợ',
  approvedBudget: 'NS duyệt',
  committed: 'Committed',
  actual: 'Actual',
  mechanism: 'Cơ chế',
  value: 'Giá trị',
  usageCount: 'Lượt dùng',
  costType: 'Loại chi',
  type: 'Loại',
  title: 'Tiêu đề',
  body: 'Nội dung',
  link: 'Link',
  isRead: 'Đã đọc',
  isActive: 'Active',
  isCurrent: 'Hiện tại',
  priority: 'Ưu tiên',
  carrier: 'Carrier',
  trackingNumber: 'Tracking',
  refundAmount: 'Hoàn tiền',
  direction: 'Hướng',
  documentDateUtc: 'Ngày CT',
  orderDateUtc: 'Ngày đơn',
  plannedAtUtc: 'Kế hoạch',
  checkInAtUtc: 'Check-in',
  checkOutAtUtc: 'Check-out',
  startDateUtc: 'Bắt đầu',
  endDateUtc: 'Kết thúc',
  createdAtUtc: 'Tạo lúc',
  lastActivityAtUtc: 'Hoạt động',
  expiresAtUtc: 'Hết hạn',
  systemQty: 'Tồn hệ thống',
  countedQty: 'Đã đếm',
  lot: 'Lot',
  uom: 'ĐVT',
  complianceScore: 'Điểm tuân thủ',
  flagKey: 'Flag',
  enabled: 'Bật',
  description: 'Mô tả',
  objective: 'Mục tiêu',
  checklistJson: 'Checklist',
  scopeType: 'Scope type',
  scopeKey: 'Scope key',
  deviceName: 'Thiết bị',
  ipAddress: 'IP',
  latitude: 'Lat',
  longitude: 'Lng',
  distributorId: 'NPP',
  distributorName: 'NPP',
  outletId: 'Outlet',
  outletName: 'Outlet',
  warehouseId: 'Kho',
  warehouseName: 'Kho',
  fromWarehouseId: 'Từ kho',
  fromWarehouseName: 'Từ kho',
  toWarehouseId: 'Đến kho',
  toWarehouseName: 'Đến kho',
  omsWarehouseId: 'Kho OMS',
  omsWarehouseName: 'Kho OMS',
  wmsWarehouseId: 'Kho WMS',
  wmsWarehouseName: 'Kho WMS',
  orderId: 'Đơn hàng',
  campaignId: 'Chiến dịch',
  campaignName: 'Chiến dịch',
  salesRepUserId: 'Sales rep',
  assignedSalesRepUserId: 'Sales rep',
  assigneeUserId: 'Assignee',
  userId: 'User',
  salesOrderId: 'Đơn field',
  fulfillmentId: 'Fulfillment',
  outletIds: 'Outlets',
  lines: 'Chi tiết dòng',
  history: 'Lịch sử',
};

const SKIP_KEYS = new Set(['tenantId', 'membershipId', 'idempotencyKey', 'externalOrderId', 'externalRef']);

const FK_KIND: Record<string, 'distributor' | 'outlet' | 'order' | 'campaign' | 'user' | 'warehouse' | 'omsWh' | 'wmsWh'> = {
  distributorId: 'distributor',
  outletId: 'outlet',
  orderId: 'order',
  campaignId: 'campaign',
  salesRepUserId: 'user',
  assignedSalesRepUserId: 'user',
  assigneeUserId: 'user',
  userId: 'user',
  warehouseId: 'warehouse',
  fromWarehouseId: 'warehouse',
  toWarehouseId: 'warehouse',
  omsWarehouseId: 'omsWh',
  wmsWarehouseId: 'wmsWh',
};

@Component({
  selector: 'app-entity-detail-drawer',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [CommonModule, BaseDrawerComponent, JsonPipe],
  template: `
    <app-base-drawer
      [open]="open()"
      (openChange)="open.set($event)"
      [title]="title() || 'Chi tiết'"
      [width]="width()"
      [showFooter]="false"
      [resizable]="true"
      widthStorageKey="entity-detail"
    >
      @if (!record()) {
        <div class="ed-empty">Không có dữ liệu</div>
      } @else {
        <div class="ed-grid">
          @for (f of fields(); track f.key) {
            <div class="ed-row" [class.ed-row--block]="f.isJson">
              <div class="ed-label">{{ f.label }}</div>
              <div class="ed-value">
                @if (f.isJson) {
                  <pre class="ed-json">{{ f.raw | json }}</pre>
                } @else {
                  {{ f.value }}
                }
              </div>
            </div>
          }
        </div>
      }
    </app-base-drawer>
  `,
  styles: [
    `
      .ed-empty {
        color: #888;
        padding: 24px;
        text-align: center;
      }
      .ed-grid {
        display: flex;
        flex-direction: column;
        gap: 10px;
      }
      .ed-row {
        display: grid;
        grid-template-columns: 140px 1fr;
        gap: 8px 12px;
        padding: 8px 0;
        border-bottom: 1px solid rgba(0, 0, 0, 0.06);
      }
      .ed-row--block {
        grid-template-columns: 1fr;
      }
      .ed-label {
        color: #8c8c8c;
        font-size: 12px;
        font-weight: 500;
      }
      .ed-value {
        color: rgba(0, 0, 0, 0.88);
        word-break: break-word;
        font-size: 13px;
      }
      .ed-json {
        margin: 0;
        padding: 10px 12px;
        background: #fafafa;
        border-radius: 6px;
        font-size: 12px;
        max-height: 280px;
        overflow: auto;
      }
    `,
  ],
})
export class EntityDetailDrawerComponent {
  private readonly rel = inject(RelationLookupService);

  readonly open = model(false);
  readonly title = input<string>('Chi tiết');
  readonly record = input<Record<string, unknown> | object | null>(null);
  readonly width = input(520);
  /** Optional extra title prefix from a field on record */
  readonly titleKey = input<string | null>(null);

  readonly fields = computed(() => {
    void this.rel.tick();
    const raw = this.record();
    if (!raw) return [] as DetailField[];
    const row = raw as Record<string, unknown>;
    const keys = Object.keys(row).filter((k) => !SKIP_KEYS.has(k));
    // Prefer human fields first
    const priority = [
      'code',
      'name',
      'orderNumber',
      'fulfillmentNumber',
      'shipmentNumber',
      'returnNumber',
      'claimNumber',
      'documentNo',
      'status',
      'customerName',
      'title',
      'sku',
      'productName',
    ];
    keys.sort((a, b) => {
      const pa = priority.indexOf(a);
      const pb = priority.indexOf(b);
      if (pa >= 0 || pb >= 0) return (pa < 0 ? 999 : pa) - (pb < 0 ? 999 : pb);
      return a.localeCompare(b);
    });

    const out: DetailField[] = [];
    for (const key of keys) {
      const val = row[key];
      if (val === undefined || val === null || val === '') continue;
      // Skip raw FK if *Name sibling exists
      if (key.endsWith('Id') && row[key.replace(/Id$/, 'Name')]) continue;
      if (key === 'id') continue; // show id last optional

      const label = LABEL_MAP[key] || this.humanize(key);
      // outletIds → show codes instead of raw UUID array
      if (key === 'outletIds' && Array.isArray(val)) {
        const labels = (val as unknown[]).map((id) => {
          const s = String(id);
          const opt = this.rel.outlets().find((o) => o.id === s);
          return opt?.code || opt?.label || this.rel.outlet(s);
        });
        out.push({
          key,
          label,
          value: labels.length ? labels.join(', ') : '—',
          raw: val,
        });
        continue;
      }
      if (Array.isArray(val) || (typeof val === 'object' && val !== null)) {
        out.push({ key, label, value: '', raw: val, isJson: true });
        continue;
      }

      let display = String(val);
      const kind = FK_KIND[key];
      if (kind) {
        const nameKey = key.replace(/Id$/, 'Name');
        const joined = row[nameKey];
        if (kind === 'distributor') display = this.rel.distributor(String(val), joined as string);
        else if (kind === 'outlet') display = this.rel.outlet(String(val), joined as string);
        else if (kind === 'order') display = this.rel.order(String(val), joined as string);
        else if (kind === 'campaign') display = this.rel.campaign(String(val), joined as string);
        else if (kind === 'user') display = this.rel.user(String(val), joined as string);
        else if (kind === 'omsWh') display = this.rel.omsWh(String(val), joined as string);
        else if (kind === 'wmsWh') display = this.rel.wmsWh(String(val), joined as string);
        else display = this.rel.warehouse(String(val), joined as string);
      } else if (typeof val === 'boolean') {
        display = val ? 'Yes' : 'No';
      } else if (typeof val === 'string' && /^\d{4}-\d{2}-\d{2}T/.test(val)) {
        try {
          display = new Date(val).toLocaleString('vi-VN');
        } catch {
          /* keep */
        }
      } else if (typeof val === 'number') {
        display = Number.isInteger(val) ? String(val) : val.toLocaleString('vi-VN');
      }

      out.push({ key, label, value: display, raw: val });
    }

    // ID at end
    if (row['id'] != null) {
      out.push({ key: 'id', label: 'ID', value: String(row['id']), raw: row['id'] });
    }
    return out;
  });

  private humanize(key: string): string {
    return key
      .replace(/([A-Z])/g, ' $1')
      .replace(/^./, (s) => s.toUpperCase())
      .replace(/Utc$/i, '')
      .trim();
  }
}
