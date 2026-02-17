using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Koenig.Web.Models
{
    public class CourseDetailViewModel
    {
        public int CourseId { get; set; }
        public string CourseName { get; set; }
        public string CourseCode { get; set; }
        public string VendorName { get; set; }
        public Nullable<int> StDuration { get; set; }
        public string CourseURL { get; set; }
        public string MetaTitle { get; set; }
        public string MetaKeyword { get; set; }
        public string MetaDescription { get; set; }
        public string UploadFilePath { get; set; }
        public string CourseIntro { get; set; }
        public string CouseAudience { get; set; }



        public string CoursePreRequisites { get; set; }
        public string ExamCode { get; set; }
        public string AllExamCode { get; set; }
        public bool IsWorkshop { get; set; }
        public string cType { get; set; }
        public string country { get; set; }

        public string CountryType { get; set; }
        public int IsAuthorized { get; set; }
        public int IsAuthorizedDubai { get; set; }

        public Nullable<int> QuestionCount { get; set; }

        public bool IsILONotShow { get; set; }
        public bool IsDubaiNotShow { get; set; }

        public string Formated_fee { get; set; }
        public string Online_fee { get; set; }

        public CourseSsTable2 CourseFee { get; set; }
        public List<CourseSsTable1> SsTable1 { get; set; }
        public List<CourseSsTable3> SsTable3 { get; set; }
        public List<WeekendBatch> WeekEndDate { get; set; }
        public List<FaqQusAns> FaqQusAnsList { get; set; }
        public List<ClientFeedBack> ClientFeedBack { get; set; }
        public List<Topic> Topic { get; set; }
        public DateTime? ExpiryDate { get; set; }

        public List<vCouserCertificateDate> vCouserCertificateDate { get; set; }
        public List<vCouserCertificatePrice> vCouserCertificatePrice { get; set; }

        public List<PriceWithExam_Result> PriceWithExam_Result { get; set; }

        public List<CourseBreadCrumbs> CourseBreadCrumbs { get; set; }

        public List<GetWeekDateWebOtherDate> otherDates { get; set; }
        public List<GroupTrainingAssignmentModel> GroupTrainingAssignmentList { get; set; }

        public string NewVersionCourseName { get; set; }
        public string NewVersionCourseURL { get; set; }
        public List<FaqQusAns> AutoFQAList { get; set; }
        public int TECHID { get; set; }
        public SelectList ddlCurrency { get; set; }
        public string CurrencyId { get; set; }
        public int? VendorId { get; set; }
        public EnquireModel enquireModel { get; set; }
        public bool IsFreelancer { get; set; }
        public string Heading { get; set; }
        public int TotalCount { get; set; }
        public List<QubitsQuestionModel> QubitsQuestionList { get; set; }
        public string MonthYear { get; set; }
        public bool IsNoIndexNofollow { get; set; }
        public string OverViewHeading { get; set; }
        public string Summary { get; set; }
        public bool IsShowFaq { get; set; }
        public bool IsShowfeedback { get; set; }
        public decimal? TotalNR { get; set; }
        public decimal? TotalNRForPs_Fee { get; set; }
        public string PSFeeAsPerFormula { get; set; }
        public decimal? ExamCost { get; set; }
        public string CertificateLink { get; set; }
        public string CertificateLogo { get; set; }
        public string LogoPath { get; set; }
        public string Online_GT_fee { get; set; }
        public string Online_1_On_1_fee { get; set; }
        public string Currency { get; set; }
        public List<CourseModuleListModel> CourseModuleList { get; set; }
        public CurrenyWithDisplyFromSS3Model CurrenyWithDisplyFromSS3 { get; set; } = new CurrenyWithDisplyFromSS3Model();
        public AutoFeeForSS3Model AutoFeeForSS3 { get; set; } = new AutoFeeForSS3Model();
        public AutoFeeForSS3Model BaseAutoFeeForSS3 { get; set; } = new AutoFeeForSS3Model();
        public List<AutoFAQBeforeAfterModel> BeforeAfterList { get; set; } = new List<AutoFAQBeforeAfterModel>();
        public List<KoenigCraftedCoursesModel> KoenigCraftedList { get; set; } = new List<KoenigCraftedCoursesModel>();
        public string og_image_path { get; set; }
        public bool IsShowFree { get; set; }
        public bool IsFourHoursShow { get; set; }
        public bool IsILORecording { get; set; }
        public int? TypeOfCourse { get; set; }
        public bool IsMO { get; set; }
        public bool IsMoAlert { get; set; }
        public List<clsWebinarTable> WebinarTable { get; set; } = new List<clsWebinarTable>();
        public List<clsRealatedCourseModel> RealatedCourselist { get; set; } = new List<clsRealatedCourseModel>();
        public string CourseModule { get; set; }
        public int QubitsPaperSet { get; set; }
        public SimilarCourseModel similarCourse { get; set; }
        public List<proc_GetBaner_Result> GetBaner { get; set; }
        public string FlexiSampleUrl { get; set; }
        public int AssignmentIDForVideo { get; set; }
        public bool IsFreelancerShowFee { get; set; }
        public string OfficialCoursewar { get; set; }
        public int RemoteLabCost { get; set; }
        public string ExternalLink { get; set; }
        public List<AutoFAQModelView> LinkAutoFAQList { get; set; } = new List<AutoFAQModelView>();
    }

    public class SimilarCourseModel
    {
        public string CourseNameFirst { get; set; }
        public int CourseId1 { get; set; }
        public string CourseNameSecond { get; set; }
        public int CourseId2 { get; set; }
        public string Url1 { get; set; }
        public string Url2 { get; set; }
        public string ExplanationText { get; set; }
    }
    public class KoenigCraftedCoursesModel
    {
        public string CraftedCourseName { get; set; }
        public int CourseId { get; set; }
        public string CraftedCourseUrl { get; set; }
    }
    public class clsRealatedCourseModel
    {
        public string Url { get; set; }
        public string CourseName { get; set; }
        public string RelatedUrl { get; set; }
        public string RelatedCourseName { get; set; }
        public int StudentCount { get; set; }
    }

    public class clsWebinarTable
    {
        public int WebinarID { get; set; }
        public int? TrainerID { get; set; }
        public string WebinarUrl { get; set; }
        public string WebsiteHtml { get; set; }
        public DateTime? Date { get; set; }
        public string CourseURL { get; set; }
        public string RecordedVideoLink { get; set; }
        public string Time { get; set; }
        public string TimeZone { get; set; }
        public string TrainerName { get; set; }
        public int? EmpId { get; set; }
        public string Topic { get; set; }
        public decimal? Duration { get; set; }

    }
    public class CourseBreadCrumbs
    {
        public string url { get; set; }
        public string name { get; set; }
        public int? level { get; set; }
        public int? Type { get; set; }
    }
    public class CourseSsTable1
    {
        public Nullable<int> CourseId { get; set; }
        public Nullable<int> Duraion { get; set; }
        public string Location { get; set; }
        public System.DateTime StartDate { get; set; }
        public System.DateTime EndDate { get; set; }
        public System.DateTime StartTime { get; set; }
        public System.DateTime EndTime { get; set; }
        public Boolean? FullyBooked { get; set; }
        public int? IsGTR { get; set; }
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

    public class CourseSsTable3
    {
        public Nullable<int> CourseId { get; set; }
        public Nullable<int> Duraion { get; set; }
        public string Location { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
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
    public class CourseSsTable2
    {
        public Nullable<decimal> PsFee { get; set; }
        public Nullable<decimal> IndiaFee { get; set; }
        public Nullable<decimal> DubaiFee { get; set; }
        public Nullable<decimal> IloFee { get; set; }
    }
    public class WeekendBatch
    {
        public string CityName { get; set; }
        public System.DateTime StartDate { get; set; }
        public System.DateTime EndDate { get; set; }
        public int? Lot { get; set; }
        public int? FullyBooked { get; set; }
    }

    public class FaqQusAns
    {
        public string CourseId { get; set; }
        public Nullable<int> QuestionId { get; set; }
        public string Question { get; set; }
        public string Answer { get; set; }
        public string TechnologyUrl { get; set; }
        public List<VendorCertCourModel> CourseListByTech { get; set; }
        public string AfterCourseURL { get; set; }
        public string BeforeCourseURL { get; set; }
        public string BeforeName { get; set; }
        public string AfterName { get; set; }
        public decimal? Cost { get; set; }
        public decimal? MRP { get; set; }
        public int? CurrencyId { get; set; }
        public string Symbol { get; set; }
    }

    public class ClientFeedBack
    {
        public int SrNo { get; set; }
        public int StdId { get; set; }
        public string StudentName { get; set; }
        public string CountryName { get; set; }
        public string Month { get; set; }
        public string CourseSDate { get; set; }
        public string TextAnswer { get; set; }

    }

    public class CourseModuleModel
    {
        public string ChapterName { get; set; }
        public string Topic { get; set; }
        public int ChapteId { get; set; }
        public int TopicID { get; set; }
        public int ChapterSequenceNumber { get; set; }
        public int TopicSequenceNumber { get; set; }

    }
    public class CurrenyWithDisplyFromSS3Model
    {
        public string Currency { get; set; }
        public int CountryId { get; set; }
        public bool Display_Fee_From_SS3 { get; set; }
    }
    public class AutoFeeForSS3Model
    {
        public string Show_domestic_or_international { get; set; }
        public decimal Ps_Fee_Domestic_GT { get; set; }
        public decimal Ps_Fee_1On1_Domestic { get; set; }
        public int DC_CostIndia { get; set; }
        public int CourseWare_CostIndia { get; set; }
        public decimal ILO_Fee_GT { get; set; }
        public decimal ILO_Fee_1On1 { get; set; }
        public int DCCostUsd { get; set; }
        public int CourseWare_CostForILO { get; set; }
        public string CourseWare_CostIndiaCWType { get; set; }
        public string MaxCWCostForILOCWType { get; set; }
        public string ExamInclude { get; set; }
        public decimal ILTIndiaUSD { get; set; }
        public decimal ILTIDubaiUSD { get; set; }
        public decimal TTFee { get; set; }
    }
    public class CourseModuleListModel
    {
        public string ChapterName { get; set; }
        public int ChapteId { get; set; }
        public int ChapterSequenceNumber { get; set; }
        public List<CourseModuleModel> TopicList { get; set; }
    }

    public class Topic
    {
        public string ChildTechnology { get; set; }
    }

    public class vCouserCertificateDate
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

    public class vCouserCertificatePrice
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

    public class vClientFeedBack
    {
        public int StdId { get; set; }
        public string StudentName { get; set; }
        public string CountryName { get; set; }
        public string Month { get; set; }
        public string CourseSDate { get; set; }
        public string TextAnswer { get; set; }

    }

    public class vTechnologyFAQ
    {
        public Nullable<int> QuestionId { get; set; }
        public string Question { get; set; }
        public string Answer { get; set; }
    }

    public class VendorTechnologyFAQModel
    {
        public List<vTechnologyFAQ> FAQList { get; set; }
        public List<AutoFAQModelView> LinkAutoFAQList { get; set; } = new List<AutoFAQModelView>();
    }

    public class PriceWithExam_Result
    {
        public int Id { get; set; }
        public Nullable<int> Course_id { get; set; }
        public Nullable<int> Certificate_id { get; set; }
        public Nullable<int> Duraion { get; set; }
        public Nullable<decimal> PS_Fee { get; set; }
        public Nullable<decimal> Dubai_Fee { get; set; }
        public Nullable<decimal> ILO_Fee { get; set; }
        public Nullable<decimal> India_Fee { get; set; }
        public Nullable<decimal> London_Fee { get; set; }
        public Nullable<bool> PS_Exam { get; set; }
        public Nullable<bool> ExamIncluded { get; set; }
        public string Remarks { get; set; }
        public Nullable<bool> Dubai_Exam { get; set; }
        public Nullable<bool> ILO_Exam { get; set; }
        public Nullable<bool> India_Exam { get; set; }
        public Nullable<int> fee { get; set; }
        public Nullable<System.DateTime> Createdate { get; set; }
        public Nullable<int> IsILOCountryPrice { get; set; }
        public Nullable<decimal> ILO_ME { get; set; }
        public Nullable<decimal> ILO_Africa { get; set; }
        public Nullable<decimal> ILO_Asia { get; set; }
        public Nullable<decimal> australia_ILO_Fee { get; set; }
        public Nullable<decimal> UK_ILO_Fee { get; set; }
        public string CountryType { get; set; }
        public Nullable<int> IsAuthorized { get; set; }
        public Nullable<int> IsAuthorizedDubai { get; set; }
        public Nullable<decimal> Australia_Fee { get; set; }
    }

    public class AutoFAQExamModel
    {
        public string Code { get; set; }
        public int ExamId { get; set; }
        public string EName { get; set; }


    }
    public class AutoFAQTechModel
    {
        public string TECHNAME { get; set; }
        public int TECHID { get; set; }
        public string TechnologyUrl { get; set; }


    }
    public class AutoFAQBeforeAfterModel
    {
        public int BeforeId { get; set; }
        public string BeforeName { get; set; }
        public int AfterId { get; set; }
        public string AfterName { get; set; }
        public string AfterCourseURL { get; set; }
        public string BeforeCourseURL { get; set; }
        public string Infographic { get; set; }
        public string MobInfographic { get; set; }

    }
    public class AutoFAQExamCostModel
    {
        public int ExamID { get; set; }
        public int? CurrIDForCost { get; set; }
        public int? CurrIDForMRP { get; set; }
        public decimal? Cost { get; set; }
        public decimal? MRP { get; set; }

    }


    public class QubitsQuestionModel
    {
        public int QuesId { get; set; }
        public int? QuesCourseId { get; set; }
        public string Question { get; set; }
        public string Ans1 { get; set; }
        public int? Tag1 { get; set; }
        public string Ans2 { get; set; }
        public int? Tag2 { get; set; }
        public string Ans3 { get; set; }
        public int? Tag3 { get; set; }
        public string Ans4 { get; set; }
        public int? Tag4 { get; set; }
        public string Ans5 { get; set; }
        public int? Tag5 { get; set; }
        public string Image { get; set; }
        public int? ScenarioId { get; set; }
        public bool? Incorrect { get; set; }
        public bool? Checked { get; set; }


    }

    public class QubitsQMModel
    {
        public string Ans { get; set; }
        public int? Tag { get; set; }
    }

    public class ClientFeedbackModel
    {
        public string FeedBack { get; set; }

    }

    public class GetBankId_Result
    {
        public string BankName { get; set; }
        public int BankId { get; set; }
    }
}