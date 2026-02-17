using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Koenig.AppService.Dto
{
    public class MST_Course
    {
        public int CId { get; set; }
        public string CName { get; set; }
        public string CCode { get; set; }
        public string MenuName { get; set; }
        public string PSName { get; set; }
        public string Summary { get; set; }
        public Nullable<int> PreCourse_O { get; set; }
        public Nullable<int> PostCourse_O { get; set; }
        public string LabReqOnsite_O { get; set; }
        public string LabReqLocal_O { get; set; }
        public Nullable<decimal> BookCost { get; set; }
        public Nullable<int> CorderNew { get; set; }
        public Nullable<int> OldCId { get; set; }
        public Nullable<int> TechId { get; set; }
        public Nullable<int> StDuration { get; set; }
        public Nullable<int> Duration1 { get; set; }
        public Nullable<int> Duration2 { get; set; }
        public Nullable<int> OldRT { get; set; }
        public Nullable<int> OldFT { get; set; }
        public Nullable<int> OldSFT { get; set; }
        public Nullable<int> TotalStDuration { get; set; }
        public Nullable<int> TotalDuration1 { get; set; }
        public Nullable<int> TotalDuration2 { get; set; }
        public Nullable<int> TotalOldRT { get; set; }
        public Nullable<int> TotalOldFT { get; set; }
        public Nullable<int> TotalOldSFT { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public string ModifiedOn { get; set; }
        public Nullable<int> OldCourseId { get; set; }
        public Nullable<int> OldParentId { get; set; }
        public string OldCourseLogo { get; set; }
        public string OldOverview { get; set; }
        public string OldExam { get; set; }
        public string CourseURL { get; set; }
        public string OldPrerequisites { get; set; }
        public Nullable<bool> Status { get; set; }
        public string MetaTitle { get; set; }
        public string MetaKeyword { get; set; }
        public string MetaDescription { get; set; }
        public string Type { get; set; }
        public string OldDescription { get; set; }
        public Nullable<int> Final { get; set; }
        public Nullable<bool> careerEnable { get; set; }
        public Nullable<int> CourseOrder { get; set; }
        public Nullable<decimal> Cost1 { get; set; }
        public Nullable<decimal> Cost2 { get; set; }
        public Nullable<decimal> Cost3 { get; set; }
        public Nullable<decimal> MiscCost { get; set; }
        public Nullable<decimal> IntDCCost { get; set; }
        public Nullable<decimal> ExtDCCost { get; set; }
        public Nullable<decimal> FCRCost { get; set; }
        public Nullable<decimal> FCRDOMCost { get; set; }
        public Nullable<decimal> TODCostIndia { get; set; }
        public Nullable<decimal> TODCostEMEA { get; set; }
        public Nullable<decimal> PSPrice { get; set; }
        public Nullable<bool> PSExam { get; set; }
        public Nullable<decimal> AddPDTrnCostGT { get; set; }
        public Nullable<decimal> AddPDTrnCostST { get; set; }
        public Nullable<decimal> DubaiCost { get; set; }
        public Nullable<decimal> PSDeduction { get; set; }
        public string UploadFileDesc { get; set; }
        public string UploadFilePath { get; set; }
        public string CourseStatus { get; set; }
        public Nullable<decimal> Frequency { get; set; }
        public Nullable<int> KoenigTrainers { get; set; }
        public Nullable<short> Courseware_Type1 { get; set; }
        public Nullable<short> Courseware_Type2 { get; set; }
        public Nullable<short> Courseware_Type3 { get; set; }
        public Nullable<int> DC_Cost1 { get; set; }
        public Nullable<int> DC_Cost2 { get; set; }
        public Nullable<int> DC_Cost3 { get; set; }
        public Nullable<short> DC_Type1 { get; set; }
        public Nullable<short> DC_Type2 { get; set; }
        public Nullable<short> DC_Type3 { get; set; }
        public Nullable<short> MachineConfigId { get; set; }
        public Nullable<short> VMachineConfigId { get; set; }
        public string CourseIntro { get; set; }
        public string CouseAudience { get; set; }
        public string CourseContent { get; set; }
        public string CoursePreRequisites { get; set; }
        public Nullable<bool> IsFreelancer { get; set; }
        public Nullable<bool> NoIndex { get; set; }
        public Nullable<int> VendorId { get; set; }
        public Nullable<byte> Priority { get; set; }
        public Nullable<short> CLevel { get; set; }
        public Nullable<int> RAM { get; set; }
        public Nullable<int> TotHardDiskMemory { get; set; }
        public Nullable<bool> IsDuplicate { get; set; }
        public Nullable<bool> IsDiscontinued { get; set; }
        public Nullable<int> BlogURL { get; set; }
        public string edxURL { get; set; }
        public Nullable<decimal> DurInHrs { get; set; }
        public string FileUrl { get; set; }
        public string pptUrl { get; set; }
        public string VideoUrl { get; set; }
        public Nullable<System.DateTime> FileupdationDate { get; set; }
        public Nullable<int> Fileupdationby { get; set; }
        public Nullable<int> ExamId { get; set; }
        public Nullable<int> courseid_d { get; set; }
        public string ServiceTemplate { get; set; }
        public Nullable<bool> IsServiceTemplate { get; set; }
        public Nullable<bool> IsAutoDateUpdatable { get; set; }
        public Nullable<bool> IsAutoFeeUpdatable { get; set; }
        public Nullable<System.DateTime> AvailabilityFrom { get; set; }
        public Nullable<short> TemplateType { get; set; }
        public Nullable<bool> IsDC { get; set; }
        public Nullable<System.DateTime> LastCltCreationDt { get; set; }
        public string EvangelistName { get; set; }
    }
}
