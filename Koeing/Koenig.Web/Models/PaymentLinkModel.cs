using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace Koenig.Web.Models
{
    public class PaymentLinkModel
    {
        [Required(ErrorMessage = "Name is required")]
        [MaxLength(100,ErrorMessage = "Name cannot be longer than 100 characters")]
        [MinLength(3,ErrorMessage = "Name can not be less than 3 characters")]
        public string Name { get; set; }
        [Required(ErrorMessage = "The Email is required.")]
        [DataType(DataType.EmailAddress, ErrorMessage = "E-mail is not valid")]
        [RegularExpression(@"^([a-zA-Z0-9_\.\-])+\@(([a-zA-Z0-9\-])+\.)+([a-zA-Z0-9]{2,4})+$",
        ErrorMessage = "Please Enter Correct Email Address")]
        public string Email { get; set; }
        public string Currency { get; set; }
        [Required(ErrorMessage = "Amount is required")]
        [RegularExpression(@"\d+(\.\d{1,2})?", ErrorMessage = "Invalid price")]
        public decimal? Amount { get; set; }
    }
}
