using BeyondSportsNamibia.Models.ViewModels;
using System;
using System.ComponentModel.DataAnnotations;

namespace BeyondSportsNamibia.Models.ViewModels
{
    public class TournamentViewModel
    {
        public int Id { get; set; }
        public int TenantId { get; set; } // <- added
        public string TournamentName { get; set; } = string.Empty;
        public string TournamentType { get; set; } = string.Empty;
        public string AgeGroup { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Venue { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string? WinnerTeam { get; set; }
        public List<TournamentGroupViewModel> Groups { get; set; } = new();
        public List<TournamentMatchViewModel> KnockoutMatches { get; set; } = new();
    }

    public class TournamentGroupViewModel
    {
        public string GroupName { get; set; } = string.Empty;
        public List<TournamentStandingViewModel> Standings { get; set; } = new();
        public List<TournamentMatchViewModel> Matches { get; set; } = new();
    }

    public class TournamentStandingViewModel
    {
        public int TeamId { get; set; }
        public string TeamName { get; set; } = string.Empty;
        public string GroupName { get; set; } = string.Empty;
        public int MatchesPlayed { get; set; }
        public int Wins { get; set; }
        public int Draws { get; set; }
        public int Losses { get; set; }
        public int GoalsFor { get; set; }
        public int GoalsAgainst { get; set; }
        public int GoalDifference => GoalsFor - GoalsAgainst;
        public int Points { get; set; }
        public int Position { get; set; }
        public bool QualifiedForNextRound { get; set; }
    }

    public class TournamentMatchViewModel
    {
        public int Id { get; set; }
        public string Stage { get; set; } = string.Empty;
        public string? GroupName { get; set; }
        public string HomeTeam { get; set; } = string.Empty;
        public string AwayTeam { get; set; } = string.Empty;
        public int? HomeScore { get; set; }
        public int? AwayScore { get; set; }
        public int? HomePenaltyScore { get; set; }
        public int? AwayPenaltyScore { get; set; }
        public DateTime MatchDate { get; set; }
        public string Venue { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string? Winner { get; set; }
    }

 
        public class TournamentTeamStatsViewModel
        {
            public int TeamId { get; set; }
            public string TeamName { get; set; } = string.Empty;
            public string Group { get; set; } = string.Empty;
            public int MatchesPlayed { get; set; }
            public int Wins { get; set; }
            public int Draws { get; set; }
            public int Losses { get; set; }
            public int GoalsFor { get; set; }
            public int GoalsAgainst { get; set; }
            public int GoalDifference => GoalsFor - GoalsAgainst;
            public int Points { get; set; }
            public bool QualifiedForNextRound { get; set; }
    }

        public class TournamentCreateViewModel
        {
            [Required(ErrorMessage = "Tournament name is required")]
            [Display(Name = "Tournament Name")]
            [StringLength(100, ErrorMessage = "Tournament name cannot exceed 100 characters")]
            public string TournamentName { get; set; } = string.Empty;

            [Required(ErrorMessage = "Tournament type is required")]
            [Display(Name = "Tournament Type")]
            public string TournamentType { get; set; } = "Knockout";

            [Required(ErrorMessage = "Age group is required")]
            [Display(Name = "Age Group")]
            public string AgeGroup { get; set; } = string.Empty;

            [Required(ErrorMessage = "Start date is required")]
            [Display(Name = "Start Date")]
            [DataType(DataType.Date)]
            public DateTime StartDate { get; set; } = DateTime.Now;

            [Required(ErrorMessage = "End date is required")]
            [Display(Name = "End Date")]
            [DataType(DataType.Date)]
            public DateTime EndDate { get; set; } = DateTime.Now.AddDays(7);

            [Required(ErrorMessage = "Venue is required")]
            [Display(Name = "Venue")]
            [StringLength(200, ErrorMessage = "Venue cannot exceed 200 characters")]
            public string Venue { get; set; } = string.Empty;

            [Display(Name = "Description")]
            [DataType(DataType.MultilineText)]
            [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
            public string? Description { get; set; }

            // Validation for dates
            public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
            {
                if (EndDate < StartDate)
                {
                    yield return new ValidationResult(
                        "End date must be after start date",
                        new[] { nameof(EndDate) });
                }
            }
        }
    }


