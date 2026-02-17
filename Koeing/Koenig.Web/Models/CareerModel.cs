using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Koenig.Web.Models
{
    public class CareerModel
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
        [Required(ErrorMessage = "Skill Number Required!")]
        public string Skill { get; set; }
        //[Required(ErrorMessage = "Current Salary Required!")]
        public int? CurrentSalary { get; set; }
        //[Required(ErrorMessage = "Expected Salary Required!")]
        public int? ExpectedSalary { get; set; }
        //[Required(ErrorMessage = "Relevant Exp.(in years) Required!")]
        public int? RelevantExp { get; set; }
        [Required(ErrorMessage = "Current Location Required!")]
        public string CurrentLocation { get; set; }
        [Required(ErrorMessage = "Notice Period Required!")]
        public int? NoticePeriod { get; set; }
        //[Required(ErrorMessage = "Resume Required!")]
        public HttpPostedFileBase Resume { get; set; }
        [Url]
        public string LinkedinProfile { get; set; }

        public int JobId { get; set; }

    }

    public class FreelancerTrainersModel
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
        [Required(ErrorMessage = "Skill Number Required!")]
        public string Skill { get; set; }
        //[Required(ErrorMessage = "Current Salary Required!")]
       // public int? CurrentSalary { get; set; }
        //[Required(ErrorMessage = "Expected Salary Required!")]
       // public int? ExpectedSalary { get; set; }
        //[Required(ErrorMessage = "Relevant Exp.(in years) Required!")]
        //public int? RelevantExp { get; set; }
       // [Required(ErrorMessage = "Current Location Required!")]
        //public string CurrentLocationId { get; set; }
        //public string CurrentLocation { get; set; }
        //[Required(ErrorMessage = "Notice Period Required!")]
        //public string NoticePeriod { get; set; }
        [Required(ErrorMessage = "Resume Required!")]
        public HttpPostedFileBase Resume { get; set; }
        public int RequestId { get; set; }
        public string CourseName { get; set; }

    }


    public class TopFreelancerTrainersModel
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
        [Required(ErrorMessage = "Skill Number Required!")]
        public string Skill { get; set; }
        public int CountryId { get; set; }
        public string Country { get; set; }
        [Required(ErrorMessage = "Resume Required!")]
        public HttpPostedFileBase TrainerResume { get; set; }

    }
    public class OutstandingFreelancerModel
    {
        public int Id { get; set; }
        public string CourseName { get; set; }
        public string StatusName { get; set; }
        public int TotolCount { get; set; }

    }
}