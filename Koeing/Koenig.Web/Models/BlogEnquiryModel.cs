//using Foolproof;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Koenig.Web.Models
{
    public class BlogEnquiryModel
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

            //[RequiredIf("CountryId", 93,ErrorMessage = "Select city name")]
            //[Required(ErrorMessage = "Select city name.")]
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

            public List<SelectListItem> ListCountry { get; set; }
             public string continent { get; set; }
             public List<SelectListItem> ListCity { get; set; }

    }
}