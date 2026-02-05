// ViewModels/AnalysisDashboardViewModel.cs
using BeyondSportsNamibia.Models;
using BeyondSportsNamibia.Models.Enums;
using System;
using System.Collections.Generic;
using BeyondSportsNamibia.ViewModels;
using BeyondSportsNamibia.Models.ViewModels;


namespace BeyondSportsNamibia.Models.ViewModels
{
    public class AnalysisDashboardViewModel
    {
        public List<VideoStreamViewModel> ActiveStreams { get; set; } = new();
        public List<VideoStreamViewModel> InactiveStreams { get; set; } = new();
        public List<AnalysisJobViewModel> RecentJobs { get; set; } = new();
        public bool IsPythonAvailable { get; set; }
        public int TotalStreams { get; set; }
        public int TotalJobs { get; set; }

    
        public int CompletedAnalyses { get; set; }
        public int PendingJobs { get; set; }
        public List<FrameAnalysis> RecentAnalyses { get; set; } = new();

    
        public int ActiveJobs => RecentJobs?.Count(j => j.Status == JobStatus.Processing) ?? 0;
        public int CompletedJobs => RecentJobs?.Count(j => j.Status == JobStatus.Completed) ?? 0;
    }

    public class VideoStreamViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Url { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public bool IsActive { get; set; }
        public string TeamHome { get; set; } = string.Empty;
        public string TeamAway { get; set; } = string.Empty;
    }

    public class AnalysisJobViewModel
    {
        public int Id { get; set; }
        public string StreamId { get; set; } = string.Empty;
        public DateTime StartedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
        public JobStatus Status { get; set; }
        public int FramesProcessed { get; set; }
        public int TotalFrames { get; set; }
        public string? ErrorMessage { get; set; }
    }

    public class LiveAnalysisViewModel
    {
        public VideoStreamViewModel Stream { get; set; } = null!;
        public FrameAnalysis? LastAnalysis { get; set; }
    }

    public class StreamAnalysisDashboardViewModel
    {
        public VideoStreamViewModel Stream { get; set; } = null!;
        public GameStatistics Statistics { get; set; } = null!;
        public List<HockeyEvent> RecentEvents { get; set; } = new();
        public List<string> ActiveStreams { get; set; } = new();
    }
}