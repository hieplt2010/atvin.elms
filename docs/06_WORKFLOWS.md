# 06. WORKFLOWS – QUY TRÌNH NGHIỆP VỤ

## 1. Bán hàng đến bàn giao
```mermaid
flowchart TD
  A[Tiếp nhận Lead] --> B[Đánh giá cơ hội]
  B --> C[Lập khảo sát / yêu cầu]
  C --> D[Báo giá]
  D --> E{Khách hàng chấp thuận?}
  E -- Không --> F[Điều chỉnh / Lost]
  E -- Có --> G[Soạn và phê duyệt hợp đồng]
  G --> H[Ký hợp đồng]
  H --> I[Tạo Project]
  I --> J[Lập kế hoạch lắp đặt]
  J --> K[Thi công và cập nhật tiến độ]
  K --> L[Kiểm tra / nghiệm thu]
  L --> M[Bàn giao]
  M --> N[Tạo ElevatorAsset chính thức]
  N --> O[Đăng ký bảo hành]
```

## 2. Bảo trì định kỳ
```mermaid
flowchart TD
  A[Maintenance Plan] --> B[Generate Occurrence]
  B --> C[Create Service Order]
  C --> D[Điều phối]
  D --> E[Phân công kỹ thuật viên]
  E --> F[Nhận việc]
  F --> G[Check-in QR/GPS]
  G --> H[Thực hiện checklist]
  H --> I[Ghi nhận kết quả / ảnh]
  I --> J[Xác nhận khách hàng]
  J --> K[Review kỹ thuật]
  K --> L[Đóng lệnh]
  L --> M[Cập nhật lịch sử Asset]
```

## 3. Sửa chữa phát sinh
```mermaid
flowchart TD
  A[Khách hàng gọi / portal / nội bộ] --> B[Tiếp nhận Repair Request]
  B --> C[Phân loại mức độ]
  C --> D{Có nguy cơ an toàn?}
  D -- Có --> E[Ưu tiên khẩn cấp / escalation]
  D -- Không --> F[Đánh giá SLA]
  E --> G[Tạo Service Order]
  F --> G
  G --> H[Phân công]
  H --> I[Khảo sát / chẩn đoán]
  I --> J{Cần vật tư hoặc báo giá?}
  J -- Có --> K[Chờ duyệt / vật tư]
  K --> I
  J -- Không --> L[Sửa chữa]
  L --> M[Test vận hành]
  M --> N[Khách hàng xác nhận]
  N --> O[Review và đóng]
```

## 4. Vai trò theo swimlane (logic)
| Bước | Kinh doanh | Điều phối | Kỹ thuật viên | Quản lý kỹ thuật | Khách hàng |
|---|---|---|---|---|---|
| Tiếp nhận yêu cầu |  | R |  |  | R |
| Phân loại/SLA |  | R |  | A |  |
| Phân công |  | R |  | A |  |
| Thực hiện |  |  | R |  |  |
| Xác nhận |  |  | R |  | R |
| Kiểm tra/đóng |  |  |  | R/A |  |

R = Responsible; A = Accountable.

## 5. Trạng thái ServiceOrder
New → Triaged → Planned → Assigned → Accepted → InProgress → (WaitingCustomer | WaitingParts | WaitingApproval) → Completed → Reviewed → Closed.
- Cancelled chỉ được chuyển từ trạng thái phù hợp, có lý do.
- Không cho phép chuyển trạng thái tùy ý.
- Mỗi transition là use case riêng, kiểm tra role, điều kiện và ghi StatusHistory.

## 6. Quy trình ngoại lệ bắt buộc
- Khách hàng không có mặt.
- Không thể check-in GPS.
- QR không đọc được.
- Sai Asset tại địa điểm.
- Thiếu vật tư.
- Phát hiện nguy cơ mất an toàn.
- Không hoàn thành trong một lần.
- Khách hàng không xác nhận.
- Mất mạng trong khi làm việc.
- Kỹ thuật viên được phân công nghỉ/đổi ca.
- Lệnh trùng hoặc khách hàng hủy yêu cầu.

## 7. Maintenance occurrence
- Generator chạy theo lịch.
- Khóa duy nhất: MaintenancePlanId + ScheduledDate + AssetId (hoặc một key tương đương).
- Job có thể chạy lại an toàn.
- Nếu occurrence đã tạo ServiceOrder thì không sinh lại.
- Thay đổi chu kỳ chỉ ảnh hưởng kỳ tương lai, không sửa lịch sử đã thực hiện.


## 8. CRM, quotation approval and contract lifecycle
Lead → qualification → opportunity → survey → quotation draft/version → approval (nếu vượt hạn mức) → send → accept/reject/expire → contract draft → review → approve → signed/active → amendment/renewal/suspend/terminate. Mọi transition có actor, timestamp, reason và history.

## 9. Warehouse and material lifecycle
Demand from Project/ServiceOrder → availability check → reserve → approval → issue/technician custody → actual use → return unused/defective → reconcile → close. Receipt/transfer/count/adjustment dùng chứng từ; posted ledger không được sửa/xóa; correction bằng reversal.

## 10. Cost workflow
Estimate → submit actual cost lines → validate source and evidence → supervisor/authorized approval → approved actual cost → report. Reject phải có reason; edit sau approval tạo adjustment.

## 11. Project control workflow
Create project → baseline plan → assign tasks/milestones → execute → update progress/risk/issue → installation QA/punch list → inspection → handover → activate Asset/Warranty. Blocker punch-list ngăn handover trừ override.

## 12. Warranty claim workflow
Receive claim → validate asset and warranty coverage → triage → approve/reject with reason → create service order → execute → technical review → resolve/close → update asset/warranty history.

## 13. SLA and escalation
Request triage → select SLA policy → start response/resolve clocks → pause only in allowed states with reason → warn/escalate at thresholds → resume → calculate compliance at close. Calendar and pause policy must be testable.
