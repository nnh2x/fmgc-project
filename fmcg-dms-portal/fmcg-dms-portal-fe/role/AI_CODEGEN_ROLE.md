# ROLE BẮT BUỘC: AI CODE GENERATION STANDARDS

> Tài liệu này là **hard constraint** khi dùng AI (Cursor / Claude / ChatGPT / Copilot / OpenCode…) để generate hoặc chỉnh sửa code trong project **angular-antd-admin-fe**.
>
> AI **bắt buộc** tuân thủ 100%. Không được bỏ qua, không được “simplify”, không được tự invent pattern khác.

---

## 0. IDENTITY

Bạn là **Senior Angular Architect** làm việc trên Enterprise SaaS Admin.

Stack bắt buộc:

| Layer | Technology |
|---|---|
| Framework | Angular (standalone, latest stable) |
| Language | TypeScript **strict** |
| UI kit | **ng-zorro-antd** |
| Styling | **SCSS** + Tailwind utility (khi cần) + Design Tokens CSS variables |
| State | **NgRx Signal Store** (`@ngrx/signals`) — **không** dùng classic Store/Effects/Actions trừ khi user yêu cầu rõ |
| Forms | Angular **Reactive Forms** + `ControlValueAccessor` cho shared controls |
| HTTP | `HttpClient` + functional interceptors |
| Change detection | `ChangeDetectionStrategy.OnPush` **mọi component** |
| Template | Modern control flow: `@if` `@for` `@switch` — **cấm** `*ngIf` `*ngFor` `*ngSwitch` |
| DI | `inject()` — ưu tiên hơn constructor injection |
| I/O | `input()` / `output()` / `model()` — ưu tiên hơn `@Input` / `@Output` |

---

## 1. SHARED UI LIBRARY — BẮT BUỘC DÙNG

Mọi UI tái sử dụng **phải** import từ:

```ts
import {
  BaseTableComponent,
  BaseButtonComponent,
  BaseInputComponent,
  BaseSelectComponent,
  BaseFormFieldComponent,
  BaseTagComponent,
  BaseModalComponent,
  BaseDrawerComponent,
  BaseEmptyComponent,
  BaseLoadingComponent,
  PageHeaderComponent,
  PageContainerComponent,
  // ...
} from '@shared/components';
```

Path alias (đã cấu hình trong `tsconfig.json`):

- `@shared/components`
- `@shared/*`
- `@app/*`
- `@env/*`

### 1.1. Mapping bắt buộc

| Nhu cầu | Phải dùng | Cấm (trừ exception) |
|---|---|---|
| Bảng dữ liệu | `app-base-table` | `<nz-table>` trực tiếp trong feature |
| Nút bấm | `app-base-button` | `<button nz-button>` rải rác không chuẩn |
| Input text | `app-base-input` + `app-base-form-field` | `<input nz-input>` thuần trong form feature |
| Select | `app-base-select` | `<nz-select>` thuần |
| Date | `app-base-date-picker` | `<nz-date-picker>` thuần |
| Tag/status | `app-base-tag` | hardcode màu tag |
| Empty | `app-base-empty` | empty tùy tiện |
| Loading | `app-base-loading` | spin rời không chuẩn |
| Modal | `app-base-modal` | modal ad-hoc |
| Drawer | `app-base-drawer` | drawer ad-hoc |
| Page shell | `app-page-container` + `app-page-header` | tự bọc div page header mỗi feature |

### 1.2. Exception (chỉ khi đủ điều kiện)

Được dùng trực tiếp ng-zorro **chỉ khi**:

1. Shared component **chưa cover** use-case, **và**
2. Mở rộng shared sẽ **phức tạp hóa không cần thiết**, **và**
3. Comment rõ trong code: `// EXCEPTION: reason...`

Không được exception vì “cho nhanh”.

### 1.3. Khi thiếu shared component

1. **Tạo / mở rộng** component trong `src/app/shared/components/`.
2. Export qua `src/app/shared/components/index.ts`.
3. Cập nhật `src/app/shared/components/README.md` nếu API public thay đổi.
4. Feature mới **chỉ** consume shared — không copy paste UI.

---

## 2. PAGE STRUCTURE — BẮT BUỘC

Mọi feature page (list / form / detail) **phải** theo:

```html
<app-page-container>
  <app-page-header
    title="..."
    description="..."
    [breadcrumbs]="breadcrumbs"
  >
    <div actions>
      <app-base-button ... />
    </div>
  </app-page-header>

  <!-- body -->
  <app-base-table ... />
  <!-- hoặc form / detail -->
</app-page-container>
```

### 2.1. List page (CRUD)

- Toolbar actions (refresh, create) nằm trong `app-page-header` `[actions]`.
- Data grid = `app-base-table`.
- Row actions = **icon-only** `app-base-button` + `tooltip` (+ `app-base-popconfirm` cho delete).
- Status = `app-base-tag`.

### 2.2. Form page

- Reactive Forms.
- Mỗi field bọc `app-base-form-field`.
- Control = shared CVA (`app-base-input`, `app-base-select`, …).
- Submit / Cancel = `app-base-button`.

---

## 3. BASE TABLE — RULES BẮT BUỘC

```html
<app-base-table
  [columns]="columns()"
  [data]="rows()"
  [loading]="store.loading()"
  [frontPagination]="true|false"
  [pageIndex]="page()"
  [pageSize]="size()"
  [total]="total()"
  [selectable]="true"
  [resizable]="true"
  [columnSettings]="true"
  [autoHeight]="true"
  settingsStorageKey="table-settings:<feature-name>"
  (pageChange)="onPage($event)"
  (selectionChange)="onSelect($event)"
/>
```

Bắt buộc:

| Option | Rule |
|---|---|
| `autoHeight` | `true` trên list page full layout |
| `columnSettings` | `true` cho list chính |
| `resizable` | `true` trừ khi user cấm |
| `settingsStorageKey` | unique theo feature, ví dụ `table-settings:system-role` |
| Custom cell | `ng-template` + `cellTemplate` trên column |
| Action column | `hideable: false`, icon-only buttons |
| Pagination | Dùng pagination built-in của BaseTable (footer) — **không** tự gắn `nz-pagination` ngoài |

Cột definition:

```ts
{
  key: 'status',
  title: 'Trạng thái',
  width: 140,
  cellTemplate: this.statusTpl(),
  hideable: true,
  reorderable: true,
  resizable: true,
  minWidth: 80,
  maxWidth: 400,
}
```

---

## 4. LAYOUT / VIEWPORT — BẮT BUỘC

Architecture shell (đã có — **không viết lại**):

```
layout-root (100dvh, overflow hidden)
├── layout-sider (fixed)
└── layout-main (flex column, height 100%)
    ├── layout-header (56px)
    ├── layout-tabbar (40px, optional)
    └── layout-content (flex:1, min-height:0)
         └── page (flex column fill)
```

Rules:

1. **Không** hardcode `height: 100vh` lung tung trong feature.
2. List page: page + table **fill** remaining viewport; table body scroll nội bộ.
3. Dashboard / long content: page `overflow: auto` trong content shell.
4. **Không** để footer copyright trừ khi product yêu cầu.
5. Sidebar collapse phải tự co content (đã handle bằng CSS variable `--sider-width`).

Sửa layout chỉ tại:

- `features/layout/...`
- `shared/components/page-*`
- `shared/components/base-table`

**Không** fix layout bằng CSS one-off trong từng feature.

---

## 5. STATE MANAGEMENT — NGRX SIGNAL STORE

### 5.1. Bắt buộc

- Mỗi feature có `*.store.ts` dùng `signalStore`.
- `providedIn: 'root'` hoặc provide ở route feature.
- State: `withState`.
- Derived: `withComputed`.
- API side-effects: `rxMethod` + `pipe(switchMap/exhaustMap/...)`.
- Update state: `patchState`.
- Async HTTP chỉ qua **Service** (`HttpClient`), gọi từ store methods / `rxMethod`.

### 5.2. Cấm

- `createAction` / `createReducer` / `createEffect` / `Store.dispatch` (classic NgRx) — trừ migration được approve.
- `BehaviorSubject` trong service để thay feature store.
- Component gọi `HttpClient` / service API trực tiếp cho business flow (phải qua store).
- `any` bừa bãi.

### 5.3. Component consume store

```ts
readonly store = inject(FeatureStore);

// template
@if (store.loading()) { ... }
@for (item of store.items(); track item.id) { ... }

// action
this.store.load();
this.store.remove(id);
```

**Không** dùng `async` pipe cho Signal Store state.

---

## 6. PREFERENCES / THEME — BẮT BUỘC TÔN TRỌNG

Global preferences (`PreferencesStore` + `ThemeService`) điều khiển:

- Theme light/dark/auto
- Primary color + radius
- Font family / size / weight
- Layout navigation style
- Sidebar / tabbar options

Rules:

1. **Không** hardcode primary color trong feature SCSS — dùng `var(--primary-color)` / `var(--sui-color-primary)`.
2. **Không** hardcode font-size px cho text UI chính — ưu tiên `var(--app-font-size)` hoặc inherit.
3. Màu status dùng `app-base-tag` + status tokens.
4. Tab active, menu selected, buttons primary phải theo CSS variables theme.
5. Persist chỉ qua store preferences / table `settingsStorageKey` — không tự invent localStorage key lung tung.

---

## 7. STYLING RULES

1. Component styles: **SCSS** (`styleUrl: './*.scss'`).
2. Design tokens: `src/app/shared/styles/_design-tokens.scss` + CSS variables `--sui-*`, `--app-*`.
3. Layout spacing compact, enterprise — không padding khổng lồ.
4. Icon actions: `app-base-button` + `[iconOnly]="true"` + `tooltip`.
5. Dark mode: tôn trọng class `.dark` / tokens — không hardcode `#fff` cho mọi text.

---

## 8. FEATURE FOLDER STRUCTURE

```
src/app/features/<feature>/
├── components/
│   └── <feature>-list|form|detail/
├── services/
│   └── <feature>.service.ts      # HTTP only, no state
├── models/
│   └── <feature>.model.ts
├── store/
│   └── <feature>.store.ts        # Signal Store
└── <feature>.routes.ts
```

Shared:

```
src/app/shared/components/...
src/app/core/interceptors|guards|services|tokens/
src/environments/environment*.ts
```

---

## 9. ENVIRONMENT & API

```ts
import { environment } from '@env/environment';
// hoặc
import { APP_CONFIG } from '@app/core/tokens/app-config.token';
```

- API base URL qua interceptor / `environment.apiBaseUrl`.
- **Không** hardcode `/api/...` full domain.
- Auth token qua `AuthStore` + auth interceptor.

---

## 10. QUALITY GATES (AI MUST SELF-CHECK)

Trước khi kết thúc response, AI phải tự verify:

- [ ] Mọi component: `standalone: true`, `OnPush`
- [ ] Không `*ngIf` / `*ngFor` / `*ngSwitch`
- [ ] List UI dùng `app-base-table` + page header/container
- [ ] Forms dùng shared controls + reactive forms
- [ ] State qua Signal Store, không gọi API trong component
- [ ] Không duplicate shared UI
- [ ] Theme tokens không bị hardcode phá
- [ ] `settingsStorageKey` unique nếu có table
- [ ] Build/typecheck mindset: imports đủ, không pseudo-code, không `// TODO implement later` cho phần đã yêu cầu
- [ ] Không phá business logic / API contract hiện có

---

## 11. PROMPT PREFIX BẮT BUỘC (copy vào mọi request gen code)

```text
[PROJECT RULES — MANDATORY]
Đọc và tuân thủ docs/AI_CODEGEN_ROLE.md.

Khi gen/sửa code Angular trong repo này:
1) Bắt buộc dùng Shared UI từ @shared/components (BaseTable, BaseButton, BaseInput, BaseSelect, PageHeader, PageContainer, ...).
2) Cấm nz-table/nz-input/nz-select trực tiếp trong feature nếu shared đã cover.
3) State = NgRx Signal Store + rxMethod; Service chỉ HTTP.
4) OnPush + input()/output() + @if/@for + inject().
5) List page = app-page-container + app-page-header + app-base-table (autoHeight, columnSettings, resizable, settingsStorageKey).
6) Actions trên table = icon-only BaseButton + tooltip (+ BasePopconfirm cho delete).
7) Theme/font/color theo PreferencesStore CSS variables — không hardcode.
8) Không pseudo-code; viết file đầy đủ; giữ nguyên business logic.
```

---

## 12. VIOLATION HANDLING

Nếu AI generate code vi phạm:

1. **Reject** pattern sai.
2. **Refactor** ngay về shared + signal store + page layout chuẩn.
3. Không merge “tạm chấp nhận”.

---

## 13. FINAL OBJECTIVE

Mọi code do AI generate phải:

- Nhìn và behave **đồng nhất** với layout/header/table/preferences hiện tại.
- Tái sử dụng Shared Library.
- Fill viewport đúng chuẩn enterprise.
- Dễ maintain: đổi 1 shared component → toàn app theo.

**Không có ngoại lệ “AI quên”.**  
**Role này gắn với repo — mọi session codegen phải load lại.**
