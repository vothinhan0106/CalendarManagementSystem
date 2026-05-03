using System.ComponentModel.DataAnnotations;

namespace CalendarManagementSystem.Models;

public class User
{
    [Key]
    public int Id { get; set; }

    [Required]
    public string Username { get; set; } = string.Empty;
    // Các cuộc hẹn mà User này là người tạo (Owner)
    public virtual ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();

    // Các nhắc nhở thuộc về User này
    public virtual ICollection<Reminder> Reminders { get; set; } = new List<Reminder>();
}