using Microsoft.EntityFrameworkCore;
using CalendarManagementSystem.Models;
using System;

namespace CalendarManagementSystem.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Appointment> Appointments { get; set; }
        public DbSet<GroupMeeting> GroupMeetings { get; set; }
        public DbSet<Reminder> Reminders { get; set; }
        public DbSet<Participant> Participants { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // 1. Cấu hình TPT (Table-per-Type)
            modelBuilder.Entity<Appointment>().ToTable("Appointments");
            modelBuilder.Entity<GroupMeeting>().ToTable("GroupMeetings");

            // Cấu hình lưu trữ chỉ đến phút cho StartTime và EndTime (bỏ giây/ms trong DB)
            modelBuilder.Entity<Appointment>()
                .Property(a => a.StartTime)
                .HasColumnType("smalldatetime");
            modelBuilder.Entity<Appointment>()
                .Property(a => a.EndTime)
                .HasColumnType("smalldatetime");

            // 2. Cấu hình Participant (Khóa chính hỗn hợp)
            modelBuilder.Entity<Participant>()
                .HasKey(p => new { p.UserId, p.GroupMeetingId });

            modelBuilder.Entity<Participant>()
                .HasOne(p => p.User)
                .WithMany()
                .HasForeignKey(p => p.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Participant>()
                .HasOne(p => p.GroupMeeting)
                .WithMany(g => g.Participants)
                .HasForeignKey(p => p.GroupMeetingId)
                .OnDelete(DeleteBehavior.Cascade);

            // 3. Cấu hình Appointment - User
            modelBuilder.Entity<Appointment>()
            .HasOne(a => a.User)
            .WithMany(u => u.Appointments)
            .HasForeignKey(a => a.UserId)
            .OnDelete(DeleteBehavior.Restrict);

            // Cấu hình RemindTime chỉ đến phút
            modelBuilder.Entity<Reminder>()
                .Property(r => r.RemindTime)
                .HasColumnType("smalldatetime");

            // --- 4. SEED DATA (TỰ ĐỘNG THÊM DỮ LIỆU) ---

            // Seed Users
            modelBuilder.Entity<User>().HasData(
                new User { Id = 1, Username = "Võ Thị Nhân" },
                new User { Id = 2, Username = "Nguyễn Thị Mai Trang" },
                new User { Id = 3, Username = "Hoàng Điệp Tiên"}
            );

            // 2. Tạo một Group Meeting cho UserId 2 (Mai Trang) 
            // Đây là "mồi" để UserId 1 thấy và tham gia vào
            modelBuilder.Entity<GroupMeeting>().HasData(
                new GroupMeeting
                {
                    Id = 10, // ID riêng biệt cho Group
                    Name = "Công nghệ phần mềm",
                    Location = "Phòng H207",
                    StartTime = new DateTime(2026, 4, 30, 13, 0, 0), // Khớp với hình ảnh bạn gửi
                    EndTime = new DateTime(2026, 4, 30, 14, 0, 0),
                    UserId = 2, // Do Mai Trang tạo
                    IsGroup = true,
                    RemindBeforeMinutes = 15
                }
            );

            // 3. Thêm Mai Trang vào danh sách Participant của cuộc họp đó
            modelBuilder.Entity<Participant>().HasData(
                new Participant { UserId = 2, GroupMeetingId = 10 }
            );

            // Seed Appointments cho UserId 1 (Nhân)
            modelBuilder.Entity<Appointment>().HasData(
                // Thứ 2: Lịch học chuyên ngành
                new Appointment
                {
                    Id = 1,
                    Name = "Học lập trình .NET",
                    Location = "Phòng máy khu C",
                    StartTime = new DateTime(2026, 4, 27, 7, 0, 0),
                    EndTime = new DateTime(2026, 4, 27, 11, 0, 0),
                    UserId = 1,
                    IsGroup = false,
                    RemindBeforeMinutes = 15
                },
                // Thứ 3: Thảo luận PBL3
                new Appointment
                {
                    Id = 2,
                    Name = "Lập trình Java",
                    Location = "Phòng F208",
                    StartTime = new DateTime(2026, 4, 28, 14, 0, 0),
                    EndTime = new DateTime(2026, 4, 28, 16, 0, 0),
                    UserId = 1,
                    IsGroup = true,
                    RemindBeforeMinutes = 30
                },
                // Thứ 4: Đồ họa máy tính
                new Appointment
                {
                    Id = 3,
                    Name = "Xác suất thống kê",
                    Location = "Phòng E402",
                    StartTime = new DateTime(2026, 4, 29, 9, 0, 0),
                    EndTime = new DateTime(2026, 4, 29, 11, 30, 0),
                    UserId = 1,
                    IsGroup = false,
                    RemindBeforeMinutes = 15
                },
                // Thứ 5: Cuộc hẹn chồng chéo (Test Conflict)
                new Appointment
                {
                    Id = 4,
                    Name = "Họp nhóm PBL3",
                    Location = "Online trực tuyến",
                    StartTime = new DateTime(2026, 4, 30, 9, 0, 0),
                    EndTime = new DateTime(2026, 4, 30, 10, 30, 0),
                    UserId = 1,
                    IsGroup = true,
                    RemindBeforeMinutes = 15
                }
            );

            // Seed Reminders
            modelBuilder.Entity<Reminder>().HasData(
                new Reminder { Id = 1, AppointmentId = 1, UserId = 1, RemindTime = new DateTime(2026, 4, 27, 6, 45, 0) },
                new Reminder { Id = 2, AppointmentId = 2, UserId = 1, RemindTime = new DateTime(2026, 4, 28, 13, 30, 0) }
            );
        }
    }
}