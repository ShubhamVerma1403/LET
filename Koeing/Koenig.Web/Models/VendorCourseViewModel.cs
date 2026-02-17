using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Koenig.Web.Models
{
    public class VendorCourseViewModel
    {
        public int Id { get; set; }
        public Nullable<int> TechId { get; set; }
        public Nullable<int> VendorId { get; set; }
        public string Headline { get; set; }
        public string TopText { get; set; }
        public string MetaTitle { get; set; }
        public string MetaKeywords { get; set; }
        public string MetaDescription { get; set; }
        public string CUrl { get; set; }
        public string BottomText { get; set; }
        public string country { get; set; }
        public VendorViewModel Vendor { get; set; }
        public List<VendorCourse> CourseIdList { get; set; }
       // public List<CourseDetailViewModel> CourseList { get; set; }
        public List<vClientFeedBack> vClientFeedBack { get; set; }
        public List<vTechnologyFAQ> vTechnologyFAQ { get; set; }

        public List<VendorCertCourModel> VendorCertCourModel { get; set; }

        public SelectList ddlCurrency { get; set; }
        public string CurrencyId { get; set; }
        public SelectList ddlMonth { get; set; }
        public string MonthYear { get; set; }
        public string MiddleContent { get; set; }
        public string RoadmapHeading { get; set; }
        public string RoadmapImage { get; set; }
        public string BenefitsContent { get; set; }
        public string VendorName { get; set; }
        public string VLogoPath { get; set; }
        public string CertificateLink { get; set; }
        public string CertificateLogo { get; set; }
        public List<clsWebinarTable> WebinarTable { get; set; } = new List<clsWebinarTable>();
    }

    public class AllCourCert
    {
        public Nullable<int> courseId { get; set; }
        public string CName { get; set; }
        public string CourseURL { get; set; }
        public Nullable<decimal> Frequency { get; set; }
        public string UploadFilePath { get; set; }
        public string cType { get; set; }
        public Nullable<int> Duraion { get; set; }
        public Nullable<decimal> PS_Fee { get; set; }
        public Nullable<decimal> Dubai_Fee { get; set; }
        public Nullable<decimal> ILO_Fee { get; set; }
        public Nullable<decimal> India_Fee { get; set; }
        public string PS_Exam { get; set; }
        public Nullable<decimal> London_Fee { get; set; }
    }
    public class VendorCourse
    {
        public int CourseId { get; set; }

        public string Ctype { get; set; }
        public decimal? Frequency { get; set; }
    }
   

}