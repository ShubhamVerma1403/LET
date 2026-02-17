using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Koenig.Web.Models
{
    public class ThankYouModel
    {
        public int CourseId { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Country { get; set; }
        public int CountryId { get; set; }
        public string City { get; set; }
        public int CityId { get; set; }
        public string CourseName { get; set; }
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
        public string TrainingWeekDateType { get; set; }
        public string DateType { get; set; }
        public bool Status { get; set; }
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
        public string TrainerName { get; set; }
        public string ActuallCountry { get; set; }
        public List<GroupTrainingAssignmentModel> DateList { get; set; }
        public List<GetWeekDateWebOtherDate> otherDates { get; set; }        
        public string DurationPerDay { get; set; }
        public string ILTTVTFee { get; set; }
        public string ILTTVTFeeType { get; set; }
        public string ILTTVTFeeCountry { get; set; }
        public string ContinentName { get; set; }
        public string OneOnOnePrice { get; set; }
        public string Fee { get; set; }
        public int SId { get; set; }
        public bool IsPaymentEmployer { get; set; }
        public string PaymentEmployerAmount { get; set; }
        public string ParticipantName { get; set; }    
        public string ParticipantEmail { get; set; }
        public string ISPublicPrivate { get; set; }
        public string StudentDetail { get; set; }
    }
}