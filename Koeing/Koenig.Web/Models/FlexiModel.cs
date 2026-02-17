using Koenig.Data;
using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Objects;
using System.Linq;
using System.Web;

namespace Koenig.Web.Models
{
    //public class FlexiModel
    //{
    //    public FlexiDetail_Result FlexiDetail { get; set; }
    //}

    public partial class FlexiModel
    {
        public int CouserId { get; set; }
        public int VendorId { get; set; }
        public string CourseName { get; set; }
        public List<CourseModuleListModel> CourseModuleList { get; set; }
        public RecordingDetails RecordingDetails { get; set; }
        public EmapDetails EmapDetail { get; set; }
        public List<EmapSkills>   EmapSkill { get; set; }
        public List<EmapCertifications>  EmapCertification { get; set; }
        public int? Assignment_ID_For_Video { get; set; }
        public string VideoDuration { get; set; }
        public string AssignmentModule { get; set; }
        public int Cost { get; set; }
        public string Country { get; set; }
        public string Currency { get; set; }
        public int FlexiCost { get; set; }
        public int RemotLabCost { get; set; }
        public bool IsFreelancer { get; set; }
        public string FlexiSampleUrl { get; set; }
        public int TotalQuestions { get; set; }
        public int StDuration { get; set; }
        public int CostInUSD { get; set; }
        public int RemotLabCostUSD { get; set; }
        public string VName { get; set; }
        public string CCode { get; set; }
        public int DCId { get; set; }
        public int CWId { get; set; }
        public int QubitsPaperSet { get; set; }
        public int CWLeadTimeToBook { get; set; }
        public int DCLeadTimeToBook { get; set; }
        public string UploadFilePath { get; set; }
        public string NewUploadFilePath { get; set; }
        public bool is_flexi_Avail_upcomming { get; set; }
        public DateTime? Future_assignment_LastDate { get; set; }
        public string LogoPath { get; set; }
        public int GHLCount { get; set; }

    }
    public partial class RecordingDetails
    {
        public int AssignmentId { get; set; }
        public DateTime EntryDateTime { get; set; }
        public DateTime AssignmentDate { get; set; }
        public string Link { get; set; }
    }
    public partial class EmapDetails
    {
        public string PhotoPath1 { get; set; }
        public string Name { get; set; }
        public int Path { get; set; }
    }
    public partial class EmapSkills
    {
        public string CName { get; set; }
        public string VName { get; set; }
        public int  NoofSkills { get; set; }
    }
    public partial class EmapCertifications
    {
        public string Certification { get; set; }
        public int Id { get; set; }
        public string Name { get; set; }
        public string CertificationName { get; set; }
        public string LogoPath { get; set; }
        public int Pos { get; set; }
    }
    public class EmapDetails_Result
    {
        public string EmpDetail { get; set; }
        public string Certification { get; set; }
        public string Skill { get; set; }
    }
}