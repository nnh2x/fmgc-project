# BRD-05 — Trade Marketing

| | |
|---|---|
| **Document** | BRD-TM-001 |
| **Module** | Trade Marketing — FE label **Trade Marketing**, path `/tms/*`, API `/api/v1/tms` |
| **Priority** | P1 |

---

## 1. Mục tiêu nghiệp vụ

Hỗ trợ đội Trade Marketing:

- Lập và vận hành **chiến dịch** (campaign) theo ngân sách.
- Thiết kế **khuyến mãi** (promotion mechanism).
- Quản lý **ngân sách trade** theo kỳ / category.
- (API) **POSM**, **claim** chi phí, **retail execution** field audit.

**Không nhầm với:**
- **OMS** (đơn/giao hàng).
- **Transport TMS** (điều phối vận tải) — chỉ trùng chữ viết tắt path `/tms`.

---

## 2. Actors

| Actor | Việc chính |
|-------|------------|
| Trade Marketing Manager | Duyệt campaign, budget |
| Trade Executive | Soạn campaign/promo |
| Finance Trade | Ngân sách, claim |
| Merchandiser | Execution / POSM |
| Sales field (hỗ trợ) | Submit execution |

---

## 3. Use Cases

| UC | Tên | Status |
|----|-----|--------|
| UC-TM-01 | Tạo & list campaign | DONE FE |
| UC-TM-02 | Submit / Approve / Publish campaign | API DONE |
| UC-TM-03 | Tạo & kích hoạt promotion | PARTIAL FE |
| UC-TM-04 | Quản lý budget kỳ | DONE FE create/list |
| UC-TM-05 | POSM master | API-ONLY |
| UC-TM-06 | Claim chi phí trade | API-ONLY |
| UC-TM-07 | Retail execution task | API-ONLY |
| UC-TM-08 | Planogram compliance AI | PLANNED |

---

## 4. Functional Requirements

### 4.1. Campaign

#### FR-TM-001 — Tạo chiến dịch  
**Status:** DONE · FE `/tms/campaigns`

**Bắt buộc:** code, name, startDate, endDate, budget ≥ 0  
**Tùy chọn:** brand, objective, owner

**Business rules:**
- **BR-TM-01:** endDate ≥ startDate.
- **BR-TM-02:** budget ≥ 0.
- **BR-TM-03:** `(TenantId, Code)` unique.
- **BR-TM-04:** Spent không bao giờ > Budget (khi AddSpend).

#### FR-TM-002 — Vòng đời campaign  
**Status:** API DONE

```
Draft → Submitted → Approved → Active (Publish)
                 ↘ Rejected
Active → Completed / Cancelled (tương lai)
```

| Action | Permission gợi ý |
|--------|------------------|
| Create | `TRADE.CAMPAIGN.CREATE` |
| Submit | `TRADE.CAMPAIGN.SUBMIT` |
| Approve | `TRADE.CAMPAIGN.APPROVE` |
| Publish | `TRADE.CAMPAIGN.PUBLISH` |

#### FR-TM-003 — Ghi nhận chi tiêu campaign  
**Status:** DONE qua approve claim  
Khi claim được approve và gắn campaignId → `AddSpend(amount)`.

---

### 4.2. Promotion

#### FR-TM-010 — Tạo promotion  
**Status:** DONE FE  

**Bắt buộc:** code, name, mechanism, start/end  
**Tùy chọn:** value, campaignId  

Mechanism ví dụ: `PERCENT`, `AMOUNT`, `BXGY`, `COMBO`.

#### FR-TM-011 — Activate promotion  
**Status:** API DONE  
Draft → Active.

**Business rules:**
- **BR-TM-10:** Code unique per tenant.
- **BR-TM-11:** (Khuyến nghị) Chỉ active trong window ngày — depth PARTIAL.

#### FR-TM-012 — Áp KM vào đơn OMS/DMS  
**Status:** PLANNED (chưa bridge pricing)

---

### 4.3. Budget

#### FR-TM-020 — Tạo ngân sách kỳ  
**Status:** DONE FE `/tms/budgets`

**Fields:** period (vd `2026-Q1`), category (vd `TRADE`), approvedBudget.

**Khái niệm số:**
- ApprovedBudget
- Committed (đã cam kết)
- Actual (đã chi)
- **Available = Approved − Committed − Actual**

**Business rules:**
- **BR-TM-20:** Unique (tenant, period, category).
- **BR-TM-21:** Commit/actual không vượt available (domain budget entity).

---

### 4.4. POSM

#### FR-TM-030 — Master POSM  
**Status:** API-ONLY  
Code, name, type, unitCost, onHandQty; adjust không âm.

---

### 4.5. Claims & Reimbursement

#### FR-TM-040 — Tạo claim  
**Status:** API-ONLY  
claimNumber, costType, amount > 0, optional campaignId, notes.

#### FR-TM-041 — Submit / Approve claim  
**Status:** API DONE  

Approve:
- Status → Approved
- Nếu có campaign → spend campaign budget

**Business rules:**
- **BR-TM-40:** Amount > 0.
- **BR-TM-41:** Claim number unique.
- **BR-TM-42:** Approve claim over campaign budget → fail.

---

### 4.6. Retail Execution

#### FR-TM-050 — Giao task thực thi  
**Status:** API-ONLY  
Title, assignee, optional campaign/outlet, checklist JSON.

#### FR-TM-051 — Submit kết quả  
**Status:** API DONE  
Compliance score + notes → Submitted.

#### FR-TM-052 — Photo AI compliance  
**Status:** PLANNED

---

## 5. UI Inventory

| Màn | Path | UI |
|-----|------|-----|
| Chiến dịch | `/tms/campaigns` | List + Create |
| Khuyến mãi | `/tms/promotions` | List + Create |
| Ngân sách | `/tms/budgets` | List + Create |

Sidebar group label: **Trade Marketing** (không hiển thị chữ TMS gây nhầm Transport).

---

## 6. UAT

| # | Scenario | Expected |
|---|----------|----------|
| 1 | Tạo campaign budget 10tr | Draft trên list |
| 2 | API submit→approve→publish | Active |
| 3 | Tạo promo PERCENT 10% | List OK |
| 4 | Activate promo | Active |
| 5 | Tạo budget 2026-Q1 | Available = approved |
| 6 | Claim 2tr gắn campaign + approve | Campaign spent +2tr |
| 7 | Claim vượt budget | Lỗi budget_exceeded |

---

## 7. Gaps

| Gap | Status |
|-----|--------|
| FE approve/publish buttons | PARTIAL |
| FE POSM / Claim / Execution | API-ONLY |
| Promo engine gắn order | PLANNED |
| Planogram | PLANNED entity depth |
