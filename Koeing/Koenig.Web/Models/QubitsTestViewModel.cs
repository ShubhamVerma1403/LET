using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Koenig.Web.Models
{
    public class QubitsTestViewModel
    {
        public int CId { get; set; }
        public int VendorId { get; set; }
        public int StDuration { get; set; }
        public string CName { get; set; }
        public string VName { get; set; }
        public string CourseURL { get; set; }
        public string UploadFilePath { get; set; }
        public string Price { get; set; }
        public string Currency { get; set; }
        public string Country { get; set; }
        public string CourseModule { get; set; }
        public string ExamCode { get; set; }
        public bool IsQubitsCertified { get; set; }
        public string ExamType { get; set; }
        public int TotalQuestions { get; set; }
        public List<CourseModuleListModel> CourseModuleList { get; set; }

    }

    public class QubitsTestRegisterModel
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
        public int CourseId { get; set; }
        public string CourseName { get; set; }
        [Required(ErrorMessage = "Course is required!")]
        public string NewCourseName { get; set; }
        public string Price { get; set; }
        public string Currency { get; set; }
        public string OrderId { get; set; }
        public string Order_Id { get; set; }
        public string Paymentid { get; set; }
        public string Signature { get; set; }
        public string Paymentstatus { get; set; }
        public int FormId { get; set; }
        public int SId { get; set; }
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
        public decimal TotalFeeWhiteout { get; set; }
        public string ClientType { get; set; }
        public int Mode { get; set; }
        public int QType { get; set; } 
        public SelectList ddlCourse { get; set; }
    }


    public class StripPayModel
    {
        public int Amount { get; set; }
        public string Currency { get; set; }

    }
}