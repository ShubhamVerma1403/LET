using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Koenig.Web.Models
{
    public class UnlimitedTrainingModel
    {
        public int CId { get; set; }
        public int VId { get; set; }
        public int StDuration { get; set; }
        public string CCode { get; set; }
        public string CName { get; set; }
        public string CourseURL { get; set; }
        public DateTimeOffset? StartDate { get; set; }
        public DateTimeOffset? EndDate { get; set; }
        public List<UnlimitedTrainingModelDateList> DateList { get; set; }
        public decimal Frequency { get; set; }
        public string GetStartDate { get; set; }
        public string GetEndDate { get; set; }
        public string StartTime { get; set; }
        public string EndTime { get; set; }
        public string PS_Fee { get; set; }
        public string ToatlHour { get; set; }


        [Required]
        public string Name { get; set; }
        [Required]
        public string Email { get; set; }
        [Required]
        public string Subject { get; set; }
        [Required(ErrorMessage = "Please select country")]
        public int EnCountryId { get; set; }
        public string Message { get; set; }
        public int CountryId { get; set; }
        public SelectList ddlCountry { get; set; }
        public SelectList ddlTimeZone { get; set; }
        public int TimeZoneId { get; set; }
        public int PDfTimeZoneId { get; set; }
        public string TimeZone { get; set; }
        public string Country { get; set; }
        public bool IsCallBack { get; set; }



    }
    public class UnlimitedTrainingModelDateList
    {
        public int CId { get; set; }
        public DateTimeOffset? StartDate { get; set; }
        public DateTimeOffset? EndDate { get; set; }
        public string StartTime { get; set; }
        public string EndTime { get; set; }
        public string ToatlHour { get; set; }

    }

}