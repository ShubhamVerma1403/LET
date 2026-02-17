using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Koenig.Web.Models
{
    public class MicroSoftViewModel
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
        public List<AustraliaCourseViewModel> CourseList { get; set; }
        public EmeaEnquiry EmeaEnquiry { get; set; }
        public OnRequest OnRequest { get; set; } = new OnRequest();

    }

    public class AustraliaCourseViewModel
    {
        public int CourseId { get; set; }
        public string CourseName { get; set; }
        public string CCode { get; set; }
        public string CourseURL { get; set; }
        public string MetaTitle { get; set; }
        public string MetaKeyword { get; set; }
        public string MetaDescription { get; set; }
        public string UploadFilePath { get; set; }
        public Nullable<int> StDuration { get; set; }

        public string CourseIntro { get; set; }
        public string CouseAudience { get; set; }
        public string CoursePreRequisites { get; set; }
        public bool IsWorkshop { get; set; }
        public List<AustraliaCourseFeeViewModel> DateFees { get; set; }
        public bool? PriceFlag { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string AliasName { get; set; }
        public string AliasEmail { get; set; }
        public string OffEmail { get; set; }
        public string OffPhone { get; set; }
        public string MenuName { get; set; }
        public string PSName { get; set; }
        public string Summary { get; set; }
        public string CourseStatus { get; set; }
        public decimal? Frequency { get; set; }
        public int? KoenigTrainers { get; set; }
        public int? VendorId { get; set; }
        public decimal? AustraliaFee { get; set; }

    }


    public class AustraliaCourseFeeViewModel
    {

        public Nullable<System.DateTime> StartDate { get; set; }
        public Nullable<System.DateTime> EndDate { get; set; }
        public string StartTime { get; set; }
        public string EndTime { get; set; }
        public string ToatlHour { get; set; }
        public string TimeZone { get; set; }
        public int TrainerBatchId { get; set; }

        public int? CourseId { get; set; }   
        public string DeliveryName { get; set; }
        public int LocationId { get; set; }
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


    public partial class AustraliaEnquiry
    {
        public int CourseId { get; set; }
        [Required(ErrorMessage = "Please enter course name.")]
        public string CourseName { get; set; }
        [Required(ErrorMessage = "Please enter name.")]
        public string Name { get; set; }

        public string CompanyName { get; set; }
        [Required(ErrorMessage = "Please enter email")]
        [EmailAddress]
        public string Email { get; set; }
        [MaxLength(15, ErrorMessage = "Phone number cannot be longer than 15 characters")]
        [MinLength(7, ErrorMessage = "Phone number cannot be less than 7 characters")]
        [Required(ErrorMessage = "Please enter Phone name.")]
        [RegularExpression(@"^([0-9\(\)\/\+ \-\.]*)$", ErrorMessage = "Phone number must be a number")]
        public string Phone { get; set; } 
        public int CountryId { get; set; } 
        public string CountryName { get; set; }         
        public decimal Amount { get; set; }
        public string Currency { get; set; }
        public string Remark { get; set; } 
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Time { get; set; }

    }



    public partial class AustraliaOnRequest
    {
        public int CourseId { get; set; }
        [Required(ErrorMessage = "Please enter course name.")]
        public string CourseName { get; set; }
        [Required(ErrorMessage = "Please enter name.")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Please enter email")]
        [EmailAddress]
        public string Email { get; set; }

        [MaxLength(15, ErrorMessage = "Phone number cannot be longer than 15 characters")]
        [MinLength(7, ErrorMessage = "Phone number cannot be less than 7 characters")]
        [Required(ErrorMessage = "Please enter Phone name.")]
        [RegularExpression(@"^([0-9\(\)\/\+ \-\.]*)$", ErrorMessage = "Phone number must be a number")]
        public string Phone { get; set; }
        public string CityName { get; set; }
        public string Remark { get; set; }
        public int CountryId { get; set; }
        [Required(ErrorMessage = "Please enter date.")]
        public string Date { get; set; }
    }
}