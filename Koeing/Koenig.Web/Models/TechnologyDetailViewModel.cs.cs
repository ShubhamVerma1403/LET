using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Koenig.Web.Models
{
    public class TechnologyDetailViewModel
    {
        public int TECHID { get; set; }
        public String TechName { get; set; }
        public String TopText { get; set; }
        public String BottomText { get; set; }
        public String country { get; set; }

        public string MetaTitle { get; set; }
        public string MetaKeywords { get; set; }
        public string MetaDescription { get; set; }
        public string TechUrl { get; set; }

        public List<SubTechnology> SubTechnology { get; set; }
      //  public List<CourseAndCertificationWithOutSubTechnology> CourseAndCertificationWithOutSubTechnology { get; set; }
        public List<TechnologyClientFeedBack> TechnologyClientFeedBack { get; set; }
        public List<TechnologyFAQ> TechnologyFAQ { get; set; }

        public List<TechnologyCourseSertification> TechSertificationList { get; set; }

        public List<VendorCertCourModel> VendorCertCourModel { get; set; }
        public SelectList ddlCurrency { get; set; }
        public string CurrencyId { get; set; }
        public List<clsWebinarTable> WebinarTable { get; set; } = new List<clsWebinarTable>();
        public List<AutoFAQModelView> LinkAutoFAQList { get; set; } = new List<AutoFAQModelView>();
        public string PEP { get; set; }
    }

    public class TechnologyCourseSertification
    {
        public int? Id { get; set; }
        public string Name { get; set; }
        public string Ctype { get; set; }
        public decimal? Frequency { get; set; }
    }



    public class SubTechnology
    {
        public Nullable<int> Id { get; set; }
        public string Name { get; set; }
        public string TypeC { get; set; }
        public string CourseURL { get; set; }
        public decimal Frequency { get; set; }
        public string Country { get; set; }
        public List<CourseAndCertification> CourseAndCertification { get; set; }

    }

    public class CourseAndCertification
    {
        public Nullable<int> CourseId { get; set; }
        public string CourseName { get; set; }
        public string TypeC { get; set; }
        public string CourseURL { get; set; }
        public string NewKey { get; set; }
        public decimal Frequency { get; set; }
        //public string CourseIntro { get; set; }
        //public string UploadFilePath { get; set; }
        //public Nullable<int> StDuration { get; set; }
        //public Nullable<int> Duraion { get; set; }
        //public Nullable<decimal> PS_Fee { get; set; }
        //public Nullable<decimal> Dubai_Fee { get; set; }
        //public Nullable<decimal> ILO_Fee { get; set; }
        //public Nullable<decimal> India_Fee { get; set; }
        //public string PS_Exam { get; set; }
        //public List<TechnologySsTable1> TechnologySsTable1 { get; set; }
        //public List<TechnologyWeekendBatch> TechnologyWeekendBatch { get; set; }
        //public List<CouserCertificateDate> CouserCertificateDate { get; set; }
        //public List<CouserCertificatePrice> CouserCertificatePrice { get; set; }
    }

    public class CourseAndCertificationWithOutSubTechnology
    {
        public Nullable<int> CourseId { get; set; }
        public string CourseName { get; set; }
        public string Type { get; set; }
        public string CourseURL { get; set; }
        public string NewKey { get; set; }
        public decimal? Frequency { get; set; }
        public string CourseIntro { get; set; }
        public string UploadFilePath { get; set; }
        public Nullable<int> StDuration { get; set; }
        public string Country { get; set; }
        public List<TechnologyWeekendBatch> TechnologyWeekendBatch { get; set; }
        public List<CouserCertificateDate> CouserCertificateDate { get; set; }
        public List<CouserCertificatePrice> CouserCertificatePrice { get; set; }
    }

    public class TechnologySsTable1
    {
        public Nullable<int> CourseId { get; set; }
        public Nullable<int> Duraion { get; set; }
        public string Location { get; set; }
        public System.DateTime StartDate { get; set; }
        public System.DateTime EndDate { get; set; }
        public Boolean? FullyBooked { get; set; }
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

         public class TechnologyWeekendBatch
    {
        public string CityName { get; set; }
        public System.DateTime StartDate { get; set; }
        public System.DateTime EndDate { get; set; }
        public int? Lot { get; set; }
        public int? FullyBooked { get; set; }
    }

        public class CouserCertificateDate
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

        public class CouserCertificatePrice
           {
                public Nullable<int> Course_id { get; set; }
                public Nullable<int> Duraion { get; set; }
                public Nullable<decimal> PS_Fee { get; set; }
                public Nullable<decimal> Dubai_Fee { get; set; }
                public Nullable<decimal> ILO_Fee { get; set; }
                public Nullable<decimal> India_Fee { get; set; }
                public string PS_Exam { get; set; }
                public Nullable<decimal> London_Fee { get; set; }
             }

        public class TechnologyClientFeedBack
    {
        public int StdId { get; set; }
        public string StudentName { get; set; }
        public string CountryName { get; set; }
        public string Month { get; set; }
        public string CourseSDate { get; set; }
        public string TextAnswer { get; set; }

    }

         public class TechnologyFAQ
    {
        public Nullable<int> QuestionId { get; set; }
        public string Question { get; set; }
        public string Answer { get; set; }
    }

}