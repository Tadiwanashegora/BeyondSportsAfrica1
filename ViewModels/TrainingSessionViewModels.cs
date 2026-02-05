using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace BeyondSportsNamibia.Models.ViewModels
{
    

    public class TrainingSessionCreateViewModel
    {
        [Required]
        [Display(Name = "Team")]
        public int TeamId { get; set; }

        [Required]
        [Display(Name = "Session Date")]
        public DateTime SessionDate { get; set; } = DateTime.Now;

        [Required]
        [Display(Name = "Session Type")]
        public string SessionType { get; set; } = "Technical";

        [Required]
        [Range(30, 240)]
        [Display(Name = "Duration (minutes)")]
        public int DurationMinutes { get; set; } = 90;

        [Required]
        [StringLength(200)]
        [Display(Name = "Location")]
        public string Location { get; set; } = "Main Field";
    }

    public class TrainingCalendarViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public DateTime Start { get; set; }
        public DateTime End { get; set; }
        public string Color { get; set; }
        public string TeamName { get; set; }
        public string SessionType { get; set; }
    }

    public class TrainingReportViewModel
    {
        public int SessionId { get; set; }
        public DateTime SessionDate { get; set; }
        public string SessionType { get; set; }
        public string TeamName { get; set; }
        public int TotalPlayers { get; set; }
        public int PresentPlayers { get; set; }
        public int AbsentPlayers { get; set; }
        public decimal AttendanceRate => TotalPlayers > 0
            ? (decimal)PresentPlayers / TotalPlayers * 100
            : 0;
    }

    public class PlayerAttendanceReportViewModel
    {
        public int PlayerId { get; set; }
        public string PlayerName { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public int TotalSessions { get; set; }
        public int PresentCount { get; set; }
        public int AbsentCount { get; set; }
        public decimal AttendanceRate => TotalSessions > 0
            ? (decimal)PresentCount / TotalSessions * 100
            : 0;
        public List<SessionAttendanceDetailViewModel> Sessions { get; set; } = new List<SessionAttendanceDetailViewModel>();
    }

    public class SessionAttendanceDetailViewModel
    {
        public DateTime Date { get; set; }
        public string SessionType { get; set; }
        public string TeamName { get; set; }
        public bool Present { get; set; }
        public string Notes { get; set; }
    }



}