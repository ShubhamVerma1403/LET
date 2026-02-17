using Foolproof;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Koenig.Web.Models
{
    public class VendorDateBookModel
    {
        public int CourseId { get; set; }
        [Required(ErrorMessage = "The Name is required.")]
        public string Name { get; set; }
        [Required(ErrorMessage = "The Email is required.")]
        [RegularExpression("^[a-zA-Z0-9_\\.-]+@([a-zA-Z0-9-]+\\.)+[a-zA-Z]{2,6}$", ErrorMessage = "The Email is not a valid e-mail address.")]
        public string Email { get; set; }
        public string Phone { get; set; }
        [Required]
        public string Country { get; set; }
        public int CountryId { get; set; }
        public string City { get; set; }
        [RequiredIf("CountryId", 93, ErrorMessage = "Please select city name.")]
        [Required(ErrorMessage = "Please select city name.")]
        public int CityId { get; set; }
        public string CourseName { get; set; }
        [Required(ErrorMessage = "The Date Range is required")]
        public string DateRange { get; set; }
        public string PaymentUrl { get; set; }
        public string CourseURL { get; set; }
        public string TrainingType { get; set; }
        public string UploadFilePath { get; set; }
        public string Type { get; set; }
        public string TimeZone { get; set; }
        public string Time { get; set; }
        public SelectList ddlCountry { get; set; }
        public SelectList ddlTimeZone { get; set; }
        public int ZoneId { get; set; }
        public string ContinentPhone { get; set; }
        //[Required(ErrorMessage = "Training Date Type Required")]
        public string TrainingWeekDateType { get; set; }
        //[Required(ErrorMessage = "Training Date Type Required")]
        public string DateType { get; set; }
        public bool Status { get; set; }
        [AllowHtml]
        public string TrainingSheduleDate { get; set; }
        public bool IsChangeCurency { get; set; }
        public string Curency { get; set; }
        public int Duration { get; set; }
        public string Remark { get; set; }
        public string Amount { get; set; }
        public int VendorId { get; set; }
        public string SATVDetal { get; set; }
        public string CLCDetail { get; set; }
        public string PaymentType { get; set; }
        public string PaymentType1 { get; set; }
        public int FormId { get; set; }
    }
}