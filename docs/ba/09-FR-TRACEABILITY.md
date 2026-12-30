# BRD-09 — Ma trận truy vết yêu cầu (FR Traceability)

| | |
|---|---|
| **Document** | BRD-TRC-001 |
| **Mục đích** | Map FR → Use Case → API → FE → Status để BA/PO/QA/Dev cùng baseline |

**Chú thích Status:** DONE · PARTIAL · API-ONLY · PLANNED · OUT

---

## 1. IAM

| FR | UC | API (tóm tắt) | FE | Status |
|----|----|----|----|--------|
| FR-IAM-001 Login | UC-IAM-01 | POST /auth/login | Auth+Portal login | DONE |
| FR-IAM-002 Refresh | UC-IAM-03 | POST /auth/refresh | Interceptor | DONE |
| FR-IAM-003 Logout | UC-IAM-02 | POST /auth/logout, logout-all | Có | DONE |
| FR-IAM-004 MFA | UC-IAM-04 | POST /auth/mfa/verify | — | API-ONLY |
| FR-IAM-010 List user | UC-IAM-07 | GET /users | /system/user | DONE |
| FR-IAM-011 Create user | UC-IAM-08 | POST /users | /system/user | DONE |
| FR-IAM-012 Invite | UC-IAM-09 | POST /users/invite | Có | DONE |
| FR-IAM-013 Update/status | UC-IAM-11 | PUT/PATCH users | Có | DONE |
| FR-IAM-014 Assign roles | UC-IAM-10 | PUT /users/{id}/roles | Có | DONE |
| FR-IAM-015 Unlock | UC-IAM-11 | POST …/unlock | Có | DONE |
| FR-IAM-016 Force PW | UC-IAM-12 | POST …/force-password-change | Có | DONE |
| FR-IAM-017 Reset PW | UC-IAM-13 | POST …/reset-password | Có | DONE |
| FR-IAM-018 Access context | UC-IAM-16 | GET …/me/access-context | App shell | DONE |
| FR-IAM-030 Role CRUD+clone | UC-IAM-14/15 | /roles, clone | /system/role | DONE |
| FR-IAM-031 Permission catalog | UC-IAM-14 | GET /permissions | /system/permission | DONE |
| FR-IAM-050 Tenant | UC-IAM-18 | /tenants/* | — | API-ONLY |
| FR-IAM-051 Sessions | UC-IAM-17 | /sessions | — | API-ONLY |
| FR-IAM-052 Scopes | UC-IAM-19 | access-control/scopes | — | API-ONLY |
| FR-IAM-053 Groups | UC-IAM-19 | /groups | — | API-ONLY |
| FR-IAM-054 Overrides | UC-IAM-19 | /overrides | — | API-ONLY |
| FR-IAM-055 Organizations | UC-IAM-19 | /organizations | — | API-ONLY |
| FR-IAM-056 Audit | UC-IAM-20 | audit-logs | /system/audit | DONE |

---

## 2. DMS

| FR | UC | API | FE | Status |
|----|----|----|----|--------|
| FR-DMS-001 List NPP | UC-DMS-01 | GET /dms/distributors | /dms/distributors | DONE |
| FR-DMS-002 Create NPP | UC-DMS-01 | POST /dms/distributors | Create drawer | DONE |
| FR-DMS-003 Update NPP | UC-DMS-01 | PATCH /dms/distributors/{id} | — | API-ONLY |
| FR-DMS-010 List outlet | UC-DMS-02 | GET /dms/outlets | /dms/outlets | DONE |
| FR-DMS-011 Create outlet | UC-DMS-02 | POST /dms/outlets | Create | DONE |
| FR-DMS-012 Update outlet | UC-DMS-02 | PATCH … | — | API-ONLY |
| FR-DMS-020 List route | UC-DMS-03 | GET /dms/routes | /dms/routes | DONE |
| FR-DMS-021 Create/update route | UC-DMS-03 | POST/PATCH | Create | PARTIAL |
| FR-DMS-022 Optimize route | — | — | — | PLANNED |
| FR-DMS-030 Create visit | UC-DMS-04 | POST /dms/visits | /dms/visits | DONE |
| FR-DMS-031 Check-in | UC-DMS-04 | POST …/check-in | — | API-ONLY |
| FR-DMS-032 Complete/cancel | UC-DMS-04 | complete/cancel | — | API-ONLY |
| FR-DMS-033 GPS/checklist | — | — | — | PLANNED |
| FR-DMS-040 Create field order | UC-DMS-05 | POST /dms/sales-orders | /dms/sales-orders | DONE |
| FR-DMS-041 Submit order | UC-DMS-05 | POST …/submit | — | API-ONLY |
| FR-DMS-042 Approve/cancel | UC-DMS-05 | approve/cancel | — | API-ONLY |
| FR-DMS-043 Complex pricing | — | — | — | PLANNED |
| FR-DMS-050 View inventory | UC-DMS-06 | GET /dms/inventory | /dms/inventory | DONE |
| FR-DMS-051 Adjust inventory | UC-DMS-06 | POST create/adjust | Create | PARTIAL |
| FR-DMS-060 Sell-in/out | UC-DMS-07 | /dms/sell-transactions | — | API-ONLY |
| FR-DMS-061 Targets | UC-DMS-08 | /dms/targets | — | API-ONLY |
| FR-DMS-062 Credit | UC-DMS-09 | /dms/credit | — | API-ONLY |
| FR-DMS-063 DMS returns | UC-DMS-10 | /dms/returns | — | API-ONLY |

---

## 3. OMS

| FR | UC | API | FE | Status |
|----|----|----|----|--------|
| FR-OMS-001 Create order | UC-OMS-01 | POST /oms/orders | /oms/orders | DONE |
| FR-OMS-002 List/detail | UC-OMS-01 | GET orders | List | DONE |
| FR-OMS-003 Edit lines | — | Domain editable states | — | PARTIAL |
| FR-OMS-010 Submit | UC-OMS-02 | POST …/submit | — | API-ONLY |
| FR-OMS-011 Confirm | UC-OMS-02 | POST …/confirm | — | API-ONLY |
| FR-OMS-012 Allocate | UC-OMS-03 | POST …/allocate | — | API-ONLY |
| FR-OMS-013 Hold | — | Domain | — | PARTIAL |
| FR-OMS-014 Cancel | UC-OMS-06 | POST …/cancel | — | API-ONLY |
| FR-OMS-020 Create fulfillment | UC-OMS-04 | POST /oms/fulfillments | — | API-ONLY |
| FR-OMS-021 Picking | UC-OMS-04 | start/complete-picking | — | API-ONLY |
| FR-OMS-022 Packing | UC-OMS-04 | start/complete-packing | — | API-ONLY |
| FR-OMS-030 Create shipment | UC-OMS-05 | POST /oms/shipments | /oms/shipments | DONE |
| FR-OMS-031 Delivery status | UC-OMS-05 | POST …/status | — | API-ONLY |
| FR-OMS-040 Create return | UC-OMS-07 | POST /oms/returns | — | API-ONLY |
| FR-OMS-041 Approve return | UC-OMS-07 | …/approve | — | API-ONLY |
| FR-OMS-042 Refund | UC-OMS-07 | …/refund | — | API-ONLY |
| FR-OMS-050 Create exception | UC-OMS-08 | POST /oms/exceptions | /oms/exceptions | DONE |
| FR-OMS-051 Resolve exception | UC-OMS-08 | …/resolve | — | API-ONLY |
| FR-OMS-060 OMS warehouses | UC-OMS-09 | GET/POST /oms/warehouses | /oms/warehouses | DONE |
| (Idempotency) | UC-OMS-10 | idempotencyKey on create | — | DONE |

---

## 4. Trade Marketing

| FR | UC | API | FE | Status |
|----|----|----|----|--------|
| FR-TM-001 Create campaign | UC-TM-01 | POST /tms/campaigns | /tms/campaigns | DONE |
| FR-TM-002 Lifecycle S/A/P | UC-TM-02 | submit/approve/publish | — | API-ONLY |
| FR-TM-003 Spend on claim | UC-TM-06 | approve claim | — | API-ONLY |
| FR-TM-010 Create promo | UC-TM-03 | POST /tms/promotions | /tms/promotions | DONE |
| FR-TM-011 Activate promo | UC-TM-03 | …/activate | — | API-ONLY |
| FR-TM-012 Apply to order | — | — | — | PLANNED |
| FR-TM-020 Budget | UC-TM-04 | GET/POST /tms/budgets | /tms/budgets | DONE |
| FR-TM-030 POSM | UC-TM-05 | /tms/posm | — | API-ONLY |
| FR-TM-040/041 Claims | UC-TM-06 | /tms/claims* | — | API-ONLY |
| FR-TM-050/051 Execution | UC-TM-07 | /tms/executions* | — | API-ONLY |
| FR-TM-052 Planogram AI | UC-TM-08 | — | — | PLANNED |

---

## 5. WMS

| FR | UC | API | FE | Status |
|----|----|----|----|--------|
| FR-WMS-001 Create WH | UC-WMS-01 | POST /wms/warehouses | /wms/warehouses | DONE |
| FR-WMS-002 List WH | UC-WMS-01 | GET /wms/warehouses | List | DONE |
| FR-WMS-010 Location | UC-WMS-02 | POST /wms/locations | — | API-ONLY |
| FR-WMS-020 View stock | UC-WMS-03 | GET /wms/stock | /wms/stock | DONE |
| FR-WMS-021 Upsert stock | UC-WMS-03 | POST /wms/stock | Drawer | DONE |
| FR-WMS-030 Create GR | UC-WMS-04 | POST /wms/goods-receipts | — | API-ONLY |
| FR-WMS-031 Confirm GR | UC-WMS-04 | …/confirm | — | API-ONLY |
| FR-WMS-040 Create transfer | UC-WMS-05 | POST /wms/transfers | — | API-ONLY |
| FR-WMS-041 Approve transfer | UC-WMS-05 | …/approve | — | API-ONLY |
| Cycle count / FEFO full | UC-WMS-06/07 | — | — | PLANNED |

---

## 6. NFR

| NFR | Mô tả | Status |
|-----|--------|--------|
| NFR-01 Security JWT | HS256 + base64 key | DONE core |
| NFR-02 Pagination | List API paged | DONE |
| NFR-03 Health | /health | DONE |
| NFR-04 Audit | IAM + partial portal | PARTIAL |
| NFR-05 UX shared | Base table/drawer | DONE |
| NFR-06 i18n | vi-VN default | PARTIAL |
| NFR-07 Token TTL local | 24h / 30d | DONE |
| NFR-08 Tenant isolation | Filter tid | DONE |
| NFR-09 Logging | Serilog | PARTIAL |
| NFR-10 Local deploy | Docker + process | DONE |

---

## 7. Coverage summary (PO view)

| Module | FR DONE | PARTIAL | API-ONLY | PLANNED |
|--------|---------|---------|----------|---------|
| IAM | Cao | Thấp | Tenant/scope UI | Delegation, bulk |
| DMS | Core 6 màn | Actions sâu | Commercial | GPS, incentive |
| OMS | Create/list + API E2E | FE workflow | Fulfill steps UI | Pricing, bridge |
| Trade | 3 màn FE | Approve UI | Claim/POSM/Exec | Promo on order |
| WMS | 2 màn FE | — | GR/Transfer UI | Cycle count |

### Ưu tiên backlog gợi ý (BA)

| Prio | Hạng mục | Lý do business |
|------|----------|----------------|
| P0 | FE nút OMS lifecycle (submit→deliver) | Ops không cần Postman |
| P0 | FE visit check-in/complete | Field force đóng loop |
| P1 | FE commercial credit/return | Kiểm soát công nợ |
| P1 | FE WMS GR/Transfer | Kho vận hành đủ |
| P1 | FE Trade approve/publish + claim | Kiểm soát ngân sách |
| P2 | Bridge DMS→OMS | Giảm double entry |
| P2 | Map OMS WH ↔ WMS site | Một master kho |
| P3 | AI / POS / BI | Vision phase |

---

## 8. Tài liệu nguồn

| Nguồn | Dùng cho |
|-------|----------|
| Codebase Auth + Portal 2026-12-30 | As-Is status |
| `enterprise-retail-ai-authorization-update.md` | Vision & permission model |
| `FEATURES.md` | API path chi tiết |
| BRD-01…08 | Mô tả nghiệp vụ |

---

**Ký xác nhận baseline (placeholder)**

| Role | Name | Date |
|------|------|------|
| PO | | |
| BA | | |
| QA Lead | | |
| Tech Lead | | |
