import { Routes } from '@angular/router';
import { LayoutComponent } from './components/layout/layout.component';

export const LAYOUT_ROUTES: Routes = [
  {
    path: '',
    component: LayoutComponent,
    children: [
      {
        path: 'home',
        loadComponent: () =>
          import('../dashboard/dashboard.component').then((m) => m.DashboardComponent),
      },
      {
        path: 'system/role',
        loadChildren: () =>
          import('../system/role/role.routes').then((m) => m.ROLE_ROUTES),
      },
      {
        path: 'system/user',
        loadChildren: () =>
          import('../system/user/user.routes').then((m) => m.USER_ROUTES),
      },
      {
        path: 'system/permission',
        loadChildren: () =>
          import('../system/permission/permission.routes').then((m) => m.PERMISSION_ROUTES),
      },
      {
        path: 'system/audit',
        loadChildren: () =>
          import('../system/audit/audit.routes').then((m) => m.AUDIT_ROUTES),
      },
      {
        path: 'dms/distributors',
        loadChildren: () =>
          import('../dms/distributors/distributor.routes').then((m) => m.DISTRIBUTOR_ROUTES),
      },
      {
        path: 'dms/outlets',
        loadChildren: () =>
          import('../dms/outlets/outlet.routes').then((m) => m.OUTLET_ROUTES),
      },
      {
        path: 'dms/sales-orders',
        loadChildren: () =>
          import('../dms/sales-orders/sales-order.routes').then((m) => m.SALES_ORDER_ROUTES),
      },
      {
        path: 'dms/routes',
        loadChildren: () =>
          import('../dms/routes/route.routes').then((m) => m.ROUTE_ROUTES),
      },
      {
        path: 'dms/visits',
        loadChildren: () =>
          import('../dms/visits/visit.routes').then((m) => m.VISIT_ROUTES),
      },
      {
        path: 'dms/inventory',
        loadChildren: () =>
          import('../dms/inventory/inventory-item.routes').then((m) => m.INVENTORY_ROUTES),
      },

      {
        path: '',
        redirectTo: 'home',
        pathMatch: 'full',
      },
    ],
  },
];
