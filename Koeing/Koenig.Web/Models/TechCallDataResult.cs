using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Koenig.Web.Models
{
    public class TechCallDataResult
    {
        public int Tech_Call_Id { get; set; }
        public string QUESTION { get; set; }
        public string ANSWER { get; set; }
        public string CourseType { get; set; }
        public string CName { get; set; }
        public int CId { get; set; }
        public string TECHNAME { get; set; }
        public string TECHID { get; set; }
        public DateTime SCStartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int Question_Id { get; set; }
    }

    public class TechCallDataModel
    {
        public int Tech_Call_Id { get; set; }
        public string CourseType { get; set; }
        public string CName { get; set; }
        public int CId { get; set; }
        public string TECHNAME { get; set; }

        public string TECHID { get; set; }
        public DateTime SCStartDate { get; set; }
        public DateTime EndDate { get; set; }
        public List<TechCallDataResult> TechData { get; set; }
    }
    public class clsCourseadviceStartTestModel
    {
        public int VendorId { get; set; }
        public SelectList ddlvendor { get; set; }

        public List<clsCourseQubitsResultModel> CourseList { get; set; }

    }
    public class clsCourseQubitsResultModel
    {
        public int CourseId { get; set; }
        public string CourseName { get; set; }
        public string CourseUrl { get; set; }

    }
    public class clsCommentModel
    {
        public int TechCallId { get; set; }
        public int QuestionId { get; set; }
        [Required(ErrorMessage = "Comment Required!")]
        [MaxLength(500, ErrorMessage = "Comment can not be greater than 5000 characters")]
        public string Comment { get; set; } 

    }
    public class clsReplyCommentModel
    {
       
        public int QuestionId { get; set; }
        [Required(ErrorMessage = "Comment Required!")]
        [MaxLength(500, ErrorMessage = "Comment can not be greater than 5000 characters")]
        public string Comment { get; set; }

    }
    public class clsCommentResultModel
    {
        public int TechCallId { get; set; }     
        public string Comment { get; set; }
        public string Answer { get; set; }

    }

}