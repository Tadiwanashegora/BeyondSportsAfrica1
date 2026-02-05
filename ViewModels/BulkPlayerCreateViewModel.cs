using BeyondSportsNamibia.Models.ViewModels;

namespace BeyondSportsNamibia.ViewModels
{
    public class BulkPlayerCreateViewModel
    {
        public List<PlayerCreateViewModel> Players { get; set; } = new List<PlayerCreateViewModel>();
    }
}