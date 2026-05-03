namespace CalendarManagementSystem.Models;

// Kế thừa từ Appointment theo yêu cầu so sánh trùng tên/thời lượng
public class GroupMeeting : Appointment
{
    public virtual ICollection<Participant> Participants { get; set; } = new List<Participant>();
}