import { Routes } from '@angular/router';

export const PERMISSION_ROUTES: Routes = [
  {
    path: '',
    loadComponent: () =>
      import('./components/permission-catalog/permission-catalog.component').then(
        (m) => m.PermissionCatalogComponent
      ),
  },
];
