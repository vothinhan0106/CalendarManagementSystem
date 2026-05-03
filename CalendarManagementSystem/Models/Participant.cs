using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CalendarManagementSystem.Models
{
    public class Participant
    {
        // Composite key {UserId, GroupMeetingId} được cấu hình trong DbContext
        public int GroupMeetingId { get; set; }

        [ForeignKey("GroupMeetingId")]
        public virtual GroupMeeting? GroupMeeting { get; set; }

        public int UserId { get; set; }

        [ForeignKey("UserId")]
        public virtual User? User { get; set; }
    }
}