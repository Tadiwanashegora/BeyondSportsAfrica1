using System.ComponentModel.DataAnnotations;

namespace BeyondSportsNamibia.Models.ViewModels
{
    public class SubStatsViewModel
    {
        public int AssessmentId { get; set; }
        public int PlayerId { get; set; }
        public string PlayerName { get; set; }
        public string PlayerStatsUrl { get; set; } = string.Empty;
        public string AgeGroup { get; set; } = string.Empty;
        public int TeamId { get; set; }
        public string TeamName { get; set; }
        public string PlayerPosition { get; set; }
        public DateTime AssessmentDate { get; set; }
        public string AssessmentType { get; set; }
        public int SeasonYear { get; set; }

        public int NumberOfSelectors { get; set; }
        public bool HasHeadCoach { get; set; }
        public string Notes { get; set; }

        // Selector scores
        public List<SelectorScoreViewModel> SelectorScores { get; set; } = new List<SelectorScoreViewModel>();
        public HeadCoachScoreViewModel HeadCoachScore { get; set; }

        // ADD THIS NEW PROPERTY
        public List<DetailedSelectorScoreViewModel>? DetailedSelectorScores { get; set; }

        // Test results
        public List<FitnessTestViewModel> FitnessTests { get; set; } = new List<FitnessTestViewModel>();
        public List<SkillTestViewModel> SkillTests { get; set; } = new List<SkillTestViewModel>();

        // Totals
        public List<FitnessTestInput> FitnessTestInputs { get; set; } = new List<FitnessTestInput>();
        public List<SkillTestInput> SkillTestInputs { get; set; } = new List<SkillTestInput>();
        public decimal TotalSelectorPercentage { get; set; }
        public decimal TotalHeadCoachPercentage { get; set; }
        public decimal FitnessTestPercentage { get; set; }
        public decimal SkillTestPercentage { get; set; }
        public decimal OverallPercentage { get; set; }
        public string Grade { get; set; }
        public string Recommendation { get; set; }
        public List<int> SelectorNumbers { get; internal set; }
    }

    public class SelectorScoreViewModel
    {
        public int SelectorNumber { get; set; }
        public string SelectorName { get; set; }
        public decimal FitnessScore { get; set; }
        public decimal SkillsScore { get; set; }
        public decimal GameIntelligenceScore { get; set; }
        public decimal AttitudeScore { get; set; }
        public decimal PotentialScore { get; set; }
        public decimal TotalScore { get; set; }
        public DateTime ScoredDate { get; set; }
    }

    // ADD THIS NEW CLASS
    public class DetailedSelectorScoreViewModel
    {
        public int SelectorNumber { get; set; }
        public string SelectorName { get; set; } = string.Empty;

        // Fitness Details (20%)
        public decimal Speed { get; set; }
        public decimal Strength { get; set; }
        public decimal TotalFitness { get; set; }

        // Skills Details (50%)
        public decimal Passing { get; set; }
        public decimal Defending { get; set; }
        public decimal Dribbling { get; set; }
        public decimal PossessionLW { get; set; }
        public decimal GoalScoring { get; set; }
        public decimal TotalSkills { get; set; }

        // Other categories
        public decimal GameIntelligence { get; set; }
        public decimal Attitude { get; set; }
        public decimal Potential { get; set; }
        public decimal TotalPercentage { get; set; }

        public DateTime ScoredDate { get; set; }
    }

    public class HeadCoachScoreViewModel
    {
        public string CoachName { get; set; }
        public decimal FitnessScore { get; set; }
        public decimal SkillsScore { get; set; }
        public decimal GameIntelligenceScore { get; set; }
        public decimal AttitudeScore { get; set; }
        public decimal PotentialScore { get; set; }
        public decimal TotalScore { get; set; }
        public string Comments { get; set; }
        public DateTime ScoredDate { get; set; }
    }

    public class FitnessTestViewModel
    {
        public string TestType { get; set; }
        public string TestName { get; set; }
        public decimal? ScoreValue { get; set; }
        public string ScoreUnit { get; set; }
        public int? Rating { get; set; }
        public decimal? PercentageScore { get; set; }
        public string Notes { get; set; }
    }

    public class SkillTestViewModel
    {
        public string SkillCategory { get; set; }
        public string TestName { get; set; }
        public int? Attempts { get; set; }
        public int? Successful { get; set; }
        public decimal? SuccessRate { get; set; }
        public int? Rating { get; set; }
        public decimal? PercentageScore { get; set; }
        public string Notes { get; set; }
    }

    // ✅ Input model for creating assessments
    public class CreateAssessmentViewModel
    {
        [Required]
        public int PlayerId { get; set; }

        [Required]
        public int TeamId { get; set; }

        [Required]
        public DateTime AssessmentDate { get; set; }

        [Required]
        public string AssessmentType { get; set; }

        [Required]
        [Range(1, 7, ErrorMessage = "Select 1-7 selectors")]
        [Display(Name = "Number of Selectors")]
        public int NumberOfSelectors { get; set; } = 1;

        [Display(Name = "Include Head Coach Assessment")]
        public bool HasHeadCoach { get; set; } = false;

        public string Notes { get; set; }
    }

    // ✅ Input models for scoring
    public class TeamPlayerScores
    {
        public Dictionary<int, SelectorScoreInput> SelectorScores { get; set; } = new();
        public HeadCoachScoreInput? HeadCoachScore { get; set; }
    }

    public class SelectorScoreInput
    {
        public decimal FitnessScore { get; set; }
        public decimal SkillsScore { get; set; }
        public decimal GameIntelligenceScore { get; set; }
        public decimal AttitudeScore { get; set; }
        public decimal PotentialScore { get; set; }
    }

    public class HeadCoachScoreInput
    {
        public decimal FitnessScore { get; set; }
        public decimal SkillsScore { get; set; }
        public decimal GameIntelligenceScore { get; set; }
        public decimal AttitudeScore { get; set; }
        public decimal PotentialScore { get; set; }
        public string? Comments { get; set; }
    }

    // ADD THIS NEW CLASS FOR DETAILED SCORING INPUT
    public class DetailedScoreInput
    {
        public decimal Speed { get; set; }
        public decimal Strength { get; set; }
        public decimal Passing { get; set; }
        public decimal Defending { get; set; }
        public decimal Dribbling { get; set; }
        public decimal PossessionLW { get; set; }
        public decimal GoalScoring { get; set; }
        public decimal GameIntelligence { get; set; }
        public decimal Attitude { get; set; }
        public decimal Potential { get; set; }
    }

    public class FitnessTestInput
    {
        public string TestType { get; set; }
        public string TestName { get; set; }
        public decimal? ScoreValue { get; set; }
        public string ScoreUnit { get; set; }
        public decimal? Rating { get; set; }
        public string Notes { get; set; }
    }

    public class SkillTestInput
    {
        public string SkillCategory { get; set; }
        public string TestName { get; set; }
        public int? Attempts { get; set; }
        public int? Successful { get; set; }
        public decimal? Rating { get; set; }
        public string Notes { get; set; }
    }
}