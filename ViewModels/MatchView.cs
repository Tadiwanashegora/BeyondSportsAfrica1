using BeyondSportsNamibia.ViewModels;
using BeyondSportsNamibia.Models.ViewModels;


namespace BeyondSportsNamibia.Models.ViewModels
{
    public class MatchViewModel
    {
        public int Id { get; set; }
        public int TenantId { get; set; } // <- added
        public string MatchType { get; set; } = string.Empty;
        public int? LeagueMatchId { get; set; }
        public int? TournamentMatchId { get; set; }
        public string HomeTeam { get; set; } = string.Empty;
        public string AwayTeam { get; set; } = string.Empty;
        public int? HomeScore { get; set; }
        public int? AwayScore { get; set; }
        public int? HomeTeamId { get; set; }
        public int? AwayTeamId { get; set; }
        public int? MatchWeek { get; set; }
        public DateTime MatchDate { get; set; }
        public string Venue { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string? Stage { get; set; }
        public string? GroupName { get; set; }
        public int? MatchNumber { get; internal set; }
    }

    public class UpcomingMatchViewModel
    {
        public int Id { get; set; }
        public string HomeTeam { get; set; } = string.Empty;
        public string AwayTeam { get; set; } = string.Empty;
        public DateTime MatchDate { get; set; }
        public string Venue { get; set; } = string.Empty;
        public string MatchType { get; set; } = string.Empty;
        public string? LeagueName { get; set; }
        public string? TournamentName { get; set; }
        public int DaysUntil => (MatchDate.Date - DateTime.Now.Date).Days;
    }

    public class MatchCreateViewModel
    {
        public string MatchType { get; set; } = "League";
        public int? LeagueId { get; set; }
        public int? TournamentId { get; set; }
        public int HomeTeamId { get; set; }
        public int AwayTeamId { get; set; }
        public DateTime MatchDate { get; set; } = DateTime.Now.AddDays(1);
        public string Venue { get; set; } = string.Empty;
        public int? MatchWeek { get; set; }
        public string? Stage { get; set; }
        public string? GroupName { get; set; }
        public int? MatchNumber { get; set; }
    }

    public class MatchEventViewModel
    {
        public int TeamId { get; set; }  // Added this
        public int? LeagueMatchId { get; set; }  // Added this
        public int? TournamentMatchId { get; set; }
        public string EventType { get; set; } = string.Empty;
        public int MinuteOfEvent { get; set; }
        public int PlayerId { get; set; }
        public string PlayerName { get; set; } = string.Empty;
        public int? AssistedByPlayerId { get; set; }
        public string? AssistedByPlayerName { get; set; }
        public string? Notes { get; set; }
        public string TeamName { get; set; } = string.Empty;
    }


    public class MatchEventCompleteViewModel
    {
        public string EventType { get; set; } = string.Empty;
        public int MinuteOfEvent { get; set; }
        public int PlayerId { get; set; }
        public string PlayerName { get; set; } = string.Empty;
        public int? AssistedByPlayerId { get; set; }
        public string? AssistedByPlayerName { get; set; }
        public string? Notes { get; set; }
        public string TeamName { get; set; } = string.Empty;
        public int TeamId { get; set; }
        public int? LeagueMatchId { get; set; }
        public int? TournamentMatchId { get; set; }
    }

    public class MatchStatsCompleteViewModel : MatchStatsViewModel
    {
        public int? LeagueMatchId { get; set; }
        public int? TournamentMatchId { get; set; }
        public int TeamId { get; set; }
    }
}