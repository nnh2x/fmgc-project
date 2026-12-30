# Shared UI Component Library

Enterprise shared components built on **ng-zorro-antd** + **Design Tokens** + **Angular Standalone** + **OnPush**.

## Import

```ts
import {
  BaseTableComponent,
  BaseButtonComponent,
  BaseInputComponent,
  BaseSelectComponent,
  // ...
} from '@shared/components';
```

Path alias (tsconfig):

```json
"@shared/components": ["src/app/shared/components/index.ts"]
```

## Components

| Component | Selector | Notes |
|---|---|---|
| BaseTable | `app-base-table` | Dynamic columns, pagination, selection, sort, custom cells |
| BaseButton | `app-base-button` | type/size/loading/icon/tooltip |
| BaseInput | `app-base-input` | CVA — formControlName |
| BaseSelect | `app-base-select` | CVA — single/multi/search/async |
| BaseTextarea | `app-base-textarea` | CVA |
| BaseCheckbox | `app-base-checkbox` | CVA |
| BaseRadio | `app-base-radio` | CVA |
| BaseSwitch | `app-base-switch` | CVA |
| BaseDatePicker | `app-base-date-picker` | CVA — date/range |
| BaseFormField | `app-base-form-field` | label/hint/error wrapper |
| BaseModal | `app-base-modal` | two-way `[(open)]` |
| BaseDrawer | `app-base-drawer` | two-way `[(open)]` |
| BaseTag | `app-base-tag` | status presets |
| BaseCard | `app-base-card` | title/actions/loading |
| BaseEmpty | `app-base-empty` | empty + action |
| BaseLoading | `app-base-loading` | spinner/skeleton/overlay |
| BasePagination | `app-base-pagination` | page events |
| BaseTabs | `app-base-tabs` | dynamic tabs |
| BaseBreadcrumb | `app-base-breadcrumb` | router links |
| BaseAlert | `app-base-alert` | semantic alerts |
| BaseAvatar | `app-base-avatar` | src/text/icon |
| BaseDivider | `app-base-divider` | section divider |
| BasePopconfirm | `app-base-popconfirm` | confirm wrapper |
| BaseSkeleton | `app-base-skeleton` | loading placeholder |
| BaseStatistic | `app-base-statistic` | KPI numbers |

## Base Table example

```html
<app-base-table
  [columns]="columns"
  [data]="rows"
  [loading]="loading"
  [pageIndex]="page"
  [pageSize]="size"
  [total]="total"
  [selectable]="true"
  [resizable]="true"
  widthStorageKey="table-widths:my-feature"
  (pageChange)="onPage($event)"
  (selectionChange)="onSelect($event)"
  (columnWidthChange)="onWidth($event)"
/>
```

### Column settings (order / visibility / width)

Nút **⚙️** trên toolbar bảng:

| Tính năng | Cách dùng |
|---|---|
| **Đổi vị trí cột** | Kéo `⋮⋮` hoặc nút ↑↓ trong panel |
| **Ẩn / hiện cột** | Checkbox (cột `hideable: false` không tắt được) |
| **Độ rộng** | Nhập px trong panel **hoặc** kéo mép header |
| **Persist** | `settingsStorageKey` → localStorage |
| **Reset** | Nút “Đặt lại” trong panel |

```html
<app-base-table
  [columns]="columns"
  [columnSettings]="true"
  [resizable]="true"
  settingsStorageKey="table-settings:orders"
  (columnSettingsChange)="onSettings($event)"
/>
```

Column flags:

```ts
{
  key: 'actions',
  title: 'Hành động',
  hideable: false,   // không cho ẩn
  reorderable: true,
  resizable: true,
  minWidth: 80,
  maxWidth: 400,
  width: 160,
}
```

`columnSettingsChange` payload:

```ts
{ order: string[]; visibility: Record<string, boolean>; widths: Record<string, number> }
```

Custom cell:

```ts
columns: BaseTableColumn<Row>[] = [
  {
    key: 'status',
    title: 'Status',
    cellTemplate: this.statusTpl(), // TemplateRef
  },
];
```

```html
<ng-template #statusTpl let-row>
  <app-base-tag [status]="row.status" />
</ng-template>
```

## Form control example

```html
<form [formGroup]="form">
  <app-base-form-field label="Email" [required]="true">
    <app-base-input formControlName="email" type="email" />
  </app-base-form-field>

  <app-base-form-field label="Role">
    <app-base-select formControlName="role" [options]="options" />
  </app-base-form-field>
</form>
```

## Design Tokens

CSS variables under `:root` / `.dark` in `shared/styles/_design-tokens.scss`.

Override primary:

```css
:root {
  --sui-color-primary: #722ed1;
}
```

## Demo

Navigate to `/shared-demo` (after login) for interactive examples.
