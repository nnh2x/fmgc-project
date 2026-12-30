import { Injectable } from '@angular/core';
import { AppMenuItem } from '../../shared/models/menu-item.model';

/**
 * Module menu:
 * - Trade Marketing = chiến dịch / KM / budget (API /trade + alias /tms)
 * - TMS = Transport (vận tải) — tách riêng, API /transport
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
        { key: '/dms/sell-transactions', label: 'Sell-in/out', icon: 'swap' },
        { key: '/dms/targets', label: 'Target', icon: 'aim' },
        { key: '/dms/credit', label: 'Công nợ', icon: 'account-book' },
        { key: '/dms/returns', label: 'Trả hàng field', icon: 'rollback' },
      ],
    },
    {
      key: '/oms',
      label: 'OMS',
      icon: 'shopping',
      children: [
        { key: '/oms/orders', label: 'Đơn hàng', icon: 'file-text' },
        { key: '/oms/fulfillments', label: 'Soạn hàng', icon: 'inbox' },
        { key: '/oms/shipments', label: 'Vận đơn OMS', icon: 'car' },
        { key: '/oms/returns', label: 'Trả hàng OMS', icon: 'rollback' },
        { key: '/oms/warehouses', label: 'Kho fulfill', icon: 'home' },
        { key: '/oms/exceptions', label: 'Ngoại lệ đơn', icon: 'warning' },
      ],
    },
    {
      key: '/trade',
      label: 'Trade Marketing',
      icon: 'flag',
      children: [
        { key: '/trade/campaigns', label: 'Chiến dịch', icon: 'flag' },
        { key: '/trade/promotions', label: 'Khuyến mãi', icon: 'gift' },
        { key: '/trade/budgets', label: 'Ngân sách', icon: 'account-book' },
        { key: '/trade/claims', label: 'Claim chi phí', icon: 'dollar' },
        { key: '/trade/posm', label: 'POSM', icon: 'gift' },
        { key: '/trade/executions', label: 'Retail execution', icon: 'check-square' },
      ],
    },
    {
      key: '/tms',
      label: 'TMS (Vận tải)',
      icon: 'car',
      children: [
        { key: '/tms/shipments', label: 'Vận đơn transport', icon: 'car' },
        { key: '/tms/carriers', label: 'Hãng vận chuyển', icon: 'cluster' },
      ],
    },
    {
      key: '/wms',
      label: 'WMS',
      icon: 'database',
      children: [
        { key: '/wms/dashboard', label: 'Dashboard', icon: 'dashboard' },
        { key: '/wms/warehouses', label: 'Kho hàng', icon: 'home' },
        { key: '/wms/locations', label: 'Vị trí kho', icon: 'environment' },
        { key: '/wms/stock', label: 'Tồn kho', icon: 'inbox' },
        { key: '/wms/goods-receipts', label: 'Nhập kho', icon: 'import' },
        { key: '/wms/transfers', label: 'Chuyển kho', icon: 'swap' },
        { key: '/wms/cycle-counts', label: 'Kiểm kê', icon: 'audit' },
        { key: '/wms/stock-movements', label: 'Biến động tồn', icon: 'history' },
        { key: '/wms/warehouse-links', label: 'Map OMS↔WMS', icon: 'link' },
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
        { key: '/system/scopes', label: 'Data scope', icon: 'cluster' },
        { key: '/system/notifications', label: 'Thông báo', icon: 'bell' },
        { key: '/system/feature-flags', label: 'Feature flags', icon: 'flag' },
        { key: '/system/import', label: 'CSV Import', icon: 'upload' },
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
