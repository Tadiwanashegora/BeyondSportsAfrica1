
using BeyondSportsNamibia.ViewModels;
using BeyondSportsNamibia.Models.ViewModels;


namespace BeyondSportsNamibia.Models.ViewModels
{
    public class PlayerViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Age { get; set; }
        public string Position { get; set; } = string.Empty;
        public string NationalTeam { get; set; } = string.Empty;
        public string School { get; set; } = string.Empty;
        public string ContactNumber { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public string CurrentTeam { get; set; } = string.Empty;
    }

    public class PlayerCreateViewModel
    {
        public string Name { get; set; } = string.Empty;
        public int Age { get; set; }
        public string Position { get; set; } = string.Empty;
        public string NationalTeam { get; set; } = string.Empty;
        public string School { get; set; } = string.Empty;
        public DateTime DateOfBirth { get; set; }
        public string ContactNumber { get; set; } = string.Empty;
        public string EmergencyContact { get; set; } = string.Empty;
        public int TenantId { get; set; }
        public int? TeamId { get; set; }
        public string? JerseyNumber { get; set; }
    }

        public class PlayerDetailsViewModel
        {
            public int Id { get; set; }
            public string Name { get; set; } = string.Empty;
            public int Age { get; set; }
            public string Position { get; set; } = string.Empty;
            public string NationalTeam { get; set; } = string.Empty;
            public string School { get; set; } = string.Empty;
            public DateTime DateOfBirth { get; set; }
            public string ContactNumber { get; set; } = string.Empty;
            public string EmergencyContact { get; set; } = string.Empty;
            public List<TeamPlayerViewModel> Teams { get; set; } = new();
            public PlayerStatsViewModel SeasonStats { get; set; } = new();
            public List<InjuryViewModel> Injuries { get; set; } = new();
            public List<MatchStatsViewModel> RecentMatches { get; set; } = new();
        }

        public class TeamPlayerViewModel
        {
            public int TeamId { get; set; }
            public int PlayerId { get; set; }  // Added this
            public string PlayerName { get; set; } = string.Empty;
            public string TeamName { get; set; } = string.Empty;
            public DateTime JoinedDate { get; set; }
            public DateTime? LeftDate { get; set; }
            public string? JerseyNumber { get; set; }
            public string? Role { get; set; }
            public bool IsActive { get; set; }
        
    }
}