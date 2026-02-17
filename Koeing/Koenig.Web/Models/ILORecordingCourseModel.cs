using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Koenig.Web.Models
{
    public class ILORecordingCourseModel
    {
        public int CId { get; set; }
        public int VendorId { get; set; }
        public string CName { get; set; }
        public string VName { get; set; }
        public string CourseURL { get; set; }
        public int Cost { get; set; }
        public int FlexiCost { get; set; }
        public int RemotLabCost { get; set; }
        public string UploadFilePath { get; set; }
        public string Currency { get; set; }
        public int Assignment_ID_For_Video { get; set; }
        public bool IsFreelancer { get; set; }
        public int PageIndex { get; set; }
        public int StDuration { get; set; }
        public int DCId { get; set; }
        public int CWId { get; set; }
        public string VideoDuration { get; set; }
    }


    public class ILORecordingEnquireModel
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

        [Required(ErrorMessage = "Select country name.")]
        public string Country { get; set; }
        public int CityId { get; set; }
        public string City { get; set; }
        public string Remark { get; set; }
        public int CourseId { get; set; }
        public string CourseName { get; set; }
        public string Price { get; set; }
        public string Currency { get; set; }
        public string Subject { get; set; }
        public string SelectedTextVal { get; set; }
        public string SelectedMailTextVal { get; set; }
        public string OrderId { get; set; }
        public string Order_Id { get; set; }
        public string Paymentid { get; set; }
        public string Signature { get; set; }
        public string Paymentstatus { get; set; }
        public int FormId { get; set; }
        public int SId { get; set; }
        public string CoursewareType { get; set; }
        public decimal BookCost { get; set; }
        public int TrainingDays { get; set; }
        public int TDays { get; set; }
        public string Track { get; set; }
        public int CurrecyId { get; set; }
        public decimal FeePerPax { get; set; }
        public decimal NetRevenuePerPax { get; set; }
        public decimal TrainingCost { get; set; }
        public decimal ServiceTex { get; set; }
        public decimal TotalFee { get; set; }
        public decimal TotalNR { get; set; }
        public decimal dc_charges { get; set; }
        public decimal TotalFeeWhiteout { get; set; }
        public string ClientType { get; set; }
        public int AssignmentId { get; set; }
        public int Mode { get; set; }
        public string ModeValue { get; set; }
        public int DCId { get; set; }
        public int CWId { get; set; }
        public string VendorName { get; set; }
        public int AnualFlexi { get; set; } = 0;
        public bool isFlexi { get; set; }
        public bool IsCW { get; set; }
        public bool IsLab { get; set; }
    }

    public class FlexiEnquireModel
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
        [RegularExpression(@"^\(?([0-9]{3})\)?[-. ]?([0-9]{3})[-. ]?([0-9]{4})$", ErrorMessage = "Not a valid phone number")]        
        public string Phone { get; set; }
        [Required(ErrorMessage = "Select country name.")]
        public int CountryId { get; set; }
        [Required(ErrorMessage = "Select country name.")]
        public string Country { get; set; }       
        public string Remark { get; set; }
        public int CourseId { get; set; }
        public string CourseName { get; set; } 
    }

}