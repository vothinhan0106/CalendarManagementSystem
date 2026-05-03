using CalendarManagementSystem.Models;

namespace CalendarManagementSystem.Services
{
    public interface ICalendarService
    {
        Task<IEnumerable<Appointment>> GetJoinedAppointmentsAsync(int userId);
        //Task<bool> IsGroupMeetingExistAsync(string name);
        //Task<bool> CheckConflictAsync(DateTime start, DateTime end, int userId);
        Task<Appointment?> GetConflictAppointmentAsync(DateTime start, DateTime end, int userId);
        Task<bool> CreateOrJoinAppointmentAsync(Appointment model, bool joinExisting, bool forceOverwrite);
        Task<string> ProcessAppointmentAsync(Appointment model, int userId, bool joinExisting = false, bool forceOverwrite = false);
        Task<IEnumerable<Reminder>> GetUpcomingRemindersAsync(int userId);
        Task MarkRemindersAsReadAsync(int userId);
    }
}

//+ IsGroupMeetingExistAsync(name: string): Task<bool>
//+CheckConflictAsync(start: DateTime, end: DateTime, userId: int): Task<bool>