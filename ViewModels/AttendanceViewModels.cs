using BeyondSportsNamibia.Models.ViewModels;

namespace BeyondSportsNamibia.Models.ViewModels
{
    public class AttendanceViewModel
    {
        public int Id { get; set; }
        public string EventName { get; set; } = string.Empty;
        public string EventType { get; set; } = string.Empty;
        public DateTime EventDate { get; set; }
        public int NumberOfAttendees { get; set; }
        public string? MatchDetails { get; set; }
        public string? TrainingDetails { get; set; }
    }

    public class EventAttendanceViewModel
    {
        public DateTime Date { get; set; }
        public string EventName { get; set; } = string.Empty;
        public string EventType { get; set; } = string.Empty;
        public int ExpectedAttendance { get; set; }
        public int ActualAttendance { get; set; }
        public decimal AttendanceRate => ExpectedAttendance > 0
            ? (decimal)ActualAttendance / ExpectedAttendance * 100m
            : 0m;
    }

    // RENAMED to avoid conflict with BeyondSportsNamibia.Models.TrainingAttendance
    public class TrainingAttendanceViewModel
    {
        public int SessionId { get; set; }
        public DateTime SessionDate { get; set; }
        public string SessionType { get; set; } = string.Empty;
        public int TeamId { get; set; }
        public string TeamName { get; set; } = string.Empty;
        public int TotalPlayers { get; set; }
        public List<PlayerAttendanceViewModel> PresentPlayers { get; set; } = new();
        public List<PlayerAttendanceViewModel> AbsentPlayers { get; set; } = new();
        public List<PlayerAttendanceViewModel> Players { get; set; } = new();
        public decimal AttendanceRate => TotalPlayers > 0
            ? (decimal)PresentPlayers.Count / TotalPlayers * 100m
            : 0m;
    }

    // REMOVED duplicate TrainingAttendanceViewModel class

    public class PlayerAttendanceViewModel
    {
        public int PlayerId { get; set; }
        public string Name { get; set; } = string.Empty;
        public bool Present { get; set; }
        public string? Notes { get; set; }
        public string? JerseyNumber { get; set; }
    }



}