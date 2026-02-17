using Koenig.Web.Helpers;
using Koenig.Web.Models;
using Koenig.Web.Models.Enum;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web.Mvc;

namespace Koenig.Web.Controllers
{
    [Authorize]
    public class LearnovaController : Controller
    {
        private readonly SessionHelper _sessionHelper;

        public LearnovaController()
        {
            _sessionHelper = new SessionHelper();
        }

        #region Main Actions

        /// <summary>
        /// Main dashboard view
        /// </summary>
        public ActionResult Index()
        {
            try
            {
                int clientId = GetClientId();
                string mode = GetCurrentMode();

                // Security check - only allow authorized users
                if (!LearnovaHelper.ShouldUseLearnovaUI(clientId, mode))
                {
                    return RedirectToAction("Index", "Student");
                }

                // Get passed model from StudentController or rebuild it
                var studentModel = TempData["StudentModel"] as StudentModel;

                LearnovaViewModel model;

                if (studentModel != null)
                {
                    // Map from passed StudentModel
                    model = MapFromStudentModel(studentModel);
                }
                else
                {
                    // Build fresh model (direct URL access)
                    model = BuildLearnovaViewModel(clientId);
                }

                return View(model);
            }
            catch (Exception ex)
            {
                // Log error and redirect to student dashboard
                LogError("LearnovaController.Index", ex);
                return RedirectToAction("Index", "Student");
            }
        }

        /// <summary>
        /// Course content tab
        /// </summary>
        public ActionResult Course()
        {
            var model = GetBaseModel();
            if (model == null) return RedirectToAction("Index", "Student");

            model.ActiveTab = TabId.Course;
            return View("Index", model);
        }

        /// <summary>
        /// Qubits practice tab
        /// </summary>
        public ActionResult Qubits()
        {
            var model = GetBaseModel();
            if (model == null) return RedirectToAction("Index", "Student");

            model.ActiveTab = TabId.Qubits;
            return View("Index", model);
        }

        /// <summary>
        /// Resources tab
        /// </summary>
        public ActionResult Resources()
        {
            var model = GetBaseModel();
            if (model == null) return RedirectToAction("Index", "Student");

            model.ActiveTab = TabId.Resources;
            return View("Index", model);
        }

        /// <summary>
        /// Ask Trainer / Support tab
        /// </summary>
        public ActionResult Support()
        {
            var model = GetBaseModel();
            if (model == null) return RedirectToAction("Index", "Student");

            model.ActiveTab = TabId.Support;
            return View("Index", model);
        }

        /// <summary>
        /// Certificate tab
        /// </summary>
        public ActionResult Certificate()
        {
            var model = GetBaseModel();
            if (model == null) return RedirectToAction("Index", "Student");

            model.ActiveTab = TabId.Certificate;
            return View("Index", model);
        }

        #endregion

        #region AJAX Actions

        /// <summary>
        /// Get tab content via AJAX
        /// </summary>
        [HttpGet]
        public ActionResult GetTabContent(string tabId)
        {
            try
            {
                var model = GetBaseModel();
                if (model == null)
                    return Json(new { success = false, error = "Unauthorized" }, JsonRequestBehavior.AllowGet);

                TabId tab;
                if (!Enum.TryParse(tabId, true, out tab))
                    tab = TabId.Course;

                model.ActiveTab = tab;

                string partialViewName;
                switch (tab)
                {
                    case TabId.Course:
                        partialViewName = "Partials/_ModuleList";
                        break;
                    case TabId.Qubits:
                        partialViewName = "Partials/_QubitsSection";
                        break;
                    case TabId.Resources:
                        partialViewName = "Partials/_ResourcesSection";
                        break;
                    case TabId.Support:
                        partialViewName = "Partials/_AskTrainerSection";
                        break;
                    case TabId.Certificate:
                        partialViewName = "Partials/_CertificateSection";
                        break;
                    default:
                        partialViewName = "Partials/_ModuleList";
                        break;
                }

                return PartialView(partialViewName, model);
            }
            catch (Exception ex)
            {
                LogError("GetTabContent", ex);
                return Json(new { success = false, error = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        /// <summary>
        /// Toggle module expand/collapse
        /// </summary>
        [HttpPost]
        public JsonResult ToggleModule(int moduleId)
        {
            try
            {
                // Store expanded state in session if needed
                return Json(new { success = true, moduleId = moduleId });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, error = ex.Message });
            }
        }

        /// <summary>
        /// Update lesson progress (video watch percentage)
        /// </summary>
        [HttpPost]
        public JsonResult UpdateLessonProgress(int lessonId, int percentage)
        {
            try
            {
                int clientId = GetClientId();

                // TODO: Save progress to database
                // Example: Call stored procedure to update progress
                // UpdateLessonProgressInDB(clientId, lessonId, percentage);

                return Json(new { success = true, lessonId = lessonId, percentage = percentage });
            }
            catch (Exception ex)
            {
                LogError("UpdateLessonProgress", ex);
                return Json(new { success = false, error = ex.Message });
            }
        }

        /// <summary>
        /// Mark lesson as complete
        /// </summary>
        [HttpPost]
        public JsonResult MarkLessonComplete(int lessonId)
        {
            try
            {
                int clientId = GetClientId();

                // TODO: Mark lesson complete in database
                // Example: Call stored procedure
                // MarkLessonCompleteInDB(clientId, lessonId);

                return Json(new { success = true, lessonId = lessonId });
            }
            catch (Exception ex)
            {
                LogError("MarkLessonComplete", ex);
                return Json(new { success = false, error = ex.Message });
            }
        }

        /// <summary>
        /// Get updated progress data
        /// </summary>
        [HttpGet]
        public ActionResult GetProgress()
        {
            try
            {
                var model = GetBaseModel();
                if (model == null)
                    return Json(new { success = false }, JsonRequestBehavior.AllowGet);

                return PartialView("Partials/_ProgressSidebar", model);
            }
            catch (Exception ex)
            {
                LogError("GetProgress", ex);
                return Json(new { success = false, error = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        #endregion

        #region Private Helper Methods

        /// <summary>
        /// Get client ID from session
        /// </summary>
        private int GetClientId()
        {
            int clientId = 0;
            if (_sessionHelper.UserId != null)
            {
                int.TryParse(_sessionHelper.UserId.ToString(), out clientId);
            }
            return clientId;
        }

        /// <summary>
        /// Get current mode from session
        /// </summary>
        private string GetCurrentMode()
        {
            // Try to get from TempData
            if (TempData["Mode"] != null)
                return TempData["Mode"].ToString();

            // Default to Mode 21 for Flexi
            return "21";
        }

        /// <summary>
        /// Get base model with security check
        /// </summary>
        private LearnovaViewModel GetBaseModel()
        {
            int clientId = GetClientId();
            string mode = GetCurrentMode();

            if (!LearnovaHelper.ShouldUseLearnovaUI(clientId, mode))
                return null;

            return BuildLearnovaViewModel(clientId);
        }

        /// <summary>
        /// Map from existing StudentModel to LearnovaViewModel
        /// </summary>
        private LearnovaViewModel MapFromStudentModel(StudentModel studentModel)
        {
            var model = new LearnovaViewModel
            {
                ClientId = studentModel.ClientId,
                TrainerBatchId = studentModel.StudentAssignment?.TrainerBatchId ?? 0,
                SCID = studentModel.StudentAssignment?.SCID ?? 0,
                Mode = studentModel.StudentAssignment?.Mode ?? "21",

                Learner = new LearnerProfile
                {
                    Id = studentModel.ClientId,
                    Name = _sessionHelper.Name ?? studentModel.StudentAssignment?.StdName ?? "Student",
                    Email = _sessionHelper.Email ?? studentModel.StudentAssignment?.StdEmail ?? "",
                    Avatar = "/Content/images/default-avatar.png",
                    UnreadNotifications = 0
                },

                Course = new LearnovaCourse
                {
                    Id = studentModel.StudentAssignment?.CourseId ?? 0,
                    Title = studentModel.StudentAssignment?.CName ?? "Course",
                    Abbreviation = studentModel.StudentAssignment?.abbre ?? "",
                    StartDate = studentModel.StudentAssignment?.StartDate ?? DateTime.Now,
                    EndDate = studentModel.StudentAssignment?.EndDate ?? DateTime.Now.AddDays(30),
                    TimeZone = studentModel.StudentAssignment?.TimeZone ?? "",
                    TrainerName = studentModel.StudentAssignment?.TrainerName ?? "",
                    TrainerEmail = studentModel.StudentAssignment?.TrainerEmail ?? "",
                    TrainerWhatsApp = studentModel.StudentAssignment?.TrainerWhatAppNo ?? "",
                    CCEName = studentModel.StudentAssignment?.CCEName ?? "",
                    CCEEmail = studentModel.StudentAssignment?.CCEmail ?? "",
                    CCEPhone = studentModel.StudentAssignment?.CceContactNumber ?? ""
                },

                Progress = CalculateProgress(studentModel.ClientId),
                Modules = GetModules(studentModel.ClientId, studentModel.StudentAssignment?.SCID ?? 0),
                ActiveTab = TabId.Course
            };

            return model;
        }

        /// <summary>
        /// Build Learnova view model from scratch
        /// </summary>
        private LearnovaViewModel BuildLearnovaViewModel(int clientId)
        {
            var model = new LearnovaViewModel
            {
                ClientId = clientId,
                Mode = "21",

                Learner = new LearnerProfile
                {
                    Id = clientId,
                    Name = _sessionHelper.Name ?? "Student",
                    Email = _sessionHelper.Email ?? "",
                    Avatar = "/Content/images/default-avatar.png",
                    UnreadNotifications = 0
                },

                Course = GetCourseDetails(clientId),
                Progress = CalculateProgress(clientId),
                Modules = GetModules(clientId, 0),
                ActiveTab = TabId.Course
            };

            return model;
        }

        /// <summary>
        /// Get course details from database
        /// </summary>
        private LearnovaCourse GetCourseDetails(int clientId)
        {
            var course = new LearnovaCourse();

            try
            {
                string connectionString = ConfigurationManager.ConnectionStrings["AdminConStr"].ConnectionString;

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("proc_LET_student_Assignment_List_v6", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@type", 1);
                        cmd.Parameters.AddWithValue("@StdId", clientId);
                        cmd.Parameters.AddWithValue("@Email", _sessionHelper.Email ?? "");
                        cmd.CommandTimeout = 60;

                        conn.Open();
                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            DataSet ds = new DataSet();
                            adapter.Fill(ds);

                            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                            {
                                DataRow row = ds.Tables[0].Rows[0];
                                course.Id = Convert.ToInt32(row["SCID"]);
                                course.Title = row["CName"].ToString();
                                course.Abbreviation = row["abbre"].ToString();
                                course.StartDate = Convert.ToDateTime(row["s_date"]);
                                course.EndDate = Convert.ToDateTime(row["e_date"]);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogError("GetCourseDetails", ex);
            }

            return course;
        }

        /// <summary>
        /// Calculate progress from database
        /// </summary>
        private LearnovaProgress CalculateProgress(int clientId)
        {
            var progress = new LearnovaProgress();

            try
            {
                // TODO: Implement actual progress calculation from database
                // For now, return sample data
                progress.OverallPercentage = 0;
                progress.CompletedLessons = 0;
                progress.TotalLessons = 0;
                progress.QuizzesPassed = 0;
                progress.TotalQuizzes = 0;
                progress.AverageQuizScore = 0;
                progress.QubitsAccuracy = 0;
                progress.QubitsCompleted = 0;
            }
            catch (Exception ex)
            {
                LogError("CalculateProgress", ex);
            }

            return progress;
        }

        /// <summary>
        /// Get modules from database
        /// </summary>
        private List<LearnovaModule> GetModules(int clientId, long scid)
        {
            var modules = new List<LearnovaModule>();

            try
            {
                // TODO: Implement actual module retrieval from database
                // For now, return sample structure

                // Sample module for testing UI
                var sampleModule = new LearnovaModule
                {
                    Id = 1,
                    Order = 1,
                    Title = "Module 1: Introduction",
                    Description = "Getting started with the course",
                    Duration = 60,
                    Status = ModuleStatus.NotStarted,
                    Progress = 0,
                    IsExpanded = true,
                    Lessons = new List<LearnovaLesson>
                    {
                        new LearnovaLesson
                        {
                            Id = 1,
                            ModuleId = 1,
                            Order = 1,
                            Title = "Welcome & Overview",
                            Duration = 15,
                            Status = LessonStatus.NotStarted,
                            ContentType = ContentType.Video
                        },
                        new LearnovaLesson
                        {
                            Id = 2,
                            ModuleId = 1,
                            Order = 2,
                            Title = "Course Structure",
                            Duration = 20,
                            Status = LessonStatus.Locked,
                            ContentType = ContentType.Video
                        }
                    },
                    Quizzes = new List<LearnovaQuiz>
                    {
                        new LearnovaQuiz
                        {
                            Id = 1,
                            ModuleId = 1,
                            Title = "Module 1 Quiz",
                            TotalQuestions = 10,
                            PassingScore = 70,
                            Status = QuizStatus.Locked
                        }
                    }
                };

                modules.Add(sampleModule);
            }
            catch (Exception ex)
            {
                LogError("GetModules", ex);
            }

            return modules;
        }

        /// <summary>
        /// Log error for debugging
        /// </summary>
        private void LogError(string method, Exception ex)
        {
            // TODO: Implement proper logging
            System.Diagnostics.Debug.WriteLine($"[LearnovaController.{method}] Error: {ex.Message}");
        }

        #endregion
    }
}
