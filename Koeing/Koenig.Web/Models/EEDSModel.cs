using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Koenig.Web.Models
{
    public class EEDSModel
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
        [Required(ErrorMessage = "Please select country.")]
        public string Country { get; set; }
        [Required(ErrorMessage = "Please enter city.")]
        [MaxLength(15, ErrorMessage = "city name can not be greater than 50 characters")]
        public string City { get; set; }
        [Required(ErrorMessage = "Qualification/Skill Number Required!")]
        public string QualificationSkills { get; set; }
        [Required(ErrorMessage = "Please select resume!")]
        public HttpPostedFileBase Resume { get; set; }
        [Required(ErrorMessage = "Please select Batch No.")]
        public string BatchNo { get; set; }
    }
}