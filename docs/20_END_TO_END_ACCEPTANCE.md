# 20. END-TO-END ACCEPTANCE SCENARIOS

Đây là kịch bản nghiệm thu tích hợp tối thiểu. QA phải tự động hóa các bước khả thi; các bước PWA/device có thể có manual test checklist.

## E2E-01 Lead to installed asset
Tạo lead → qualify → opportunity → survey → quotation v1 → revise v2 → approve → accept → contract → select assets/scope → project → tasks → installation → inspection → resolve punch list → handover → activate assets → warranty registration. Kiểm tra toàn bộ liên kết và lịch sử.

## E2E-02 Contract coverage precision
Một Site có 3 ElevatorAsset; hợp đồng chỉ bao phủ Asset A và B. Sinh maintenance occurrence chỉ cho A/B; C phải bị loại trừ. Contract hết hạn không được tiếp tục tạo lệnh có coverage trừ override.

## E2E-03 External-installed asset service
Tạo Asset InstallerType=External, tạo service agreement/one-off request và hoàn thành repair. Không bắt buộc có Project nội bộ.

## E2E-04 Preventive maintenance
Tạo plan theo chu kỳ; chạy generator hai lần; không duplicate. Dispatch, assign, accept, execute checklist, ảnh/GPS/QR, customer confirm, review, close. Asset history và KPI cập nhật.

## E2E-05 Emergency repair with SLA
Portal/CSKH tạo request có nguy cơ an toàn; triage emergency, SLA/escalation, assign, pause rule, execute, test, customer feedback, close. Kiểm tra SLA dashboard.

## E2E-06 Spare part and cost
Repair cần 2 items; reserve; issue; dùng một phần; return phần còn lại; actual stock và stock ledger đúng. Ghi labor/travel/other cost; submit/approve; báo cáo cost đúng và không double count.

## E2E-07 Offline technician
Bootstrap; chuyển offline; mở assigned task; check-in; checklist; ảnh; material usage; check-out; đóng/mở trình duyệt; online sync; duplicate batch; conflict. Không mất operation và không ghi trùng.

## E2E-08 Portal security
Customer A chỉ xem Asset/Contract/Service của A; thử thay ID để xem Customer B phải 403/404. Customer confirm lưu audit.

## E2E-09 Project and inventory
Project plan có vật tư; issue từ kho; cập nhật tiến độ; nghiệm thu; trả vật tư dư; project cost và stock balance đối soát.

## E2E-10 Role and branch isolation
Sales, dispatcher, technician, warehouse, branch manager, executive và customer user thực hiện đúng quyền; negative authorization tests bắt buộc.

## E2E-11 Demo/seed repeatability
Reset demo ở môi trường demo; seed StandardDemo; chạy lại seed không nhân đôi; toàn bộ dashboard có dữ liệu; report drill-down đúng.

## Release acceptance
Tất cả E2E critical pass; không còn blocker/critical/high; migration từ DB rỗng và phiên bản trước pass; backup/restore pass; QA/QC độc lập pass; PM ký nghiệm thu.
