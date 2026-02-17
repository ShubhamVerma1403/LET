using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Koenig.Web.Models
{
    public class UltraFastEnquireModel
    {
        [Required(ErrorMessage = "The Name is required.")]
        [RegularExpression(@"^[a-zA-Z ]+$", ErrorMessage = "Use letters only.")]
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
        [Required(ErrorMessage = "Select country name.")]
        public int CountryId { get; set; }
        public string Country { get; set; }
        public string Remark { get; set; }
        public int CourseId { get; set; }
        public string CourseName { get; set; }
        public string Amount { get; set; }
        public string Currency { get; set; }
        public int VendorId { get; set; }
        public string RequestType { get; set; }
        public string VendorName { get; set; }

    }
    public class FeeOnRequestEnquireModel
    {
        [Required(ErrorMessage = "The Name is required.")]
        [RegularExpression(@"^[a-zA-Z ]+$", ErrorMessage = "Use letters only.")]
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
        [Required(ErrorMessage = "Select country name.")]
        public int CountryId { get; set; }
        public string Country { get; set; }
        public string Remark { get; set; }
        public int CourseId { get; set; }
        public string CourseName { get; set; }
        public int VendorId { get; set; }
        public string VendorName { get; set; }

    }


    public class ILTFeeOnRequestEnquireModel
    {
        [Required(ErrorMessage = "The Name is required.")]
        [RegularExpression(@"^[a-zA-Z ]+$", ErrorMessage = "Use letters only.")]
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
        [Required(ErrorMessage = "Select country name.")]
        public int CountryId { get; set; }
        public string Country { get; set; }
        [Required(ErrorMessage = "Select city name.")]
        public string City { get; set; }
        //[Required(ErrorMessage = "Select city name.")]
        public int CityId { get; set; }
        public string Remark { get; set; }
        public int CourseId { get; set; }
        public string CourseName { get; set; }
        public int VendorId { get; set; }
        public bool IsTravel { get; set; }
        public string VendorName { get; set; }

    }
    public class DateOnRequestEnquireModel
    {
        [Required(ErrorMessage = "The Name is required.")]
        [RegularExpression(@"^[a-zA-Z ]+$", ErrorMessage = "Use letters only.")]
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
        [Required(ErrorMessage = "Select country name.")]
        public int CountryId { get; set; }
        public string Country { get; set; }
        public string Remark { get; set; }
        public int CourseId { get; set; }
        public string CourseName { get; set; }
        [Required(ErrorMessage = "Select Date.")]
        public string RequestDate { get; set; }
        public int VendorId { get; set; }
        public string VendorName { get; set; }

    }
}