using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Koenig.Web.Models
{
    public class ESIIndiaViewModel
    {
        public int Id { get; set; }
        public string SubDomainName { get; set; }
        public int? EmpId { get; set; }
        public bool? Flag { get; set; }
        public bool? CountryFlag { get; set; }
        public bool? PaymentFlag { get; set; }
        public string Currency { get; set; }
        public string CultureInfoCode { get; set; }
        public string AbbreviationsCode { get; set; }
        
    }

    public class ESIIndiaCourseViewModel
    {
        public int CourseId { get; set; }
        public string CourseName { get; set; }
        public string CCode { get; set; }
        public string CourseURL { get; set; } 
        public string UploadFilePath { get; set; }
        public int? StDuration { get; set; } 
        public string CourseIntro { get; set; }
        public string CouseAudience { get; set; }
        public string CoursePreRequisites { get; set; }
        public string Infographic { get; set; }
        public List<CourseDateViewModel> Dates { get; set; }
        public AutoFeeForSS3Model Fee { get; set; }
    }

    public   class CourseDateViewModel
    {

        public int? CourseId { get; set; }
        public int? Duraion { get; set; }        
        public System.DateTime StartDate { get; set; }
        public System.DateTime EndDate { get; set; }
        public string Start_Time { get; set; }
        public string EndTime { get; set; }
        public string ToatlHour { get; set; }
        public int TrainerBatchId { get; set; }
        public string Month
        {
            get
            {
                string month = string.Empty;

                month = StartDate.ToString("MMMM");

                return month;
            }
        }
        public DateTime? StartTime { get; set; }
        public int? HoursPerDay { get; set; }
        public string TimeZone { get; set; } 

    }

    public partial class ESIIndiaEnquiry
    {
        public int CourseId { get; set; }
        //[Required(ErrorMessage = "Please enter course name.")]
        public string CourseName { get; set; }
        [Required(ErrorMessage = "Please enter name.")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Please enter insitute name")]
        public string InstituteName { get; set; }
        [Required(ErrorMessage = "Please enter email")]
        [EmailAddress]
        public string Email { get; set; }
        [MaxLength(15, ErrorMessage = "Phone number cannot be longer than 15 characters")]
        [MinLength(7, ErrorMessage = "Phone number cannot be less than 7 characters")]
        [Required(ErrorMessage = "Please enter Phone number.")]
        [RegularExpression(@"^([0-9\(\)\/\+ \-\.]*)$", ErrorMessage = "Phone number must be a number")]
        public string Phone { get; set; }           
        public string Remark { get; set; } 
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Time { get; set; }
        public int SubDomainId { get; set; }
        public string VirtualId { get; set; }

    }
    public partial class AWSESIEnquiry
    {
        public int CourseId { get; set; }       
        public string CourseName { get; set; }
        [Required(ErrorMessage = "Please enter name.")]
        public string Name { get; set; }
        //[Required(ErrorMessage = "Please enter company name")]
        public string CompanyName { get; set; }
        [Required(ErrorMessage = "Please enter email")]
        [EmailAddress]
        public string Email { get; set; }
        [MaxLength(15, ErrorMessage = "Phone number cannot be longer than 15 characters")]
        [MinLength(7, ErrorMessage = "Phone number cannot be less than 7 characters")]
        [Required(ErrorMessage = "Please enter Phone number.")]
        [RegularExpression(@"^([0-9\(\)\/\+ \-\.]*)$", ErrorMessage = "Phone number must be a number")]
        public string Phone { get; set; }
        public bool IsCertification { get; set; }
        public string Date { get; set; }

    }
}
 
