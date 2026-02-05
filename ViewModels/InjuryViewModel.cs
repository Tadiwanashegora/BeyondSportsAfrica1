// BeyondSportsNamibia.Models.ViewModels.InjuryViewModels.cs
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.ComponentModel.DataAnnotations;

namespace BeyondSportsNamibia.Models.ViewModels
{
    // ViewModel for displaying injury details
    public class InjuryViewModel
    {
        public int Id { get; set; }

        [Display(Name = "Injury Type")]
        public string InjuryType { get; set; } = string.Empty;

        [Display(Name = "Injury Date")]
        [DataType(DataType.Date)]
        public DateTime InjuryDate { get; set; }

        [Display(Name = "Expected Recovery Date")]
        [DataType(DataType.Date)]
        public DateTime? ExpectedRecoveryDate { get; set; }

        [Display(Name = "Recovery Status")]
        public string RecoveryStatus { get; set; } = string.Empty;

        [Display(Name = "Treatment Notes")]
        public string TreatmentNotes { get; set; } = string.Empty;

        [Display(Name = "Player")]
        public string PlayerName { get; set; } = string.Empty;
       public int DaysInjured { get; set; }
        public int PlayerId { get; set; }

        // Helper properties
        [Display(Name = "Days Since Injury")]
        public int DaysSinceInjury => (DateTime.Now - InjuryDate).Days;

        [Display(Name = "Days to Recovery")]
        public int? DaysToRecovery => ExpectedRecoveryDate.HasValue ?
            (ExpectedRecoveryDate.Value - DateTime.Now).Days : null;

        [Display(Name = "Status Color")]
        public string StatusColor
        {
            get
            {
                return RecoveryStatus switch
                {
                    "Active" => "danger",
                    "Recovering" => "warning",
                    "Recovered" => "success",
                    _ => "secondary"
                };
            }
        }

        [Display(Name = "Severity Indicator")]
        public string SeverityIndicator
        {
            get
            {
                var days = (DateTime.Now - InjuryDate).Days;
                return days switch
                {
                    <= 7 => "Acute",
                    > 7 and <= 30 => "Subacute",
                    > 30 => "Chronic"
                    
                };
            }
        }
    }

    // ViewModel for creating/editing injuries
    public class InjuryCreateViewModel
    {
        [Display(Name = "Player")]
        [Required(ErrorMessage = "Please select a player")]
        public int PlayerId { get; set; }

        [Display(Name = "Injury Type")]
        [Required(ErrorMessage = "Please select an injury type")]
        [StringLength(100, ErrorMessage = "Injury type cannot exceed 100 characters")]
        public string InjuryType { get; set; } = string.Empty;

        [Display(Name = "Injury Date")]
        [Required(ErrorMessage = "Please select the injury date")]
        [DataType(DataType.Date)]
        public DateTime InjuryDate { get; set; } = DateTime.Now;

        [Display(Name = "Expected Recovery Date")]
        [DataType(DataType.Date)]
        public DateTime? ExpectedRecoveryDate { get; set; }

        [Display(Name = "Recovery Status")]
        [Required(ErrorMessage = "Please select recovery status")]
        public string RecoveryStatus { get; set; } = "Active";

        [Display(Name = "Treatment Notes")]
        [DataType(DataType.MultilineText)]
        [StringLength(1000, ErrorMessage = "Treatment notes cannot exceed 1000 characters")]
        public string TreatmentNotes { get; set; } = string.Empty;

        // Additional fields that might be useful
        [Display(Name = "Body Part")]
        [StringLength(50, ErrorMessage = "Body part cannot exceed 50 characters")]
        public string? BodyPart { get; set; }

        [Display(Name = "Severity")]
        [StringLength(20, ErrorMessage = "Severity cannot exceed 20 characters")]
        public string? Severity { get; set; }

        [Display(Name = "Mechanism of Injury")]
        [StringLength(200, ErrorMessage = "Mechanism cannot exceed 200 characters")]
        public string? Mechanism { get; set; }

        [Display(Name = "Physician Contact")]
        [StringLength(100, ErrorMessage = "Physician contact cannot exceed 100 characters")]
        public string? PhysicianContact { get; set; }

        [Display(Name = "Return to Play Date")]
        [DataType(DataType.Date)]
        public DateTime? ReturnToPlayDate { get; set; }

        [Display(Name = "Re-injury Risk Assessment")]
        [StringLength(20, ErrorMessage = "Risk assessment cannot exceed 20 characters")]
        public string? ReInjuryRisk { get; set; }

        [Display(Name = "Pre-existing Condition")]
        public bool PreExistingCondition { get; set; }

        [Display(Name = "Surgery Required")]
        public bool SurgeryRequired { get; set; }

        [Display(Name = "Surgery Date")]
        [DataType(DataType.Date)]
        public DateTime? SurgeryDate { get; set; }

        [Display(Name = "Rehabilitation Plan")]
        [DataType(DataType.MultilineText)]
        [StringLength(500, ErrorMessage = "Rehabilitation plan cannot exceed 500 characters")]
        public string? RehabilitationPlan { get; set; }

        // Validation methods
        public bool IsValidRecoveryDate()
        {
            if (!ExpectedRecoveryDate.HasValue) return true;
            return ExpectedRecoveryDate.Value >= InjuryDate;
        }

        public bool IsValidReturnToPlayDate()
        {
            if (!ReturnToPlayDate.HasValue) return true;
            return ReturnToPlayDate.Value >= InjuryDate;
        }
    }

    // ViewModel for injury summary/statistics
    public class InjurySummaryViewModel
    {
        public int TotalInjuries { get; set; }
        public int ActiveInjuries { get; set; }
        public int RecoveringInjuries { get; set; }
        public int RecoveredInjuries { get; set; }

        [Display(Name = "Average Recovery Time (days)")]
        public double AverageRecoveryTime { get; set; }

        [Display(Name = "Most Common Injury Type")]
        public string MostCommonInjury { get; set; } = string.Empty;

        [Display(Name = "Most Affected Body Part")]
        public string MostAffectedBodyPart { get; set; } = string.Empty;

        public Dictionary<string, int> InjuriesByType { get; set; } = new();
        public Dictionary<string, int> InjuriesByMonth { get; set; } = new();
        public Dictionary<string, int> InjuriesByPlayer { get; set; } = new();
        public Dictionary<string, int> InjuriesBySeverity { get; set; } = new();

        // Additional statistics
        public decimal InjuryRatePer1000Hours { get; set; }
        public decimal ReInjuryRate { get; set; }
        public decimal SurgeryRate { get; set; }

        public List<PlayerInjurySummary> PlayerInjurySummaries { get; set; } = new();

        // Time-based statistics
        public int InjuriesLast30Days { get; set; }
        public int InjuriesLast90Days { get; set; }
        public int InjuriesLastYear { get; set; }

        [Display(Name = "Injury Trend")]
        public string Trend => GetInjuryTrend();

        private string GetInjuryTrend()
        {
            if (InjuriesLast30Days == 0 || InjuriesLast90Days == 0) return "Stable";

            var rate30Days = InjuriesLast30Days;
            var rate90Days = InjuriesLast90Days / 3.0; // Average per 30 days

            if (rate30Days > rate90Days * 1.2) return "Increasing";
            if (rate30Days < rate90Days * 0.8) return "Decreasing";
            return "Stable";
        }
    }

    public class PlayerInjurySummary
    {
        public int PlayerId { get; set; }
        public string PlayerName { get; set; } = string.Empty;
        public string Position { get; set; } = string.Empty;
        public int TotalInjuries { get; set; }
        public int ActiveInjuries { get; set; }
        public int DaysLostToInjury { get; set; }
        public DateTime? LastInjuryDate { get; set; }
        public string MostCommonInjury { get; set; } = string.Empty;

        [Display(Name = "Injury Risk Level")]
        public string RiskLevel
        {
            get
            {
                if (TotalInjuries >= 3 || DaysLostToInjury > 90) return "High";
                if (TotalInjuries >= 2 || DaysLostToInjury > 30) return "Medium";
                return "Low";
            }
        }
    }

    // ViewModel for injury reports
    public class InjuryReportViewModel
    {
        [Display(Name = "Start Date")]
        [DataType(DataType.Date)]
        [Required(ErrorMessage = "Please select a start date")]
        public DateTime StartDate { get; set; } = DateTime.Now.AddMonths(-3);

        [Display(Name = "End Date")]
        [DataType(DataType.Date)]
        [Required(ErrorMessage = "Please select an end date")]
        public DateTime EndDate { get; set; } = DateTime.Now;

        [Display(Name = "Player")]
        public int? PlayerId { get; set; }

        [Display(Name = "Injury Type")]
        public string? InjuryType { get; set; }

        [Display(Name = "Recovery Status")]
        public string? RecoveryStatus { get; set; }

        [Display(Name = "Include Inactive Players")]
        public bool IncludeInactivePlayers { get; set; }

        [Display(Name = "Group By")]
        public string GroupBy { get; set; } = "Month"; // Month, Player, InjuryType, Status

        // Report results
        public List<InjuryViewModel> Injuries { get; set; } = new();
        public InjurySummaryViewModel Summary { get; set; } = new();

        // Report metadata
        public DateTime GeneratedAt { get; set; } = DateTime.Now;
        public string GeneratedBy { get; set; } = string.Empty;

        // Filter options for the view
        public List<SelectListItem> Players { get; set; } = new();
        public List<SelectListItem> InjuryTypes { get; set; } = new();
        public List<SelectListItem> RecoveryStatuses { get; set; } = new();
        public List<SelectListItem> GroupByOptions { get; set; } = new();

        public InjuryReportViewModel()
        {
            // Initialize default grouping options
            GroupByOptions = new List<SelectListItem>
            {
                new SelectListItem { Value = "Month", Text = "Month" },
                new SelectListItem { Value = "Player", Text = "Player" },
                new SelectListItem { Value = "InjuryType", Text = "Injury Type" },
                new SelectListItem { Value = "Status", Text = "Recovery Status" },
                new SelectListItem { Value = "Severity", Text = "Severity" }
            };
        }

        public bool IsValidDateRange()
        {
            return StartDate <= EndDate;
        }

        public string GetReportTitle()
        {
            var title = "Injury Report";

            if (StartDate != default && EndDate != default)
            {
                title += $" ({StartDate:yyyy-MM-dd} to {EndDate:yyyy-MM-dd})";
            }

            if (!string.IsNullOrEmpty(RecoveryStatus))
            {
                title += $" - {RecoveryStatus} Injuries";
            }

            return title;
        }
    }

    // ViewModel for injury prevention analytics
    public class InjuryPreventionViewModel
    {
        public Dictionary<string, int> InjuriesByPosition { get; set; } = new();
        public Dictionary<string, int> InjuriesBySessionType { get; set; } = new();
        public Dictionary<string, int> InjuriesBySurfaceType { get; set; } = new();
        public Dictionary<string, int> InjuriesByWeatherCondition { get; set; } = new();
        public Dictionary<string, int> InjuriesByTimeOfDay { get; set; } = new();

        public List<InjuryRiskFactor> TopRiskFactors { get; set; } = new();
        public List<PreventionRecommendation> Recommendations { get; set; } = new();

        public decimal OverallRiskScore { get; set; }
        public string RiskLevel => OverallRiskScore switch
        {
            < 30 => "Low",
            < 60 => "Medium",
            < 80 => "High",
            _ => "Critical"
        };

        public Dictionary<string, decimal> PlayerRiskScores { get; set; } = new();
    }

    public class InjuryRiskFactor
    {
        public string Factor { get; set; } = string.Empty;
        public int Frequency { get; set; }
        public decimal RelativeRisk { get; set; }
        public string MitigationStrategy { get; set; } = string.Empty;
    }

    public class PreventionRecommendation
    {
        public string Area { get; set; } = string.Empty;
        public string Recommendation { get; set; } = string.Empty;
        public string Priority { get; set; } = "Medium"; // High, Medium, Low
        public string ExpectedImpact { get; set; } = string.Empty;
        public string ActionSteps { get; set; } = string.Empty;
    }
}