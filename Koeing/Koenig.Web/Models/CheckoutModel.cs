using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Koenig.Web.Models
{
    public class CheckoutModel
    {
        [Required(ErrorMessage = "Name is required.")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Email is not a valid e-mail address.")]
        public string Email { get; set; }
        public string CountryName { get; set; }
        [Required(ErrorMessage = "Select Country Name.")]
        public int CountryId { get; set; }
        public string CityName { get; set; }
        [Required(ErrorMessage = "Select City Name.")]
        public int CityId { get; set; }
        [DataType(DataType.PhoneNumber)]
        //[Required(ErrorMessage = "Phone Number Required!")]
        
        [MaxLength(15, ErrorMessage = "Phone number can not be greater than 15 characters")]
        public string Phone { get; set; }
        public SelectList ddlTimeZone { get; set; }
        public int ZoneId { get; set; }
        public string TimeZone { get; set; }
        public SelectList ddlCoutry { get; set; }

        public string DeliveryFormat { get; set; }
        public string Dates { get; set; }

        public string Location { get; set; }
        public string CourseName { get; set; }
        public int CourseId { get; set; }
        public int Quantity { get; set; }
        public int Price { get; set; }
        public string OfferingId { get; set; }
        public string VisitorId { get; set; }
        public int newPrice { get; set; }
        public string StartDate { get; set; }
        public string EndDate { get; set; }
        public string EventId { get; set; }
        public string start_time { get; set; }
        public string end_time { get; set; }
        public string Currency { get; set; }
        public int BankId { get; set; }
        public string OrderId { get; set; }
        public string Order_Id { get; set; }
        public string Paymentid { get; set; }
        public string Signature { get; set; }
        public string Paymentstatus { get; set; }
    }
}