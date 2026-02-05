using BeyondSportsNamibia.ViewModels;
using BeyondSportsNamibia.Models.ViewModels;


namespace BeyondSportsNamibia.Models.ViewModels
{
    public class HomePageViewModel
    {
        public string SearchTerm { get; set; } = "";
        public int? SelectedCategoryId { get; set; }
        public string SortBy { get; set; } = "newest";
        public int TotalProducts { get; set; }
        public int TotalServices { get; set; }
    }
}