# Bộ tài liệu BA / BRD — FMCG Retail Platform

| | |
|---|---|
| **Phiên bản** | 1.0 |
| **Ngày** | 2026-12-30 |
| **Trạng thái** | Draft for UAT / Product baseline |
| **Phạm vi** | Hệ thống **đã triển khai** (As-Is Implemented) + đánh dấu gap so với vision |

## Danh mục tài liệu

| Mã | File | Nội dung |
|----|------|----------|
| **BRD-00** | [00-INDEX.md](./00-INDEX.md) | Mục lục & quy ước |
| **BRD-01** | [01-BRD-OVERVIEW.md](./01-BRD-OVERVIEW.md) | BRD tổng thể: bối cảnh, mục tiêu, stakeholder, phạm vi, NFR |
| **BRD-02** | [02-BRD-IAM.md](./02-BRD-IAM.md) | IAM / Authentication — yêu cầu chi tiết |
| **BRD-03** | [03-BRD-DMS.md](./03-BRD-DMS.md) | DMS — Nhà phân phối & bán hàng hiện trường |
| **BRD-04** | [04-BRD-OMS.md](./04-BRD-OMS.md) | OMS — Quản lý đơn & fulfillment |
| **BRD-05** | [05-BRD-TRADE.md](./05-BRD-TRADE.md) | Trade Marketing |
| **BRD-06** | [06-BRD-WMS.md](./06-BRD-WMS.md) | WMS — Kho vận |
| **BRD-07** | [07-PROCESS-FLOWS.md](./07-PROCESS-FLOWS.md) | Luồng nghiệp vụ E2E & user journey |
| **BRD-08** | [08-DATA-DICTIONARY.md](./08-DATA-DICTIONARY.md) | Từ điển dữ liệu nghiệp vụ |
| **BRD-09** | [09-FR-TRACEABILITY.md](./09-FR-TRACEABILITY.md) | Ma trận FR ↔ API ↔ FE ↔ trạng thái |

## Tài liệu kỹ thuật liên quan (không thay BRD)

| File | Vai trò |
|------|---------|
| [`../FMCG-Enterprise-Tasks/00-INDEX.md`](../FMCG-Enterprise-Tasks/00-INDEX.md) | **Backlog task full BA** (48 tasks P0–P2) |
| [`../FEATURES.md`](../FEATURES.md) | Catalog kỹ thuật API/FE |
| [`../run.md`](../run.md) | Runbook local |
| [`../enterprise-retail-ai-authorization-update.md`](../enterprise-retail-ai-authorization-update.md) | Vision / authorization master |
| [`../../fmcg-dms-portal/MODULES.md`](../../fmcg-dms-portal/MODULES.md) | Ranh giới module code |

## Quy ước

### Trạng thái yêu cầu (Status)

| Mã | Ý nghĩa |
|----|---------|
| **DONE** | Đã có API + (thường) FE list/create; dùng được UAT cơ bản |
| **PARTIAL** | Có API hoặc FE một phần; workflow chưa đủ trên UI |
| **API-ONLY** | Backend có; chưa có màn FE dedicated |
| **PLANNED** | Có trong vision doc; **chưa** implement |
| **OUT** | Ngoài phạm vi release hiện tại |

### Mã yêu cầu

| Prefix | Ý nghĩa |
|--------|---------|
| `BR-xx` | Business rule |
| `FR-IAM-xxx` | Functional — IAM |
| `FR-DMS-xxx` | Functional — DMS |
| `FR-OMS-xxx` | Functional — OMS |
| `FR-TM-xxx` | Functional — Trade Marketing |
| `FR-WMS-xxx` | Functional — WMS |
| `NFR-xxx` | Non-functional |
| `UC-xxx` | Use case |
| `BP-xxx` | Business process |

### Actor (persona)

| Actor | Mô tả |
|-------|--------|
| **Super Admin** | Toàn quyền platform / tenant bootstrap |
| **User Admin** | Quản lý user/role trong tenant |
| **Sales Rep / Field** | NVBH hiện trường (DMS) |
| **Sales Manager** | Quản lý tuyến, duyệt đơn DMS |
| **Order Operator** | Xử lý đơn OMS |
| **Fulfillment / Picker-Packer** | Soạn hàng |
| **Shipping Operator** | Vận chuyển |
| **Trade Marketer** | Chiến dịch / KM / ngân sách |
| **Warehouse Operator** | Nhập xuất tồn WMS |
| **Auditor** | Chỉ đọc audit / báo cáo |

---

**Cách đọc:** Bắt đầu **BRD-01** → module cần quan tâm → **BRD-07** luồng E2E → **BRD-09** traceability.
