using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;


namespace Koenig.Web.Models
{
    public class ContactUsModel
    {
        [Required(ErrorMessage = "Name is required.")]
        [RegularExpression(@"^[a-zA-Z ]+$", ErrorMessage = "Use letters only.")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Email is not a valid e-mail address.")]
        public string Email { get; set; }
        
        [Required(ErrorMessage = "Subject is required.")] 
        public string Subject { get; set; } 
        public string Message { get; set; }
        public string CountryName { get; set; }
        [Required(ErrorMessage ="Select Country Name.")]
        public int CountryId { get; set; }
        public string CityName { get; set; }
        [Required(ErrorMessage = "Select City Name.")]
        public int CityId { get; set; }
        [DataType(DataType.PhoneNumber)]
        [Required(ErrorMessage = "Phone Number Required!")]
        //[RegularExpression(@"^\(?([0-9]{15})\)?[-.+]?([0-9]{15})[-.+ ]?([0-9]{15})$",
        //           ErrorMessage = "Entered phone format is not valid.")]

        [MaxLength(15, ErrorMessage = "Phone number can not be greater than 15 characters")]
        public string Phone { get; set; }
        public SelectList ddlTimeZone { get; set; }
        public int ZoneId { get; set; }
        public int FormId { get; set; }
        public string TimeZone { get; set; }
        public SelectList ddlCoutry { get; set; }
        public int? LangId { get; set; }
        public SelectList ddlLang { get; set; }
        public bool IsCallBack { get; set; }
    }


    public class LanguageDetail
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }
}