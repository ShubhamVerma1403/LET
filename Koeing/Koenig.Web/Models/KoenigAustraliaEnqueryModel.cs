using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Koenig.Web.Models
{
    public class KoenigAustraliaEnqueryModel
    {
        public int CourseId { get; set; }
        [Required(ErrorMessage = "Please enter course name.")]
        public string CourseName { get; set; }
        [Required(ErrorMessage = "Please enter name.")]
        public string Name { get; set; }        
        [Required(ErrorMessage = "Please enter email")]
        [EmailAddress]
        public string Email { get; set; }
        [MaxLength(15, ErrorMessage = "Phone number cannot be longer than 15 characters")]
        [MinLength(7, ErrorMessage = "Phone number cannot be less than 7 characters")]
        [Required(ErrorMessage = "Please enter Phone number.")]
        [RegularExpression(@"^([0-9\(\)\/\+ \-\.]*)$", ErrorMessage = "Phone number must be a number")]
        public string Phone { get; set; } 
        public string Remark { get; set; }
       
    }
}