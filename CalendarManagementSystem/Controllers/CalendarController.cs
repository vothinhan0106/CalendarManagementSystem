using CalendarManagementSystem.Models;
using CalendarManagementSystem.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CalendarManagementSystem.Controllers
{
    public class CalendarController : Controller
    {
        private readonly ICalendarService _calendarService;
        private const int CURRENT_USER_ID = 1;

        public CalendarController(ICalendarService calendarService)
        {
            _calendarService = calendarService;
        }

        public async Task<IActionResult> Index(int weekOffset = 0)
        {
            var allData = await _calendarService.GetJoinedAppointmentsAsync(CURRENT_USER_ID);
            DateTime today = DateTime.Today;
            int diff = (7 + (today.DayOfWeek - DayOfWeek.Monday)) % 7;
            DateTime startOfWeek = today.AddDays(-1 * diff).AddDays(weekOffset * 7);
            DateTime endOfWeek = startOfWeek.AddDays(7).AddSeconds(-1);

            ViewBag.StartOfWeek = startOfWeek;
            ViewBag.WeekOffset = weekOffset;

            var appointmentsForWeek = allData
                .Where(a => a.StartTime >= startOfWeek && a.StartTime <= endOfWeek)
                .ToList();

            return View(appointmentsForWeek);
        }

        [HttpGet]
        public IActionResult Create(DateTime? startTime)
        {
            var now = DateTime.Now;
            var roundedNow = new DateTime(now.Year, now.Month, now.Day, now.Hour, now.Minute, 0);

            var model = new Appointment
            {
                UserId = CURRENT_USER_ID,
                StartTime = startTime ?? roundedNow,
                EndTime = (startTime ?? roundedNow).AddHours(1),
                RemindBeforeMinutes = 15
            };
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Appointment model, bool isReminderEnabled, int remindBeforeMinutes, bool forceOverwrite = false, bool joinExisting = false)
        {
            // BƯỚC 1: Làm tròn thời gian, bỏ giây/mili giây để SQL sạch sẽ
            model.StartTime = new DateTime(model.StartTime.Year, model.StartTime.Month, model.StartTime.Day, model.StartTime.Hour, model.StartTime.Minute, 0);
            model.EndTime = new DateTime(model.EndTime.Year, model.EndTime.Month, model.EndTime.Day, model.EndTime.Hour, model.EndTime.Minute, 0);

            ModelState.Remove("User");
            ModelState.Remove("Reminders");
            ModelState.Remove("Participants");

            if (!ModelState.IsValid) return View(model);

            model.UserId = CURRENT_USER_ID;
            model.IsReminderEnabled = isReminderEnabled; // Lưu lại trạng thái để nếu có conflict thì View vẫn hiện đúng
            model.RemindBeforeMinutes = remindBeforeMinutes;

            // BƯỚC 2: Kiểm tra xung đột và phân loại
            if (!forceOverwrite && !joinExisting)
            {
                var conflictApp = await _calendarService.GetConflictAppointmentAsync(model.StartTime, model.EndTime, CURRENT_USER_ID);

                if (conflictApp != null)
                {
                    ViewBag.ShowConflictWarning = true;
                    ViewBag.ConflictName = conflictApp.Name;
                    ViewBag.ConflictLocation = conflictApp.Location;

                    // Kiểm tra điều kiện: Cùng là Group, cùng Tên, cùng Thời lượng
                    var newDuration = model.EndTime - model.StartTime;
                    var conflictDuration = conflictApp.EndTime - conflictApp.StartTime;

                    if (conflictApp.IsGroup &&
                        conflictApp.Name.Trim().Equals(model.Name.Trim(), StringComparison.OrdinalIgnoreCase) &&
                        conflictApp.StartTime == model.StartTime &&
                        conflictApp.EndTime == model.EndTime)
                    {
                        ViewBag.IsSameGroup = true; // Sẽ hiện nút "Tham gia nhóm"
                    }
                    else
                    {
                        ViewBag.IsSameGroup = false; // Sẽ hiện nút "Thay thế"
                    }
                    return View(model);
                }
            }

            // BƯỚC 3: Xử lý nhắc nhở
            if (isReminderEnabled)
            {
                model.Reminders = new List<Reminder> {
                    new Reminder {
                        RemindTime = model.StartTime.AddMinutes(-remindBeforeMinutes),
                        UserId = CURRENT_USER_ID
                    }
                };
            }

            // BƯỚC 4: Lưu dữ liệu (Service sẽ xử lý logic joinExisting hoặc forceOverwrite)
            var result = await _calendarService.CreateOrJoinAppointmentAsync(model, joinExisting, forceOverwrite);

            if (result) 
            {
                // Tính toán tuần chứa cuộc hẹn vừa tạo để trả về đúng trang tuần đó
                DateTime today = DateTime.Today;
                int diffToday = (7 + (today.DayOfWeek - DayOfWeek.Monday)) % 7;
                DateTime startOfCurrentWeek = today.AddDays(-1 * diffToday).Date;

                int diffAppt = (7 + (model.StartTime.DayOfWeek - DayOfWeek.Monday)) % 7;
                DateTime startOfApptWeek = model.StartTime.AddDays(-1 * diffAppt).Date;

                int offset = (int)Math.Round((startOfApptWeek - startOfCurrentWeek).TotalDays / 7);

                return RedirectToAction("Index", new { weekOffset = offset });
            }

            ModelState.AddModelError("", "Lỗi lưu dữ liệu. Vui lòng kiểm tra lại kết nối!");
            return View(model);
        }

        // Action phụ hỗ trợ cho các nút bấm từ Modal
        [HttpPost]
        public async Task<IActionResult> HandleConflict(Appointment model, string actionType)
        {
            bool overwrite = (actionType == "overwrite");
            bool join = (actionType == "join");
            return await Create(model, true, model.RemindBeforeMinutes, forceOverwrite: overwrite, joinExisting: join);
        }

        [HttpGet]
        public async Task<JsonResult> GetReminders()
        {
            // Gọi Service lấy danh sách nhắc nhở
            var remindersData = await _calendarService.GetUpcomingRemindersAsync(CURRENT_USER_ID);

            var now = DateTime.Now;

            // Chuyển đổi dữ liệu sang dạng JSON để gửi về View
            var result = remindersData.Select(r => new {
                id = r.Id,
                appointmentName = (r.Appointment != null ? r.Appointment.Name : "Sự kiện") + (r.Appointment != null && r.Appointment.IsGroup ? " (Nhóm)" : ""),
                location = r.Appointment?.Location ?? "Chưa có địa điểm",
                startTime = r.Appointment?.StartTime.ToString("HH:mm") ?? "--:--",
                endTime = r.Appointment?.EndTime.ToString("HH:mm") ?? "--:--",
                isRead = r.IsRead
            }).ToList();

            return Json(new
            {
                unreadCount = result.Count(r => !r.isRead),
                allReminders = result
            });
        }

        [HttpPost]
        public async Task<IActionResult> MarkAsRead()
        {
            try
            {
                await _calendarService.MarkRemindersAsReadAsync(CURRENT_USER_ID);
                return Ok();
            }
            catch
            {
                return BadRequest();
            }
        }
    }
}