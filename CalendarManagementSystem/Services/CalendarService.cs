using Microsoft.EntityFrameworkCore;
using CalendarManagementSystem.Data;
using CalendarManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CalendarManagementSystem.Services
{
    public class CalendarService : ICalendarService
    {
        private readonly ApplicationDbContext _context;

        public CalendarService(ApplicationDbContext context)
        {
            _context = context;
        }

        // 1. LẤY LỊCH CÁ NHÂN VÀ CÁC NHÓM ĐÃ THAM GIA
        public async Task<IEnumerable<Appointment>> GetJoinedAppointmentsAsync(int userId)
        {
            var joinedGroupIds = await _context.Participants
                .Where(p => p.UserId == userId)
                .Select(p => p.GroupMeetingId)
                .ToListAsync();

            return await _context.Appointments
                .Include(a => a.Reminders)
                .Where(a => (a.UserId == userId) || (a.IsGroup && joinedGroupIds.Contains(a.Id)))
                .OrderBy(a => a.StartTime)
                .ToListAsync();
        }

        // 2. LẤY THÔNG TIN CUỘC HẸN XUNG ĐỘT (Dùng để hiển thị thông báo)
        public async Task<Appointment?> GetConflictAppointmentAsync(DateTime start, DateTime end, int userId)
        {
            // Tìm Group bất kỳ HOẶC lịch cá nhân của chính mình
            return await _context.Appointments
                .FirstOrDefaultAsync(a =>
                    (a.IsGroup || a.UserId == userId)
                    && start < a.EndTime
                    && end > a.StartTime);
        }

        public async Task<bool> CheckConflictAsync(DateTime start, DateTime end, int userId)
        {
            var conflict = await GetConflictAppointmentAsync(start, end, userId);
            return conflict != null;
        }

        // 3. XỬ LÝ TỔNG HỢP: TẠO MỚI, GHI ĐÈ HOẶC GIA NHẬP
        public async Task<string> ProcessAppointmentAsync(Appointment model, int userId, bool joinExisting = false, bool forceOverwrite = false)
        {
            // Làm tròn thời gian để SQL sạch (bỏ giây)
            model.StartTime = new DateTime(model.StartTime.Year, model.StartTime.Month, model.StartTime.Day, model.StartTime.Hour, model.StartTime.Minute, 0);
            model.EndTime = new DateTime(model.EndTime.Year, model.EndTime.Month, model.EndTime.Day, model.EndTime.Hour, model.EndTime.Minute, 0);

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // BƯỚC 1: Tìm xem có Group Meeting nào trùng Tên + Giờ + Thời lượng không (Để gợi ý Join)
                var existingGroup = await _context.Appointments
                    .FirstOrDefaultAsync(a => a.IsGroup
                                         && a.Name.ToLower() == model.Name.ToLower()
                                         && a.StartTime == model.StartTime
                                         && a.EndTime == model.EndTime);

                // Nếu thấy Group mà chưa bấm Join
                if (existingGroup != null && !joinExisting)
                {
                    return "SUGGEST_JOIN_GROUP";
                }

                // Nếu đồng ý Join
                if (existingGroup != null && joinExisting)
                {
                    var isMember = await _context.Participants
                        .AnyAsync(p => p.GroupMeetingId == existingGroup.Id && p.UserId == userId);

                    if (!isMember)
                    {
                        _context.Participants.Add(new Participant { GroupMeetingId = existingGroup.Id, UserId = userId });

                        // Thêm nhắc nhở
                        _context.Reminders.Add(new Reminder
                        {
                            AppointmentId = existingGroup.Id,
                            UserId = userId,
                            RemindTime = existingGroup.StartTime.AddMinutes(-model.RemindBeforeMinutes)
                        });
                    }
                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();
                    return "SUCCESS_JOINED";
                }

                // BƯỚC 2: Kiểm tra xung đột lịch CÁ NHÂN
                var personalConflict = await _context.Appointments
                    .AnyAsync(a => a.UserId == userId && model.StartTime < a.EndTime && model.EndTime > a.StartTime);

                if (personalConflict && !forceOverwrite)
                {
                    return "PERSONAL_CONFLICT";
                }

                // BƯỚC 3: Thực hiện Lưu hoặc Ghi đè
                if (forceOverwrite)
                {
                    var oldAppts = await _context.Appointments
                        .Where(a => a.UserId == userId && model.StartTime < a.EndTime && model.EndTime > a.StartTime)
                        .ToListAsync();
                    _context.Appointments.RemoveRange(oldAppts);
                }

                model.UserId = userId;
                _context.Appointments.Add(model);

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                return "SUCCESS";
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                return "ERROR";
            }
        }

        // --- CÁC HÀM CŨ GIỮ NGUYÊN ---
        public async Task<bool> CreateOrJoinAppointmentAsync(Appointment model, bool joinExisting, bool forceOverwrite)
        {
            var res = await ProcessAppointmentAsync(model, model.UserId, joinExisting, forceOverwrite);
            return res.StartsWith("SUCCESS");
        }

        public async Task<IEnumerable<Reminder>> GetUpcomingRemindersAsync(int userId)
        {
            var now = DateTime.Now;
            return await _context.Reminders
                .Include(r => r.Appointment)
                .Where(r => r.UserId == userId && r.RemindTime <= now && r.Appointment != null)
                .OrderByDescending(r => r.RemindTime)
                .Take(20)
                .ToListAsync();
        }

        public async Task<bool> IsGroupMeetingExistAsync(string name)
        {
            return await _context.Appointments
                .AnyAsync(a => a.IsGroup && a.Name.ToLower() == name.ToLower());
        }

        public async Task MarkRemindersAsReadAsync(int userId)
        {
            var unread = await _context.Reminders
                .Where(r => r.UserId == userId && !r.IsRead)
                .ToListAsync();

            foreach (var item in unread)
            {
                item.IsRead = true;
            }
            await _context.SaveChangesAsync();
        }
    }
}