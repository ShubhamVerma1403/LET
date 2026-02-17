using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Koenig.Web.Models
{
    public class VendorCertCourModel
    {
        public Nullable<int> courseId { get; set; }
        public Nullable<int> VendorId { get; set; }
        public string CName { get; set; }
        public string CourseURL { get; set; }
        public Nullable<decimal> Frequency { get; set; }
        public string UploadFilePath { get; set; }
        public string cType { get; set; }
        public Nullable<int> Duraion { get; set; }
        public Nullable<decimal> PS_Fee { get; set; }
        public Nullable<decimal> Dubai_Fee { get; set; }
        public Nullable<decimal> ILO_Fee { get; set; }
        public Nullable<decimal> India_Fee { get; set; }
        public string PS_Exam { get; set; }
        public Nullable<decimal> London_Fee { get; set; }
        public string Country { get; set; }
        public Nullable<decimal> australia_ILO_Fee { get; set; }
        public Nullable<decimal> UK_ILO_Fee { get; set; }
        public string CountryType { get; set; }
        public Nullable<int> IsAuthorized { get; set; }
        public Nullable<int> IsAuthorizedDubai { get; set; }
        public Nullable<decimal> Australia_Fee { get; set; }
        public string Formated_fee { get; set; }
        public int TotalCount { get; set; }
        public string ExamCode { get; set; }
        public bool? IsILORecording { get; set; }
        public string ExternalLink { get; set; }


    }
    //public void GeneratePdfVendor()
    public class VendorCertCourCalModel
    {
        public int? courseId { get; set; }
        public string CName { get; set; }
        public string CourseURL { get; set; }
        public string UploadFilePath { get; set; }
        public string cType { get; set; }
        public int? Duraion { get; set; }
        public string Formated_fee { get; set; }
        public string PSFeeAsPerFormula { get; set; }
        public List<CertCourCalModel> CertCourCalList { get; set; }
        public List<GroupTrainingAssignmentModel> GMODate { get; set; }
    }

    public class CertCourCalModel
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

    public class CourseCheckAvailibility
    {
        public string CName { get; set; }
        public int? StDuration { get; set; }
        public int CId { get; set; }
    }
    public class Coursequbits
    {
        public string CName { get; set; }
        public int CId { get; set; }
        public int total_question { get; set; }
        public string CourseURL { get; set; }
        public int TotalNoOfWordle { get; set; }
    }

    public class SearchTBTCourseModuleModel
    {
        public string CourseName { get; set; }
        public int CourseId { get; set; }
        public string ChapterName { get; set; }
    }
    public class StudentCoursequbits
    {
        public int StdId { get; set; }
        public string Email { get; set; }
    }

}