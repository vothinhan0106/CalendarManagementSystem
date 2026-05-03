classDiagram
    class CalendarController {
        -ICalendarService _calendarService
        -int CURRENT_USER_ID
        +Index(weekOffset: int) Task~IActionResult~
        +Create(startTime: DateTime?) Task~IActionResult~
        +Create(model: Appointment, isReminderEnabled: bool, remindBeforeMinutes: int, ...) Task~IActionResult~
        +HandleConflict(model: Appointment, actionType: string) Task~IActionResult~
        +GetReminders() Task~JsonResult~
        +MarkAsRead() Task~IActionResult~
    }

    class ICalendarService {
        <<interface>>
        +GetJoinedAppointmentsAsync(userId: int) Task~IEnumerable~Appointment~~
        +GetConflictAppointmentAsync(start: DateTime, end: DateTime, userId: int) Task~Appointment~
        +CreateOrJoinAppointmentAsync(model: Appointment, join: bool, overwrite: bool) Task~bool~
        +ProcessAppointmentAsync(model: Appointment, userId: int, join: bool, overwrite: bool) Task~string~
        +GetUpcomingRemindersAsync(userId: int) Task~IEnumerable~Reminder~~
        +MarkRemindersAsReadAsync(userId: int) Task~void~
    }

    class CalendarService {
        -ApplicationDbContext _context
        +GetJoinedAppointmentsAsync()
        +GetConflictAppointmentAsync()
        +CreateOrJoinAppointmentAsync()
        +ProcessAppointmentAsync()
        +GetUpcomingRemindersAsync()
        +MarkRemindersAsReadAsync()
    }

    class Appointment {
        +int Id
        +string Name
        +string Location
        +DateTime StartTime
        +DateTime EndTime
        +bool IsGroup
        +int UserId
        +int RemindBeforeMinutes
        +bool IsReminderEnabled
        +IsValid() bool
    }

    class GroupMeeting {
        +ICollection~Participant~ Participants
    }

    class User {
        +int Id
        +string Username
    }

    class Reminder {
        +int Id
        +DateTime RemindTime
        +bool IsRead
        +int UserId
        +int AppointmentId
    }

    class Participant {
        +int GroupMeetingId
        +int UserId
    }

    %% Relationships
    CalendarController ..> ICalendarService : use
    CalendarService ..|> ICalendarService : implements
    
    %% Inheritance
    Appointment <|-- GroupMeeting : inheritance

    %% Service Dependencies
    CalendarService ..> Appointment : manages/returns
    CalendarService ..> Reminder : creates/manages
    CalendarService ..> Participant : creates/manages

    %% Entity Relationships
    Appointment "1" -- "0..*" Reminder : triggers
    User "1" -- "0..*" Appointment : owns
    User "1" -- "0..*" Reminder : receives
    GroupMeeting "1" -- "0..*" Participant : contains
    User "1" -- "0..*" Participant : registers
