# Sequence Diagram — Add Calendar Appointment

Sơ đồ tuần tự mô tả thuật toán thực hiện chức năng **Add Calendar Appointment**, bao gồm 3 luồng chính:
1. Tạo lịch thành công (Happy Path)
2. Xung đột lịch → Thay thế hoặc chọn lại giờ
3. Trùng cuộc họp nhóm → Tham gia nhóm

```mermaid
sequenceDiagram
    actor User as User
    participant UI as CalendarView<br/>(Boundary)
    participant Ctrl as CalendarController<br/>(Boundary)
    participant Svc as CalendarService<br/>(Control)
    participant DB as ApplicationDbContext<br/>(Entity)

    Note over User, DB: Giai đoạn A — Mở form tạo lịch

    alt Mở form từ ô trống
        User ->> UI: Chọn ô trống trên lịch
        UI ->> UI: Xác định ngày/giờ đang active theo ô
        UI ->> Ctrl: GET /Calendar/Create?startTime=...
    else Mở form bằng nút bấm
        User ->> UI: Nhấn nút "Tạo lịch"
        UI ->> UI: Xác định ngày/giờ hiện tại
        UI ->> Ctrl: GET /Calendar/Create
    end
    Ctrl ->> Ctrl: Tạo Appointment model với StartTime, EndTime (mặc định 1h), RemindBeforeMinutes = 15
    Ctrl -->> UI: Hiển thị form Add Appointment (Create.cshtml)

    Note over User, DB: Giai đoạn B — Nhập thông tin và Validate

    User ->> UI: Nhập Name, Location, StartTime, EndTime
    User ->> UI: Chọn Reminder (tùy chọn)
    User ->> UI: Bấm "Lưu"

    UI ->> UI: Client-side Validation (Tên trống, EndTime <= StartTime)
    
    alt Thông tin không hợp lệ
        UI -->> User: Hiện lỗi validation (đỏ + rung)
    else Thông tin hợp lệ
        UI ->> Ctrl: POST /Calendar/Create (model, isReminderEnabled, remindBeforeMinutes)

        Note over User, DB: Giai đoạn C — Kiểm tra xung đột

        Ctrl ->> Ctrl: Làm tròn StartTime, EndTime (bỏ giây)
        Ctrl ->> Ctrl: ModelState.Remove("User", "Reminders", "Participants")
        
        alt ModelState không hợp lệ
            Ctrl -->> UI: Trả về View với lỗi
            UI -->> User: Hiện lỗi server-side
        else ModelState hợp lệ
            Ctrl ->> Svc: GetConflictAppointmentAsync(model.StartTime, model.EndTime, CURRENT_USER_ID)
            Svc ->> DB: Query Appointments WHERE thời gian chồng chéo
            DB -->> Svc: Trả về Appointment bị trùng (hoặc null)
            Svc -->> Ctrl: conflictApp

            alt conflictApp != null (Có xung đột)
                
                Ctrl ->> Ctrl: So sánh IsGroup, Name, Duration

                alt (IsGroup == true) AND (Trùng Tên) AND (Khớp Start & End)
                    Note over Ctrl: ViewBag.IsSameGroup = true
                    Note over Ctrl: ViewBag.ConflictLocation = conflictApp.Location
                    Ctrl -->> UI: Hiện Modal "Phát hiện cuộc họp nhóm!" (Có thông tin Địa điểm)
                    UI -->> User: Hiển thị thông báo chi tiết: "Nhóm [Tên] tại phòng [Địa điểm]"

                    alt User chọn "Đồng ý tham gia nhóm"
                        User ->> UI: Bấm "Đồng ý tham gia nhóm"
                        UI ->> Ctrl: POST /Calendar/Create (joinExisting=true)
                        Ctrl ->> Svc: CreateOrJoinAppointmentAsync(model, joinExisting=true, forceOverwrite=false)
                        Svc ->> Svc: ProcessAppointmentAsync(model, model.UserId, joinExisting=true, forceOverwrite=false)
                        Svc ->> DB: Tìm GroupMeeting trùng tên + giờ + thời lượng
                        DB -->> Svc: existingGroup
                        Svc ->> DB: Kiểm tra đã là member chưa (Participants)
                        DB -->> Svc: isMember = false
                        Svc ->> DB: INSERT Participant (userId, groupMeetingId)
                        Svc ->> DB: INSERT Reminder cho user
                        Svc ->> DB: SaveChangesAsync + CommitAsync
                        DB -->> Svc: OK
                        Svc -->> Ctrl: true (SUCCESS_JOINED)
                        Ctrl -->> UI: RedirectToAction("Index", weekOffset)
                        UI -->> User: Hiển thị lịch với cuộc họp nhóm mới
                    else User chọn "Chọn lại giờ"
                        User ->> UI: Bấm "Để mình chọn lại giờ"
                        User ->> UI: Chỉnh sửa thời gian
                    end

                else (IsGroup == false) OR (Khác Tên) OR (Khác Start/End)
                    Note over Ctrl: ViewBag.IsSameGroup = false (Trùng lịch hẹn/cá nhân)
                    Ctrl -->> UI: Hiện Modal "Xung đột lịch trình!"
                    UI -->> User: Hiển thị 2 lựa chọn (Thay thế / Chọn lại)

                    alt User chọn "Thay thế cuộc hẹn cũ"
                        User ->> UI: Bấm "Thay thế cuộc hẹn cũ"
                        UI ->> Ctrl: POST /Calendar/Create (forceOverwrite=true)
                        Ctrl ->> Svc: CreateOrJoinAppointmentAsync(model, joinExisting=false, forceOverwrite=true)
                        Svc ->> Svc: ProcessAppointmentAsync(model, model.UserId, joinExisting=false, forceOverwrite=true)
                        Svc ->> DB: DELETE các Appointments cá nhân bị chồng chéo (UserId == userId)
                        Svc ->> DB: INSERT Appointment mới
                        Svc ->> DB: SaveChangesAsync + CommitAsync
                        DB -->> Svc: OK
                        Svc -->> Ctrl: true (SUCCESS)
                        Ctrl -->> UI: RedirectToAction("Index", weekOffset)
                        UI -->> User: Hiển thị lịch đã cập nhật
                    else User chọn "Chọn lại"
                        User ->> UI: Bấm "Để mình chọn"
                        User ->> UI: Chỉnh sửa thời gian
                    end
                end

            else conflictApp == null (Không xung đột)
                Note over User, DB: Giai đoạn D — Lưu lịch mới

                alt User bật Reminder (isReminderEnabled == true)
                    Ctrl ->> Ctrl: Tạo Reminder (RemindTime = StartTime - remindBeforeMinutes)
                    Ctrl ->> Ctrl: Gán vào model.Reminders
                end

                Ctrl ->> Svc: CreateOrJoinAppointmentAsync(model, joinExisting=false, forceOverwrite=false)
                Svc ->> Svc: ProcessAppointmentAsync(model, model.UserId, joinExisting=false, forceOverwrite=false)
                Svc ->> DB: INSERT Appointment mới (+ Reminder nếu có)
                Svc ->> DB: SaveChangesAsync + CommitAsync
                DB -->> Svc: OK
                Svc -->> Ctrl: true (SUCCESS)
                Ctrl -->> UI: RedirectToAction("Index", weekOffset)
            end
        end
    end
```

## Giải thích các giai đoạn

| Giai đoạn | Mô tả |
|-----------|-------|
| **A** | User click vào ô trống trên lịch HOẶC nhấn nút "Tạo lịch" → UI xác định ngày/giờ active → Mở form Create |
| **B** | User nhập thông tin → Client-side validation (tên trống, thời gian âm) |
| **C** | Server kiểm tra xung đột: Trùng lịch? Trùng cuộc họp nhóm? → Hiện modal tương ứng |
| **D** | Không xung đột → Lưu Appointment + Reminder vào Database → Redirect về Index |

## Các luồng xử lý (Flow)

1. **Happy Path**: A → B → C (không xung đột) → D → Thành công
2. **Conflict → Replace**: A → B → C (xung đột, khác nhóm) → User chọn "Thay thế" → Xóa cũ, lưu mới → Thành công
3. **Conflict → Choose Another Time**: A → B → C (xung đột) → User chọn "Chọn lại giờ" → Quay lại B
4. **Group Join**: A → B → C (trùng nhóm) → User chọn "Tham gia nhóm" → Thêm Participant → Thành công
