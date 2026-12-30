import { Routes } from '@angular/router';
import { LayoutComponent } from './components/layout/layout.component';

export const LAYOUT_ROUTES: Routes = [
  {
    path: '',
    component: LayoutComponent,
    children: [
      { path: 'home', loadComponent: () => import('../dashboard/dashboard.component').then((m) => m.DashboardComponent) },

      { path: 'system/role', loadChildren: () => import('../system/role/role.routes').then((m) => m.ROLE_ROUTES) },
      { path: 'system/user', loadChildren: () => import('../system/user/user.routes').then((m) => m.USER_ROUTES) },
      { path: 'system/permission', loadChildren: () => import('../system/permission/permission.routes').then((m) => m.PERMISSION_ROUTES) },
      { path: 'system/audit', loadChildren: () => import('../system/audit/audit.routes').then((m) => m.AUDIT_ROUTES) },

      // DMS
      { path: 'dms/distributors', loadChildren: () => import('../dms/distributors/distributor.routes').then((m) => m.DISTRIBUTOR_ROUTES) },
      { path: 'dms/outlets', loadChildren: () => import('../dms/outlets/outlet.routes').then((m) => m.OUTLET_ROUTES) },
      { path: 'dms/sales-orders', loadChildren: () => import('../dms/sales-orders/sales-order.routes').then((m) => m.SALES_ORDER_ROUTES) },
      { path: 'dms/routes', loadChildren: () => import('../dms/routes/route.routes').then((m) => m.ROUTE_ROUTES) },
      { path: 'dms/visits', loadChildren: () => import('../dms/visits/visit.routes').then((m) => m.VISIT_ROUTES) },
      { path: 'dms/inventory', loadChildren: () => import('../dms/inventory/inventory-item.routes').then((m) => m.INVENTORY_ROUTES) },

      // OMS
      { path: 'oms/orders', loadChildren: () => import('../oms/orders/order.routes').then((m) => m.ORDER_ROUTES) },
      { path: 'oms/shipments', loadChildren: () => import('../oms/shipments/shipment.routes').then((m) => m.SHIPMENT_ROUTES) },
      { path: 'oms/warehouses', loadChildren: () => import('../oms/warehouses/warehouse.routes').then((m) => m.OMS_WAREHOUSE_ROUTES) },
      { path: 'oms/exceptions', loadChildren: () => import('../oms/exceptions/exception.routes').then((m) => m.EXCEPTION_ROUTES) },

      // TMS
      { path: 'tms/campaigns', loadChildren: () => import('../tms/campaigns/campaign.routes').then((m) => m.CAMPAIGN_ROUTES) },
      { path: 'tms/promotions', loadChildren: () => import('../tms/promotions/promotion.routes').then((m) => m.PROMOTION_ROUTES) },
      { path: 'tms/budgets', loadChildren: () => import('../tms/budgets/budget.routes').then((m) => m.BUDGET_ROUTES) },

      // WMS
      { path: 'wms/warehouses', loadChildren: () => import('../wms/warehouses/warehouse.routes').then((m) => m.WMS_WAREHOUSE_ROUTES) },
      { path: 'wms/stock', loadChildren: () => import('../wms/stock/stock.routes').then((m) => m.STOCK_ROUTES) },

      { path: '', redirectTo: 'home', pathMatch: 'full' },
    ],
  },
];
