using Foolproof;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Koenig.Web.Models
{
    public class WebPaymentModel
    {


        [Required(ErrorMessage = "The Name is required.")]
        [RegularExpression(@"^[a-zA-Z ]+$", ErrorMessage = "Use letters only.")]
        public string Name { get; set; }
        [Required(ErrorMessage = "The Email is required.")]
        [RegularExpression("^[a-zA-Z0-9_\\.-]+@([a-zA-Z0-9-]+\\.)+[a-zA-Z]{2,6}$", ErrorMessage = "The Email is not a valid e-mail address.")]
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Country { get; set; }
        //[RequiredIf("CountryId", 93, ErrorMessage = "Please select city name.")]
        [Required(ErrorMessage = "Please select city name.")]
        public int CityId { get; set; }        
        public string ChangeCurency { get; set; }
        public string Amount { get; set; }
        public string OrderId { get; set; }
        public string Order_Id { get; set; }
        public string Paymentid { get; set; }
        public string Signature { get; set; }
        public string Paymentstatus { get; set; }
    }


}
