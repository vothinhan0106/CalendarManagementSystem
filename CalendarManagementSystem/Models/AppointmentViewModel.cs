using System.ComponentModel.DataAnnotations;

namespace CalendarManagementSystem.Models;

public class AppointmentViewModel
{
    [Required(ErrorMessage = "Tên cuộc hẹn không được để trống")]
    public string Name { get; set; } = string.Empty;

    public string Location { get; set; } = string.Empty;

    [Required]
    public DateTime StartTime { get; set; } = DateTime.Now;

    [Required]
    public DateTime EndTime { get; set; } = DateTime.Now.AddHours(1);

    // Thuộc tính để chọn số phút nhắc nhở (0, 15, 30, 60...)
    public int ReminderMinutes { get; set; }

    // Kiểm tra logic thời gian
    public bool IsValidDuration => EndTime > StartTime;
}