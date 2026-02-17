using Koenig.Dal;
using Koenig.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace Koenig.Web.Models
{
    public class AutoResumeModel
    {
        public EmployeeModel EmployeeDetaill { get; set; }
        public EmployeeSummaryExperienceModel SummaryExperience { get; set; }
        public List<EmployeeCertificationModel> EmployeeLogoList { get; set; }
        public List<EmployeeCertificationModel> EmployeeCertificationList { get; set; }
        public List<TrainingDeliveredModel> TrainingDelivered { get; set; }
        public List<SkillsModel> Skills { get; set; }
        public List<CorporatesClientsModel> CorporatesClients { get; set; }
        public List<StudentFeedbackModel> StudentFeedback { get; set; }
    }

    public class EmployeeModel
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string PhotoPath1 { get; set; }
        public int path { get; set; }
    }
    public class EmployeeSummaryExperienceModel
    {
        public string autoSummary { get; set; }
        public string Years { get; set; }
        public string Months { get; set; }
        public string AcadQualification { get; set; }
        public string auroPreExperience { get; set; }
        public string Path { get; set; }
    }
    public class EmployeeCertificationModel
    {
        public int? Certification { get; set; }
        public int id { get; set; }
        public string name { get; set; }
        public int? empcode { get; set; }
        public int? modifiedby { get; set; }
        public DateTime? modifiedDate { get; set; }
        public int? isActive { get; set; }
        public int? isApproved { get; set; }
        public int? RANKING { get; set; }
        public string certificationName { get; set; }
        public int vendorId { get; set; }
        public string logoPath { get; set; }
        public string TrainerCertificateUrl { get; set; }
    }
    public class TrainingDeliveredModel
    {
        public string CustomerName { get; set; }
        public string CourseName { get; set; }
        public string CountryName { get; set; }
        public string Monthyear { get; set; }
    }
    public class SkillsModel
    {
        public string CName { get; set; }
        public string VName { get; set; }
    }
    public class CorporatesClientsModel
    {
        public string URL { get; set; }
        public int CCEID { get; set; }
        public string FullURL { get; set; }

    }
    public class StudentFeedbackModel
    {
        public string StudentName { get; set; }
        public string CountryName { get; set; }
        public string TextAnswer { get; set; }
        public DateTime? CourseSDate { get; set; }

    }

    public class venodrModel
    {
        public int COUNTMAX { get; set; }
        public int vendorid { get; set; }


    }

    public class CourseCerModel
    {
        public string Formated_fee { get; set; }
        public string Online_fee { get; set; }


    }

    public class clsEntityModel
    {
        public (int? VendorId, int? TechId) GetVendorTech(int Cid)
        {
            using (var db = new CourseMasterDBEntities())
            {
                var VendorId = db.MST_Course.Where(x => x.CId == Cid).Select(x => x.VendorId).AsQueryable().FirstOrDefault();

                var TechId = db.PCTables.Where(x => x.ChildTechID == Cid && x.TypeC == "Course").Select(x => x.ParentTechID).AsQueryable().FirstOrDefault();

                return (VendorId, TechId);
            }
        }


        public (string CourseName, string CourseURL) GetNewCourseVersion(int Cid)
        {
            using (var db = new CourseMasterDBEntities())
            {

                string CourseName = string.Empty;
                string CourseURL = string.Empty;

                var _Course = db.MST_Course.Where(x => x.OldCId == Cid && x.IsDiscontinued==false && x.IsDuplicate==false && x.IsActive==true && x.CourseStatus== "Standard").Select(x => new { x.CName, x.CourseURL }).AsQueryable().FirstOrDefault();
                if (_Course != null)
                {
                    CourseName = _Course.CName;
                    CourseURL = _Course.CourseURL;
                }
                return (CourseName, CourseURL);
            }
        }

        public CourseCerModel GetCourseCerFee(int Cid, int type, string Country)
        {
            using (var db = new KoeingEntities())
            {

                CourseCerModel courseCer = new CourseCerModel();
                SqlParameter[] parameters0 ={
                new SqlParameter("@Id", SqlDbType.Int) { Value = Cid },
                new SqlParameter("@type", SqlDbType.Int) { Value = 2},
                new SqlParameter("@type2", SqlDbType.Int) { Value = type },
                 new SqlParameter("@country", SqlDbType.VarChar) { Value = Country }
                };
                courseCer = db.Database.SqlQuery<CourseCerModel>("Exec ProcGetCourseCerFee @Id, @type,@type2, @country", parameters0.ToArray()).FirstOrDefault();

                return courseCer;
            }
        }
        public List<AutoFAQExamModel> GetAutoFAQExam(int Cid)
        {
            using (var db = new KoeingEntities())
            {

                List<AutoFAQExamModel> courseExam = new List<AutoFAQExamModel>();
                SqlParameter[] parameters0 ={
                new SqlParameter("@CId", SqlDbType.Int) { Value = Cid }
                };
                courseExam = db.Database.SqlQuery<AutoFAQExamModel>("Exec GetExamByCourse_FAQ @CId", parameters0.ToArray()).ToList();

                return courseExam;
            }
        }

        public List<AutoFAQTechModel> AutoFAQTech(int Cid)
        {
            using (var db = new CourseMasterDBEntities())
            {
                var res = (from p1 in db.PCTables
                           join t1 in db.MST_TECHNOLOGY
                               on p1.ParentTechID equals t1.TECHID
                           join c1 in db.MST_CATEGOTY_LIST on t1.TECHID equals c1.TechId
                           where p1.IsActive == 1 && t1.ISACTIVE==true && p1.ChildTechID == Cid && p1.TypeC == "Course"
                           select new AutoFAQTechModel
                           {
                               TECHNAME = t1.TECHNAME,
                               TECHID = t1.TECHID,
                               TechnologyUrl = c1.CUrl
                           }).AsQueryable();

                return res.ToList();
            }
        }

        public List<AutoFAQBeforeAfterModel> GetBeforAfterFAQ(int Cid)
        {
            using (var db = new KoeingEntities())
            {

                List<AutoFAQBeforeAfterModel> courseFQA = new List<AutoFAQBeforeAfterModel>();
                SqlParameter[] parameters0 ={
                new SqlParameter("@CId", SqlDbType.Int) { Value = Cid }
                };
                courseFQA = db.Database.SqlQuery<AutoFAQBeforeAfterModel>("Exec ProGetBeforAfterFAQ @CId", parameters0.ToArray()).ToList();

                return courseFQA;
            }
        }

        public List<AutoFAQExamCostModel> GetExamCost(string CountryName, int ExamId)
        {
            using (var db = new KoeingEntities())
            {

                var res = (from lnkc in db.LnkExamCountries
                           join c in db.MST_COUNTRY
                               on lnkc.CountryID equals c.CountryId
                           where c.CountryName == CountryName && lnkc.ExamID == ExamId
                           select new AutoFAQExamCostModel
                           {
                               Cost = lnkc.Cost,
                               ExamID = lnkc.ExamID,
                               CurrIDForCost = lnkc.CurrIDForCost,
                               MRP = lnkc.MRP,
                               CurrIDForMRP = lnkc.CurrIDForMRP
                           }).AsQueryable().ToList();

                return res;
            }
        }

        public string GetCURRENCYSymbol(string CountryName)
        {
            using (var db = new KoeingEntities())
            {

                var res = (from lnkc in db.MST_COUNTRY
                           join c in db.MST_CURRENCY
                               on lnkc.currencyid_for_website equals c.CurrencyCode
                           where lnkc.CountryName == CountryName
                           select new
                           {
                               c.csymbol
                           }).AsQueryable().FirstOrDefault();

                return res == null ? "" : res.csymbol;
            }
        }
        public CourseDetailViewModel GetVName(int Cid)
        {
            using (var db = new CourseMasterDBEntities())
            {

                var res = (from c in db.MST_Course
                           join v in db.MST_VENDOR
                               on c.VendorId equals v.VId
                           where c.CId == Cid
                           select new CourseDetailViewModel
                           {
                               VendorName = v.VName,
                               CourseCode = c.CCode
                           }).AsQueryable().FirstOrDefault();

                return res;
            }
        }
    }
}

