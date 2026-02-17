using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Koenig.Web.Models
{
    public partial class tblMicroTrainingRegistrationDateView
    {
        public int Id { get; set; }
        public Nullable<int> CId { get; set; }
        public string BatchId { get; set; }
        public string Cname { get; set; }
        public string TopHeading { get; set; }
        public string SubHeading { get; set; }
        public string TrainingDate { get; set; }
        public string AboutCourse { get; set; }
        public string CourseOutline { get; set; }
        public string Deliverables { get; set; }
        public string Schedule { get; set; }
        public string JobRole { get; set; }
        public string Prerequisites { get; set; }
        public string DownloadCourseOutline { get; set; }
        public bool CloseRegistration { get; set; }
    }
    public class MicroTrainingModel
    {
        public int Id { get; set; }
        public int? CId { get; set; }
        public string BatchId { get; set; }
        public string Cname { get; set; }
        public string TopHeading { get; set; }
        public string SubHeading { get; set; }
        public string TrainingDate { get; set; }
        public string AboutCourse { get; set; }
        public string CourseOutline { get; set; }
        public string Deliverables { get; set; }
        public string Schedule { get; set; }
        public string JobRole { get; set; }
        public string Prerequisites { get; set; }
        public string DownloadCourseOutline { get; set; }
        public bool CloseRegistration { get; set; }
    }

    public class MicroTrainingRegisterModel
    {
        [Required(ErrorMessage = "The Name is required!")]
        [RegularExpression(@"^[a-zA-Z ]+$", ErrorMessage = "Use letters only.")]
        public string Name { get; set; }
        [Required(ErrorMessage = "The Email is required!")]
        [DataType(DataType.EmailAddress, ErrorMessage = "E-mail is not valid")]
        [RegularExpression(@"^([a-zA-Z0-9_\.\-])+\@(([a-zA-Z0-9\-])+\.)+([a-zA-Z0-9]{2,4})+$",
        ErrorMessage = "Please Enter Correct Email Address!")]
        public string Email { get; set; }

        [Required(ErrorMessage = "You must provide a phone number")]        
        [DataType(DataType.PhoneNumber)]
        [RegularExpression(@"^\(?([0-9]{3})\)?[-. ]?([0-9]{3})[-. ]?([0-9]{4})$", ErrorMessage = "Not a valid phone number")]
        [MaxLength(13, ErrorMessage = "Phone number can not be greater than 13 characters")]
        public string Phone { get; set; }
        [Required(ErrorMessage = "Select country name!")]
        public string Country { get; set; }
        //[Required(ErrorMessage = "*")]
        //[Range(typeof(bool), "true", "true", ErrorMessage = "*")]
        //public bool IsUnderstand { get; set; }
        [Required(ErrorMessage = "*")]
        //[Range(typeof(bool), "true", "true", ErrorMessage = "*")]
        public bool IsServicesEvents { get; set; }
        
        //[Required(ErrorMessage = "Certification Voucher Required")]
        //public string Certification { get; set; }
        public string BatchId { get; set; }
        [AllowHtml]
        public string Date { get; set; }
        [Required(ErrorMessage = "The Company name is required!")]
        public string CompanyName { get; set; }
        public DateTime StartDate { get; set; }
        public bool CloseRegistration { get; set; }
        public string CourseName { get; set; }
        [Required(ErrorMessage = "The nominated name!")]
        public string NominatedName { get; set; }
        [Required(ErrorMessage = "The nominated email!")]        
        [DataType(DataType.EmailAddress, ErrorMessage = "E-mail is not valid")]
        [RegularExpression(@"^([a-zA-Z0-9_\.\-])+\@(([a-zA-Z0-9\-])+\.)+([a-zA-Z0-9]{2,4})+$",
        ErrorMessage = "Please Enter Correct Email Address!")]
        public string NominatedEmail { get; set; }
        public string Nominatedby { get; set; }


    }
}