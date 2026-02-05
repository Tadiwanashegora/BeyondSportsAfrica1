using BeyondSportsNamibia.ViewModels;
using BeyondSportsNamibia.Models.ViewModels;
using System.ComponentModel.DataAnnotations;


namespace BeyondSportsNamibia.Models.ViewModels
{
    public class VerifyEmailViewModel
    {
        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress]
        public string Email { get; set; }
    }
}