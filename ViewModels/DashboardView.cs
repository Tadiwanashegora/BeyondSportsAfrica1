using System;
using System.Collections.Generic;
using BeyondSportsNamibia.ViewModels;
using BeyondSportsNamibia.Models.ViewModels;


namespace BeyondSportsNamibia.Models.ViewModels
{  // Main Dashboard ViewModel for DashboardController
    public class DashboardViewModel
    {
        public int TotalPlayers { get; set; }
        public int TotalTeams { get; set; }
        public int ActiveLeagues { get; set; }
        public int ActiveTournaments { get; set; }
        public int UpcomingMatches { get; set; }
        public int ActiveInjuries { get; set; }
        public string RecentEvents { get; set; }
        public List<UpcomingMatchViewModel> UpcomingMatchesList { get; set; } = new();
        public List<TopScorerViewModel> TopScorers { get; set; } = new();
        public List<InjuryViewModel> RecentInjuries { get; set; } = new();
        public AttendanceOverviewViewModel AttendanceOverview { get; set; } = new();
    }

   

    public class TopScorerViewModel
    {
        public int PlayerId { get; set; }
        public string PlayerName { get; set; } = string.Empty;
        public string TeamName { get; set; } = string.Empty;
        public int Goals { get; set; }
        public int Assists { get; set; }
        public int GamesPlayed { get; set; }
        public decimal GoalsPerGame { get; set; }
    }

   
    public class AttendanceOverviewViewModel
    {
        public int TotalEventsThisMonth { get; set; }
        public int TotalAttendeesThisMonth { get; set; }
        public decimal MatchAttendanceRate { get; set; }
        public decimal TrainingAttendanceRate { get; set; }
    }

    public class AttendanceReportViewModel
    {
        public DateTime FromDate { get; set; } = DateTime.Now.AddMonths(-1);
        public DateTime ToDate { get; set; } = DateTime.Now;
        public List<EventAttendanceViewModel> Events { get; set; } = new();
        public decimal OverallAttendanceRate { get; set; }
        public int TotalEvents { get; set; }
        public int TotalExpected { get; set; }
        public int TotalActual { get; set; }
    }

   
}