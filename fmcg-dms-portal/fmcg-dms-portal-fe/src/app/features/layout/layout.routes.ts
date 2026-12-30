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
      { path: 'system/scopes', loadChildren: () => import('../system/scopes/scope.routes').then((m) => m.SCOPE_ROUTES) },
      { path: 'system/notifications', loadChildren: () => import('../system/notifications/notification.routes').then((m) => m.NOTIFICATION_ROUTES) },
      { path: 'system/feature-flags', loadChildren: () => import('../system/feature-flags/feature-flag.routes').then((m) => m.FEATURE_FLAG_ROUTES) },
      { path: 'system/import', loadChildren: () => import('../system/import/csv-import.routes').then((m) => m.CSV_IMPORT_ROUTES) },

      { path: 'dms/distributors', loadChildren: () => import('../dms/distributors/distributor.routes').then((m) => m.DISTRIBUTOR_ROUTES) },
      { path: 'dms/outlets', loadChildren: () => import('../dms/outlets/outlet.routes').then((m) => m.OUTLET_ROUTES) },
      { path: 'dms/sales-orders', loadChildren: () => import('../dms/sales-orders/sales-order.routes').then((m) => m.SALES_ORDER_ROUTES) },
      { path: 'dms/routes', loadChildren: () => import('../dms/routes/route.routes').then((m) => m.ROUTE_ROUTES) },
      { path: 'dms/visits', loadChildren: () => import('../dms/visits/visit.routes').then((m) => m.VISIT_ROUTES) },
      { path: 'dms/inventory', loadChildren: () => import('../dms/inventory/inventory-item.routes').then((m) => m.INVENTORY_ROUTES) },
      { path: 'dms/sell-transactions', loadChildren: () => import('../dms/sell-transactions/sell-txn.routes').then((m) => m.SELL_TXN_ROUTES) },
      { path: 'dms/targets', loadChildren: () => import('../dms/targets/target.routes').then((m) => m.TARGET_ROUTES) },
      { path: 'dms/credit', loadChildren: () => import('../dms/credit/credit.routes').then((m) => m.CREDIT_ROUTES) },
      { path: 'dms/returns', loadChildren: () => import('../dms/returns/dms-return.routes').then((m) => m.DMS_RETURN_ROUTES) },

      { path: 'oms/orders', loadChildren: () => import('../oms/orders/order.routes').then((m) => m.ORDER_ROUTES) },
      { path: 'oms/fulfillments', loadChildren: () => import('../oms/fulfillments/fulfillment.routes').then((m) => m.FULFILLMENT_ROUTES) },
      { path: 'oms/shipments', loadChildren: () => import('../oms/shipments/shipment.routes').then((m) => m.SHIPMENT_ROUTES) },
      { path: 'oms/returns', loadChildren: () => import('../oms/returns/oms-return.routes').then((m) => m.OMS_RETURN_ROUTES) },
      { path: 'oms/warehouses', loadChildren: () => import('../oms/warehouses/warehouse.routes').then((m) => m.OMS_WAREHOUSE_ROUTES) },
      { path: 'oms/exceptions', loadChildren: () => import('../oms/exceptions/exception.routes').then((m) => m.EXCEPTION_ROUTES) },

      // Trade Marketing (not Transport) — UI path /trade, API /api/v1/trade (+ alias /tms)
      { path: 'trade/campaigns', loadChildren: () => import('../tms/campaigns/campaign.routes').then((m) => m.CAMPAIGN_ROUTES) },
      { path: 'trade/promotions', loadChildren: () => import('../tms/promotions/promotion.routes').then((m) => m.PROMOTION_ROUTES) },
      { path: 'trade/budgets', loadChildren: () => import('../tms/budgets/budget.routes').then((m) => m.BUDGET_ROUTES) },
      { path: 'trade/claims', loadChildren: () => import('../tms/claims/claim.routes').then((m) => m.CLAIM_ROUTES) },
      { path: 'trade/executions', loadChildren: () => import('../tms/executions/execution.routes').then((m) => m.EXECUTION_ROUTES) },
      { path: 'trade/posm', loadChildren: () => import('../tms/posm/posm.routes').then((m) => m.POSM_ROUTES) },
      // legacy redirects
      { path: 'tms/campaigns', redirectTo: 'trade/campaigns', pathMatch: 'full' },
      { path: 'tms/promotions', redirectTo: 'trade/promotions', pathMatch: 'full' },
      { path: 'tms/budgets', redirectTo: 'trade/budgets', pathMatch: 'full' },
      { path: 'tms/claims', redirectTo: 'trade/claims', pathMatch: 'full' },
      { path: 'tms/executions', redirectTo: 'trade/executions', pathMatch: 'full' },
      { path: 'tms/posm', redirectTo: 'trade/posm', pathMatch: 'full' },

      // Transport TMS
      { path: 'tms/shipments', loadChildren: () => import('../transport/shipments/transport-shipment.routes').then((m) => m.TRANSPORT_SHIPMENT_ROUTES) },
      { path: 'tms/carriers', loadChildren: () => import('../transport/carriers/carrier.routes').then((m) => m.CARRIER_ROUTES) },

      { path: 'wms/dashboard', loadChildren: () => import('../wms/dashboard/wms-dashboard.routes').then((m) => m.WMS_DASHBOARD_ROUTES) },
      { path: 'wms/warehouses', loadChildren: () => import('../wms/warehouses/warehouse.routes').then((m) => m.WMS_WAREHOUSE_ROUTES) },
      { path: 'wms/stock', loadChildren: () => import('../wms/stock/stock.routes').then((m) => m.STOCK_ROUTES) },
      { path: 'wms/goods-receipts', loadChildren: () => import('../wms/goods-receipts/goods-receipt.routes').then((m) => m.GOODS_RECEIPT_ROUTES) },
      { path: 'wms/transfers', loadChildren: () => import('../wms/transfers/transfer.routes').then((m) => m.TRANSFER_ROUTES) },
      { path: 'wms/locations', loadChildren: () => import('../wms/locations/location.routes').then((m) => m.LOCATION_ROUTES) },
      { path: 'wms/cycle-counts', loadChildren: () => import('../wms/cycle-counts/cycle-count.routes').then((m) => m.CYCLE_COUNT_ROUTES) },
      { path: 'wms/stock-movements', loadChildren: () => import('../wms/stock-movements/stock-movement.routes').then((m) => m.STOCK_MOVEMENT_ROUTES) },
      { path: 'wms/warehouse-links', loadChildren: () => import('../wms/warehouse-links/warehouse-link.routes').then((m) => m.WAREHOUSE_LINK_ROUTES) },

      { path: '', redirectTo: 'home', pathMatch: 'full' },
    ],
  },
];
