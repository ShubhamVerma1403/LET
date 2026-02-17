using Koenig.Web.Utility;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Koenig.Web.Models
{
    public class ILTrainersModel
    {
        [Required(ErrorMessage = "The Name is required.")]
        public string Name { get; set; }
        [Required(ErrorMessage = "The Email is required.")]
        [DataType(DataType.EmailAddress, ErrorMessage = "E-mail is not valid")]
        [RegularExpression(@"^([a-zA-Z0-9_\.\-])+\@(([a-zA-Z0-9\-])+\.)+([a-zA-Z0-9]{2,4})+$",
        ErrorMessage = "Please Enter Correct Email Address")]
        public string Email { get; set; }
         
        [Required(ErrorMessage = "Resume Required!")]
        public HttpPostedFileBase Resume { get; set; }
        public string Remark { get; set; }
    }
    public class PlusTrainersModel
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
        [MaxLength(15, ErrorMessage = "Phone number can not be greater than 15 characters")]
        public string Phone { get; set; }
        public string Country { get; set; }
        public int CountryId { get; set; }
        public int CourseId { get; set; }
        public string CourseName { get; set; }
        public string Remark { get; set; }
        [Required(ErrorMessage = "Select city name.")]
        public string City { get; set; }
        public SelectList ddlCourse { get; set; }
        
    }

    public class AppleMybyteModel
    {
        [Required(ErrorMessage = "Full Name is required.")]
        public string Name { get; set; }
        [Required(ErrorMessage = "The Email is required.")]
        [DataType(DataType.EmailAddress, ErrorMessage = "E-mail is not valid")]
        [RegularExpression(@"^([a-zA-Z0-9_\.\-])+\@(([a-zA-Z0-9\-])+\.)+([a-zA-Z0-9]{2,4})+$",
        ErrorMessage = "Please Enter Correct Email Address")]
        public string Email { get; set; }

        [DataType(DataType.PhoneNumber)]
        [Required(ErrorMessage = "Contact Nmber Required!")]
        [MaxLength(15, ErrorMessage = "Contact number can not be greater than 15 characters")]
        public string Phone { get; set; }

        [Required(ErrorMessage = "File Required!")]
        [AllowDocPadfExtensions(Extensions = "pdf,doc,docx", ErrorMessage = "Please select only Supported Files .dco|.docx|.pdf")]
        public HttpPostedFileBase Files { get; set; }
        public string Remark { get; set; }
        public string Country { get; set; }
        [Required(ErrorMessage = "Select country name.")]
        public int MyByteCountryId { get; set; }
    }

}