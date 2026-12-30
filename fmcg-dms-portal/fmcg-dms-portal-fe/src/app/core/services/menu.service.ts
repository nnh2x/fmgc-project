import { Injectable } from '@angular/core';
import { AppMenuItem } from '../../shared/models/menu-item.model';

/**
 * Sidebar modules (monolith):
 * - DMS  = Distribution
 * - OMS  = Order Management (đơn / fulfill / ship) — không chứa trade
 * - TM   = Trade Marketing (chiến dịch / KM / ngân sách) — code path /tms
 * - WMS  = Warehouse
 *
 * Lưu ý: "TMS" trong logistics thường = Transport. Ở đây /tms = Trade Marketing.
 */
@Injectable({ providedIn: 'root' })
export class MenuService {
  private readonly menus: AppMenuItem[] = [
    { key: '/home', label: 'Trang chủ', icon: 'dashboard' },
    {
      key: '/dms',
      label: 'DMS',
      icon: 'shop',
      children: [
        { key: '/dms/distributors', label: 'Nhà phân phối', icon: 'bank' },
        { key: '/dms/outlets', label: 'Điểm bán', icon: 'environment' },
        { key: '/dms/sales-orders', label: 'Đơn bán', icon: 'shopping-cart' },
        { key: '/dms/routes', label: 'Tuyến BH', icon: 'node-index' },
        { key: '/dms/visits', label: 'Viếng thăm', icon: 'schedule' },
        { key: '/dms/inventory', label: 'Tồn NPP', icon: 'database' },
      ],
    },
    {
      key: '/oms',
      label: 'OMS',
      icon: 'shopping',
      children: [
        { key: '/oms/orders', label: 'Đơn hàng', icon: 'file-text' },
        { key: '/oms/shipments', label: 'Vận chuyển', icon: 'car' },
        { key: '/oms/warehouses', label: 'Kho fulfill', icon: 'home' },
        { key: '/oms/exceptions', label: 'Ngoại lệ đơn', icon: 'warning' },
      ],
    },
    {
      key: '/tms',
      label: 'Trade Marketing',
      icon: 'flag',
      children: [
        { key: '/tms/campaigns', label: 'Chiến dịch', icon: 'flag' },
        { key: '/tms/promotions', label: 'Khuyến mãi', icon: 'gift' },
        { key: '/tms/budgets', label: 'Ngân sách', icon: 'account-book' },
      ],
    },
    {
      key: '/wms',
      label: 'WMS',
      icon: 'database',
      children: [
        { key: '/wms/warehouses', label: 'Kho hàng', icon: 'home' },
        { key: '/wms/stock', label: 'Tồn kho', icon: 'inbox' },
      ],
    },
    {
      key: '/system',
      label: 'Hệ thống',
      icon: 'setting',
      children: [
        { key: '/system/user', label: 'Tài khoản', icon: 'user' },
        { key: '/system/role', label: 'Vai trò', icon: 'team' },
        { key: '/system/permission', label: 'Quyền hạn', icon: 'safety-certificate' },
        { key: '/system/audit', label: 'Nhật ký', icon: 'file-search' },
      ],
    },
  ];

  getMenus(): AppMenuItem[] {
    return this.menus;
  }

  getFlatMenus(): AppMenuItem[] {
    return this.flatten(this.menus);
  }

  private flatten(items: AppMenuItem[], acc: AppMenuItem[] = []): AppMenuItem[] {
    for (const item of items) {
      if (!item.children?.length) acc.push(item);
      else this.flatten(item.children, acc);
    }
    return acc;
  }
}
