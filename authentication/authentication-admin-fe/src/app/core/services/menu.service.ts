import { Injectable } from '@angular/core';
import { AppMenuItem } from '../../shared/models/menu-item.model';

/**
 * Application menu source.
 * Later can be loaded from backend dynamic routes + permission filtering.
 */
@Injectable({ providedIn: 'root' })
export class MenuService {
  private readonly menus: AppMenuItem[] = [
    {
      key: '/home',
      label: 'Trang chủ',
      icon: 'dashboard',
    },
    {
      key: '/system',
      label: 'Hệ thống',
      icon: 'setting',
      children: [
        {
          key: '/system/user',
          label: 'Quản lý tài khoản',
          icon: 'user',
        },
        {
          key: '/system/role',
          label: 'Quản lý vai trò',
          icon: 'team',
        },
        {
          key: '/system/permission',
          label: 'Permission catalog',
          icon: 'safety-certificate',
        },
        {
          key: '/system/audit',
          label: 'Audit logs',
          icon: 'file-search',
        },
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
      if (!item.children?.length) {
        acc.push(item);
      } else {
        this.flatten(item.children, acc);
      }
    }
    return acc;
  }
}
