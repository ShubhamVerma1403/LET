using Koenig.Web.Models.Enum;
using System;
using System.Collections.Generic;

namespace Koenig.Web.Models
{
    /// <summary>
    /// Main view model for the Learnova dashboard
    /// </summary>
    public class LearnovaViewModel
    {
        public LearnovaViewModel()
        {
            Modules = new List<LearnovaModule>();
            ActiveTab = TabId.Course;
        }

        // Identity - mapped from existing StudentModel
        public int ClientId { get; set; }
        public int TrainerBatchId { get; set; }
        public long SCID { get; set; }
        public string Mode { get; set; }

        // Display data
        public LearnerProfile Learner { get; set; }
        public LearnovaCourse Course { get; set; }
        public LearnovaProgress Progress { get; set; }
        public List<LearnovaModule> Modules { get; set; }

        // UI State
        public TabId ActiveTab { get; set; }
        public int? SelectedModuleId { get; set; }
        public int? SelectedLessonId { get; set; }
    }

    /// <summary>
    /// Learner/Student profile information
    /// </summary>
    public class LearnerProfile
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Avatar { get; set; }
        public string Phone { get; set; }
        public int UnreadNotifications { get; set; }

        public LearnerProfile()
        {
            Avatar = "/Content/images/default-avatar.png";
            UnreadNotifications = 0;
        }
    }

    /// <summary>
    /// Course information
    /// </summary>
    public class LearnovaCourse
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Provider { get; set; }
        public string ProviderLogo { get; set; }
        public string Description { get; set; }
        public string Abbreviation { get; set; }
        public int TotalHours { get; set; }
        public int TotalModules { get; set; }
        public int TotalLessons { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool CertificateAvailable { get; set; }
        public string TimeZone { get; set; }

        // Trainer info
        public string TrainerName { get; set; }
        public string TrainerEmail { get; set; }
        public string TrainerWhatsApp { get; set; }

        // CCE info
        public string CCEName { get; set; }
        public string CCEEmail { get; set; }
        public string CCEPhone { get; set; }

        public LearnovaCourse()
        {
            Provider = "Koenig Solutions";
            ProviderLogo = "/Content/images/koenig-logo.png";
            CertificateAvailable = false;
        }
    }

    /// <summary>
    /// Overall progress tracking
    /// </summary>
    public class LearnovaProgress
    {
        public int OverallPercentage { get; set; }
        public int CompletedLessons { get; set; }
        public int TotalLessons { get; set; }
        public int CompletedModules { get; set; }
        public int TotalModules { get; set; }
        public int QuizzesPassed { get; set; }
        public int TotalQuizzes { get; set; }
        public int AverageQuizScore { get; set; }
        public int QubitsAccuracy { get; set; }
        public int QubitsCompleted { get; set; }
        public int QubitsTotal { get; set; }
        public int TotalWatchedMinutes { get; set; }
        public int TotalCourseMinutes { get; set; }

        public LearnovaProgress()
        {
            OverallPercentage = 0;
            CompletedLessons = 0;
            TotalLessons = 0;
            QuizzesPassed = 0;
            TotalQuizzes = 0;
            AverageQuizScore = 0;
            QubitsAccuracy = 0;
            QubitsCompleted = 0;
        }
    }

    /// <summary>
    /// A module/chapter in the course
    /// </summary>
    public class LearnovaModule
    {
        public LearnovaModule()
        {
            Lessons = new List<LearnovaLesson>();
            Quizzes = new List<LearnovaQuiz>();
            Status = ModuleStatus.Locked;
        }

        public int Id { get; set; }
        public int Order { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public int Duration { get; set; } // in minutes
        public ModuleStatus Status { get; set; }
        public int Progress { get; set; } // percentage 0-100
        public List<LearnovaLesson> Lessons { get; set; }
        public List<LearnovaQuiz> Quizzes { get; set; }
        public bool IsExpanded { get; set; }
    }

    /// <summary>
    /// A lesson/video within a module
    /// </summary>
    public class LearnovaLesson
    {
        public int Id { get; set; }
        public int ModuleId { get; set; }
        public int Order { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public int Duration { get; set; } // in minutes
        public LessonStatus Status { get; set; }
        public string VideoUrl { get; set; }
        public string ThumbnailUrl { get; set; }
        public int WatchedSeconds { get; set; }
        public int TotalSeconds { get; set; }
        public int WatchedPercentage { get; set; }
        public ContentType ContentType { get; set; }
        public DateTime? CompletedDate { get; set; }

        public LearnovaLesson()
        {
            Status = LessonStatus.Locked;
            ContentType = ContentType.Video;
            WatchedPercentage = 0;
        }
    }

    /// <summary>
    /// A quiz/assessment within a module
    /// </summary>
    public class LearnovaQuiz
    {
        public int Id { get; set; }
        public int ModuleId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public int TotalQuestions { get; set; }
        public int PassingScore { get; set; } // percentage required to pass
        public int TimeLimit { get; set; } // in minutes, 0 = no limit
        public QuizStatus Status { get; set; }
        public int? Score { get; set; }
        public int? Attempts { get; set; }
        public int MaxAttempts { get; set; } // 0 = unlimited
        public DateTime? LastAttemptDate { get; set; }
        public DateTime? PassedDate { get; set; }

        public LearnovaQuiz()
        {
            Status = QuizStatus.Locked;
            PassingScore = 70;
            MaxAttempts = 0; // unlimited by default
        }
    }

    /// <summary>
    /// Resource/document available for download
    /// </summary>
    public class LearnovaResource
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string FileUrl { get; set; }
        public string FileType { get; set; } // pdf, doc, zip, etc.
        public long FileSize { get; set; } // in bytes
        public string Icon { get; set; }
        public DateTime UploadedDate { get; set; }

        public string FileSizeDisplay
        {
            get
            {
                if (FileSize < 1024)
                    return $"{FileSize} B";
                if (FileSize < 1024 * 1024)
                    return $"{FileSize / 1024} KB";
                return $"{FileSize / (1024 * 1024)} MB";
            }
        }
    }

    /// <summary>
    /// Notification item
    /// </summary>
    public class LearnovaNotification
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Message { get; set; }
        public string Type { get; set; } // info, success, warning, error
        public string Icon { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool IsRead { get; set; }
        public string ActionUrl { get; set; }
    }

    /// <summary>
    /// Qubits practice session data
    /// </summary>
    public class LearnovaQubitsSession
    {
        public int Id { get; set; }
        public int ModuleId { get; set; }
        public string ModuleName { get; set; }
        public int TotalQuestions { get; set; }
        public int CorrectAnswers { get; set; }
        public int Accuracy { get; set; }
        public DateTime? LastPracticeDate { get; set; }
        public bool IsAvailable { get; set; }

        public LearnovaQubitsSession()
        {
            IsAvailable = true;
        }
    }
}
