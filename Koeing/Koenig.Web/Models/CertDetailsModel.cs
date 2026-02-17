using Koenig.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Koenig.Web.Models
{
    public class CertDetailsModel
    {
        public int CertifID { get; set; }
        public string NAME { get; set; }
        public string Summary { get; set; }
        public string Prerequisites { get; set; }
        public Nullable<bool> CType { get; set; }
        public Nullable<bool> ISACTIVE { get; set; }
        public string CourseOverview { get; set; }
        public string CourseExam { get; set; }
        public string CourseURL { get; set; }
        public string CoursePrerequisites { get; set; }
        public string MetaKeyword { get; set; }
        public string MetaDescription { get; set; }
        public string MetaTitle { get; set; }
        public string CouseAudience { get; set; }
        public Nullable<decimal> Frequency { get; set; }
        public string CourseType { get; set; }

        public String country { get; set; }

        public bool IsILONotShow { get; set; }
        public bool IsDubaiNotShow { get; set; }
        public string CountryType { get; set; }
        public int IsAuthorized { get; set; }
        public int IsAuthorizedDubai { get; set; }
        public string Formated_fee { get; set; }
        public string Online_fee { get; set; }
        public string Vname { get; set; }
        public string VUrl { get; set; }

        //public List<GetConsistCourses_Result> GetConsistCourses_Result { get; set; }
        public List<GetConsistCoursesModel> GetConsistCourses_Result { get; set; }
        public List<CertCertificateDate> CertCertificateDate { get; set; }
        public List<CertPrice> CertPrice { get; set; }

        public List<CertClientFeedBack> CertClientFeedBack { get; set; }
        

        public List<CertFAQ> CertFAQ { get; set; }

        public List<CertFeeModel> CertFeeModel { get; set; }

         public SelectList ddlCurrency { get; set; }
        public string CurrencyId { get; set; }
        public bool IsNoIndexNofollow { get; set; }

        public AutoFeeForSS3Model AutoFeeForSS3 { get; set; } = new AutoFeeForSS3Model();
        public AutoFeeForSS3Model BaseAutoFeeForSS3 { get; set; } = new AutoFeeForSS3Model();
        public CurrenyWithDisplyFromSS3Model CurrenyWithDisplyFromSS3 { get; set; } = new CurrenyWithDisplyFromSS3Model();
    }

    public partial class GetConsistCoursesModel
    {
        public string CCode { get; set; }
        public string CName { get; set; }
        public string Code { get; set; }
        public string EName { get; set; }
        public int StDuration { get; set; }
        public int Duration1 { get; set; }
        public int Duration2 { get; set; }
        public int cntEName { get; set; }
        public int cntCCode { get; set; }
        public int CourseId { get; set; }
        public Nullable<int> CourseOrder { get; set; }
        public string CourseURL { get; set; }
        public string CourseIntro { get; set; }

        public string UploadFilePath { get; set; }
    }

    public class CertCertificateDate
    {
        public System.DateTime StartDate { get; set; }
        public System.DateTime EndDate { get; set; }
        public string Location { get; set; }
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

    public class CertPrice
    {
        public Nullable<int> Course_id { get; set; }
        public Nullable<int> Duraion { get; set; }
        public Nullable<decimal> PS_Fee { get; set; }
        public Nullable<decimal> Dubai_Fee { get; set; }
        public Nullable<decimal> ILO_Fee { get; set; }
        public Nullable<decimal> India_Fee { get; set; }
        public string PS_Exam { get; set; }
    }

    public class CertClientFeedBack
    {
        public int StdId { get; set; }
        public string StudentName { get; set; }
        public string CountryName { get; set; }
        public string Month { get; set; }
        public string CourseSDate { get; set; }
        public string TextAnswer { get; set; }

    }

    public class CertFAQ
    {
        public Nullable<int> QuestionId { get; set; }
        public string Question { get; set; }
        public string Answer { get; set; }
    }


}