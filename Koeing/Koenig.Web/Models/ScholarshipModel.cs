using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Koenig.Web.Models
{
    public class ScholarshipModel
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Name is required.")]
        [RegularExpression(@"^[a-zA-Z ]+$", ErrorMessage = "Use letters only.")]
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
        public int? CountryId { get; set; }
        [Required(ErrorMessage = "College Name is required.")]
        [MaxLength(300, ErrorMessage = "College name can not be greater than 300 characters.")]
        public string CollageName { get; set; }
        [MaxLength(500, ErrorMessage = "Link or Url can not be greater than 500 characters.")]
        [Required(ErrorMessage = "Link or Url is required.")]
        [Url(ErrorMessage = "The Link or Url field is not a valid fully-qualified http, https, or ftp URL.")]
        public string LinkUrl { get; set; }
        [Required(ErrorMessage = "Please accept Terms & Conditions.")]
        [Range(typeof(bool), "true", "true", ErrorMessage = "Please accept Terms & Conditions.")]
        public bool IsTermsConditions { get; set; }
        public string CountryName { get; set; }

    }
    public class OneOneTraingModel
    {
        [Required(ErrorMessage = "Select Trianing Type.")]
        public string TraingType { get; set; }
        [Required(ErrorMessage = "Select Time Zone.")]
        public string TimeZone { get; set; }
        [Required(ErrorMessage = "Select Start Date.")]
        public string FromDate { get; set; }
        //[Required(ErrorMessage = "Select To Date.")]
       // public string ToDate { get; set; }
        [Required(ErrorMessage = "Select Course Name.")]
        public string CourseName { get; set; }
        [Required(ErrorMessage = "Name is required.")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Email is required.")]
        [DataType(DataType.EmailAddress, ErrorMessage = "E-mail is not valid.")]
        [RegularExpression(@"^([a-zA-Z0-9_\.\-])+\@(([a-zA-Z0-9\-])+\.)+([a-zA-Z0-9]{2,4})+$",
        ErrorMessage = "Please Enter Correct Email Address.")]
        public string Email { get; set; }
        public SelectList ddlCountry { get; set; }
        public SelectList ddTimeZone { get; set; }
        public int CId { get; set; }
        public int FormId { get; set; }
    }

}
