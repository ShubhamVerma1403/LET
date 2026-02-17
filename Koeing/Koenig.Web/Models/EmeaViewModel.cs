using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Koenig.Web.Models
{
    public class EmeaViewModel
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
        public List<EmeaCourseViewModel> CourseList { get; set; }
        public EmeaEnquiry EmeaEnquiry { get; set; } = new EmeaEnquiry();
        public OnRequest OnRequest { get; set; } = new OnRequest();
    }

    public class EmeaCourseViewModel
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
        public Nullable<decimal> OldIndiaFee { get; set; }
        public Nullable<decimal> IndiaFee { get; set; }
        public Nullable<decimal> OldDubaiFee { get; set; }
        public Nullable<decimal> DubaiFee { get; set; }
        public string CourseIntro { get; set; }
        public string CouseAudience { get; set; }
        public string CoursePreRequisites { get; set; }
        public bool IsWorkshop { get; set; }
        public List<CourseFeeViewModel> DateFees { get; set; }
        public bool? PriceFlag { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string AliasName { get; set; }
        public string AliasEmail { get; set; }
        public string OffEmail { get; set; }
        public string OffPhone { get; set; }

        public string UploadFileDesc { get; set; }
        public string MenuName { get; set; }
        public string PSName { get; set; }
        public string Summary { get; set; }
        public string CourseStatus { get; set; }
        public decimal? Frequency { get; set; }
        public int? KoenigTrainers { get; set; }
        public int? VendorId { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public int? Duraion { get; set; }
        public decimal? PS_Fee { get; set; }
        public decimal? Dubai_Fee { get; set; }
        public decimal? ILO_Fee { get; set; }
        public decimal? India_Fee { get; set; }
        public decimal? London_Fee { get; set; }
        public decimal? PSFee { get; set; }
        public decimal? LondonFee { get; set; }
        public decimal? Australia_Fee { get; set; }
        public List<Venue> VenueList { get; set; }
    }
    public class CourseFeeViewModel
    {


        public int? CourseId { get; set; }
        public Nullable<int> Duraion { get; set; }
        public string Location { get; set; }
        public int? PS { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public DateTime? StartTime { get; set; }
        public int? HoursPerDay { get; set; }
        public string TimeZone { get; set; }
        public string DeliveryName { get; set; }
        public int LocationId { get; set; }
        public string Month
        {
            get
            {
                string month = string.Empty;

                month = StartDate.ToString("MMMM");

                return month;
            }
        }

    }


    public class OnRequest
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
    public class EmeaEnquiry
    {
        public int CourseId { get; set; }
        [Required(ErrorMessage = "Please enter course name.")]
        public string CourseName { get; set; }
        [Required(ErrorMessage = "Please enter name.")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Please enter company name.")]
        public string CompanyName { get; set; }
        [Required(ErrorMessage = "Please enter email")]
        [EmailAddress]
        public string Email { get; set; }
        [MaxLength(15, ErrorMessage = "Phone number cannot be longer than 15 characters")]
        [MinLength(7, ErrorMessage = "Phone number cannot be less than 7 characters")]
        [Required(ErrorMessage = "Please enter Phone name.")]
        [RegularExpression(@"^([0-9\(\)\/\+ \-\.]*)$", ErrorMessage = "Phone number must be a number")]
        public string Phone { get; set; }
        //[Required(ErrorMessage = "Please select city.")]
        public int CountryId { get; set; }
        //[Required(ErrorMessage = "Please select Date.")]
        public string CountryName { get; set; }
        public string CityName { get; set; }
        public string ReservationDate { get; set; }
        public decimal Amount { get; set; }
        public string Currency { get; set; }
        public string Remark { get; set; }
        public bool IsCertification { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public  string Time { get; set; }

    }


    public class customers
    {
        public string name;
        public string email;
        public string contact;
    }
    public class OtherDetails
    {

        public string type;
        public int view_less;
        public decimal amount;
        public string currency;
        public string description;
        public customers customer;
    }

}