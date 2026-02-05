using BeyondSportsNamibia.Models;
using BeyondSportsNamibia.Models.ViewModels;
using BeyondSportsNamibia.ViewModels;
using System.ComponentModel.DataAnnotations.Schema;

namespace BeyondSportsNamibia.Models.ViewModels
{
    public class LeagueViewModel
    {
        public int Id { get; set; }
        public int TenantId { get; set; }
        public string LeagueName { get; set; } = string.Empty;
        public string Season { get; set; } = string.Empty;
        public string Division { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Status { get; set; } = string.Empty;
        public string? Description { get; set; }
        public List<TeamViewModel> Teams { get; set; } = new();
        public List<LeagueStandingViewModel> Standings { get; set; } = new();
    }

    public class LeagueStandingViewModel
    {
        public int TeamId { get; set; }
        public string TeamName { get; set; } = string.Empty;
        public int Position { get; set; }
        public int MatchesPlayed { get; set; }
        public int Wins { get; set; }
        public int Draws { get; set; }
        public int Losses { get; set; }
        public int GoalsFor { get; set; }
        public int GoalsAgainst { get; set; }
        public int GoalDifference => GoalsFor - GoalsAgainst;
        public int Points { get; set; }
        public string Form { get; set; } = string.Empty; // Last 5 matches: W-W-D-L-W
    }

    public class LeagueCreateViewModel
    {
        public string LeagueName { get; set; } = string.Empty;

        public int TenantId { get; set; }
       
        [ForeignKey("TenantId")]
        public virtual Tenant Tenant { get; set; } = null!;
        public string Season { get; set; } = string.Empty;
        public string Division { get; set; } = string.Empty;
        public DateTime StartDate { get; set; } = DateTime.Now;
        public DateTime EndDate { get; set; } = DateTime.Now.AddMonths(6);
        public string? Description { get; set; }
        public List<int> TeamIds { get; set; } = new();
        public List<Team> AvailableTeams { get; internal set; }

        
    
       
    }
    
    public class TeamSelectViewModel
    {
        public int Id { get; set; }
        public string TeamName { get; set; } = string.Empty;
        public string AgeGroup { get; set; } = string.Empty;
    }

    
}