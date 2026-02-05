using BeyondSportsNamibia.ViewModels;
using BeyondSportsNamibia.Models.ViewModels;


namespace BeyondSportsNamibia.Models.ViewModels
{
    public class TeamViewModel
    {
        public int Id { get; set; }
        public string TeamName { get; set; } = string.Empty;
        public string AgeGroup { get; set; } = string.Empty;
        public string Division { get; set; } = string.Empty;
        public string? CoachName { get; set; }
        public string? CoachContact { get; set; }
        public DateTime EstablishedDate { get; set; }
        public bool IsActive { get; set; }
        public int PlayerCount { get; set; }
        public List<PlayerViewModel> Players { get; set; } = new();
        public List<UpcomingMatchViewModel> UpcomingMatches { get; set; } = new();
    }

    public class TeamCreateViewModel
    {
        public string TeamName { get; set; } = string.Empty;
        public string AgeGroup { get; set; } = string.Empty;
        public string Division { get; set; } = string.Empty;
        public string? CoachName { get; set; }
        public string? CoachContact { get; set; }
        public DateTime EstablishedDate { get; set; } = DateTime.Now;
        public int TenantId { get; set; }
    }

    public class TeamPlayerAssignmentViewModel
    {
        public int TeamId { get; set; }
        public int PlayerId { get; set; }
        public string? JerseyNumber { get; set; }
        public string? Role { get; set; } = "Player";
        public DateTime JoinedDate { get; set; } = DateTime.Now;
    }
}