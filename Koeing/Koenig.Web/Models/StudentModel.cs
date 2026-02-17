using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;

namespace Koenig.Web.Models
{
    public class LoginViewModel
    {

        [Display(Name = "Email")]
        [Required(ErrorMessage = "Please enter your email")]
        //[EmailAddress]
        public string Email { get; set; }
        [Display(Name = "Password")]
        [Required(ErrorMessage = "Please enter your password")]
        public string Password { get; set; }
        [Display(Name = "Remember me?")]
        public bool RememberMe { get; set; }

        public string IsFromGoogleSignIn { get; set; }
        public string VideoUrl { get; set; }
        public bool UserAlreadyExist { get; set; }
        public bool IsSecondTimeLogin { get; set; }
        public bool IsFirstTimeLogin { get; set; }
        public string IsAssignmentIdPwd { get; set; }
        public bool IsPDFGeneration { get; set; }
        public string SecondaryEmail { get; set; }

    }
    public class CourseFileModel
    {
        public int CourseId { get; set; }
        public string CourseName { get; set; }
        public string CourseUrl { get; set; }
        public string DatabaseCourseUrl { get; set; }
    }

    public class ForgotViewModel
    {
        [EmailAddress]
        [Required(ErrorMessage = "Please enter your email")]
        public string ForgotEmail { get; set; }
    }

    public class ResetPasswordViewModel
    {
        public string stdId { get; set; }
        public int LoginCount { get; set; }
    }

    public class StudentBuyExam
    {
        [Required(ErrorMessage = "Please select vendor")]
        public int VendorId { get; set; }
        public SelectList ddlVendor { get; set; }
        [Required(ErrorMessage = "Please select exam")]
        public int ExamId { get; set; }
        public SelectList ddlExam { get; set; }
        [Required(ErrorMessage = "Please select country")]
        public int CountryId { get; set; }
        public decimal? MRP_Amount { get; set; }
        public decimal? Cost_Amount { get; set; }   // added on 01-11-2021
        public string ECustomerName { get; set; }   // added on 01-11-2021
        public string EEmail { get; set; }   // added on 01-11-2021
        public string CurrencySymbol { get; set; }
        public string CurrencySymbol1 { get; set; }
        public SelectList ddlCountry { get; set; }
        public SelectList ddlCurrency { get; set; }
        [DataType(DataType.PhoneNumber)]
        [Required(ErrorMessage = "Phone Number is Required.")]
        [RegularExpression(@"^([0-9\(\)\/\+ \-\.]*)$", ErrorMessage = "Phone number must be a number.")]
        [MaxLength(15, ErrorMessage = "Phone number can not be greater than 15 characters.")]
        [MinLength(10, ErrorMessage = "Phone number can not be less than 10 characters.")]
        public string Phone { get; set; }
        public string ExamName { get; set; }
        public string country { get; set; }
        public string VoucherNo { get; set; }
        public string VoucherId { get; set; }
        public string ValidDate { get; set; }
        public string CCEEmail { get; set; }
        public string CCEName { get; set; }
        public string ExamCode { get; set; }
        public bool IsCCEActive { get; set; }
        public List<VoucherDetail> voucherDetail { get; set; }        
    }

    public class VoucherDetail
    {
        public string Voucher_Id { get; set; }
        public string ExamId { get; set; }
        public string Code { get; set; }
        public string EName { get; set; }
        public string CodeName { get; set; }
        public string Cost { get; set; }
        public string MRP { get; set; }
        public string Voucher_No { get; set; }
        public string Country_Id { get; set; }
        public string ExpDt { get; set; }
    }


    public class proc_GetExamfeeModel
    {
        public decimal? MRP_Amount { get; set; }
        public string CurrencySymbol { get; set; }
        public string ExamCost { get; set; }

    }
    public class proc_GetExam
    {
        public int ExamId { get; set; }
        public string Code { get; set; }
        public string EName { get; set; }
        public string CodeName { get; set; }

    }
    public class proc_GetVoucher
    {
        public int Id { get; set; }
        public string Voucher_Series { get; set; }
        public string Voucher_No { get; set; }
        public decimal? MRP { get; set; }
        public decimal? Cost { get; set; }
        public DateTime? ValidDate { get; set; }
        public string ValidateDate { get; set; }

    }

    public class RequestSameTrainer
    {
        public int Id { get; set; }
    }

    public class GetVoucherAfterTransaction
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public string Voucher_No { get; set; }
        public decimal? Price { get; set; }
        public string Currency { get; set; }

    }

    public class GetAssignment
    {
        public int AssignmentId { get; set; }
        

    }
    public class DirectLoginRequest
    {
        public string client_email { get; set; }
        public string password { get; set; }
    }

}