//using System;
//using System.ComponentModel.DataAnnotations;
//using System.ComponentModel.DataAnnotations.Schema;
//using System.Collections.Generic;

//namespace CalendarManagementSystem.Models
//{
//    public class Appointment
//    {
//        [Key]
//        public int Id { get; set; }

//        [Required(ErrorMessage = "Vui lòng nhập tên cuộc hẹn")]
//        public string Name { get; set; } = string.Empty;

//        [Required(ErrorMessage = "Vui lòng chọn địa điểm tổ chức")]
//        public string Location { get; set; } = string.Empty;

//        [Required(ErrorMessage = "Vui lòng chọn thời gian bắt đầu")]
//        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy-MM-ddTHH:mm}")]
//        public DateTime StartTime { get; set; }

//        [Required(ErrorMessage = "Vui lòng chọn thời gian kết thúc")]
//        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy-MM-ddTHH:mm}")]
//        public DateTime EndTime { get; set; }

//        public bool IsGroup { get; set; }

//        // Khóa ngoại liên kết tới User
//        [Required]
//        public int UserId { get; set; }

//        [ForeignKey("UserId")]
//        public virtual User? User { get; set; }

//        public virtual ICollection<Reminder> Reminders { get; set; } = new List<Reminder>();

//        public int RemindBeforeMinutes { get; set; } = 15;

//        public bool IsValid() => EndTime > StartTime;
//    }
//}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CalendarManagementSystem.Models
{
    public class Appointment
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên cuộc hẹn")]
        [StringLength(200)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng chọn địa điểm tổ chức")]
        public string Location { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng chọn thời gian bắt đầu")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy-MM-ddTHH:mm}")]
        public DateTime StartTime { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn thời gian kết thúc")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy-MM-ddTHH:mm}")]
        public DateTime EndTime { get; set; }

        public bool IsGroup { get; set; }

        // 1. Khai báo thuộc tính khóa ngoại
        [Required]
        public int UserId { get; set; }

        // 2. Chỉ định rõ UserId là khóa ngoại cho thuộc tính User
        // Việc thêm [ForeignKey] ở đây giúp EF không tự tạo thêm cột UserId1
        [ForeignKey("UserId")]
        public virtual User? User { get; set; }

        public virtual ICollection<Reminder> Reminders { get; set; } = new HashSet<Reminder>();

        public int RemindBeforeMinutes { get; set; } = 15;

        public bool IsReminderEnabled { get; set; } = false;

        public bool IsValid() => EndTime > StartTime;
    }
}