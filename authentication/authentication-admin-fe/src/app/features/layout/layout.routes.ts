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
        path: '',
        redirectTo: 'home',
        pathMatch: 'full',
      },
    ],
  },
];
