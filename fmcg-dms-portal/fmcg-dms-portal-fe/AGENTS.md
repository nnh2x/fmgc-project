# AI Agent Rules — angular-antd-admin-fe

**Full spec:** [`docs/AI_CODEGEN_ROLE.md`](docs/AI_CODEGEN_ROLE.md)  
**Shared UI README:** [`src/app/shared/components/README.md`](src/app/shared/components/README.md)

## Mandatory stack

- Angular standalone + `OnPush` + `inject()` + `input()`/`output()`
- Template: `@if` `@for` `@switch` only (no `*ngIf`/`*ngFor`)
- State: **NgRx Signal Store** + `rxMethod` (no classic Actions/Effects unless asked)
- HTTP: feature `*.service.ts` only; components never call API directly
- UI: **@shared/components** first (BaseTable, BaseButton, BaseInput, BaseSelect, PageHeader, PageContainer, …)
- Theme: CSS vars `--primary-color`, `--app-font-size`, `--app-font-family` via PreferencesStore

## Page template (list)

```html
<app-page-container>
  <app-page-header title="..." description="..." [breadcrumbs]="...">
    <div actions>
      <app-base-button type="primary" icon="plus">Thêm</app-base-button>
    </div>
  </app-page-header>

  <app-base-table
    [columns]="columns()"
    [data]="store.items()"
    [loading]="store.loading()"
    [autoHeight]="true"
    [columnSettings]="true"
    [resizable]="true"
    settingsStorageKey="table-settings:<feature>"
  />
</app-page-container>
```

## Table actions

Icon-only + tooltip (+ popconfirm for delete):

```html
<app-base-button type="text" icon="edit" [iconOnly]="true" tooltip="Sửa" />
<app-base-popconfirm title="Xóa?" [danger]="true" (confirmed)="store.remove(row.id)">
  <app-base-button type="text" icon="delete" [iconOnly]="true" [danger]="true" tooltip="Xóa" />
</app-base-popconfirm>
```

## Forbidden unless documented exception

- Raw `nz-table` / `nz-input` / `nz-select` in features when shared covers the case
- Classic NgRx Store/Effects boilerplate for new features
- Hardcoded primary colors / one-off full-page layout hacks
- Pseudo-code, `TODO: implement later`, or skipping shared wrappers “for speed”

## Before finish

Self-check against section **10. QUALITY GATES** in `docs/AI_CODEGEN_ROLE.md`.
