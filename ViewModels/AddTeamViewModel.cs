using Microsoft.AspNetCore.Mvc.Rendering;

namespace BeyondSportsNamibia.Models.ViewModels
{
    public class AddTeamViewModel
    {
        public int LeagueId { get; set; }
        public int TeamId { get; set; }
        public List<SelectListItem> AvailableTeams { get; set; } = new List<SelectListItem>();
    }
}