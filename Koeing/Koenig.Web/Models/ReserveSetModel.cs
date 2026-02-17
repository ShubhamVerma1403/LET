using Foolproof;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Koenig.Web.Models
{
    public class ReserveSetModel
    {
        public int CourseId { get; set; }
        [Required(ErrorMessage = "The Name is required.")]
        [RegularExpression(@"^[a-zA-Z ]+$", ErrorMessage = "Use letters only.")]
        public string Name { get; set; }
        [Required(ErrorMessage = "The Email is required.")]
        [RegularExpression("^[a-zA-Z0-9_\\.-]+@([a-zA-Z0-9-]+\\.)+[a-zA-Z]{2,6}$", ErrorMessage = "The Email is not a valid e-mail address.")]
        public string Email { get; set; }
        public string Phone { get; set; }
        [Required(ErrorMessage = "Select country name.")]
        public string Country { get; set; }


        public int CountryId { get; set; }


        public string City { get; set; }

        //  [RequiredIf("CountryId", 93, ErrorMessage = "Select city name")]
        // [Required(ErrorMessage = "Please select city name.")]
        public int CityId { get; set; }

        public string ActuallCountry { get; set; }

        public string CourseName { get; set; }
        //[Required(ErrorMessage = "The Date Range is required")]
        public string DateRange { get; set; }
        public string PaymentUrl { get; set; }
        public string Type { get; set; }

        public string CourseURL { get; set; }
        public string UploadFilePath { get; set; }
        public List<CourseSsTbl> DateList { get; set; }
        public List<GetWeekDateWebOtherDate> otherDates { get; set; }
        public string TrainingType { get; set; }
        public bool Status { get; set; }
        public string ContinentPhone { get; set; }
        public string ChangeCurency { get; set; }
        public bool IsChangeCurency { get; set; }
        public SelectList ddlTimeZone { get; set; }
        [Required(ErrorMessage = "Please select time zone.")]
        public int ZoneId { get; set; }
        public string TimeZone { get; set; }
        public string PageName { get; set; }
        public string Amount { get; set; }
        public string OneOnOnePrice { get; set; }
        public string DurationPerDay { get; set; }
        public string ILTTVTFee { get; set; }
        public string ILTTVTFeeType { get; set; }
        public string ILTTVTFeeCountry { get; set; }
        public string ContinentName { get; set; }
        public int VendorId { get; set; }
        public int FormId { get; set; }
    }

    public class CourseSsTbl
    {
        public Nullable<int> CourseId { get; set; }
        public string Location { get; set; }
        public System.DateTime StartDate { get; set; }
        public System.DateTime EndDate { get; set; }
        public Boolean? FullyBooked { get; set; }

        public string Datewithfromat { get; set; }
        public string Month
        {
            get
            {
                string month = string.Empty;

                month = StartDate.ToString("MMMM");

                return month;
            }
        }



        public string DateVal
        {
            get
            {
                string list = string.Empty;
                if (StartDate == EndDate)
                {
                    list = Month + ' ' + StartDate.ToString("dd") + ' ' + Location;
                }
                else
                {
                    list = Month + ' ' + StartDate.ToString("dd") + '-' + EndDate.ToString("dd") + ' ' + Location;
                }


                return list;
            }
        }


    }


    public class GetWeekDateWebOtherDate
    {
        public Nullable<int> CourseId { get; set; }
        public string Location { get; set; }
        public System.DateTime StartDate { get; set; }
        public System.DateTime EndDate { get; set; }
        public Boolean? FullyBooked { get; set; }

        public string Datewithfromat { get; set; }
        public string Month
        {
            get
            {
                string month = string.Empty;

                month = StartDate.ToString("MMMM");

                return month;
            }
        }



        public string DateVal
        {
            get
            {
                string list = string.Empty;
                if (StartDate == EndDate)
                {
                    list = Month + ' ' + StartDate.ToString("dd") + ' ' + Location;
                }
                else
                {
                    list = Month + ' ' + StartDate.ToString("dd") + '-' + EndDate.ToString("dd") + ' ' + Location;
                }


                return list;
            }
        }
    }

    public class RequestTrialClassILOModel
    {
        public int CourseId { get; set; }
        [Required(ErrorMessage = "The Name is required.")]
        [RegularExpression(@"^[a-zA-Z ]+$", ErrorMessage = "Use letters only.")]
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
        public int FormId { get; set; }
        public bool IsVerified { get; set; } = true;
        public int SId { get; set; }

    }

    public class BuyNowModel
    {
        public int CourseId { get; set; }
        [Required(ErrorMessage = "The Name is required.")]
        [RegularExpression(@"^[a-zA-Z ]+$", ErrorMessage = "Use letters only.")]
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
        [Required(ErrorMessage = "Training Date Type Required")]
        public string TrainingWeekDateType { get; set; }
        [Required(ErrorMessage = "Training Date Type Required")]
        public string DateType { get; set; }
        public bool Status { get; set; }
        [AllowHtml]
        public string TrainingSheduleDate { get; set; }
        public bool IsChangeCurency { get; set; }
        public string ChangeCurency { get; set; }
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


    public class BookNowModel
    {
        public int CourseId { get; set; }
        [Required(ErrorMessage = "The Name is required.")]
        [RegularExpression(@"^[a-zA-Z ]+$", ErrorMessage = "Use letters only.")]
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
        // [Required(ErrorMessage = "Training Date Type Required")]
        public string TrainingWeekDateType { get; set; }
        //[Required(ErrorMessage = "Training Date Type Required")]
        public string DateType { get; set; }
        public bool Status { get; set; }
        [AllowHtml]
        public string TrainingSheduleDate { get; set; }
        public bool IsChangeCurency { get; set; }
        public string ChangeCurency { get; set; }
        public int Duration { get; set; } 
        public string Remark { get; set; }
        public string Amount { get; set; }
        public int VendorId { get; set; }
        public string SATVDetal { get; set; }
        public string CLCDetail { get; set; }
        public string PaymentType { get; set; }
        public string PaymentType1 { get; set; }
        public int FormId { get; set; }
        public string EmployerName { get; set; }
        [RegularExpression("^[a-zA-Z0-9_\\.-]+@([a-zA-Z0-9-]+\\.)+[a-zA-Z]{2,6}$", ErrorMessage = "The Email is not a valid e-mail address.")]
        public string EmployerEmail { get; set; }
        public string EmployerAddress { get; set; }
        public bool IsSurcharge { get; set; }
        public string ISPublicPrivate { get; set; }
        public string VendorName { get; set; }
        public string StudentDetails { get; set; }
        public string StudentDetail { get; set; }
        public int EmpPrticipant { get; set; }
    }
    public class RequestOnlineDemoModel
    {
        public int CourseId { get; set; }
        [Required(ErrorMessage = "The Name is required.")]
        [RegularExpression(@"^[a-zA-Z ]+$", ErrorMessage = "Use letters only.")]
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
        [Required(ErrorMessage = "The Course name is required.")]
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
        public string Remark { get; set; }
        public int FormId { get; set; }
        public bool IsVerified { get; set; }
        public int SId { get; set; }
    }


    public class TrainerAvailbleModel
    {
        public int CourseId { get; set; }
        [Required(ErrorMessage = "The Name is required.")]
        [RegularExpression(@"^[a-zA-Z ]+$", ErrorMessage = "Use letters only.")]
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
        [AllowHtml]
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
        [Required(ErrorMessage = "Training Date Type Required")]
        public string TrainingWeekDateType { get; set; }
        [Required(ErrorMessage = "Training Date Type Required")]
        public string DateType { get; set; }
        public bool Status { get; set; }
        [AllowHtml]
        public string TrainingSheduleDate { get; set; }
        public bool IsChangeCurency { get; set; }
        public string ChangeCurency { get; set; }
        public int Duration { get; set; } 
        public string Remark { get; set; }
        public string Amount { get; set; }
        public int VendorId { get; set; }
        public string PaymentType { get; set; }
        public string TrainerName { get; set; }
        public int FormId { get; set; }

    }


    public class GroupTrainingBuyNowModel
    {
        public int CourseId { get; set; }
        [Required(ErrorMessage = "The Name is required.")]
        [RegularExpression(@"^[a-zA-Z ]+$", ErrorMessage = "Use letters only.")]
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
        [AllowHtml]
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
        public string DateType { get; set; }
        public bool Status { get; set; }
        [AllowHtml]
        public string TrainingSheduleDate { get; set; }
        public bool IsChangeCurency { get; set; }
        public string ChangeCurency { get; set; }
        public int Duration { get; set; } 
        public string Remark { get; set; }
        public string Amount { get; set; }
        public int VendorId { get; set; }
        public string PaymentType { get; set; }
        public string TrainerName { get; set; }
        public int FormId { get; set; }
        [RegularExpression(@"^[a-zA-Z ]+$", ErrorMessage = "Use letters only.")]
        public string ParticipantName { get; set; }
        [RegularExpression("^[a-zA-Z0-9_\\.-]+@([a-zA-Z0-9-]+\\.)+[a-zA-Z]{2,6}$", ErrorMessage = "The Email is not a valid e-mail address.")]
        public string ParticipantEmail { get; set; }
        public bool IsPaymentEmployer { get; set; }
        public string PaymentEmployerAmount { get; set; }
        public string VendorName { get; set; }
        public string ExamType { get; set; }
        [MaxLength(13, ErrorMessage = "Phone number cannot be longer than 13 characters")]
        [MinLength(7, ErrorMessage = "Phone number cannot be less than 7 characters")]
        [RegularExpression(@"^([0-9\(\)\/\+ \-\.]*)$", ErrorMessage = "Phone number must be a number")]
        public string ParticipantPhone { get; set; }
        public string PromoCode { get; set; }
        public string CertificationName { get; set; }
    }

    public class ReserveSetGroupTraingModel
    {
        public int CourseId { get; set; }
        [Required(ErrorMessage = "The Name is required.")]
        [RegularExpression(@"^[a-zA-Z ]+$", ErrorMessage = "Use letters only.")]
        public string Name { get; set; }
        [Required(ErrorMessage = "The Email is required.")]
        [RegularExpression("^[a-zA-Z0-9_\\.-]+@([a-zA-Z0-9-]+\\.)+[a-zA-Z]{2,6}$", ErrorMessage = "The Email is not a valid e-mail address.")]
        public string Email { get; set; }
        public string Phone { get; set; }
        [Required(ErrorMessage = "Select country name.")]
        public string Country { get; set; }


        public int CountryId { get; set; }


        public string City { get; set; }

        [RequiredIf("CountryId", 93, ErrorMessage = "Select city name")]
        [Required(ErrorMessage = "Please select city name.")]
        public int CityId { get; set; }

        public string ActuallCountry { get; set; }

        public string CourseName { get; set; }
        [Required(ErrorMessage = "The Date Range is required")]
        public string DateRange { get; set; }
        public string PaymentUrl { get; set; }
        public string Type { get; set; }

        public string CourseURL { get; set; }
        public string UploadFilePath { get; set; }
        public List<GroupTrainingAssignmentModel> DateList { get; set; }
        public List<GetWeekDateWebOtherDate> otherDates { get; set; }
        public string TrainingType { get; set; }
        public bool Status { get; set; }
        public string ContinentPhone { get; set; }
        public string ChangeCurency { get; set; }
        public bool IsChangeCurency { get; set; }
        public SelectList ddlTimeZone { get; set; }
        [Required(ErrorMessage = "Please select time zone.")]
        public int ZoneId { get; set; }
        public string TimeZone { get; set; }
        public string PageName { get; set; }
        public string Amount { get; set; }
        public string DurationPerDay { get; set; }
        public string ILTTVTFee { get; set; }
        public string ILTTVTFeeType { get; set; }
        public string ILTTVTFeeCountry { get; set; }
        public string ContinentName { get; set; }
        public int Duration { get; set; }
        public int FormId { get; set; }
    }

    public class ReserveOneOnOneSetModel
    {
        public int CourseId { get; set; }
        public int VendorId { get; set; }
        [Required(ErrorMessage = "The Name is required.")]
        public string Name { get; set; }
        [Required(ErrorMessage = "The Email is required.")]
        [RegularExpression("^[a-zA-Z0-9_\\.-]+@([a-zA-Z0-9-]+\\.)+[a-zA-Z]{2,6}$", ErrorMessage = "The Email is not a valid e-mail address.")]
        public string Email { get; set; }
        public string Phone { get; set; }
        [Required(ErrorMessage = "Select country name.")]
        public string Country { get; set; }


        public int CountryId { get; set; }


        public string City { get; set; }

        [RequiredIf("CountryId", 93, ErrorMessage = "Select city name")]
        [Required(ErrorMessage = "Please select city name.")]
        public int CityId { get; set; }

        public string ActuallCountry { get; set; }

        public string CourseName { get; set; }

        [AllowHtml]
        public string DateRange { get; set; }
        public string PaymentUrl { get; set; }
        public string Type { get; set; }

        public string CourseURL { get; set; }
        public string UploadFilePath { get; set; }
        public List<CourseSsTbl> DateList { get; set; }
        public List<GetWeekDateWebOtherDate> otherDates { get; set; }
        public string TrainingType { get; set; }
        public bool Status { get; set; }
        public string ContinentPhone { get; set; }
        public string ChangeCurency { get; set; }
        public bool IsChangeCurency { get; set; }
        public bool IsFourHoursShow { get; set; }
        public SelectList ddlTimeZone { get; set; }
        [Required(ErrorMessage = "Please select time zone.")]
        public int ZoneId { get; set; }
        public string TimeZone { get; set; }
        public string PageName { get; set; }
        public string Amount { get; set; }
        public string OneOnOnePrice { get; set; }
        public string Fee { get; set; }
        public string DurationPerDay { get; set; }
        public string ILTTVTFee { get; set; }
        public string ILTTVTFeeType { get; set; }
        public string ILTTVTFeeCountry { get; set; }
        public string ContinentName { get; set; }
        public string SATVDetal { get; set; }
        public string CLCDetail { get; set; }
        public string PaymentType { get; set; }
        public string PaymentType1 { get; set; }
        public int FormId { get; set; }
        public string EmployerName { get; set; }
        [RegularExpression("^[a-zA-Z0-9_\\.-]+@([a-zA-Z0-9-]+\\.)+[a-zA-Z]{2,6}$", ErrorMessage = "The Email is not a valid e-mail address.")]
        public string EmployerEmail { get; set; }
        public bool IsWeekEnd { get; set; }

    }

    public class OneOnOnePriceConvert
    {
        public string PriceStraing { get; set; }
    }
    public class GetExamCostByCourseIdResult
    {
        public decimal? MRP { get; set; }
        public int CurrIDForMRP { get; set; }
        public string csymbol { get; set; }
    }

    public class clsScheduleDate
    {
        public string ScheduleDate { get; set; }
    }
    
}