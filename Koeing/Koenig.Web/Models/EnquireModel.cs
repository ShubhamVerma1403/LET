using Foolproof;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Koenig.Web.Models
{
    public class EnquireModel
    {
        [Required(ErrorMessage = "The Name is required.")]
        [RegularExpression(@"^[a-zA-Z ]+$", ErrorMessage = "Use letters only.")]
        public string Name { get; set; }

        [Required(ErrorMessage = "The Email is required.")]
        [DataType(DataType.EmailAddress, ErrorMessage = "E-mail is not valid")]
        [RegularExpression(@"^([a-zA-Z0-9_\.\-])+\@(([a-zA-Z0-9\-])+\.)+([a-zA-Z0-9]{2,4})+$",
        ErrorMessage = "Please Enter Correct Email Address")]
        public string Email { get; set; }

        [DataType(DataType.PhoneNumber)]
        [Required(ErrorMessage = "Phone Number Required!")]
        [MaxLength(15, ErrorMessage = "Phone number can not be greater than 15 characters")]
        public string Phone { get; set; }

        [Required(ErrorMessage = "Select country name.")]
        public int CountryId { get; set; }

        [Required(ErrorMessage = "Select country name.")]
        public string Country { get; set; }
        public int CityId { get; set; }
        public string City { get; set; }      
        public string Remark { get; set; }

        public int CourseId { get; set; }
        public int TechId { get; set; }
        public int VendorId { get; set; }
        public SelectList ddlTimeZone { get; set; }
        public int ZoneId { get; set; }
        public string TimeZone { get; set; }
        public string TechName { get; set; }
        public bool IsCallBack { get; set; }
        public string SocialTracking { get; set; }
        public int FormId { get; set; }
        public int FormType { get; set; }

    }

    public class TBTEnquireModel
    {
        [Required(ErrorMessage = "The Name is required.")]
        [RegularExpression(@"^[a-zA-Z ]+$", ErrorMessage = "Use letters only.")]
        public string Name { get; set; }

        [Required(ErrorMessage = "The Email is required.")]
        [DataType(DataType.EmailAddress, ErrorMessage = "E-mail is not valid")]
        [RegularExpression(@"^([a-zA-Z0-9_\.\-])+\@(([a-zA-Z0-9\-])+\.)+([a-zA-Z0-9]{2,4})+$",
        ErrorMessage = "Please Enter Correct Email Address")]
        public string Email { get; set; }

        [DataType(DataType.PhoneNumber)]
        [Required(ErrorMessage = "Phone Number Required!")]
        [MaxLength(15, ErrorMessage = "Phone number can not be greater than 15 characters")]
        public string Phone { get; set; }

        [Required(ErrorMessage = "Select country name.")]
        public int CountryId { get; set; }

        [Required(ErrorMessage = "Select country name.")]
        public string Country { get; set; }
        [Required(ErrorMessage = "Select city name.")]
        public int CityId { get; set; }
        public string City { get; set; }        
        public string Remark { get; set; }         
        public bool IsCallBack { get; set; } 
        public int FormId { get; set; }
        public string Topic { get; set; }

    }

    public class ButtomEnquireModel
    {
        [Required(ErrorMessage = "The Name is required.")]
        [RegularExpression(@"^[a-zA-Z ]+$", ErrorMessage = "Use letters only.")]
        public string Name { get; set; }

        [Required(ErrorMessage = "The Email is required.")]
        [DataType(DataType.EmailAddress, ErrorMessage = "E-mail is not valid")]
        [RegularExpression(@"^([a-zA-Z0-9_\.\-])+\@(([a-zA-Z0-9\-])+\.)+([a-zA-Z0-9]{2,4})+$",
        ErrorMessage = "Please Enter Correct Email Address")]
        public string Email { get; set; }

        [DataType(DataType.PhoneNumber)]
        [Required(ErrorMessage = "Phone Number Required!")]
        [MaxLength(15, ErrorMessage = "Phone number can not be greater than 15 characters")]
        public string Phone { get; set; }

        [Required(ErrorMessage = "Select country name.")]
        public int CountryId { get; set; }

        [Required(ErrorMessage = "Select country name.")]
        public string Country { get; set; }
        public int CityId { get; set; }
        public int NewCityId { get; set; }
        public string City { get; set; }
        
        public string Remark { get; set; }

        public int CourseId { get; set; }
        public string CourceName { get; set; }
        [AllowHtml]
        public string Date { get; set; }
        public int TechId { get; set; }
        public int VendorId { get; set; }
        public SelectList ddlTimeZone { get; set; }
        public int ZoneId { get; set; }
        public string TimeZone { get; set; }
        public string TechName { get; set; }
        public bool IsCallBack { get; set; }
        public string SocialTracking { get; set; }
        public string Subject { get; set; }
        public int FormId { get; set; }
        [RegularExpression(@"^[a-zA-Z ]+$", ErrorMessage = "Use letters only.")]
        public string ParticipantName { get; set; }
        [RegularExpression("^[a-zA-Z0-9_\\.-]+@([a-zA-Z0-9-]+\\.)+[a-zA-Z]{2,6}$", ErrorMessage = "The Email is not a valid e-mail address.")]
        public string ParticipantEmail { get; set; }       
        public bool IsText { get; set; }
        public bool IsWhatsapp { get; set; }
        public bool IsEmail { get; set; }
        public string YourGoal { get; set; }
        public bool IsEnquiryLogin { get; set; }

    }


    public class MicrosoftCampaignEnquireModel
    {
        [Required(ErrorMessage = "The Name is required.")]

        public string Name { get; set; }

        [Required(ErrorMessage = "The Email is required.")]
        [DataType(DataType.EmailAddress, ErrorMessage = "E-mail is not valid")]
        [RegularExpression(@"^([a-zA-Z0-9_\.\-])+\@(([a-zA-Z0-9\-])+\.)+([a-zA-Z0-9]{2,4})+$",
        ErrorMessage = "Please Enter Correct Email Address")]
        public string Email { get; set; }

        [DataType(DataType.PhoneNumber)]
        [Required(ErrorMessage = "Phone Number Required!")]
        //[RegularExpression(@"^\(?([0-9]{15})\)?[-.+]?([0-9]{15})[-.+ ]?([0-9]{15})$",
        //           ErrorMessage = "Entered phone format is not valid.")]

        [MaxLength(15, ErrorMessage = "Phone number can not be greater than 15 characters")]
        public string Phone { get; set; }
        [Required(ErrorMessage = "LinkedIn profile link required!")]
        [Url(ErrorMessage = "Enter valid link")]
        public string LinkedInprofilelink { get; set; }

        [Required(ErrorMessage = "Select country name.")]
        public int CountryId { get; set; }

        [Required(ErrorMessage = "Select country name.")]
        public string Country { get; set; }

        
        public int CityId { get; set; }
        public string City { get; set; }
        public string Remark { get; set; }

        public int CourseId { get; set; }
        public int TechId { get; set; }
        public int VendorId { get; set; }
        public SelectList ddlTimeZone { get; set; }
        public int ZoneId { get; set; }
        public string TimeZone { get; set; }
        public string TechName { get; set; }
        public bool IsCallBack { get; set; }
        public string SocialTracking { get; set; }

    }
    public class EnquireFormModel
    {
        [Required(ErrorMessage = "The Name is required.")]

        public string Name { get; set; }

        [Required(ErrorMessage = "The Email is required.")]
        [DataType(DataType.EmailAddress, ErrorMessage = "E-mail is not valid")]
        [RegularExpression(@"^([a-zA-Z0-9_\.\-])+\@(([a-zA-Z0-9\-])+\.)+([a-zA-Z0-9]{2,4})+$",
        ErrorMessage = "Please Enter Correct Email Address")]
        public string Email { get; set; }

        [DataType(DataType.PhoneNumber)]
        [Required(ErrorMessage = "Phone Number Required!")]
        //[RegularExpression(@"^\(?([0-9]{15})\)?[-.+]?([0-9]{15})[-.+ ]?([0-9]{15})$",
        //           ErrorMessage = "Entered phone format is not valid.")]

        [MaxLength(15, ErrorMessage = "Phone number can not be greater than 15 characters")]
        public string Phone { get; set; }

        [Required(ErrorMessage = "Course name Required!")]
        public string CourseName { get; set; }

        [Required(ErrorMessage = "Select country name.")]
        public int CountryId { get; set; }

        [Required(ErrorMessage = "Select country name.")]
        public string Country { get; set; }

        public int CityId { get; set; }
        public string City { get; set; }
        public string Remark { get; set; }

        public int CourseId { get; set; }
        public int TechId { get; set; }
        public int VendorId { get; set; }
        public SelectList ddlTimeZone { get; set; }
        public int ZoneId { get; set; }
        public string TimeZone { get; set; }
        public string TechName { get; set; }
        public bool IsCallBack { get; set; }
        public string SocialTracking { get; set; }
        public int FormId { get; set; }

    }

    public class CareerEnquireModel
    {
        [Required(ErrorMessage = "The Name is required.")]

        public string Name { get; set; }

        [Required(ErrorMessage = "The Email is required.")]
        [DataType(DataType.EmailAddress, ErrorMessage = "E-mail is not valid")]
        [RegularExpression(@"^([a-zA-Z0-9_\.\-])+\@(([a-zA-Z0-9\-])+\.)+([a-zA-Z0-9]{2,4})+$",
        ErrorMessage = "Please Enter Correct Email Address")]
        public string Email { get; set; }

        [DataType(DataType.PhoneNumber)]
        [Required(ErrorMessage = "Phone Number Required!")]
        //[RegularExpression(@"^\(?([0-9]{15})\)?[-.+]?([0-9]{15})[-.+ ]?([0-9]{15})$",
        //           ErrorMessage = "Entered phone format is not valid.")]

        [MaxLength(15, ErrorMessage = "Phone number can not be greater than 15 characters")]
        public string Phone { get; set; }


        [Required(ErrorMessage = "Select country name.")]
        public int CountryId { get; set; }

        [Required(ErrorMessage = "Select country name.")]
        public string Country { get; set; }
         
        public int CityId { get; set; }
        public string City { get; set; }
        public string Remark { get; set; }

        public int CourseId { get; set; }
        public int TechId { get; set; }
        public int VendorId { get; set; }
        public SelectList ddlTimeZone { get; set; }
        public int ZoneId { get; set; }
        public string TimeZone { get; set; }
        public string TechName { get; set; }
        public bool IsCallBack { get; set; }
        public string SocialTracking { get; set; }
        public int FormId { get; set; }
        [Required(ErrorMessage = "Resume Required!")]
        public HttpPostedFileBase Resume { get; set; }

    }
}