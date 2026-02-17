using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Koenig.Web.Models
{
    public class AwsAccelerationProgramModel
    {
        public int CourseId { get; set; }
        public string CourseName { get; set; }
        public string CCode { get; set; }
        public string CourseURL { get; set; }            
        public int? StDuration { get; set; }
        public string UploadFilePath { get; set; }
        public List<DateAwsAccelerationProgramModel> Date { get; set; }
        
    }
    public class DateAwsAccelerationProgramModel
    {
        public int? CourseId { get; set; }
        public int? Duraion { get; set; }        
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string StartTime { get; set; }
        public string EndTime { get; set; }
        public int ScheduleHours { get; set; }
        public string TimeZone { get; set; }
        public string DeliveryName { get; set; }
        public string Month
        {
            get
            {
                string month = string.Empty;

                month = StartDate.ToString("MMMM");

                return month;
            }
        }

    }

    public class AwsAccelerationEnquiry
    {
        public int CourseId { get; set; }
        [Required(ErrorMessage = "Please enter course name.")]
        public string CourseName { get; set; }
        [Required(ErrorMessage = "Please enter name.")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Please enter company name.")]
        public string CompanyName { get; set; }
        [Required(ErrorMessage = "Please enter email")]
        [EmailAddress]
        public string Email { get; set; }
        [MaxLength(15, ErrorMessage = "Phone number cannot be longer than 15 characters")]
        [MinLength(7, ErrorMessage = "Phone number cannot be less than 7 characters")]
        [Required(ErrorMessage = "Please enter Phone name.")]
        [RegularExpression(@"^([0-9\(\)\/\+ \-\.]*)$", ErrorMessage = "Phone number must be a number")]
        public string Phone { get; set; }  
        public string CountryName { get; set; }   
        public string Remark { get; set; } 
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string StartTime { get; set; }
        public string EndTime { get; set; }
    }


}