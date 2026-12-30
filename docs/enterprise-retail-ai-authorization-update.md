# Enterprise Retail Ecosystem – AI, Trade Marketing, DMS, OMS và Authorization

> Tài liệu tổng hợp kiến trúc nghiệp vụ và thiết kế phân quyền Enterprise Authorization cho hệ sinh thái bán lẻ. Trọng tâm triển khai hiện tại là hoàn thiện quyền tạo/quản lý tài khoản sau khi Authentication đã được xây dựng.

## 1. Mục tiêu và phạm vi

Hệ thống hướng đến một nền tảng Enterprise Retail tích hợp các miền nghiệp vụ:

- **AI Platform**: AI models, agents, tools, prompts, knowledge bases, conversations, execution logs, evaluations, guardrails và quản lý chi phí.
- **Trade Marketing**: chiến dịch, khuyến mãi, ngân sách, POSM, planogram, merchandising, retail execution và phân tích hiệu quả.
- **DMS (Distributor Management System)**: nhà phân phối, điểm bán, nhân viên sales, tuyến bán hàng, viếng thăm, đơn hàng, sell-in/sell-out, tồn kho, công nợ và trả hàng.
- **OMS (Order Management System)**: quản lý đơn hàng, phân bổ, điều phối, fulfillment, picking, packing, shipping, delivery, returns và refunds.
- **Retail/POS**: cửa hàng, quầy POS, giao dịch, danh mục sản phẩm, tồn kho cửa hàng, giá bán, loyalty và chăm sóc khách hàng.
- **Warehouse**: kho, vị trí kho, nhập/xuất/điều chỉnh/chuyển kho, kiểm kê, lô, serial và hạn sử dụng.
- **BI & Analytics**: dashboard, reports, datasets, KPIs, analytics và scheduled reports.
- **Integration & Platform**: APIs, webhooks, event subscriptions, sync jobs, logs, notifications, files, localization, feature flags và licenses.
- **IAM / User & Access Management**: tài khoản, vai trò, quyền, phạm vi dữ liệu, nhóm người dùng, phiên đăng nhập và audit.

Mục tiêu của tài liệu là đưa ra mô hình phân quyền dùng chung cho toàn bộ hệ sinh thái, không xây dựng quyền riêng lẻ rời rạc trong từng module.

## 2. Nguyên tắc kiến trúc phân quyền

Nên tách rõ hai lớp:

1. **Authentication** xác minh người dùng là ai: login, password, MFA, JWT/access token, refresh token, session, logout, password reset.
2. **Authorization** xác định người dùng được làm gì, trên tài nguyên nào và trong phạm vi dữ liệu nào.

Nếu Authentication đã hoàn thành thì không nên viết lại. Hãy kiểm tra và tái sử dụng user, tenant, JWT/session, auth guard, password policy và các service hiện có.

Mô hình đề xuất:

**RBAC + ABAC + Tenant Isolation + Data Scope + Resource-level Authorization + Approval Authority + Audit Log**

- **RBAC**: quyền được gom vào Role; User được gán một hoặc nhiều Role.
- **ABAC**: quyết định truy cập dựa trên thuộc tính như tenant, organization, department, region, store, owner, trạng thái tài nguyên, loại giao dịch.
- **Tenant isolation**: dữ liệu của tenant này không thể bị truy cập bởi tenant khác.
- **Data scope**: giới hạn dữ liệu theo tổ chức, khu vực, nhà phân phối, kho, cửa hàng hoặc dữ liệu được giao.
- **Resource-level check**: kiểm tra quyền trên bản ghi cụ thể, không chỉ kiểm tra quyền module.
- **Approval authority**: giới hạn quyền phê duyệt theo hạn mức, cấp bậc hoặc loại nghiệp vụ.
- **Audit**: ghi lại các thay đổi quyền và hành động nhạy cảm.

Nguyên tắc bắt buộc:

- Default deny: mặc định từ chối nếu chưa được cấp quyền.
- Least privilege: chỉ cấp quyền tối thiểu cần thiết.
- Không tin dữ liệu phân quyền gửi từ frontend; backend là nguồn quyết định cuối cùng.
- Không cho phép vượt tenant hoặc scope của người thực hiện.
- Người dùng không được tự nâng quyền cho chính mình.
- Tách biệt người tạo, người kiểm tra và người phê duyệt khi nghiệp vụ yêu cầu.

## 3. Phân biệt Account Type, Role, Permission và Data Scope

Đây là bốn khái niệm khác nhau, không được gộp làm một:

| Khái niệm | Ý nghĩa | Ví dụ |
|---|---|---|
| Account Type | Phân loại tài khoản để onboarding/quản lý | INTERNAL, DISTRIBUTOR, STORE, SALES |
| Role | Nhóm chức năng/nghiệp vụ mà người dùng đảm nhiệm | SALES_MANAGER, STORE_MANAGER |
| Permission | Hành động cụ thể được phép thực hiện | `dms.outlet.update` |
| Data Scope | Phạm vi dữ liệu mà quyền được áp dụng | REGION, STORE, ASSIGNED |

Một tài khoản có thể có nhiều Role và nhiều scope assignment. Account Type không tự động đồng nghĩa với quyền truy cập.

### 3.1. Account Type đề xuất

- `INTERNAL`
- `ADMIN`
- `DISTRIBUTOR`
- `RETAILER`
- `STORE`
- `SALES`
- `WAREHOUSE`
- `CUSTOMER`
- `SERVICE`

Có thể điều chỉnh danh mục theo nghiệp vụ thực tế. Account Type chủ yếu phục vụ phân loại, onboarding, policy và báo cáo; không thay thế Role/Permission.

## 4. Role Catalog toàn hệ thống

Role Catalog là thư viện vai trò dùng chung. Không nhất thiết bật toàn bộ role cho mọi tenant. Tenant chỉ kích hoạt những role phù hợp với các module đã mua hoặc sử dụng.

### 4.1. System & Administration

- `SUPER_ADMIN`
- `SYSTEM_ADMIN`
- `TENANT_ADMIN`
- `SECURITY_ADMIN`
- `USER_ADMIN`
- `AUDITOR`
- `INTEGRATION_ADMIN`
- `AI_ADMIN`

### 4.2. Executive & Management

- `CEO`
- `COO`
- `COMMERCIAL_DIRECTOR`
- `SALES_DIRECTOR`
- `MARKETING_DIRECTOR`
- `FINANCE_DIRECTOR`
- `REGIONAL_MANAGER`
- `AREA_MANAGER`
- `DEPARTMENT_MANAGER`

### 4.3. Trade Marketing

- `TRADE_MARKETING_ADMIN`
- `TRADE_MARKETING_MANAGER`
- `TRADE_MARKETING_EXECUTIVE`
- `CAMPAIGN_MANAGER`
- `PROMOTION_MANAGER`
- `MERCHANDISING_MANAGER`
- `MERCHANDISER`
- `TRADE_ANALYST`
- `POSM_MANAGER`

### 4.4. DMS

- `DMS_ADMIN`
- `DISTRIBUTOR_OWNER`
- `DISTRIBUTOR_MANAGER`
- `SALES_MANAGER`
- `SALES_SUPERVISOR`
- `SALES_REPRESENTATIVE`
- `FIELD_SALES`
- `ROUTE_PLANNER`
- `INVENTORY_MANAGER`
- `CREDIT_CONTROLLER`
- `DELIVERY_MANAGER`

### 4.5. OMS

- `OMS_ADMIN`
- `ORDER_MANAGER`
- `ORDER_OPERATOR`
- `ORDER_APPROVER`
- `FULFILLMENT_MANAGER`
- `PICKER`
- `PACKER`
- `SHIPPING_OPERATOR`
- `CUSTOMER_SERVICE`
- `RETURN_MANAGER`

### 4.6. Retail & POS

- `RETAIL_ADMIN`
- `RETAIL_MANAGER`
- `STORE_MANAGER`
- `ASSISTANT_STORE_MANAGER`
- `CASHIER`
- `STORE_STAFF`
- `POS_OPERATOR`
- `STOCK_CONTROLLER`
- `CUSTOMER_SUPPORT`

### 4.7. AI, Data & BI

- `AI_PLATFORM_ADMIN`
- `AI_AGENT_MANAGER`
- `AI_AGENT_OPERATOR`
- `AI_ANALYST`
- `DATA_ENGINEER`
- `DATA_ANALYST`
- `BI_ADMIN`
- `BI_VIEWER`
- `ML_ENGINEER`

> Role catalog cần được rà soát theo cơ cấu tổ chức thực tế. Không nên cấp tất cả role cho mọi user hoặc tạo role chỉ vì một cá nhân đang cần một quyền đơn lẻ.

## 5. Permission Naming Convention

Dùng quy ước:

```text
module.resource.action
```

Ví dụ:

```text
iam.user.view
iam.user.create
iam.user.assign_role
dms.outlet.view
dms.outlet.update
oms.order.approve
trade_marketing.campaign.publish
warehouse.inventory.adjust
ai.agent.execute
bi.dashboard.export
```

### 5.1. Action Catalog

Các action phổ biến:

- `view`
- `create`
- `update`
- `delete`
- `restore`
- `approve`
- `reject`
- `submit`
- `cancel`
- `assign`
- `import`
- `export`
- `print`
- `download`
- `configure`
- `manage`
- `execute`
- `sync`
- `audit`

Không phải resource nào cũng cần toàn bộ action. Chỉ khai báo action có ý nghĩa nghiệp vụ.

## 6. Permission Catalog theo module

Danh mục dưới đây là baseline để thiết kế Permission Master. Khi triển khai cần map vào resource và API thực tế, tránh tạo permission không được sử dụng.

### 6.1. IAM / Administration

Resources:

- users, invitations, profiles, accounts
- roles, permissions, role_permissions, user_roles
- groups, group_members
- organizations, departments, positions
- scopes, scope_assignments
- sessions, security, login_history
- audit_logs, API_keys, service_accounts

Permission ví dụ:

```text
iam.user.view
iam.user.create
iam.user.update
iam.user.delete
iam.user.invite
iam.user.activate
iam.user.deactivate
iam.user.suspend
iam.user.unlock
iam.user.reset_password
iam.user.force_password_change
iam.user.assign_role
iam.user.revoke_role
iam.user.assign_scope
iam.user.revoke_scope
iam.user.assign_group
iam.user.revoke_group
iam.user.view_activity
iam.user.view_sessions
iam.user.revoke_sessions
iam.user.import
iam.user.export
```

### 6.2. Trade Marketing

Resources:

- campaigns
- promotions
- budgets
- claims
- POSM
- planograms
- merchandising
- retail_execution
- reports
- ROI
- marketing_calendar

Permission ví dụ:

```text
trade_marketing.campaign.view
trade_marketing.campaign.create
trade_marketing.campaign.update
trade_marketing.campaign.submit
trade_marketing.campaign.approve
trade_marketing.campaign.reject
trade_marketing.campaign.publish
trade_marketing.promotion.manage
trade_marketing.budget.view
trade_marketing.budget.allocate
trade_marketing.claim.approve
trade_marketing.posm.manage
trade_marketing.planogram.manage
trade_marketing.merchandising.assign
trade_marketing.execution.view
trade_marketing.execution.submit
trade_marketing.report.view
trade_marketing.report.export
trade_marketing.roi.view
```

### 6.3. DMS

Resources:

- distributors, contracts
- outlets, customers
- sales_reps
- territories, routes
- visit_plans, visits
- sales_orders
- sell_in, sell_out
- inventory
- targets
- credit
- returns
- reports

Permission ví dụ:

```text
dms.distributor.view
dms.distributor.create
dms.distributor.update
dms.distributor.manage
dms.contract.view
dms.contract.manage
dms.outlet.view
dms.outlet.create
dms.outlet.update
dms.outlet.delete
dms.customer.view
dms.customer.manage
dms.sales_rep.view
dms.sales_rep.assign
dms.territory.manage
dms.route.manage
dms.visit_plan.view
dms.visit_plan.create
dms.visit.assign
dms.visit.submit
dms.sales_order.view
dms.sales_order.create
dms.sales_order.update
dms.sales_order.approve
dms.sell_in.view
dms.sell_out.view
dms.inventory.view
dms.inventory.adjust
dms.target.manage
dms.credit.view
dms.credit.manage
dms.return.manage
dms.report.view
dms.report.export
```

### 6.4. OMS

Resources:

- orders, order_items
- allocation, routing
- pricing, discounts
- inventory_availability
- fulfillment
- picking, packing
- shipping, delivery
- returns, refunds
- exceptions, reports

Permission ví dụ:

```text
oms.order.view
oms.order.create
oms.order.update
oms.order.cancel
oms.order.approve
oms.order.allocate
oms.order.route
oms.pricing.view
oms.pricing.manage
oms.discount.apply
oms.fulfillment.manage
oms.picking.execute
oms.packing.execute
oms.shipping.manage
oms.delivery.update_status
oms.return.create
oms.return.approve
oms.refund.approve
oms.exception.manage
oms.report.view
oms.report.export
```

### 6.5. Retail / POS

Resources:

- stores, terminals
- transactions, cash_register
- product_catalog, categories, SKUs
- stock_count, stock_transfer
- store_prices
- loyalty
- complaints

Permission ví dụ:

```text
retail.store.view
retail.store.manage
retail.terminal.manage
retail.transaction.view
retail.transaction.create
retail.transaction.void
retail.cash_register.open
retail.cash_register.close
retail.product.view
retail.product.manage
retail.stock_count.execute
retail.stock_transfer.create
retail.price.manage
retail.loyalty.manage
retail.complaint.manage
```

### 6.6. Warehouse

Resources:

- warehouses, locations
- inventory
- goods_receipt, goods_issue
- adjustments, transfers
- cycle_count
- lot, batch, serial, expiry
- reports

Permission ví dụ:

```text
warehouse.warehouse.view
warehouse.warehouse.manage
warehouse.location.manage
warehouse.inventory.view
warehouse.inventory.adjust
warehouse.goods_receipt.create
warehouse.goods_receipt.confirm
warehouse.goods_issue.create
warehouse.goods_issue.confirm
warehouse.transfer.create
warehouse.transfer.approve
warehouse.cycle_count.execute
warehouse.lot.manage
warehouse.report.view
warehouse.report.export
```

### 6.7. AI Platform

Resources:

- models
- agents
- tools
- prompts
- knowledge_bases
- conversations
- execution_logs
- usage, budgets
- evaluations
- guardrails
- approvals

Permission ví dụ:

```text
ai.model.view
ai.model.configure
ai.agent.view
ai.agent.create
ai.agent.update
ai.agent.publish
ai.agent.execute
ai.agent.assign_tools
ai.tool.view
ai.tool.configure
ai.prompt.manage
ai.knowledge_base.manage
ai.conversation.view
ai.execution_log.view
ai.usage.view
ai.budget.manage
ai.evaluation.execute
ai.guardrail.configure
ai.action.approve
```

AI Agent không được mặc nhiên thừa hưởng toàn bộ quyền của nền tảng. Khi Agent thực hiện hành động thay user, cần kiểm tra cả quyền của user, quyền của Agent/tool và policy của hành động. Các thao tác nhạy cảm nên yêu cầu human approval.

### 6.8. BI & Analytics

Resources:

- dashboards
- reports
- datasets
- data_sources
- KPIs
- analytics
- scheduled_reports
- exports

Permission ví dụ:

```text
bi.dashboard.view
bi.dashboard.create
bi.dashboard.manage
bi.report.view
bi.report.create
bi.report.export
bi.dataset.view
bi.dataset.manage
bi.data_source.configure
bi.kpi.manage
bi.analytics.execute
bi.scheduled_report.manage
```

### 6.9. Integration & Platform

Resources:

- APIs
- webhooks
- subscriptions
- event_subscriptions
- sync_jobs
- integration_logs
- system_config
- notifications
- email
- file_management
- localization
- feature_flags
- licenses

Permission ví dụ:

```text
platform.api.view
platform.api.manage
platform.webhook.manage
platform.subscription.manage
platform.sync_job.execute
platform.integration_log.view
platform.system_config.manage
platform.notification.manage
platform.email.configure
platform.file.manage
platform.localization.manage
platform.feature_flag.manage
platform.license.manage
```

## 7. Data Scope và phạm vi dữ liệu

Đề xuất các scope type:

- `GLOBAL`: toàn hệ thống.
- `TENANT`: toàn bộ dữ liệu trong tenant.
- `ORGANIZATION`: một tổ chức/pháp nhân.
- `DEPARTMENT`: một phòng ban.
- `REGION`: một vùng/khu vực.
- `AREA`: một địa bàn nhỏ hơn region.
- `DISTRIBUTOR`: một hoặc nhiều nhà phân phối.
- `WAREHOUSE`: một hoặc nhiều kho.
- `STORE`: một hoặc nhiều cửa hàng.
- `ASSIGNED`: các bản ghi được giao cho user.
- `OWN`: bản ghi do user sở hữu/tạo, tùy policy nghiệp vụ.

Ví dụ mapping:

| Role | Scope thường dùng |
|---|---|
| SUPER_ADMIN | GLOBAL |
| TENANT_ADMIN | TENANT |
| Regional Manager | REGION |
| Distributor Manager | DISTRIBUTOR |
| Sales Representative | ASSIGNED |
| Store Manager | STORE |
| Warehouse Manager | WAREHOUSE |

Scope không phải permission. User có `dms.outlet.view` nhưng scope chỉ thuộc một region thì chỉ được xem outlet trong region đó.

Backend cần kiểm tra cả permission và scope. Không được chỉ lọc dữ liệu ở frontend.

## 8. Trọng tâm: User & Access Management

Đây là module cần ưu tiên vì hệ thống đã có Authentication và hiện cần cơ chế cấp quyền tạo/quản lý tài khoản.

### 8.1. Quyền quản lý tài khoản

```text
iam.user.view
iam.user.create
iam.user.update
iam.user.delete
iam.user.invite
iam.user.activate
iam.user.deactivate
iam.user.suspend
iam.user.unlock
iam.user.reset_password
iam.user.force_password_change
iam.user.assign_role
iam.user.revoke_role
iam.user.assign_scope
iam.user.revoke_scope
iam.user.assign_group
iam.user.revoke_group
iam.user.view_activity
iam.user.view_sessions
iam.user.revoke_sessions
iam.user.export
iam.user.import
```

### 8.2. Ai được tạo tài khoản?

| Role | Phạm vi quyền đề xuất |
|---|---|
| SUPER_ADMIN | Toàn hệ thống, mọi tenant theo policy hệ thống |
| TENANT_ADMIN | Tạo và quản lý user trong tenant của mình |
| USER_ADMIN | Tạo/quản lý user trong scope được giao |
| DEPARTMENT_MANAGER | Chỉ tạo hoặc gửi yêu cầu tạo user cho phòng ban nếu được cấp quyền |
| DISTRIBUTOR_MANAGER | Quản lý nhân viên thuộc distributor của mình |
| STORE_MANAGER | Quản lý nhân viên thuộc store của mình |
| SALES_SUPERVISOR | Quản lý sales reps được phân công trong phạm vi phụ trách |
| CUSTOMER_SERVICE | Không mặc định có quyền tạo user; chỉ được cấp nếu có nhu cầu và policy rõ ràng |

Đây là policy mặc định tham khảo, cần điều chỉnh theo cơ cấu doanh nghiệp. Không cấp quyền chỉ dựa trên tên role; phải có permission và scope assignment tương ứng.

### 8.3. Create User UI

Màn hình tạo tài khoản nên có các trường:

- Account Type
- First Name, Last Name
- Email
- Username
- Phone
- Organization
- Department
- Role(s)
- Data Scope
- Send Invitation Email
- Force Password Change on First Login

Các trường phụ thuộc Account Type. Ví dụ tài khoản Distributor cần chọn Distributor; tài khoản Store cần chọn Store. Các lựa chọn tổ chức/phạm vi phải được giới hạn theo quyền của người tạo.

Màn hình User Management nên hỗ trợ:

- Search theo tên, email, username.
- Filter theo Account Type, Role, Status, Organization, Department, Scope.
- Create/Edit/Invite/Activate/Deactivate/Suspend.
- Gán hoặc thu hồi Role và Scope.
- Reset password hoặc gửi password reset link.
- Force logout / revoke sessions.
- Xem effective permissions.
- Xem lịch sử thay đổi và hoạt động.
- Import/export nếu được cấp quyền.
- Bulk actions có kiểm tra scope và audit.

### 8.4. Luồng tạo tài khoản

1. User Admin mở Create User.
2. Nhập thông tin định danh và liên hệ.
3. Chọn Account Type.
4. Chọn Organization/Department hoặc entity nghiệp vụ tương ứng.
5. Chọn Role(s).
6. Chọn Data Scope.
7. Backend xác thực creator có `iam.user.create` và có quyền gán Role/Scope đã chọn.
8. Backend kiểm tra tenant, scope, dữ liệu bắt buộc và trùng email/username.
9. Tạo user và các assignment trong transaction.
10. Tạo invitation token nếu dùng invitation flow.
11. Gửi email mời; user xác minh email và thiết lập mật khẩu.
12. Kích hoạt tài khoản theo policy.
13. Ghi audit log cho thao tác tạo user, gán role và scope.

### 8.5. Ràng buộc bảo mật khi tạo user

- Creator không được gán role cao hơn role mà họ có quyền delegate.
- Không được tạo user ở tenant khác.
- Không được tự gán SUPER_ADMIN hoặc tự nâng quyền.
- Scope được gán phải nằm trong phạm vi creator được quản lý.
- Không cho phép gán role nhạy cảm nếu thiếu approval.
- Không hard-delete user đã phát sinh giao dịch; ưu tiên deactivate/soft delete.
- Tạo user và các role/scope assignment cần transactional consistency.
- Invitation token phải có thời hạn, dùng một lần và được lưu an toàn.
- Các thao tác reset password, revoke session, thay role cần audit.

## 9. Database Design đề xuất

Trước khi tạo bảng, phải audit schema hiện có để tránh duplicate `users`, `tenants`, `organizations`, `departments`, `user_profiles`, `user_sessions` hoặc các bảng tương đương.

### 9.1. Các bảng chính

| Table | Mục đích |
|---|---|
| `roles` | Danh mục role theo tenant/system |
| `permissions` | Permission catalog |
| `role_permissions` | Mapping role và permission |
| `user_roles` | Gán role cho user |
| `user_scopes` | Danh mục scope type hoặc scope definition |
| `user_scope_assignments` | Gán scope cho user/role tùy mô hình |
| `user_groups` | Nhóm người dùng |
| `user_group_members` | Thành viên nhóm |
| `permission_overrides` | Ngoại lệ ALLOW/DENY có kiểm soát |
| `user_invitations` | Invitation token và trạng thái |
| `approval_delegations` | Ủy quyền phê duyệt có thời hạn |
| `access_audit_logs` | Audit thay đổi quyền và truy cập nhạy cảm |

Các bảng nền có thể đã tồn tại:

- `users`
- `tenants`
- `organizations`
- `departments`
- `user_profiles`
- `user_sessions`

### 9.2. Trường dữ liệu gợi ý

**roles**

- `id`
- `tenant_id` (nullable nếu system role)
- `code`
- `name`
- `description`
- `is_system`
- `is_active`
- `created_at`, `updated_at`

**permissions**

- `id`
- `code` (unique, ví dụ `dms.outlet.view`)
- `module`
- `resource`
- `action`
- `description`
- `is_system`
- `created_at`, `updated_at`

**role_permissions**

- `id`
- `role_id`
- `permission_id`
- `created_at`
- Unique constraint trên `(role_id, permission_id)`.

**user_roles**

- `id`
- `tenant_id`
- `user_id`
- `role_id`
- `assigned_by`
- `assigned_at`
- `expires_at` (nullable)
- `status`

**user_scope_assignments**

- `id`
- `tenant_id`
- `user_id`
- `scope_type`
- `scope_id`
- `assigned_by`
- `assigned_at`
- `expires_at` (nullable)
- `status`

**permission_overrides**

- `id`
- `tenant_id`
- `user_id` hoặc principal phù hợp
- `permission_id`
- `effect` (`ALLOW` / `DENY`)
- `resource_type`, `resource_id` nếu là resource-specific
- `reason`
- `expires_at`
- `created_by`, `created_at`

Permission override chỉ dùng cho ngoại lệ có lý do, thời hạn và audit. Không nên dùng override để thay thế role design.

### 9.3. Database constraints và indexes

- Unique permission code.
- Unique role code trong phạm vi tenant phù hợp.
- Unique mapping role-permission và user-role.
- Foreign keys đầy đủ.
- Tenant-aware unique constraints.
- Index theo `tenant_id`, `user_id`, `role_id`, `permission_id`, `scope_type`, `scope_id`.
- Kiểm tra tenant consistency giữa user, role, assignment.
- Có `created_at`, `updated_at`, `created_by` khi cần audit.
- Migration phải reversible và an toàn với dữ liệu hiện tại.

## 10. Backend Architecture & API

### 10.1. API gợi ý

**Users**

```http
GET    /api/v1/iam/users
POST   /api/v1/iam/users
GET    /api/v1/iam/users/:id
PATCH  /api/v1/iam/users/:id
DELETE /api/v1/iam/users/:id
POST   /api/v1/iam/users/:id/activate
POST   /api/v1/iam/users/:id/deactivate
POST   /api/v1/iam/users/:id/invite
```

**Role assignments**

```http
POST   /api/v1/iam/users/:id/roles
DELETE /api/v1/iam/users/:id/roles/:roleId
POST   /api/v1/iam/users/:id/scopes
DELETE /api/v1/iam/users/:id/scopes/:scopeId
```

**Roles & permissions**

```http
GET    /api/v1/iam/roles
POST   /api/v1/iam/roles
GET    /api/v1/iam/roles/:id
PATCH  /api/v1/iam/roles/:id
POST   /api/v1/iam/roles/:id/permissions
GET    /api/v1/iam/permissions
```

**Current user access context**

```http
GET /api/v1/iam/me/permissions
GET /api/v1/iam/me/scopes
GET /api/v1/iam/me/access-context
```

**Audit**

```http
GET /api/v1/iam/audit-logs
```

API phải có pagination, filtering, sorting, DTO validation, consistent error codes và audit cho thao tác nhạy cảm.

### 10.2. Authorization guard/policy

Ví dụ NestJS:

```ts
@RequirePermissions('dms.outlet.update')
@Patch(':id')
updateOutlet(@Param('id') id: string, @Body() dto: UpdateOutletDto) {
  return this.outletService.update(id, dto);
}
```

Decorator/guard chỉ là lớp đầu. Service hoặc policy layer vẫn phải kiểm tra tenant, scope và quyền trên resource cụ thể.

Chuỗi kiểm tra gợi ý:

1. Authentication: token/session hợp lệ.
2. Tenant context: xác định tenant hợp lệ.
3. User status: user active, không bị suspend/locked.
4. Permission: có permission cần thiết.
5. Scope: resource thuộc scope được phép.
6. Ownership/relationship: kiểm tra owner hoặc quan hệ nghiệp vụ nếu cần.
7. Approval policy: kiểm tra hạn mức và separation of duties.
8. Audit: ghi nhận hành động nhạy cảm.

Không nên chỉ trả permission list cho frontend rồi tin rằng frontend sẽ bảo vệ API. Mọi API phải enforce authorization ở backend.

### 10.3. Effective Permission

Effective permissions nên được tính từ:

```text
User Roles
  -> Role Permissions
  -> Permission Overrides (nếu có)
  -> Tenant / Organization / Data Scope constraints
  -> Resource-level policy
  -> Final decision: ALLOW or DENY
```

Nếu hỗ trợ explicit DENY, phải định nghĩa precedence rõ ràng. Một policy an toàn thường ưu tiên DENY trong các trường hợp conflict, nhưng cần nhất quán toàn hệ thống.

## 11. Frontend Administration Screens

Các màn hình nên có:

1. **User Management**: danh sách, tìm kiếm, lọc, trạng thái, thao tác tài khoản.
2. **Create/Edit User**: thông tin user, Account Type, organization, role, scope.
3. **Role Management**: tạo role, clone role, cấu hình role.
4. **Permission Catalog / Matrix**: module → resource → action; gán permission vào role.
5. **Organization Management**: tenant, organization, department, position.
6. **User Groups**: quản lý nhóm và thành viên.
7. **Data Scope Management**: gán region/store/distributor/warehouse/assigned scope.
8. **Approval Delegation**: ủy quyền phê duyệt có thời hạn.
9. **Audit Logs**: lịch sử thay đổi quyền, tạo user, revoke session.
10. **Security Settings**: policy mật khẩu, MFA, session, invitation.
11. **Service Accounts & API Keys**: tài khoản máy và credentials tích hợp.

Role Management nên có:

- Create/clone role.
- Chọn module/resource/action.
- Xem permission matrix.
- Xem effective access preview.
- Cảnh báo role quá rộng hoặc xung đột.
- Xác định role hệ thống không thể sửa/xóa.
- Kiểm soát ai được tạo, sửa, gán role.

## 12. Security, Audit và vận hành

- Least privilege và default deny.
- Tenant isolation xuyên suốt query, service và background jobs.
- Privileged role protection cho `SUPER_ADMIN`, `SYSTEM_ADMIN`, `SECURITY_ADMIN`.
- Separation of duties cho các nghiệp vụ tạo/duyệt/thanh toán/hoàn tiền.
- Temporary access có expiry và lý do.
- Audit mọi thay đổi role, permission, scope, override, API key và session.
- Cache effective permissions nếu cần hiệu năng, nhưng phải invalidation ngay khi role/scope thay đổi hoặc có SLA rõ ràng.
- Revoke session/token khi tài khoản bị suspend hoặc có sự kiện bảo mật.
- Không log password, access token, refresh token hoặc invitation secret.
- Service account phải có identity, owner, scope, expiry/rotation và audit riêng.
- AI Agent chỉ được gọi tools đã được cho phép; tool action cần enforce quyền tương đương API người dùng.

## 13. Seed dữ liệu và Bootstrap Super Admin

Cần có seed idempotent cho:

- Permission catalog.
- System roles.
- Role-permission mapping mặc định.
- Account types nếu lưu DB.

Seed phải chạy nhiều lần không tạo duplicate và không ghi đè tùy chỉnh tenant ngoài ý muốn.

Super Admin bootstrap cần được bảo vệ:

- Không tạo tài khoản Super Admin mặc định với password công khai.
- Dùng quy trình bootstrap an toàn qua environment/CLI/one-time setup hoặc quy trình được phê duyệt.
- Buộc đổi password và bật MFA nếu hệ thống hỗ trợ.
- Audit việc tạo và thay đổi Super Admin.
- Không cho phép tự gán Super Admin qua giao diện thông thường.

## 14. Testing & Acceptance Criteria

### 14.1. Functional tests

- User có thể được tạo khi creator có đúng permission và scope.
- User không thể được tạo nếu creator thiếu `iam.user.create`.
- Không thể gán role cao hơn delegation authority.
- Không thể gán scope ngoài scope của creator.
- Không thể truy cập dữ liệu tenant khác.
- User bị deactivate/suspend không thể tiếp tục thực hiện thao tác được bảo vệ.
- Role permission thay đổi được phản ánh theo cache invalidation policy.
- Invitation token hết hạn hoặc đã dùng không thể sử dụng lại.
- Audit log được ghi cho các thay đổi nhạy cảm.

### 14.2. Security tests

- IDOR/resource-level access.
- Cross-tenant access.
- Privilege escalation.
- Self-role escalation.
- Scope bypass qua query params/body.
- Mass assignment.
- Session/token revocation.
- Race condition khi gán role hoặc tạo user.
- API trực tiếp không có frontend vẫn bị chặn đúng.

### 14.3. Acceptance criteria

- Authentication hiện tại được giữ nguyên và tái sử dụng.
- Có permission catalog chuẩn, không hardcode role logic rải rác.
- Có role-permission mapping.
- Có user-role assignment.
- Có data scope assignment.
- Backend guard/policy kiểm tra permission + tenant + scope.
- Có màn hình quản lý user, role và permission.
- Có audit log cho thay đổi quyền.
- Có seed idempotent và bootstrap Super Admin an toàn.
- Có test cho các trường hợp allow/deny quan trọng.
- Các module nghiệp vụ có thể tích hợp authorization engine dùng chung.

## 15. Lộ trình triển khai

### Phase 1 – Authorization Foundation

- Audit Authentication hiện tại và database schema.
- Xác định entity hiện có, tránh tạo bảng trùng.
- Thiết kế Permission Master và Role Master.
- Tạo migration cho roles, permissions, role_permissions và các bảng cần thiết.
- Seed permission catalog và system roles.
- Thiết lập bootstrap Super Admin an toàn.

### Phase 2 – Account Management

- User list/detail/create/edit.
- Invite, activate, deactivate, suspend.
- Assign/revoke roles.
- Assign/revoke data scopes.
- Validate creator authority.
- Audit mọi thay đổi.

### Phase 3 – Authorization Engine

- Permission guard.
- Tenant guard.
- Scope/policy service.
- Resource-level authorization.
- Effective permission API.
- Cache và invalidation.

### Phase 4 – Admin UI

- User Management.
- Role Management.
- Permission Matrix.
- Scope Management.
- Audit Logs.
- Security settings cần thiết.

### Phase 5 – Business Module Integration

- Tích hợp lần lượt Trade Marketing, DMS, OMS, Retail/POS, Warehouse, AI và BI.
- Mỗi endpoint phải khai báo permission và policy scope tương ứng.
- Tránh tạo authorization logic riêng biệt cho từng module.

### Phase 6 – Security & UAT

- Unit/integration/e2e tests.
- Cross-tenant và privilege escalation tests.
- Kiểm tra audit, cache invalidation, revoke sessions.
- UAT với các role nghiệp vụ thực tế.
- Hoàn thiện tài liệu vận hành và ma trận quyền.

**Khuyến nghị:** hoàn thành Phase 1–4 trước khi mở rộng quyền chi tiết cho tất cả business modules. Như vậy nền tảng user/role/permission/scope ổn định trước khi tích hợp sâu.

## 16. Prompt triển khai cho AI Coding Agent

Có thể dùng prompt dưới đây cho agent đọc codebase và triển khai. Agent phải audit trước, không được tự ý viết lại Authentication.

```text
You are a Senior Enterprise Software Architect and Full-Stack Engineer.

OBJECTIVE
Implement a centralized Enterprise Authorization & Access Control system for the existing application. Authentication has already been implemented. Do not rebuild or replace the existing Authentication system.

FIRST: AUDIT THE EXISTING CODEBASE
1. Inspect the existing authentication module, users, tenants, JWT/session implementation, guards, middleware, database entities, migrations, frontend routing, API client, and current admin screens.
2. Identify existing entities and reuse them. Do not create duplicate users, tenants, organizations, departments, profiles, or sessions tables.
3. Provide a concise audit report and implementation plan before making structural changes.
4. Preserve existing business logic and backward compatibility.

ARCHITECTURE
Implement centralized authorization using:
- RBAC (Role-Based Access Control)
- ABAC (Attribute-Based Access Control)
- Tenant isolation
- Data scopes
- Resource-level authorization
- Approval/delegation policy where relevant
- Audit logging

CORE CONCEPTS
Keep these separate:
- Account Type: INTERNAL, ADMIN, DISTRIBUTOR, RETAILER, STORE, SALES, WAREHOUSE, CUSTOMER, SERVICE.
- Role: a set of responsibilities and permissions.
- Permission: module.resource.action.
- Data Scope: GLOBAL, TENANT, ORGANIZATION, DEPARTMENT, REGION, AREA, DISTRIBUTOR, WAREHOUSE, STORE, ASSIGNED, OWN.

PERMISSION NAMING
Use module.resource.action, for example:
- iam.user.view
- iam.user.create
- iam.user.assign_role
- dms.outlet.update
- oms.order.approve
- trade_marketing.campaign.publish
- warehouse.inventory.adjust
- ai.agent.execute
- bi.dashboard.export

Create a centralized permission catalog for IAM, Trade Marketing, DMS, OMS, Retail/POS, Warehouse, AI Platform, BI/Analytics, and Integration/Platform. Define only meaningful actions for each resource.

ROLE CATALOG
Support system, executive, Trade Marketing, DMS, OMS, Retail/POS, Warehouse, AI/Data/BI roles. Include at least:
SUPER_ADMIN, SYSTEM_ADMIN, TENANT_ADMIN, SECURITY_ADMIN, USER_ADMIN, AUDITOR, INTEGRATION_ADMIN, AI_ADMIN, REGIONAL_MANAGER, AREA_MANAGER, DEPARTMENT_MANAGER, TRADE_MARKETING_MANAGER, CAMPAIGN_MANAGER, PROMOTION_MANAGER, MERCHANDISING_MANAGER, MERCHANDISER, DMS_ADMIN, DISTRIBUTOR_OWNER, DISTRIBUTOR_MANAGER, SALES_MANAGER, SALES_SUPERVISOR, SALES_REPRESENTATIVE, ROUTE_PLANNER, INVENTORY_MANAGER, CREDIT_CONTROLLER, OMS_ADMIN, ORDER_MANAGER, ORDER_OPERATOR, ORDER_APPROVER, FULFILLMENT_MANAGER, PICKER, PACKER, SHIPPING_OPERATOR, CUSTOMER_SERVICE, RETURN_MANAGER, RETAIL_ADMIN, RETAIL_MANAGER, STORE_MANAGER, ASSISTANT_STORE_MANAGER, CASHIER, STORE_STAFF, POS_OPERATOR, STOCK_CONTROLLER, AI_PLATFORM_ADMIN, AI_AGENT_MANAGER, AI_AGENT_OPERATOR, AI_ANALYST, DATA_ENGINEER, DATA_ANALYST, BI_ADMIN, BI_VIEWER, ML_ENGINEER.

ACCOUNT MANAGEMENT
Implement permissions including:
- iam.user.view/create/update/delete/invite
- iam.user.activate/deactivate/suspend/unlock
- iam.user.reset_password/force_password_change
- iam.user.assign_role/revoke_role
- iam.user.assign_scope/revoke_scope
- iam.user.assign_group/revoke_group
- iam.user.view_activity/view_sessions/revoke_sessions
- iam.user.import/export

Enforce creator authority:
- SUPER_ADMIN: system-wide according to system policy.
- TENANT_ADMIN: within own tenant.
- USER_ADMIN: within assigned scope.
- Department Manager: only if explicitly granted and limited to department.
- Distributor Manager: only users belonging to their distributor.
- Store Manager: only users belonging to their store.
- Sales Supervisor: only assigned sales representatives.
- Never allow a creator to assign a role or scope above their delegation authority.
- Never allow cross-tenant user creation or self-privilege escalation.

DATABASE
Audit existing schema first. Add only missing tables, likely:
roles, permissions, role_permissions, user_roles, user_scopes or scope definitions, user_scope_assignments, user_groups, user_group_members, permission_overrides, user_invitations, approval_delegations, access_audit_logs.
Reuse existing users, tenants, organizations, departments, user_profiles, and user_sessions when present.
Add foreign keys, tenant-aware constraints, unique constraints, indexes, timestamps, and reversible migrations.
Permission overrides must be exceptional, reasoned, expiring, and audited. Prefer role and scope design over individual overrides.

BACKEND
Implement:
- Permission decorators/metadata.
- Authentication integration using the existing auth implementation.
- Permission guard.
- Tenant context validation.
- Scope and resource-level policy checks.
- Effective permission resolver.
- Role and scope delegation checks.
- Audit service.
- Cache invalidation when roles, permissions, or scopes change.
- Transactional user creation and role/scope assignments.

Example permission declaration:
@RequirePermissions('dms.outlet.update')

A permission guard alone is not sufficient. Verify tenant, scope, ownership, and resource-level access in the service/policy layer.

FRONTEND
Build enterprise-grade administration screens:
1. User Management.
2. Create/Edit User.
3. Role Management.
4. Permission Catalog/Matrix.
5. Organization/Department management integration.
6. User Groups.
7. Data Scope Management.
8. Approval Delegation.
9. Audit Logs.
10. Security Settings.
11. Service Accounts/API Keys if supported by existing architecture.

Create User form should include Account Type, name, email, username, phone, organization, department, role(s), data scope, invitation email, and force password change. Filter all selectable organizations, roles, and scopes based on the creator's authority. Do not trust frontend checks as security enforcement.

SEEDING
Create idempotent seeds for permissions, system roles, and default role-permission mappings. Do not overwrite tenant customizations. Protect Super Admin bootstrap; do not ship a public default password or allow normal UI self-assignment of Super Admin.

SECURITY
- Default deny and least privilege.
- Tenant isolation on every relevant API and query.
- Prevent privilege escalation, IDOR, mass assignment, and scope bypass.
- Enforce separation of duties for sensitive approvals.
- Support expiring access where appropriate.
- Revoke or invalidate sessions when required.
- Never log passwords, tokens, or invitation secrets.
- AI Agent tool execution must check both user authority and agent/tool policy; require approval for sensitive actions.

TESTS
Add unit, integration, and e2e tests for:
- User creation allowed/denied.
- Role delegation boundaries.
- Scope boundaries.
- Cross-tenant access denial.
- Self-role escalation denial.
- Resource-level access.
- User suspension/deactivation.
- Invitation expiry and one-time use.
- Audit logging.
- Permission cache invalidation.
- Direct API access without frontend.

DELIVERABLES
1. Existing-auth and database audit report.
2. Architecture/design summary.
3. Database migrations and entity changes.
4. Permission and role seeds.
5. Backend authorization engine and APIs.
6. Frontend administration screens.
7. Automated tests.
8. API documentation and permission matrix.
9. Migration/rollback and deployment notes.

IMPLEMENTATION RULES
- Follow the existing project conventions and stack.
- Do not replace working Authentication.
- Do not duplicate existing entities or tables.
- Do not hardcode role checks throughout business services; centralize policies.
- Do not rely on frontend-only authorization.
- Make changes incrementally and keep the application buildable after each phase.
- Report assumptions and ask before making irreversible or high-impact changes.
```

## 17. Các quyết định cần chốt trước khi code

Để triển khai chính xác, cần xác nhận trong dự án:

1. **Tenant model**: một công ty là một tenant hay tenant có nhiều legal entities/organizations?
2. **Role ownership**: system role, tenant role hay cả hai? Tenant có được clone/customize role hệ thống không?
3. **Scope model**: scope gán trực tiếp cho user, gán theo role, hay hỗ trợ cả hai?
4. **Permission override**: có thực sự cần ALLOW/DENY override không, hay chỉ dùng role + scope?
5. **Invitation lifecycle**: user được active sau khi admin tạo hay sau khi user xác minh email?
6. **Approval limits**: có hạn mức phê duyệt theo giá trị tiền, loại giao dịch hoặc cấp quản lý không?
7. **Super Admin ownership**: ai được bootstrap và quản lý tài khoản quyền cao nhất?
8. **Module licensing**: tenant có thể chỉ bật một phần module hay không?
9. **Existing Auth implementation**: user/JWT/session/guard hiện tại đang tổ chức như thế nào?

## 18. Kết luận

Hướng thiết kế phù hợp là xây dựng một **Centralized Enterprise Authorization Service** dùng chung cho toàn bộ hệ sinh thái. Authentication tiếp tục chịu trách nhiệm xác thực danh tính; Authorization chịu trách nhiệm quyết định quyền thao tác và phạm vi dữ liệu.

Ưu tiên trước mắt:

1. Audit Authentication và database hiện tại.
2. Xây dựng Role Master + Permission Master.
3. Xây dựng User Management với quyền tạo tài khoản có kiểm soát.
4. Xây dựng Data Scope và backend authorization policy.
5. Xây dựng giao diện quản trị Role/Permission/Scope/Audit.
6. Sau đó mới tích hợp lần lượt vào Trade Marketing, DMS, OMS, Retail, Warehouse, AI và BI.

**Điểm quan trọng nhất:** có quyền tạo user không đồng nghĩa với quyền tạo mọi loại user. Creator phải bị giới hạn bởi tenant, role delegation và data scope của chính họ.

---

# PHẦN II – ĐẶC TẢ TÍNH NĂNG NGHIỆP VỤ CHI TIẾT

> Phần này mô tả chức năng ở góc độ sản phẩm và nghiệp vụ. Đây là baseline để Product Owner, BA, UI/UX, Backend, Frontend và QA phân rã thành Epic, Feature, User Story và Test Case. Các quy tắc như hạn mức phê duyệt, công thức KPI, trạng thái đơn hàng và chính sách tồn kho cần được cấu hình theo doanh nghiệp thực tế.

## 12. Quy ước mô tả chức năng

Mỗi chức năng nên được đặc tả tối thiểu theo các nội dung:

- **Mục tiêu:** vấn đề nghiệp vụ cần giải quyết.
- **Đối tượng sử dụng:** role hoặc nhóm người dùng chính.
- **Chức năng:** thao tác người dùng có thể thực hiện.
- **Luồng chính:** trình tự xử lý thành công.
- **Quy tắc nghiệp vụ:** điều kiện, giới hạn, công thức và ngoại lệ.
- **Dữ liệu:** thông tin đầu vào, đầu ra và dữ liệu liên quan.
- **Phân quyền:** permission cần kiểm tra và data scope áp dụng.
- **Audit:** sự kiện cần lưu vết.

## 13. IAM – User & Access Management

### 13.1. User Directory – Danh sách tài khoản

**Mục tiêu:** quản lý tập trung toàn bộ tài khoản nội bộ và tài khoản đối tác trong tenant.

**Chức năng chi tiết:**

1. Hiển thị danh sách tài khoản theo bảng, hỗ trợ phân trang server-side.
2. Tìm kiếm theo tên, email, username, số điện thoại, mã nhân viên hoặc mã đối tác.
3. Lọc theo Account Type, Role, trạng thái, tổ chức, phòng ban, khu vực, nhà phân phối, cửa hàng và ngày tạo.
4. Xem hồ sơ tài khoản, các role đang được gán, scope, nhóm, trạng thái invitation và lần đăng nhập gần nhất.
5. Tạo mới, chỉnh sửa thông tin, gửi lại lời mời, kích hoạt, vô hiệu hóa, khóa, mở khóa và yêu cầu đổi mật khẩu.
6. Thu hồi session/token của một tài khoản khi phát hiện rủi ro.
7. Import danh sách tài khoản theo template; kiểm tra dữ liệu trước khi ghi nhận và xuất báo cáo lỗi theo từng dòng.
8. Export danh sách theo đúng scope và quyền export của người dùng.
9. Bulk action chỉ áp dụng trên các bản ghi mà người thực hiện có quyền quản lý; thao tác nhạy cảm cần xác nhận.

**Luồng tạo tài khoản:** người quản trị chọn Create User → nhập thông tin → chọn Account Type → chọn Organization/Department → gán Role → gán Data Scope → kiểm tra quyền delegating → kiểm tra trùng email/username → tạo tài khoản ở trạng thái INVITED hoặc PENDING_ACTIVATION → gửi invitation → người dùng xác minh email và thiết lập mật khẩu → kích hoạt → ghi audit.

**Quy tắc:** người tạo không thể gán role cao hơn quyền được phép ủy quyền; không tạo user ngoài tenant; scope được gán phải nằm trong scope người tạo được quản lý; không tự cấp quyền cao hơn cho bản thân; không hard-delete tài khoản đã phát sinh giao dịch.

**Permissions:** `iam.user.view`, `create`, `update`, `invite`, `activate`, `deactivate`, `suspend`, `unlock`, `reset_password`, `force_password_change`, `assign_role`, `revoke_role`, `assign_scope`, `revoke_scope`, `view_sessions`, `revoke_sessions`, `import`, `export`.

### 13.2. Role Management – Quản lý vai trò

- Tạo role mới theo tenant hoặc kích hoạt role mẫu từ hệ thống.
- Clone role để tạo biến thể mà không làm thay đổi role gốc.
- Khai báo tên, mã, mô tả, module áp dụng, loại role (system/tenant/custom), trạng thái và role cha nếu có hỗ trợ kế thừa.
- Gán permission theo module → resource → action.
- Xem permission hiệu lực của role, cảnh báo quyền nhạy cảm và quyền xung đột.
- Xem số lượng user đang sử dụng role trước khi sửa hoặc ngừng kích hoạt.
- Không cho xóa role hệ thống hoặc role đang được gán; thay vào đó ngừng kích hoạt và yêu cầu chuyển user sang role khác.
- Hỗ trợ versioning hoặc lưu lịch sử thay đổi để có thể audit và khôi phục cấu hình.

**Quy tắc:** thay đổi role phải có hiệu lực theo chính sách cache invalidation; không để user tiếp tục sử dụng quyền đã bị thu hồi chỉ vì access token cũ còn hiệu lực. Với thay đổi đặc quyền, có thể yêu cầu phê duyệt thứ hai.

### 13.3. Permission Catalog & Permission Matrix

- Hiển thị danh mục quyền chuẩn theo module/resource/action.
- Mỗi permission có mã duy nhất, tên hiển thị, mô tả, mức độ nhạy cảm và module sở hữu.
- Cho phép lọc theo module, resource, action và nhóm quyền nhạy cảm.
- Permission Matrix hiển thị Role ở hàng/cột và permission ở chiều còn lại, hỗ trợ tìm kiếm và chỉnh sửa hàng loạt.
- Có màn hình Preview Effective Permissions để xem một user thực tế được phép làm gì sau khi cộng các role và exception.
- Cảnh báo khi cấp quyền delete, approve, export dữ liệu nhạy cảm, manage users, manage roles hoặc system configuration.

Permission là định danh kỹ thuật; không đổi mã permission tùy tiện sau khi đã được sử dụng trong code hoặc audit.

### 13.4. Data Scope Management

- Quản lý cấu trúc tổ chức: tenant, organization, department, region, area, distributor, warehouse và store.
- Gán một hoặc nhiều scope cho user; mỗi assignment có thể gắn role, thời hạn hiệu lực và trạng thái.
- Hỗ trợ scope `GLOBAL`, `TENANT`, `ORGANIZATION`, `DEPARTMENT`, `REGION`, `AREA`, `DISTRIBUTOR`, `WAREHOUSE`, `STORE`, `ASSIGNED`, `OWN`.
- Cho phép xem trước dữ liệu mà user có thể truy cập khi kết hợp permission và scope.
- Hỗ trợ temporary scope có ngày bắt đầu/kết thúc; tự hết hiệu lực khi đến hạn.
- Kiểm tra scope ở backend cho cả list, detail, export, report, background job và API integration.

**Ví dụ:** Sales Supervisor có `dms.outlet.view` và scope REGION chỉ được xem outlet thuộc region được giao; không được truy cập outlet ở region khác bằng cách sửa ID trên URL.

### 13.5. User Groups & Organization

- Tạo nhóm người dùng theo phòng ban, dự án, khu vực hoặc nhóm vận hành.
- Thêm/xóa thành viên; hỗ trợ nhóm động theo điều kiện nếu cần.
- Gán role cho group chỉ khi doanh nghiệp chấp nhận cơ chế role inheritance; cần hiển thị rõ quyền kế thừa.
- Quản lý sơ đồ tổ chức, vị trí công việc, người quản lý trực tiếp và đơn vị trực thuộc.
- Khi chuyển phòng ban hoặc khu vực, hệ thống cần đánh giá lại scope và role liên quan; không tự động giữ scope cũ nếu không còn hợp lệ.

### 13.6. Approval Delegation – Ủy quyền phê duyệt

- Người có thẩm quyền ủy quyền cho người thay thế trong một khoảng thời gian.
- Giới hạn theo loại nghiệp vụ, module, hạn mức, tenant và scope.
- Cấu hình ngày bắt đầu, ngày kết thúc, lý do và trạng thái.
- Người nhận ủy quyền chỉ được phê duyệt trong phạm vi được giao, không được tự ủy quyền tiếp nếu policy không cho phép.
- Lưu lại người phê duyệt thực tế, người ủy quyền và căn cứ ủy quyền trong audit trail.

### 13.7. Security, Session & Audit

- Xem session đang hoạt động, thiết bị, IP, thời gian đăng nhập và lần hoạt động cuối.
- Thu hồi session đơn lẻ hoặc toàn bộ session.
- Theo dõi login success/failure, password reset, MFA event, account lockout và thay đổi thông tin bảo mật.
- Audit mọi thao tác tạo/sửa/xóa/khóa user, gán role, thu hồi role, thay đổi scope, permission, policy và cấu hình hệ thống.
- Audit record cần có actor, tenant, action, resource type/id, timestamp, source IP/device nếu có, kết quả, lý do và before/after snapshot phù hợp.
- Audit log chỉ đọc đối với người kiểm toán; không cho admin thông thường sửa hoặc xóa log.

## 14. Trade Marketing Management

### 14.1. Trade Marketing Dashboard

**Mục tiêu:** cung cấp bức tranh tổng thể về hoạt động trade marketing và hiệu quả đầu tư tại thị trường.

**KPI tham khảo:** tổng ngân sách, ngân sách đã sử dụng, ngân sách còn lại, số campaign đang chạy, tỷ lệ hoàn thành, số outlet tham gia, compliance rate, doanh số uplift, ROI và chi phí trên mỗi outlet. KPI phải có định nghĩa, nguồn dữ liệu, kỳ tính và quy tắc loại trừ rõ ràng.

**Chức năng:** lọc theo thời gian, brand, product category, campaign, region, distributor và channel; drill-down từ KPI xuống campaign/outlet; so sánh actual với target và kỳ trước; export theo quyền.

### 14.2. Campaign Management – Quản lý chiến dịch

- Tạo campaign với mã, tên, mục tiêu, brand, sản phẩm, kênh bán, khu vực, thời gian, ngân sách và người phụ trách.
- Xây dựng kế hoạch theo phase, khu vực, distributor hoặc nhóm outlet.
- Đính kèm brief, artwork, guideline, hợp đồng và tài liệu triển khai.
- Thiết lập KPI mục tiêu, đối tượng áp dụng và điều kiện tham gia.
- Gửi campaign qua luồng review/approve trước khi publish.
- Theo dõi trạng thái Draft → Submitted → Under Review → Approved/Rejected → Scheduled → Active → Completed/Cancelled.
- Theo dõi tiến độ triển khai, cập nhật actual, ghi nhận issue và yêu cầu điều chỉnh.
- Lưu lịch sử phiên bản khi thay đổi ngân sách, thời gian hoặc phạm vi campaign.

**Quy tắc:** campaign đã phát sinh giao dịch hoặc claim không được xóa cứng; thay đổi nội dung trọng yếu sau khi duyệt phải tạo revision hoặc gửi duyệt lại.

### 14.3. Promotion Management – Quản lý khuyến mãi

- Khai báo chương trình khuyến mãi theo sản phẩm, nhóm sản phẩm, khách hàng, outlet, channel hoặc khu vực.
- Hỗ trợ các cơ chế: giảm giá phần trăm/số tiền, mua X tặng Y, combo/bundle, rebate, voucher, chiết khấu theo sản lượng và quà tặng.
- Cấu hình thời gian hiệu lực, số lượng giới hạn, ngân sách, điều kiện đơn hàng và khả năng cộng dồn.
- Kiểm tra trùng lặp hoặc xung đột promotion theo cùng sản phẩm/kênh/thời gian.
- Mô phỏng giá sau khuyến mãi và chi phí dự kiến trước khi gửi duyệt.
- Theo dõi lượt sử dụng, doanh số, chi phí khuyến mãi, mức độ đạt mục tiêu và ngân sách còn lại.
- Đối soát promotion với đơn hàng, POS và claim để tránh tính trùng.

### 14.4. Budget Management – Quản lý ngân sách

- Lập ngân sách theo năm/quý/tháng, brand, campaign, channel, region và cost category.
- Phân bổ ngân sách từ cấp tổng xuống cấp campaign/địa bàn.
- Theo dõi Planned, Committed, Actual, Accrued và Available Budget.
- Ghi nhận yêu cầu tăng/giảm/chuyển ngân sách và gửi duyệt.
- Cảnh báo vượt ngân sách hoặc tỷ lệ sử dụng bất thường.
- Đối chiếu chi phí từ claim, POSM, agency invoice và dữ liệu tài chính.

**Công thức tham khảo:** Available Budget = Approved Budget - Committed Amount - Actual Amount, tùy chính sách kế toán. Cần định nghĩa rõ committed và actual để không trừ hai lần.

### 14.5. POSM Management

- Quản lý danh mục POSM: mã, tên, loại, kích thước, chất liệu, hình ảnh, đơn vị tính và chi phí chuẩn.
- Lập kế hoạch POSM theo campaign, outlet, region và thời gian.
- Tạo yêu cầu cấp phát, điều chuyển, thu hồi hoặc thay thế POSM.
- Theo dõi số lượng yêu cầu, đã duyệt, đã giao, đã lắp đặt, hư hỏng và tồn.
- Ghi nhận ảnh trước/sau lắp đặt, GPS, timestamp và người thực hiện khi có retail execution.
- Quản lý nhà cung cấp, đơn giá, SLA và chứng từ liên quan.
- Đối chiếu POSM đã cấp với POSM thực tế tại outlet.

### 14.6. Planogram & Merchandising

- Quản lý planogram theo channel, store format, diện tích, category và phiên bản.
- Khai báo vị trí kệ, tầng kệ, facing, SKU và số lượng trưng bày mục tiêu.
- Gán planogram cho danh sách outlet hoặc nhóm cửa hàng.
- Nhân viên thị trường chụp ảnh kệ và checklist để xác nhận thực thi.
- So sánh thực tế với planogram: đúng SKU, facing, vị trí, share of shelf và tình trạng thiếu hàng.
- Tính compliance score theo trọng số cấu hình.
- Tạo corrective action khi không đạt chuẩn và theo dõi đến khi hoàn thành.

### 14.7. Retail Execution & Field Audit

- Tạo checklist theo campaign, loại outlet, channel và loại hoạt động.
- Giao nhiệm vụ cho merchandiser/sales rep theo lịch hoặc khu vực.
- Check-in/check-out có timestamp và GPS theo chính sách quyền riêng tư của doanh nghiệp.
- Thu thập ảnh, câu trả lời, số liệu trưng bày, giá bán, tồn kho và ghi chú.
- Hỗ trợ offline capture và đồng bộ khi có mạng; xử lý xung đột dữ liệu khi đồng bộ.
- Chấm điểm tuân thủ, phát hiện thiếu bằng chứng và đánh dấu nhiệm vụ cần kiểm tra lại.
- Quản lý issue/corrective action, người phụ trách, deadline và trạng thái xử lý.

### 14.8. Claims & Reimbursement

- Tạo claim cho chi phí campaign, promotion, POSM hoặc hoạt động tại outlet.
- Nhập loại chi phí, số tiền, outlet/campaign liên quan, thời gian và chứng từ.
- Kiểm tra trùng claim, hạn mức, ngân sách và tính đầy đủ của hồ sơ.
- Luồng Submit → Validate → Review → Approve/Reject → Pay/Close.
- Hỗ trợ trả lại yêu cầu để bổ sung chứng từ và ghi nhận lý do từ chối.
- Đối chiếu claim với hóa đơn, hợp đồng, đơn hàng hoặc dữ liệu thực thi.

## 15. DMS – Distributor Management System

### 15.1. Distributor Master

- Tạo và quản lý hồ sơ nhà phân phối: mã, tên pháp lý, mã số thuế, địa chỉ, người liên hệ, khu vực, channel và trạng thái.
- Quản lý hợp đồng, thời hạn, điều khoản thương mại, hạn mức công nợ và tài liệu pháp lý.
- Gán territory, warehouse, outlet và sales team cho distributor.
- Theo dõi hiệu quả nhà phân phối: sell-in, sell-out, tồn kho, độ phủ, công nợ và mức đạt target.
- Hỗ trợ onboarding, đánh giá, tạm ngưng và chấm dứt hợp tác.

### 15.2. Outlet / Customer Management

- Quản lý điểm bán/khách hàng: outlet code, tên, loại hình, địa chỉ, GPS, channel, phân hạng, người liên hệ và trạng thái.
- Gán outlet cho distributor, sales representative, territory và tuyến bán hàng.
- Quản lý thông tin cửa hàng, giờ hoạt động, hình ảnh, giấy phép và lịch sử giao dịch.
- Hỗ trợ outlet onboarding, xác minh, phê duyệt và cập nhật thông tin.
- Phát hiện outlet trùng dựa trên mã, số điện thoại, địa chỉ hoặc vị trí; cho phép quy trình merge có kiểm soát.
- Xem lịch sử đơn hàng, viếng thăm, công nợ, trả hàng và chương trình khuyến mãi.

### 15.3. Sales Force Management

- Quản lý hồ sơ sales rep, supervisor, team, khu vực và trạng thái làm việc.
- Phân công outlet, route, target và lịch viếng thăm.
- Theo dõi hiệu suất: số visit, productive visit, số đơn hàng, doanh số, độ phủ và tỷ lệ hoàn thành KPI.
- Quản lý thiết bị/phiên đăng nhập nếu cần kiểm soát truy cập mobile.
- Cho phép supervisor điều chỉnh phân công trong scope được cấp và lưu lịch sử thay đổi.

### 15.4. Territory & Route Planning

- Khai báo vùng bán hàng theo region/area/distributor.
- Gán outlet vào territory và route.
- Tạo lịch viếng thăm theo ngày/tuần, tần suất, thứ tự ưu tiên và thời lượng dự kiến.
- Hỗ trợ tối ưu tuyến dựa trên vị trí, giờ hoạt động, thời gian di chuyển và năng lực nhân viên.
- Cho phép supervisor điều chỉnh tuyến thủ công.
- Phát hiện outlet chưa được phân công, route quá tải hoặc lịch trùng.
- Theo dõi planned route so với actual route; chỉ thu thập vị trí theo chính sách và thông báo phù hợp.

### 15.5. Visit Management

- Sales rep xem danh sách outlet cần viếng thăm trong ngày.
- Check-in/check-out; ghi nhận GPS và thời gian theo policy.
- Ghi nhận kết quả visit: gặp khách hàng, không gặp, outlet đóng cửa, không có nhu cầu hoặc lý do khác.
- Thực hiện checklist: tồn kho, giá, trưng bày, đối thủ, chương trình khuyến mãi và hình ảnh.
- Tạo đơn hàng ngay trong visit nếu có nhu cầu.
- Ghi nhận follow-up task và lịch hẹn tiếp theo.
- Supervisor xem visit compliance, visit productivity và các trường hợp bất thường.

### 15.6. DMS Sales Order

- Tạo đơn bán hàng từ outlet, visit hoặc thao tác thủ công.
- Chọn SKU, quantity, UOM, warehouse, giá, discount, promotion và ngày giao dự kiến.
- Kiểm tra assortment, customer eligibility, credit limit, tồn khả dụng và giá hiệu lực.
- Tính subtotal, discount, tax, phí và total theo price policy.
- Lưu nháp, submit, sửa trước khi xác nhận, hủy theo điều kiện và theo dõi trạng thái.
- Đồng bộ đơn sang OMS/ERP theo integration contract; lưu external reference và trạng thái đồng bộ.
- Chống tạo trùng khi client retry bằng idempotency key.

### 15.7. Sell-in / Sell-out

- Sell-in: ghi nhận hàng bán từ công ty tới distributor.
- Sell-out: ghi nhận hàng distributor bán ra outlet hoặc dữ liệu POS được thu thập.
- Import file theo template, validate mã hàng, ngày, outlet, quantity và đơn vị tính.
- Theo dõi nguồn dữ liệu, thời điểm nhận, kỳ dữ liệu và trạng thái xác minh.
- Đối chiếu sell-in, sell-out và tồn kho để phát hiện chênh lệch hoặc dữ liệu bất thường.
- Không cộng gộp dữ liệu trùng; cần khóa nghiệp vụ theo nguồn, chứng từ và kỳ dữ liệu.

### 15.8. Distributor Inventory

- Xem tồn theo distributor, warehouse, SKU, lot/batch và expiry date nếu có.
- Ghi nhận tồn đầu kỳ, nhập, xuất, điều chỉnh, chuyển kho và tồn cuối kỳ.
- Cảnh báo out-of-stock, low-stock, overstock và hàng gần hết hạn.
- Theo dõi inventory aging và days of inventory.
- Đối chiếu tồn kho báo cáo với giao dịch sell-in/sell-out.

### 15.9. Target & Incentive

- Thiết lập target theo sales rep, outlet, distributor, SKU, category, territory và kỳ.
- Phân bổ target từ cấp tổng xuống cấp dưới; theo dõi target version.
- Tính actual từ nguồn giao dịch đã xác định và có trạng thái hợp lệ.
- Tính achievement rate, gap và forecast.
- Quản lý chính sách thưởng/commission theo điều kiện, bậc doanh số và kỳ tính.
- Cho phép mô phỏng trước khi publish; lưu snapshot kết quả đã chốt.

### 15.10. Credit & Returns

- Quản lý hạn mức tín dụng, dư nợ, công nợ quá hạn và lịch sử thanh toán.
- Cảnh báo hoặc chặn đơn hàng khi vượt hạn mức theo policy.
- Tạo yêu cầu trả hàng với lý do, SKU, số lượng, ảnh và chứng từ.
- Review/approve return, xác nhận nhận hàng, kiểm tra chất lượng và cập nhật tồn.
- Phân loại hoàn tiền, credit note, đổi hàng hoặc từ chối.
- Lưu liên kết tới đơn gốc và audit mọi điều chỉnh công nợ.

## 16. OMS – Order Management System

### 16.1. Order Intake

- Nhận đơn từ DMS, e-commerce, marketplace, POS, customer service hoặc API đối tác.
- Chuẩn hóa dữ liệu đầu vào về customer, address, SKU, quantity, price, promotion và payment.
- Validate customer, sản phẩm, địa chỉ, giá, điều kiện bán và dữ liệu bắt buộc.
- Phát hiện đơn trùng qua external order ID/idempotency key.
- Ghi nhận nguồn đơn, channel, thời gian nhận và payload tham chiếu để truy vết.

### 16.2. Order Lifecycle

- Quản lý trạng thái đơn hàng thống nhất, ví dụ: Draft, Submitted, Confirmed, On Hold, Allocated, Processing, Partially Fulfilled, Fulfilled, Shipped, Delivered, Cancelled, Returned, Closed.
- Mỗi transition có điều kiện, actor được phép, side effect và audit event.
- Không cho phép chuyển trạng thái tùy ý bằng cách gọi API trực tiếp.
- Hỗ trợ đơn một phần, giao nhiều đợt, backorder và split shipment nếu nghiệp vụ cần.
- Lưu lịch sử trạng thái, lý do hold/cancel và người thao tác.

### 16.3. Pricing & Promotion Validation

- Xác định price list theo customer, channel, region, thời gian và currency.
- Tính giá, discount, tax, phí vận chuyển và tổng tiền ở backend.
- Validate promotion eligibility và stacking rule.
- Lưu price snapshot tại thời điểm xác nhận đơn để tránh thay đổi giá master làm thay đổi đơn cũ.
- Quy định rõ làm tròn, thuế, currency và thời điểm áp dụng tỷ giá.

### 16.4. Inventory Availability & Allocation

- Kiểm tra tồn khả dụng theo warehouse, SKU và thời điểm.
- Phân biệt on-hand, reserved, allocated, damaged, blocked và available-to-promise.
- Allocation theo rule: gần khách hàng, ưu tiên kho, FIFO/FEFO, chi phí hoặc SLA.
- Hỗ trợ partial allocation, split order, backorder và reallocation.
- Reservation có thời hạn; tự giải phóng khi đơn hết hạn/hủy theo policy.
- Tránh oversell bằng transaction, locking hoặc cơ chế reservation nhất quán.

### 16.5. Fulfillment, Picking & Packing

- Tạo fulfillment task từ đơn đã allocation.
- Gom đơn theo warehouse, wave, zone hoặc shipping method.
- Picker nhận nhiệm vụ, scan SKU/location, xác nhận quantity và báo thiếu/hỏng.
- Packer kiểm tra hàng, đóng gói, chọn carton/package, cân đo và in label.
- Ghi nhận serial/lot/expiry khi sản phẩm yêu cầu traceability.
- Hỗ trợ short pick, substitution hoặc exception theo quyền và policy.
- Lưu packing details và liên kết package với order lines.

### 16.6. Shipping & Delivery

- Chọn carrier, dịch vụ, phí, SLA và thời gian giao dự kiến.
- Tạo shipment, tracking number, shipping label và manifest.
- Gửi thông tin cho carrier qua API/webhook hoặc thao tác thủ công.
- Nhận tracking events: picked up, in transit, out for delivery, delivered, failed, returned.
- Quản lý proof of delivery, chữ ký, ảnh và lý do giao thất bại.
- Hỗ trợ giao nhiều kiện, nhiều lần hoặc nhiều địa chỉ nếu nghiệp vụ cho phép.

### 16.7. Cancellation, Return & Refund

- Kiểm tra điều kiện hủy theo trạng thái fulfillment và payment.
- Cho phép hủy toàn bộ hoặc một phần order line.
- Tạo return request, kiểm tra điều kiện trả, nhận hàng và phân loại tình trạng.
- Tạo refund hoặc credit theo payment method và policy.
- Đồng bộ điều chỉnh tồn kho, doanh thu và công nợ với hệ thống liên quan.
- Mọi thao tác hoàn tiền cần permission và approval threshold phù hợp.

### 16.8. Order Exception & Customer Service

- Hàng đợi exception cho đơn thiếu hàng, sai giá, lỗi thanh toán, địa chỉ không hợp lệ, carrier failure và integration failure.
- Gán case cho nhân viên, đặt SLA, mức ưu tiên và deadline.
- Ghi chú nội bộ, trao đổi với khách hàng và lưu lịch sử xử lý.
- Cho phép retry/reprocess có kiểm soát; tránh chạy lặp side effect.
- Dashboard theo exception type, aging, resolution time và SLA breach.

## 17. Retail & POS

### 17.1. Store Management

- Quản lý cửa hàng, mã cửa hàng, địa chỉ, GPS, loại cửa hàng, giờ hoạt động, khu vực, manager và trạng thái.
- Gán terminal, warehouse/store stock location, price list và assortment.
- Theo dõi doanh số, tồn kho, giao dịch, nhân sự và tình trạng thiết bị.

### 17.2. Product Catalog & Store Pricing

- Quản lý category, brand, SKU, barcode, UOM, hình ảnh, thuộc tính và trạng thái bán.
- Quản lý assortment theo store/channel/region.
- Quản lý giá bán theo store, thời gian, channel và promotion.
- Có lịch sử hiệu lực giá; không ghi đè làm mất giá lịch sử.
- Đồng bộ danh mục và giá tới POS theo version/sync status.

### 17.3. POS Transaction

- Mở/đóng ca và quản lý cash register.
- Quét barcode hoặc tìm SKU; thêm/xóa item, thay đổi quantity theo permission.
- Áp dụng promotion, voucher, loyalty và discount theo policy.
- Hỗ trợ cash/card/transfer/online payment và split payment nếu cần.
- In hoặc gửi hóa đơn điện tử/receipt theo tích hợp.
- Xử lý void, refund, exchange và transaction correction với lý do và approval.
- Hỗ trợ offline mode nếu cần: lưu giao dịch cục bộ, đánh số/idempotency, đồng bộ khi online và xử lý xung đột.

### 17.4. Store Inventory

- Theo dõi tồn theo store, SKU, lot và serial nếu áp dụng.
- Nhận hàng, điều chuyển, điều chỉnh, kiểm kê và xử lý shrinkage.
- Cảnh báo tồn thấp, tồn âm, chênh lệch kiểm kê và hàng gần hết hạn.
- Đối chiếu tồn với POS transaction và OMS fulfillment.

### 17.5. Loyalty & Customer Service

- Quản lý hồ sơ thành viên, điểm, tier, voucher và lịch sử sử dụng.
- Cấu hình earn/burn rule, expiry và điều kiện chương trình.
- Ghi nhận khiếu nại, yêu cầu đổi trả, thông tin liên hệ và lịch sử xử lý.
- Bảo vệ dữ liệu cá nhân; giới hạn truy cập/export theo vai trò và mục đích.

## 18. Warehouse Management

### 18.1. Warehouse & Location Master

- Quản lý warehouse, zone, aisle, rack, bin và capacity.
- Thiết lập loại location: receiving, storage, picking, packing, staging, quarantine và damaged.
- Gán SKU/handling rule vào location khi cần.

### 18.2. Inbound & Goods Receipt

- Nhận ASN/PO hoặc phiếu nhập từ hệ thống nguồn.
- Scan chứng từ, SKU, quantity, lot, serial và expiry.
- Ghi nhận shortage, overage, damage và discrepancy.
- QC/quality inspection trước khi đưa hàng vào available stock.
- Put-away task đề xuất vị trí lưu kho dựa trên rule.

### 18.3. Outbound & Picking

- Nhận outbound request từ OMS/DMS.
- Tạo picking wave/task theo priority, route, zone hoặc carrier cutoff.
- Hỗ trợ pick-by-order, batch picking hoặc zone picking.
- Scan xác nhận location/SKU/quantity.
- Quản lý short pick, substitute, damaged item và task reassignment.

### 18.4. Inventory Control

- Stock adjustment có reason code và approval threshold.
- Stock transfer giữa location/warehouse.
- Cycle count và full stocktake.
- Quản lý lot, batch, serial, expiry, FIFO/FEFO.
- Theo dõi stock ledger bất biến hoặc có cơ chế reversal thay vì sửa lịch sử giao dịch.
- Đối chiếu on-hand với reserved/allocated và transaction ledger.

## 19. AI Platform – AI-native Capabilities

### 19.1. AI Assistant & Conversational Interface

- Cung cấp giao diện hỏi đáp theo ngữ cảnh nghiệp vụ: sales, inventory, campaign, order, finance hoặc vận hành.
- Hiểu câu hỏi tự nhiên và chuyển thành truy vấn hoặc workflow có kiểm soát.
- Trả lời kèm nguồn dữ liệu, thời điểm cập nhật, bộ lọc và định nghĩa KPI.
- Hỏi lại khi thiếu điều kiện quan trọng; không tự suy diễn số liệu không có.
- Phân biệt dữ liệu thực tế, dự báo, giả định và khuyến nghị.
- Lưu conversation theo policy; hỗ trợ feedback và đánh giá câu trả lời.

### 19.2. Knowledge Base & RAG

- Nạp tài liệu: PDF, DOCX, XLSX, CSV, HTML, hướng dẫn nội bộ và policy.
- Quản lý collection, metadata, version, owner, tenant, department và ACL.
- Pipeline ingest: upload → parse → clean → chunk → embed → index → evaluate → publish.
- Tìm kiếm hybrid (keyword + vector) và reranking nếu cần.
- Lọc retrieval theo tenant và quyền truy cập tài liệu của user.
- Trả lời có citation tới tài liệu/đoạn nguồn; hiển thị cảnh báo khi nguồn cũ hoặc mâu thuẫn.
- Re-index khi tài liệu thay đổi; vô hiệu hóa chunk khi tài liệu bị thu hồi.

**Quy tắc quan trọng:** đưa tài liệu vào Knowledge Base/RAG không đồng nghĩa với fine-tuning model. RAG truy xuất nội dung khi trả lời; fine-tuning thay đổi hành vi/weights của model qua quy trình huấn luyện riêng.

### 19.3. AI Agent Management

- Tạo agent theo nhiệm vụ: Sales Analyst, Trade Marketing Analyst, Inventory Assistant, Order Support, Procurement Analyst.
- Khai báo system instruction, model provider, model, temperature/limits, knowledge base và tool allowlist.
- Khai báo quyền của agent và quyền tối đa agent có thể sử dụng thay mặt user.
- Thiết lập trạng thái Draft, Testing, Published, Disabled.
- Version prompt/config; hỗ trợ rollback.
- Gán agent theo tenant, role, department hoặc nhóm user.
- Theo dõi execution, latency, token, chi phí, tool calls và lỗi.

### 19.4. Tool & Workflow Execution

- Quản lý tool được phép gọi: search data, create draft, calculate KPI, query order, create task hoặc gửi notification.
- Mỗi tool có schema input/output, permission yêu cầu, timeout, rate limit và side-effect classification.
- Tool đọc dữ liệu cần kiểm tra quyền xem; tool ghi dữ liệu cần kiểm tra quyền tạo/sửa và có thể yêu cầu xác nhận.
- Hành động nhạy cảm như approve, refund, delete, change role hoặc transfer money không được tự thực hiện chỉ dựa trên câu lệnh hội thoại; phải tuân thủ approval workflow.
- Lưu tool call, input đã mask dữ liệu nhạy cảm, output, actor, agent và correlation ID.
- Hỗ trợ human-in-the-loop: AI đề xuất → user review → user xác nhận → hệ thống thực thi.

### 19.5. AI Analytics & Forecasting

- Phân tích sales trend, sell-in/sell-out, demand, stock risk, campaign ROI và outlet performance.
- Dự báo demand theo SKU, region, channel, distributor và thời gian.
- Phát hiện anomaly: doanh số bất thường, tồn kho lệch, đơn hàng tăng/giảm đột biến hoặc dữ liệu thiếu.
- Giải thích yếu tố ảnh hưởng và độ tin cậy; không chỉ trả một con số dự báo.
- Hiển thị actual vs forecast, confidence interval và model version.
- Cho phép người dùng feedback kết quả để đánh giá chất lượng.

### 19.6. Model Provider & Cost Management

- Quản lý nhiều provider/model theo cấu hình và chính sách doanh nghiệp.
- Lưu credential trong secret manager; không hiển thị API key dạng plaintext.
- Cấu hình fallback, timeout, retry, rate limit và provider health.
- Theo dõi token input/output, request count, latency, error rate và cost theo tenant/agent/user.
- Thiết lập monthly budget, quota, alert và hard/soft limit.
- Không gửi dữ liệu nhạy cảm tới provider nếu chưa được policy cho phép; hỗ trợ masking/redaction.

### 19.7. AI Evaluation & Guardrails

- Xây dựng test dataset cho các câu hỏi nghiệp vụ quan trọng.
- Đánh giá groundedness, correctness, citation quality, retrieval recall, refusal behavior và latency.
- Test regression trước khi publish prompt/model/knowledge base version.
- Chặn prompt injection, data exfiltration, unauthorized tool use và cross-tenant retrieval.
- Có fallback khi không đủ dữ liệu: nói rõ không đủ căn cứ, yêu cầu bổ sung hoặc chuyển chuyên viên.
- Lưu feedback, incident và kết quả đánh giá theo version.

## 20. BI & Analytics

### 20.1. Dashboard Builder

- Tạo dashboard từ widget: KPI card, table, bar/line/pie chart, map, funnel và trend.
- Chọn dataset, dimension, measure, filter, date range và grouping.
- Lưu dashboard cá nhân hoặc chia sẻ theo role/group.
- Drill-down và cross-filter giữa widget nếu được hỗ trợ.
- Kiểm soát quyền trên dashboard và cả dataset nguồn; dashboard không được làm lộ dữ liệu vượt scope.

### 20.2. Report Management

- Tạo report chuẩn và report tùy chỉnh.
- Lọc theo tenant, organization, region, distributor, store, SKU và thời gian.
- Export CSV/XLSX/PDF theo permission và giới hạn dữ liệu.
- Lập lịch gửi report qua email hoặc notification.
- Ghi nhận người tạo, phiên bản, thời điểm chạy, bộ lọc và trạng thái export.

### 20.3. KPI & Metric Definition

- Quản lý tên KPI, business definition, formula, unit, source dataset, owner và refresh frequency.
- Phân biệt metric additive/non-additive và grain dữ liệu.
- Quản lý version khi công thức KPI thay đổi.
- Mỗi báo cáo cần thể hiện thời điểm dữ liệu cập nhật và timezone.
- Tránh để cùng một KPI có công thức khác nhau giữa dashboard và AI assistant.

## 21. Integration & Platform Services

### 21.1. API Management

- Quản lý API client/service account, credential, scope, rate limit và expiry.
- Hỗ trợ version API, idempotency, pagination, filtering và chuẩn error response.
- Phân quyền theo service account; không dùng tài khoản cá nhân cho integration.
- Theo dõi request, latency, error, quota và caller identity.

### 21.2. Webhook & Event Management

- Đăng ký event theo topic và endpoint.
- Ký payload, retry có backoff, lưu delivery attempt và dead-letter queue.
- Hỗ trợ replay event có kiểm soát.
- Định nghĩa event schema/version và correlation ID.
- Không gửi event chứa dữ liệu nhạy cảm nếu subscriber không có quyền.

### 21.3. Data Synchronization

- Quản lý mapping giữa hệ thống nội bộ và ERP/POS/e-commerce/carrier/partner.
- Theo dõi job, batch, record count, success/failure và lỗi từng record.
- Hỗ trợ retry record lỗi, reconciliation và cảnh báo đồng bộ chậm.
- Định nghĩa source of truth cho từng entity để tránh ghi đè dữ liệu sai chiều.

### 21.4. Notification & File Management

- Quản lý template email, in-app, push và SMS nếu tích hợp.
- Cấu hình recipient, trigger, retry và notification preference.
- File có metadata, owner, tenant, classification, retention và access control.
- Download file phải kiểm tra quyền tại thời điểm tải; URL tạm thời cần expiry.

### 21.5. System Configuration & Feature Flags

- Cấu hình timezone, currency, locale, tax, numbering, business calendar và master policy.
- Feature flag theo tenant/module/role hoặc rollout percentage.
- License/entitlement xác định module và giới hạn sử dụng tenant.
- Thay đổi cấu hình nhạy cảm phải audit và có thể yêu cầu approval.

## 22. Các luồng liên module quan trọng

### 22.1. Trade Campaign → DMS → Retail Execution → BI

1. Trade Marketing tạo campaign và xác định sản phẩm, ngân sách, thời gian, khu vực, outlet mục tiêu.
2. Người có thẩm quyền review và approve campaign.
3. DMS phân phối danh sách outlet/nhiệm vụ tới sales rep hoặc merchandiser.
4. Nhân viên thực hiện visit, checklist, chụp ảnh và ghi nhận kết quả.
5. Hệ thống ghi nhận compliance, claim và dữ liệu sell-out liên quan.
6. BI tổng hợp actual, spend, uplift và ROI theo định nghĩa KPI.
7. AI có thể giải thích hiệu quả hoặc phát hiện khu vực triển khai kém, nhưng chỉ dựa trên dữ liệu được phép truy cập.

### 22.2. DMS Order → OMS → Warehouse → Delivery

1. Sales rep tạo đơn từ outlet trong DMS.
2. DMS validate customer, price, promotion, credit và dữ liệu đơn.
3. Đơn được chuyển OMS qua API/event có idempotency.
4. OMS xác nhận, kiểm tra tồn và allocation.
5. Warehouse nhận picking task, scan hàng và packing.
6. OMS tạo shipment, carrier nhận yêu cầu giao.
7. Carrier gửi tracking event; OMS cập nhật trạng thái.
8. DMS/Customer Service nhận trạng thái và hiển thị cho người dùng phù hợp.
9. Nếu giao thất bại/trả hàng, OMS tạo exception/return workflow và đồng bộ điều chỉnh liên quan.

### 22.3. AI hỏi dữ liệu nghiệp vụ

1. User đặt câu hỏi trong AI Assistant.
2. Backend xác định tenant, user identity, role, permission và data scope.
3. Agent chọn tool/dataset được phép; không tự tạo quyền.
4. Tool chạy truy vấn đã kiểm soát, áp dụng tenant/scope ở backend.
5. AI tổng hợp kết quả, nêu thời điểm dữ liệu và nguồn.
6. Nếu yêu cầu có side effect, AI tạo bản nháp hoặc yêu cầu user xác nhận/approval.
7. Ghi audit conversation/tool execution theo retention policy.

## 23. Yêu cầu dùng chung cho mọi module

### 23.1. Search, Filter & List

- Danh sách cần hỗ trợ server-side pagination, sorting và filtering.
- Filter có thể lưu thành view cá nhân hoặc shared view nếu được cấp quyền.
- Không tải toàn bộ dữ liệu lên frontend để lọc các tập dữ liệu lớn.
- Search phải áp dụng tenant và data scope ngay tại backend.

### 23.2. Workflow & Approval

- Trạng thái và transition phải được định nghĩa rõ theo nghiệp vụ.
- Cấu hình điều kiện phê duyệt theo amount, risk, department, region hoặc loại giao dịch.
- Không cho user tự phê duyệt giao dịch do chính mình tạo nếu separation of duties được bật.
- Hỗ trợ approve, reject, return for correction, delegate và escalation.
- Lưu snapshot dữ liệu tại thời điểm submit để reviewer biết nội dung đã được trình duyệt.

### 23.3. Audit & History

- Lưu created_by, created_at, updated_by, updated_at và version cho entity cần truy vết.
- Với giao dịch tài chính/kho/đơn hàng, ưu tiên ledger/event/reversal thay vì sửa lịch sử trực tiếp.
- Lưu reason code cho các thao tác hủy, điều chỉnh, override và phê duyệt ngoại lệ.

### 23.4. Import & Export

- Có template chính thức, version và hướng dẫn cột bắt buộc.
- Validate file trước khi import; hiển thị lỗi theo row/column.
- Hỗ trợ preview, dry-run và commit nếu dữ liệu có rủi ro cao.
- Import job phải có trạng thái, người thực hiện, file reference, tổng dòng, thành công/thất bại.
- Export phải kiểm tra quyền, scope, giới hạn dữ liệu và audit; file tạm có expiry.

### 23.5. Attachments & Evidence

- Hỗ trợ upload/download theo quyền; validate file type, size và malware scan nếu có.
- Metadata cần lưu tenant, entity reference, uploader, timestamp, classification và retention.
- Không dùng URL công khai lâu dài cho tài liệu nội bộ.

### 23.6. Mobile & Offline

- Mobile app cần hỗ trợ đồng bộ dữ liệu theo user scope và assignment.
- Dữ liệu offline cần giới hạn thời gian lưu, mã hóa local storage và xóa khi logout/revoke access theo khả năng nền tảng.
- Mọi thao tác offline phải có local ID/idempotency để chống tạo trùng khi sync.
- Xung đột phải có rule rõ ràng: server wins, client wins có điều kiện hoặc manual resolution; không âm thầm ghi đè.

## 24. Ma trận quyền nghiệp vụ – ví dụ

| Nhóm người dùng | Phạm vi dữ liệu | Quyền điển hình | Giới hạn quan trọng |
|---|---|---|---|
| Tenant Admin | Tenant | Quản lý user, role, cấu hình tenant | Không tự cấp System Super Admin |
| Trade Marketing Manager | Region/tenant được giao | Quản lý campaign, promotion, budget, approve theo hạn mức | Không xem region ngoài scope |
| Merchandiser | Outlet được giao | View task, check-in, checklist, upload evidence | Không tự duyệt claim của mình |
| Distributor Manager | Distributor | Quản lý sales team, outlet, order, inventory trong distributor | Không truy cập distributor khác |
| Sales Representative | Assigned outlets | Visit, tạo đơn, xem lịch sử outlet được giao | Không sửa master pricing hoặc role |
| OMS Operator | Tenant/warehouse scope | Xử lý order, exception, fulfillment | Refund/override cần quyền riêng |
| Picker/Packer | Assigned warehouse tasks | Pick, pack, scan, report shortage | Không thay đổi giá/khách hàng |
| Store Manager | Store | Quản lý nhân viên, ca, tồn và báo cáo store | Không xem dữ liệu store khác |
| Cashier | Assigned terminal/store | POS sale, payment, receipt | Void/refund theo hạn mức |
| BI Viewer | Dataset scope | Xem dashboard/report | Export có thể bị giới hạn |
| AI Agent Operator | Agent được giao | Chạy/test agent và xem execution | Không tự cấp tool permission cho agent |
| Auditor | Scope kiểm toán | Read audit/report | Không sửa dữ liệu hoặc audit log |

## 25. Data entities gợi ý theo domain

Đây là danh sách entity tham khảo để phân tích database; không yêu cầu tạo toàn bộ bảng nếu hệ thống đã có cấu trúc tương đương.

- **IAM:** users, user_profiles, tenants, organizations, departments, positions, roles, permissions, role_permissions, user_roles, user_scope_assignments, user_groups, user_group_members, invitations, sessions, approval_delegations, access_audit_logs.
- **Trade Marketing:** campaigns, campaign_products, campaign_outlets, campaign_phases, promotions, promotion_rules, budgets, budget_allocations, posm_items, posm_requests, planograms, planogram_items, merchandising_tasks, retail_audits, claims, claim_attachments.
- **DMS:** distributors, distributor_contracts, outlets, outlet_contacts, sales_teams, sales_reps, territories, routes, route_stops, visit_plans, visits, visit_checklists, dms_orders, dms_order_lines, sell_in_records, sell_out_records, distributor_inventory, sales_targets, incentives, credit_accounts, return_requests.
- **OMS:** orders, order_lines, order_status_history, order_allocations, inventory_reservations, fulfillment_orders, picking_waves, picking_tasks, packing_records, packages, shipments, shipment_events, delivery_proofs, returns, refunds, order_exceptions.
- **Retail/POS:** stores, terminals, cash_sessions, pos_transactions, pos_transaction_lines, payments, receipts, store_prices, assortments, stock_counts, stock_transfers, loyalty_accounts, loyalty_transactions, customer_cases.
- **Warehouse:** warehouses, warehouse_zones, warehouse_locations, inventory_balances, inventory_ledger, goods_receipts, goods_receipt_lines, goods_issues, stock_adjustments, stock_transfers, cycle_counts, lots, serial_numbers.
- **AI:** ai_providers, ai_models, ai_agents, agent_versions, prompts, tools, agent_tool_permissions, knowledge_bases, documents, document_chunks, embeddings/index references, conversations, messages, tool_executions, model_usage, evaluations, guardrail_events.
- **BI/Integration:** datasets, metrics, dashboards, dashboard_widgets, reports, report_runs, api_clients, webhooks, event_subscriptions, sync_jobs, sync_job_records, integration_logs, notification_templates, feature_flags.

## 26. Yêu cầu phi chức năng

- **Security:** tenant isolation, least privilege, encryption in transit/at rest, secret management, secure file access, rate limiting và chống abuse.
- **Performance:** index theo tenant và field lọc phổ biến; pagination; cache có invalidation; xử lý báo cáo nặng bằng async job.
- **Reliability:** retry có giới hạn, idempotency, dead-letter queue, health checks, backup/restore và disaster recovery.
- **Observability:** structured logs, metrics, tracing, correlation ID, alerting và dashboard vận hành.
- **Scalability:** tách workload online, reporting, AI inference và background processing khi tải tăng.
- **Data governance:** data classification, retention, masking, lineage và ownership.
- **Accessibility & UX:** responsive, keyboard navigation, trạng thái loading/empty/error rõ ràng, bulk operation có xác nhận và form validation nhất quán.
- **Localization:** timezone, locale, currency, date/number format và ngôn ngữ theo tenant/user.

## 27. Acceptance criteria tổng quát

1. User không thể đọc hoặc thao tác dữ liệu ngoài tenant, kể cả khi tự sửa ID trong URL/API.
2. User chỉ truy cập dữ liệu nằm trong scope được gán.
3. Permission được kiểm tra ở backend cho cả API, export, background job và AI tool.
4. Người tạo tài khoản không thể cấp role/scope vượt quyền delegating của mình.
5. Thu hồi role/scope có hiệu lực trong thời gian được quy định; cache/token không giữ quyền trái phép.
6. Tất cả thay đổi role, permission, scope và thao tác nhạy cảm có audit.
7. Workflow không cho phép bỏ qua transition hoặc approval bằng cách gọi API trực tiếp.
8. Giao dịch có idempotency khi retry từ mobile/integration.
9. Báo cáo và AI assistant dùng chung định nghĩa KPI và áp dụng data scope.
10. AI không được gọi tool vượt quyền user; hành động ghi dữ liệu phải có confirmation/approval phù hợp.
11. Import/export có validation, trạng thái job, giới hạn dữ liệu và audit.
12. Có automated tests cho permission, tenant isolation, scope, workflow và các tình huống từ chối truy cập.

## 28. Thứ tự triển khai đề xuất

### Phase 1 – Foundation & IAM

- Audit Authentication hiện tại và xác định entity/service/guard có thể tái sử dụng.
- Hoàn thiện tenant, organization và data model cho role/permission/scope.
- Xây Permission Catalog, Role Catalog và seed dữ liệu chuẩn.
- Xây User Management, Role Management, Permission Matrix và Scope Management.
- Hoàn thiện backend authorization guard/policy, audit và test tenant isolation.

### Phase 2 – Master Data & Platform Core

- Product/SKU, customer/outlet, distributor, store, warehouse, organization và territory.
- API/integration foundation, import/export, notification, file service.
- Chuẩn hóa workflow, status history, audit và event contract.

### Phase 3 – DMS & OMS Core

- Distributor/outlet/sales force/route/visit.
- DMS order và đồng bộ OMS.
- Order lifecycle, allocation, fulfillment, picking/packing/shipping.
- Inventory ledger, return và exception handling.

### Phase 4 – Trade Marketing & Retail

- Campaign, promotion, budget, POSM, planogram, retail execution và claim.
- Store/POS, store inventory, loyalty và customer service.
- Liên kết campaign execution với sell-out/order data.

### Phase 5 – BI & AI

- KPI catalog, datasets, dashboard và report.
- Knowledge Base/RAG với ACL.
- AI Assistant, agent/tool registry, cost tracking, evaluation và guardrails.
- Forecasting/anomaly detection sau khi chất lượng dữ liệu đạt yêu cầu.

### Phase 6 – Hardening & Rollout

- UAT theo từng role và data scope.
- Performance/load/security testing.
- Migration/reconciliation, monitoring, backup/restore và runbook.
- Pilot một tenant/region trước khi rollout diện rộng.

## 29. Lưu ý phạm vi và quyết định cần chốt trước khi phát triển

Các nội dung dưới đây cần Product Owner/BA xác nhận trước khi biến thành acceptance criteria cuối cùng:

- Doanh nghiệp có một hay nhiều tenant; tenant có nhiều legal entity/organization không.
- DMS có quản lý sell-in, sell-out, tồn distributor và công nợ đến mức nào.
- OMS có quản lý payment, carrier, split shipment, backorder và multi-warehouse không.
- POS cần online-only hay offline-first.
- Promotion engine dùng chung cho DMS, OMS và POS hay từng domain có rule riêng.
- Campaign ROI dùng doanh số uplift theo baseline nào và attribution window bao lâu.
- Approval matrix theo số tiền, loại giao dịch, region hay cấp quản lý.
- Data scope có cho phép user đồng thời thuộc nhiều organization/region/distributor không.
- AI được phép chỉ đọc hay được tạo draft/ghi dữ liệu; hành động nào cần human approval.
- Dữ liệu nào được gửi tới model provider bên ngoài; yêu cầu masking, residency và retention.
- KPI nào là nguồn chuẩn và hệ thống nào là source of truth cho từng master/transaction entity.

**Nguyên tắc cuối cùng:** không nên triển khai tất cả module cùng lúc. Hoàn thiện IAM và master data trước; sau đó triển khai luồng giao dịch DMS → OMS → Warehouse/Delivery; tiếp theo Trade Marketing/Retail; cuối cùng mở rộng BI và AI dựa trên dữ liệu đã được chuẩn hóa.
