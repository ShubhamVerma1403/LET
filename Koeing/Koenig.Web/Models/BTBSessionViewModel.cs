using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Koenig.Web.Models
{
    public class BTBSessionViewModel
    {

        public int Id { get; set; }
        public int CId { get; set; }
        public int TrainerId { get; set; }
        public string CName { get; set; }
        public string TrainerName { get; set; }
        public DateTime AvailableDate { get; set; }
        public DateTime AvailableTime { get; set; }
        public string TimeZoneName { get; set; }

    }

    public class BTBSessionEnquireModel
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
        public string Country { get; set; }
        public int CourseId { get; set; }
        public int Id { get; set; }
        public string CourseName { get; set; }
        public string Date { get; set; }
        public string Time { get; set; }
        public string TimeZoneName { get; set; }
        public string Query { get; set; }

    }

    public class BTBSessionStatusModel
    {
        public int Status { get; set; }
        public int Id { get; set; }
        public string TrainerName { get; set; }
        public string MeetingLink { get; set; }
        public string MeetingId { get; set; }
        public string TrainerEmal { get; set; }
        public int Pass { get; set; }
    }
    public class CreateTeamMeetingResponse
    {
        public string MeetingId { get; set; }
        public string MeetingLink { get; set; } 
    }

    public class ComplusaryAttendee
    {
        public string username { get; set; }
        public string useremail { get; set; }
    }

    public class OptionalAttendee
    {
        public string username { get; set; }
        public string useremail { get; set; }
    }

    public class APIAttributes
    {
        public string OrgniserEmailId { get; set; }
        public string OrgniserEmailPassowrd { get; set; }
        public string StartDateTime { get; set; }
        public string EndDateTime { get; set; }
        public string ComplusaryAttendee { get; set; }
        public string OptionalAttendee { get; set; }
        public string Duration { get; set; }
        public string Subject { get; set; }
        public string SubjectAttachment { get; set; }
        public string Body { get; set; }
    }
    public class BTBRequestModel
    {
        public string OrgniserEmailId { get; set; }
        public string StartDateTime { get; set; }
        public string EndDateTime { get; set; }
        public List<ComplusaryAttendee> ComplusaryAttendee { get; set; } = new List<ComplusaryAttendee>();
        public List<OptionalAttendee> OptionalAttendee { get; set; } = new List<OptionalAttendee>();
        public int Duration { get; set; }
        public string Subject { get; set; }
        public string Body { get; set; }
    }
}