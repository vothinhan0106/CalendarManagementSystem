using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CalendarManagementSystem.Models;

public class Reminder
{
    public int Id { get; set; }

    [Required]
    public DateTime RemindTime { get; set; }

    // Thêm dòng này để định nghĩa cột UserId trong bảng Reminder
    public int UserId { get; set; }

    [ForeignKey("UserId")]
    public virtual User? User { get; set; }

    public int AppointmentId { get; set; }

    [ForeignKey("AppointmentId")]
    public virtual Appointment? Appointment { get; set; }

    public bool IsRead { get; set; } = false;
}