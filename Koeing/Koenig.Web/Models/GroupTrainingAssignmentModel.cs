using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Koenig.Web.Models
{
    public class GroupTrainingAssignmentModel
    {
        public int CId { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string StartTime { get; set; }
        public string EndTime { get; set; }
        public string ToatlHour { get; set; }
        public string TimeZone { get; set; }
        public int? TrainerBatchId { get; set; }
        public string SCStatus { get; set; }
        public int IsGTR { get; set; }
        public bool? IsReseller { get; set; }
        public string Mode { get; set; }
        public string Location { get; set; }
        public string Price { get; set; }
        public string Currency { get; set; }
        public int TotalStudentCount { get; set; }
        public int Type { get; set; }
        public string all_dates { get; set; }
        public string Month
        {
            get
            {
                string month = string.Empty;

                month = StartDate.GetValueOrDefault().ToString("MMMM");

                return month;
            }
        }
        public List<GroupTrainingListAssignmentModel> GroupTrainingList { get; set; }
    }

    public class NewGroupTrainingAssignmentModel
    {
        
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public string ToatlHour { get; set; }
        public string TimeZone { get; set; }
        public string Type { get; set; }



    }

    public class GroupTrainingListAssignmentModel
    {
        public int CId { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string StartTime { get; set; }
        public string EndTime { get; set; }
        public string ToatlHour { get; set; }
        public string TimeZone { get; set; }
        public int? TrainerBatchId { get; set; }
        public string SCStatus { get; set; }
        public string Mode { get; set; }
        public string Location { get; set; }
        public int TotalStudentCount { get; set; }
        public int Type { get; set; }
        public string Price { get; set; }
        public string Currency { get; set; }
        public string Month
        {
            get
            {
                string month = string.Empty;

                month = StartDate.GetValueOrDefault().ToString("MMMM");

                return month;
            }
        }
    }

    public class SortGroupTrainingListAssignmentModel
    {
       
        public string Month { get; set; }
        public DateTime MonthDate { get; set; }
        public string DateRange { get; set; }
        public string Date { get; set; }

    }
    public class TrainerModel
    {
        public string start { get; set; }
        public string title { get; set; }
        public string timeSlot { get; set; }
    }

    public class TrainerListModel
    {
        public DateTime? Dates { get; set; }
        public string TrainerId { get; set; }
        public string TrainerName { get; set; }
    }

   public class clsprice
    {
        public string PSFeeAsPerFormula { get; set; }
    }

    public class CoursesAssociatedTechModel
    {
        public int Id { get; set; }
        public string TechName { get; set; } = "";
        public string TechnologyName { get; set; } = "";
        public string CUrl { get; set; } = "";
        public decimal Frequency { get; set; }
    }

    public class GetExamBundal_Resilt
    {
        public int ExamId { get; set; }
        public string ExamName { get; set; }
        public string ExamCode { get; set; }
        public string ExamCost { get; set; }
    }

    public class Course1on1BookingModel
    {
        public int CourseId { get; set; }
        [Required(ErrorMessage = "The Name is required.")]
        [RegularExpression(@"^[a-zA-Z ]+$", ErrorMessage = "Use letters only.")]
        public string Name { get; set; }
        [Required(ErrorMessage = "The Email is required.")]
        [RegularExpression("^[a-zA-Z0-9_\\.-]+@([a-zA-Z0-9-]+\\.)+[a-zA-Z]{2,6}$", ErrorMessage = "The Email is not a valid e-mail address.")]
        public string Email { get; set; }
        public string Phone { get; set; }
        [Required]
        public string Country { get; set; }
        public int CountryId { get; set; }
        public string City { get; set; }

        [Required(ErrorMessage = "Please select city name.")]
        public int CityId { get; set; }
        public string CourseName { get; set; }
        [Required(ErrorMessage = "The Date Range is required")]
        [AllowHtml]
        public string DateRange { get; set; }
        public string ISPublicPrivate { get; set; }
        public string VendorName { get; set; }
        public bool IsBoookSeat { get; set; }
        public string Remark { get; set; }
        public string Amount { get; set; }
        public int VendorId { get; set; }
        public int Duration { get; set; }
        public string CourseURL { get; set; }
        public string TrainingType { get; set; }
        public string TimeZone { get; set; }
        public string Type { get; set; }
        public SelectList ddlCountry { get; set; }
        public bool IsPaymentEmployer { get; set; }
        public string PaymentEmployerAmount { get; set; }
        public string Currency { get; set; }
        public string TrainingWeekDateType { get; set; }
        public string DateType { get; set; }
        public string StudentDetail { get; set; }
        public string ExamType { get; set; }
        public string CertificationName { get; set; }
    }

}