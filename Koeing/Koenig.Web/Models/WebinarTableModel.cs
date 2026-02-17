using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Koenig.Web.Models
{
    public partial class WebinarTableModel
    {
        public int WebinarID { get; set; }
        public int? TrainerID { get; set; }
        public string KeyPoint { get; set; }
        public string WebinarUrl { get; set; }
        public int? CountryID { get; set; }
        public int? CityID { get; set; }
        public string WebsiteHtml { get; set; }
        public DateTime? Date { get; set; }
        public string CourseURL { get; set; }
        public string CName { get; set; }
        public string RecordedVideoLink { get; set; }
        public string Time { get; set; }
        public string TimeZone { get; set; }
        public string TrainerName { get; set; }
        public int EmpId { get; set; }
        public string Type { get; set; }
        public int CId { get; set; }
        public string Topic { get; set; }
        public decimal? Duration { get; set; }
        public int VendorId { get; set; }
        public int NoOfAttendees { get; set; }
    }

    public partial class WebinarTableListModel
    {
        public int WebinarID { get; set; }
        public int? TrainerID { get; set; }
        public string KeyPoint { get; set; }
        public string WebinarUrl { get; set; }
        public int? CountryID { get; set; }
        public int? CityID { get; set; }
        public string WebsiteHtml { get; set; }
        public DateTime? Date { get; set; }
        public string CourseURL { get; set; }
        public string CName { get; set; }
        public string RecordedVideoLink { get; set; }
        public string Time { get; set; }
        public string TimeZone { get; set; }
        public string TrainerName { get; set; }
        public int EmpId { get; set; }
        public string Type { get; set; }
        public int CId { get; set; }
        public string Topic { get; set; }
        public decimal? Duration { get; set; }
        public int VendorId { get; set; }
        public List<WebinarTableModel> WebinarTable { get; set; }

    }
    public class WebinarModel
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Name is required.")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Email is required.")]
        [DataType(DataType.EmailAddress, ErrorMessage = "E-mail is not valid.")]
        [RegularExpression(@"^([a-zA-Z0-9_\.\-])+\@(([a-zA-Z0-9\-])+\.)+([a-zA-Z0-9]{2,4})+$",
        ErrorMessage = "Please Enter Correct Email Address.")]
        public string Email { get; set; }
        [DataType(DataType.PhoneNumber)]
        [Required(ErrorMessage = "Phone Number is Required.")]
        [RegularExpression(@"^([0-9\(\)\/\+ \-\.]*)$", ErrorMessage = "Phone number must be a number.")]
        [MaxLength(20, ErrorMessage = "Phone number can not be greater than 15 characters.")]
        [MinLength(9, ErrorMessage = "Phone number can not be less than 9 characters.")]
        public string Phone { get; set; }
        [Required(ErrorMessage = "Select Country Name.")]
        public int CountryId { get; set; }
        [Required(ErrorMessage = "Select Country City.")]
        public int CityId { get; set; }
        public string CountryName { get; set; }
        public string City { get; set; }
        public SelectList ddlTimeZone { get; set; }
        public int ZoneId { get; set; }
        public string TimeZone { get; set; }
        public string Remark { get; set; }
        public string CertificationName { get; set; }
        public DateTime Date { get; set; }
        public int STId { get; set; }
        public string Source { get; set; }
    }


    public class MicrosoftSecurityWorkhop
    {
        public int Id { get; set; }
        public string Date { get; set; }
        [Required(ErrorMessage = "Name is required.")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Email is required.")]
        [DataType(DataType.EmailAddress, ErrorMessage = "E-mail is not valid.")]
        [RegularExpression(@"^([a-zA-Z0-9_\.\-])+\@(([a-zA-Z0-9\-])+\.)+([a-zA-Z0-9]{2,4})+$",
        ErrorMessage = "Please Enter Correct Email Address.")]
        public string Email { get; set; }
        [DataType(DataType.PhoneNumber)]
        [Required(ErrorMessage = "Phone Number is Required.")]
        [RegularExpression(@"^([0-9\(\)\/\+ \-\.]*)$", ErrorMessage = "Phone number must be a number.")]
        [MaxLength(20, ErrorMessage = "Phone number can not be greater than 15 characters.")]
        [MinLength(9, ErrorMessage = "Phone number can not be less than 9 characters.")]
        public string Phone { get; set; }
        [Required(ErrorMessage = "Select Country Name.")]
        public int CountryId { get; set; }
        [Required(ErrorMessage = "Select Country City.")]
        public int CityId { get; set; }
        public string CountryName { get; set; }
        public string City { get; set; }
        public SelectList ddlTimeZone { get; set; }
        public int ZoneId { get; set; }
        public string TimeZone { get; set; }
        public string Remark { get; set; }
    }
    public class SubscribeModel
    {
        [Required(ErrorMessage = "Email is required.")]
        [DataType(DataType.EmailAddress, ErrorMessage = "E-mail is not valid.")]
        [RegularExpression(@"^([a-zA-Z0-9_\.\-])+\@(([a-zA-Z0-9\-])+\.)+([a-zA-Z0-9]{2,4})+$",
          ErrorMessage = "Please Enter Correct Email Address.")]
        public string Email { get; set; }

    }

    public class WebinarRequestModel
    {
        public int Id { get; set; }
        public int FormId { get; set; }
        [Required(ErrorMessage = "Name is required.")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Topic is required.")]
        public string Topic { get; set; }
        [Required(ErrorMessage = "Email is required.")]
        [DataType(DataType.EmailAddress, ErrorMessage = "E-mail is not valid.")]
        [RegularExpression(@"^([a-zA-Z0-9_\.\-])+\@(([a-zA-Z0-9\-])+\.)+([a-zA-Z0-9]{2,4})+$",
        ErrorMessage = "Please Enter Correct Email Address.")]
        public string Email { get; set; }
        [DataType(DataType.PhoneNumber)]
        [Required(ErrorMessage = "Phone Number is Required.")]
        [RegularExpression(@"^([0-9\(\)\/\+ \-\.]*)$", ErrorMessage = "Phone number must be a number.")]
        [MaxLength(20, ErrorMessage = "Phone number can not be greater than 15 characters.")]
        [MinLength(9, ErrorMessage = "Phone number can not be less than 9 characters.")]
        public string Phone { get; set; }
        [Required(ErrorMessage = "Select Country Name.")]
        public int CountryId { get; set; }
        [Required(ErrorMessage = "Select Country City.")]
        public int CityId { get; set; }
        public string CountryName { get; set; }
        public string City { get; set; }
        public SelectList ddlTimeZone { get; set; }
        public int ZoneId { get; set; }
        public string TimeZone { get; set; }
        public string Remark { get; set; }
        public bool IsVerified { get; set; }
    }
}