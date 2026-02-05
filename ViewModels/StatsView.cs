using BeyondSportsNamibia.ViewModels;
using BeyondSportsNamibia.Models.ViewModels;


namespace BeyondSportsNamibia.Models.ViewModels
{
    public class PlayerStatsViewModel
    {
        public int PlayerId { get; set; }
        public string PlayerName { get; set; } = string.Empty;
        public int SeasonYear { get; set; }
        public int GamesPlayed { get; set; }
        public int GoalsScored { get; set; }
        public int Assists { get; set; }
        public int Scores { get; set; }
        public int PassesCompleted { get; set; }
        public int PassesFailed { get; set; }
        public int TacklesCompleted { get; set; }
        public int TacklesFailed { get; set; }
        public int DribblesCompleted { get; set; }
        public int DribblesFailed { get; set; }

        public decimal? AssessmentAverage { get; set; }
        public DateTime? LastAssessmentDate { get; set; }
        public string AssessmentDetailsUrl { get; set; } = string.Empty;

        // Calculated properties
        public decimal GoalsPerGame => GamesPlayed > 0 ? (decimal)GoalsScored / GamesPlayed : 0;
        public decimal AssistsPerGame => GamesPlayed > 0 ? (decimal)Assists / GamesPlayed : 0;
        public decimal PassAccuracy => (PassesCompleted + PassesFailed) > 0
            ? (decimal)PassesCompleted / (PassesCompleted + PassesFailed) * 100
            : 0;
        public decimal TackleSuccessRate => (TacklesCompleted + TacklesFailed) > 0
            ? (decimal)TacklesCompleted / (TacklesCompleted + TacklesFailed) * 100
            : 0;
    }

   public class MatchStatsViewModel
    {
        public int MatchId { get; set; }
        public int PlayerId { get; set; }
        public string PlayerName { get; set; } = string.Empty;
        public int MinutesPlayed { get; set; }
        public int Goals { get; set; }
        public int Assists { get; set; }
        public int Shots { get; set; }
        public int ShotsOnTarget { get; set; }
        public int PassesCompleted { get; set; }
        public int PassesAttempted { get; set; }
        public int TacklesWon { get; set; }
        public int TacklesAttempted { get; set; }
        public int DribblesCompleted { get; set; }
        public int DribblesAttempted { get; set; }
        public int YellowCards { get; set; }
        public int RedCards { get; set; }
        public decimal? Rating { get; set; }
        public string TeamName { get; set; } = string.Empty;
        public string Opponent { get; set; } = string.Empty;
        public DateTime MatchDate { get; set; }

        // Add these properties
        public int? LeagueMatchId { get; set; }
        public int? TournamentMatchId { get; set; }
        public int TeamId { get; set; }

        public decimal PassCompletionRate => PassesAttempted > 0
            ? (decimal)PassesCompleted / PassesAttempted * 100
            : 0;
        public decimal ShotAccuracy => Shots > 0
            ? (decimal)ShotsOnTarget / Shots * 100
            : 0;
    }


    

    public class PlayerStatisticsViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Position { get; set; } = string.Empty;
        public Team Teams { get; set; }
        public int? Appearances { get; set; }
        public int? GoalsScored { get; set; }
        public int? Assists { get; set; }
        public int? YellowCards { get; set; }
        public int? RedCards { get; set; }
        public decimal? Rating { get; set; }
    }
}

