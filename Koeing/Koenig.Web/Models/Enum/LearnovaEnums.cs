using System;

namespace Koenig.Web.Models.Enum
{
    /// <summary>
    /// Status of a lesson in the course
    /// </summary>
    public enum LessonStatus
    {
        Locked = 0,
        NotStarted = 1,
        InProgress = 2,
        Completed = 3
    }

    /// <summary>
    /// Status of a quiz/assessment
    /// </summary>
    public enum QuizStatus
    {
        Locked = 0,
        NotStarted = 1,
        InProgress = 2,
        Passed = 3,
        Failed = 4
    }

    /// <summary>
    /// Status of a module (collection of lessons)
    /// </summary>
    public enum ModuleStatus
    {
        Locked = 0,
        NotStarted = 1,
        InProgress = 2,
        Completed = 3
    }

    /// <summary>
    /// Tab identifiers for the main navigation
    /// </summary>
    public enum TabId
    {
        Course = 0,
        Qubits = 1,
        Resources = 2,
        Support = 3,
        Certificate = 4
    }

    /// <summary>
    /// Type of content item in a module
    /// </summary>
    public enum ContentType
    {
        Video = 0,
        Document = 1,
        Quiz = 2,
        Assignment = 3,
        Lab = 4
    }
}
