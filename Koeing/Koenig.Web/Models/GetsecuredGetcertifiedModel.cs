using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Koenig.Web.Models
{
    public class GetsecuredGetcertifiedModel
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
        [Required(ErrorMessage = "Please select Schedule.")]
        public string Schedule { get; set; }
        public string CourseName { get; set; }
        public string Time { get; set; }
        public string Hours { get; set; }
        public string Amount { get; set; }
        public string Currency { get; set; }

    }
}