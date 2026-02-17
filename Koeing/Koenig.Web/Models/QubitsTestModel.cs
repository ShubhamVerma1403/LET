using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Koenig.Web.Models
{
    public class QubitsTestModel
    {
        public string c_id { get; set; }
        public string clientid { get; set; } = "0";
        public string paperset { get; set; }
        public string paper_type { get; set; } = "";
    }

    public class QubitsModel
    {
        public string q_no { get; set; }
        public int QuesId { get; set; }
        public string Question { get; set; }
        public string Ans1 { get; set; }
        public string Ans2 { get; set; }
        public string Ans3 { get; set; }
        public string Ans4 { get; set; }
        public object attempted { get; set; }
        public int total { get; set; }
        public int multi { get; set; }
        public string CName { get; set; }
        public string QuestionImage { get; set; }
        public string OptionOneFilepath { get; set; }
        public string OptionTwoFilepath { get; set; }
        public string OptionThreeFilepath { get; set; }
        public string OptionFourFilepath { get; set; }
        public int rating { get; set; }
        public int IsWordly { get; set; }
        public int LenthOfAnswer { get; set; }
    }

    public class QubitsRegistrationModel
    {
        public int Id { get; set; }
        public int Cid { get; set; }
        public string CourseName { get; set; }

        [Required(ErrorMessage = "The Name is required.")]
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
        public int Paperset { get; set; }
    }

    public class QubitsShareModel
    {
        public int Id { get; set; }
        public int Paperset { get; set; }
        public string CourseName { get; set; }
        public int QId { get; set; }
        [Required(ErrorMessage = "The Name is required.")]
        public string Name { get; set; }
        [Required(ErrorMessage = "The Email is required.")]
        [DataType(DataType.EmailAddress, ErrorMessage = "E-mail is not valid")]
        [RegularExpression(@"^([a-zA-Z0-9_\.\-])+\@(([a-zA-Z0-9\-])+\.)+([a-zA-Z0-9]{2,4})+$",
        ErrorMessage = "Please Enter Correct Email Address")]
        public string Email { get; set; }

    }

    public class QubitsAnswerStatus
    {
        public string AnswerStatus { get; set; }
        public string Question { get; set; }
        public int QuesId { get; set; }
        public string AllAnswer { get; set; }
        public string CorrectAnswer { get; set; }
        public string YourAttampted { get; set; }
        public string IsWordleQuestion { get; set; }
        public string ChapterName { get; set; }
    }
    public class QubitsStatsMedel
    {
        public string CreatedOn { get; set; }
        public int TotalCount { get; set; }
        public int TotalCorrect { get; set; }
        public int TotalInCorrect { get; set; }
        public int Rate { get; set; }
        public int TotalLikes { get; set; }
    }
    public class TechnicalQuestionsAnswersMedel
    {
        public int CId { get; set; }
        public string CName { get; set; }
        public string CourseURL { get; set; }
        public string Heading { get; set; }
        public string ExamCode { get; set; }
        public decimal Frequency { get; set; }
    }

    public class ResultDataDetailModel
    {
        public string CName { get; set; }
        public bool IsFlexi { get; set; }
        public string CourseURL { get; set; }
        public string StudentEmail { get; set; }
        public int TotalQuestionAttempts { get; set; }
        public int CorrectAnswer { get; set; }
        public int IncorrectAnswer { get; set; }
        public List<string> Email { get; set; }
        public int Percentage { get; set; }
        public string Date { get; set; }
        public object questionattemped { get; set; }
        public string Papertype { get; set; }
        public string Evangelist { get; set; }
        public string StudentName { get; set; }
        public bool domianSpeci { get; set; }
        public string domainres { get; set; }
        public int domshow { get; set; }
    }

    public class QubitsThanksModel
    {
        public List<ResultDataDetailModel> ResultData { get; set; }
        public List<QubitsAnswerStatus> ResultDataDetail { get; set; }
         
    }

}