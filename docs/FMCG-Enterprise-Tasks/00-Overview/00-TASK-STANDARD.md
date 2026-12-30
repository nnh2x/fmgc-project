# Chuẩn viết Task BA/BRD — FMCG Enterprise

## 1. Mục tiêu

Task phải đủ chi tiết để:

- BA/PO review và duyệt
- Dev implement không phải đoán
- QA viết test case
- Business Owner UAT được

## 2. Cấu trúc bắt buộc của mỗi task

Mỗi file task phải có các mục:

1. **ID + Tiêu đề**
2. **Priority** (P0/P1/P2)
3. **Traceability** (FR / UC / BP liên quan)
4. **Mục tiêu nghiệp vụ**
5. **Actors**
6. **Preconditions**
7. **Main Flow** (bước đánh số)
8. **Alternate / Exception Flows**
9. **Business Rules**
10. **Fields / Data**
11. **Permissions**
12. **UI Requirements** (màn hình, trạng thái loading/empty/error)
13. **Acceptance Criteria** (Given/When/Then)
14. **Audit & Side Effects**
15. **Notes / Open points**

## 3. Định nghĩa “Usable for Enterprise”

Một task được coi là hoàn thành khi:

- Có UI cho thao tác chính (không để API-only nếu user nghiệp vụ cần dùng)
- Có phân quyền + data scope
- Có xử lý exception / sai trạng thái
- Có audit
- Có UAT scenario chạy được bằng user thật

## 4. Quy ước trạng thái

| Status | Ý nghĩa |
|--------|---------|
| TO-BE | Yêu cầu mục tiêu cần implement |
| AS-IS | Đã có một phần trong baseline hiện tại |
| GAP | Còn thiếu so với usable enterprise |

## 5. Nguyên tắc không suy diễn

- Không tự đặt công thức tài chính / thuế / credit nếu chưa có quyết định Business Owner
- Không coi API là UI đã có
- Mọi chuyển trạng thái phải có actor + điều kiện + side effect
- Mọi dữ liệu nghiệp vụ phải gắn TenantId

## 6. Format Acceptance Criteria

```
Given [precondition]
When [action]
Then [expected result]
And [additional verification]
```

---

Tài liệu này là chuẩn bắt buộc cho toàn bộ folder task.