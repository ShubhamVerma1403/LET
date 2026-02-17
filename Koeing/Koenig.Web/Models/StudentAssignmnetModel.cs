using DocumentFormat.OpenXml.EMMA;
using DocumentFormat.OpenXml.Spreadsheet;
using Org.BouncyCastle.Bcpg.OpenPgp;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Web;
using System.Web.Mvc;

namespace Koenig.Web.Models
{
    public class StudentModel
    {
        public StudentAssignmentModel StudentAssignment { get; set; }
        public List<StudentAssignmentModel> StudentAssignmentList { get; set; }
        public List<StudentAssignmentModel> AllAssignmentList { get; set; }
        public List<SuggestedCourses> SuggestedCourses { get; set; }
        public List<string> FlexiKeywordList { get; set; }
        public string StudentDetial { get; set; }
        public string Map { get; set; }
        public DataTable _dataTable { get; set; }
        public bool IsTCScid { get; set; } = false;
        public int scType { get; set; }
        public int RecordingType { get; set; }
        public int IsDVT { get; set; }
        public bool IsLOD { get; set; }
        public string LifeTime_correct_Answer { get; set; }
        public string TeamsChatSummary { get; set; }
        public List<modules> module { get; set; }
        public string suggestedCourse { get; set; }
        public PersonalizeModel PersonalizeModel { get; set; }
        public string error { get; set; }
        public string VendorName { get; set; }
        public string VendorLogo { get; set; }
        public int vendorId { get; set; }
        public List<string> coursecontent { get; set; }
        public List<LabAccessDetail> LabAccessDetails { get; set; }
        public List<VoucherProcess> voucherProcess { get; set; }
        public List<ExamOnlySCs> examonlyscs { get; set; }
        public List<RedeemProcess> redeemProcess { get; set; }
        public string preRequisiteLink { get; set; }
        public List<VMStatus> getVmStatus { get; set; }
        public List<QmsDetail> courseQuestion { get; set; }
        public List<QmsDetail> PreparatoryDocuments { get; set; }
        public List<quibitDetail> qubitPrePostTest { get; set; }
        public List<QubitsLive> QubitsLiveTestDetail { get; set; }
        public List<ExamPassDetail> examPassList { get; set; }
        public bool IsCertificate { get; set; }
        public List<QubitScore> QuibitTestDetail { get; set; }
        public List<ILORecordingModel> ILORecordingList { get; set; }
        public string TrainerType { get; set; }
        public bool IsEnquiryLogin { get; set; }
        public int ClientId { get; set; }
        public string ClientEmail { get; set; }
        public List<StudentEnq> enquiry { get; set; }
        public List<SelectListItem> ListCity { get; set; }
        public List<SelectListItem> ListCountry { get; set; }
        public int CityId { get; set; }
        public int CountryID { get; set; }
        public int UserType { get; set; }     // 1-student , 2-enquiry , 3-TC
        public bool IsMergedBatch { get; set; }
        public bool IsGroupBatch { get; set; }
        public bool IsZoomPreference { get; set; }
        public List<CourseMO> courseMOList { get; set; }
        public int paxCount { get; set; }
        public int ILT_RoomNo { get; set; }
        public bool IsQubitsAvailable { get; set; } = false;
        public string courseUrl { get; set; }
        public int IsTeamsLink { get; set; }
        public string PreRequisiteTrainingLink { get; set; }
        public List<quibitFAQDetail> qubitFAQ { get; set; }
        public List<QubitsFAQResult> QubitsFAQResult { get; set; }
        public List<quibitFAQByClientDetail> qubitFAQByClient { get; set; }
        public int CW_Type { get; set; }
        public List<quibitDetailFlexi> qubitFlexiDailyTest { get; set; }
        public int no_of_days { get; set; }
        public string TrainingCompletion { get; set; }
        public string beforeCourseName { get; set; }
        public string beforeCourseUrl { get; set; }
        public int IsLabAvailable { get; set; }
        public int ModuleCompleted { get; set; }  // module studied as per day
        public decimal QubitScore { get; set; }
        public decimal QubitCorrectQuestions { get; set; }
        public decimal QubitLiveScore { get; set; }
        public decimal module_percentage { get; set; } = 0;
        public decimal StdAttendance { get; set; }
        public string stdAttendanceHtml { get; set; }
        public string stdQubitSummaryHtml { get; set; }
        public List<studentFeedbackModel> AllStdFeedback { get; set; }
        public List<studentFeedbackModel> AllStd { get; set; }
        public FilterTC sectionFilter { get; set; }
        public DateTime clientTimeZone { get; set; }
        public int DC_Type { get; set; }
        public DateTime? CWValidity { get; set; }
        public int ShowLabSection { get; set; }
        public int StudentLoginType { get; set; }
        public int searchKey { get; set; }
        public string abbre { get; set; }  //used to diplay Timezone abbreviation like IST etc.
        public int pax { get; set; }
        public List<StudentVoucher> StdVoucher { get; set; }
        public bool IsExam { get; set; }
        public string TemplateId { get; set; }
        public string QTemplateId { get; set; }  //Qubits template id
        public StudentVoucherInput VInput { get; set; }
        public List<StudentWebinar> studentwebinar { get; set; }
        public List<StudentWebinar> OngoingWebinarList { get; set; }
        public List<ReportWeeklyTC> reportWeeklyTC { get; set; }
        public List<DayWiseTotalPaxCount> reportDayWisePaxCount { get; set; }
        public DateTime scDate { get; set; }

        public DateTime? AnnualFlexiCourseStartDate { get; set; }
        public List<ILTDetail> iltDetail { get; set; }
        public string CourseDownloadContentUrl { get; set; }
        public string dcType { get; set; }
        public string LabGuide { get; set; }
        public string LabGuideName { get; set; }
        public string clientCountry { get; set; }
        public List<StudentBTB> studentBTB { get; set; }
        public bool IsLabDetailAvailable { get; set; }
        public int IsLabExtended { get; set; }
        public string EnrollmentLink { get; set; }
        public bool IsAdditionalTrainer { get; set; } = false;
        public bool IsTeachingAssistant { get; set; } = false;
        public string IsVendorCalledName { get; set; } = "";
        public string ClientVendorId { get; set; } = "";
        public string VendorCalledName { get; set; } = "";
        public string clientPhone { get; set; } = "";
        public DateTime CourseStartDateTimeZone { get; set; } // Card table Date For 24,25 (Qubits) mode
        public bool IsInstantFlexiAvailable { get; set; }
        public List<StudentQubitsRecord> studentQubitsRecord { get; set; }
        public string IsPrePostFlag { get; set; }
        public List<TC_StudentAttendanceDetail> tcStudentAttDetail { get; set; }
        public TC_MSAttendance TC_MSAttendance { get; set; }
        public List<TC_RecordingList> tcRecordingList { get; set; }
        public List<TC_ClientRecordingStatus> tcClientRecordingStatus { get; set; }
        public List<TC_StudentPreReqRevisionDetail> TCStudentPreReqRevisionDetail { get; set; }
        public int CoursewareIssuedCount { get; set; }
        public bool IsCourseware { get; set; }
        public List<AttendanceDateWiseCount> daywiseAttendance { get; set; }
        public List<TC_VoucherDetail> tc_VoucherDetail { get; set; }
        public List<eedsInfo> eeds_info { get; set; }
        public DateTime labValidTillDate { get; set; }
        public ChartMasterModel chartList { get; set; }
        public string pieChartData { get; set; }
        public List<WebinarDetailModel> WebinarDetail { get; set; }
        public List<ChapterWiseVideoUrl> chapterWiseQubitsVideo { get; set; }    
        public VideoPlayerModel videoplayerModel { get; set; }
        public List<SelectListItem> EnquiredCourses { get; set; }
        public string EnquiredId { get; set; }
        public string CertificateFAQs { get; set; }
        public string CourseWareContent { get; set; }
        public string CourseWareHeader { get; set; }
        public string LETVideoURL { get; set; }
        public List<LetVideoDetails> LetVideoDetails { get; set; }
        public List<TrainingPictures> TrainingPictures { get; set; }
        public int Location { get; set; }
        public GetQubitsScoreDetails GetScoreDetails { get; set; }
        public bool IsAwsOfficial { get; set; }
        public bool IsCompanyShow { get; set; }
        public string ProfilePath { get; set; }
        public string CompanyName { get; set; }
        public string Designation { get; set; }
        public string SecondaryEmail { get; set; }
        public bool IsSecondTimeLogin { get; set; }
        public bool IsFirstTimeLogin { get; set; }
        public List<SelectListItem> AssistantList { get; set; }

        public bool IsMSTC { get; set; }

        public CourseRecordingsVm courseRecordingsViewModel { get; set; }

    }
    public class CourseSummaryDto
    {
        // Course Level
        public int TotalCourseVideos { get; set; }
        public int TotalAvailableCourseVideos { get; set; }
        public int TotalCompletedCourseVideos { get; set; }
        public int TotalCourseVideoDuration { get; set; }
        public int TotalCourseWatchedDuration { get; set; }
        public int TotalModules { get; set; }
        public int CompletedModules { get; set; }

        // Module Level
        public int CurrentModuleID { get; set; }
        public int CurrentModuleTotalVideos { get; set; }
        public int CurrentModuleCompletedVideos { get; set; }
        public int CurrentModuleVideoDuration { get; set; }
        public int CurrentModuleWatchedDuration { get; set; }
        public bool IsCurrentModuleCompleted { get; set; }

        // Video Level
        public int CurrentVideoID { get; set; }
        public int CurrentVideoDuration { get; set; }
        public int CurrentVideoWatchedDuration { get; set; }
        public int CurrentVideoLastPosition { get; set; }
        public bool IsCurrentVideoCompleted { get; set; }

    }
    public class CourseRecordingsVm
    {
        public int CourseID { get; set; }

        public int TotalVideoCount { get; set; }
        public int TotalDuration { get; set; }
        public bool IsRecordingAvailable { get; set; }
        public List<RecordingDto> CourseLevelVideos { get; set; } = new List<RecordingDto>();
        public List<ModuleVm> Modules { get; set; } = new List<ModuleVm>();

    }
    public class TopicVm
    {
        public int? TopicID { get; set; }
        public string TopicName { get; set; }    // optional
        public List<RecordingDto> Videos { get; set; } = new List<RecordingDto>();
        public RecordingDto Recording { get; set; }
    }

    public class ModuleVm
    {
        public int? ModuleID { get; set; }
        public string ModuleName { get; set; }   // optional
        public int ModuleCompletedCount { get; set; }
        public int VideoCount { get; set; }
        public int TotalDuration { get; set; }

        public bool IsModuleCompleted { get; set; }
        public List<RecordingDto> Videos { get; set; } = new List<RecordingDto>(); // module-level videos (TopicID null)
        public List<TopicVm> Topics { get; set; } = new List<TopicVm>();
        public List<quibitDetail> Qubits { get; set; } = new List<quibitDetail>();
    }

    public class RecordingDto
    {
        public int ID { get; set; }
        public int AssignmentID { get; set; }
        public int CourseID { get; set; }
        public int? ModuleID { get; set; }
        public string ModuleName { get; set; }
        public int? TopicID { get; set; }
        public string TopicName { get; set; }
        public string VideoPath { get; set; }
        public string RecordingName { get; set; }
        public int TotalDuration { get; set; }
        public bool isVideo { get; set; }
        public bool IsVideoCompleted { get; set; }
        public int WatchDuration { get; set; }
        public string URL { get; set; }
        public int LastClosedPosition { get; set; }
    }

    public class SuggestedCourses
    {
        public string URL { get; set; }
        public string CourseName { get; set; }
    }

    public class LetVideoDetails
    {
        public int ModeId { get; set; }
        public int Id { get; set; }
        public string YoutubeUrl { get; set; }
        public string EmbeddedUrl { get; set; }
    }

    public class DayWiseTotalPaxCount
    {
        public string Day { get; set; }
        public DateTime DateOfAssignment { get; set; }
        public int TotalPax { get; set; } = 0;
    }

    public class ReportWeeklyTC
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int AssignmentId { get; set; }
        public string VName { get; set; }
        public string CName { get; set; }
        public int total_pax { get; set; }
        public string PartnerName { get; set; }
        public string SPOC_Name { get; set; }
        public int SCID { get; set; }
        public string CourseCode { get; set; }
        public string CourseTitle { get; set; }
    }


    public class GTRList
    {
        public DateTime? stDate { get; set; }
        public DateTime? enDate { get; set; }
        public string CName { get; set; }
        public string stTime { get; set; }
        public string enTime { get; set; }
        public string timezone { get; set; }
        public string totalHour { get; set; }
        public int courseId { get; set; }
    }

    public class ILTDetail
    {
        public AccomodationDetail accomodationDetail { get; set; }
        public GoogleMapDetail googleMapDetail { get; set; }
        public string FCR_Doc_Link { get; set; }
        public FlightDetail flightDetail { get; set; }
        public List<CityPDFDetails> CityPDFs  { get; set; }
        public string CityPdf { get; set; }
        public VenueDetails VenueDetails { get; set; }
    }

    public class FlightDetail
    {
        public DateTime arrivalDate { get; set; }
        public DateTime departureDate { get; set; }
        public DateTime arrivalTime { get; set; }
        public DateTime departureTime { get; set; }
    }

    public class AccomodationDetail
    {
        public int clientId { get; set; }
        public int assignmentId { get; set; }
        public string roomNumber { get; set; }
        public string accomodationName { get; set; }
        public DateTime dt { get; set; }

        public string MapAddress { get; set; }
        public string FilePath { get; set; }
        public string location { get; set; }
    }
     public class VenueDetails
    {
        public string ClientId { get; set; }
        public string AssignmentId { get; set; }
        public string Room { get; set; }
        public string VenueName { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public string MapAddress { get; set; }
        public string VenueAddress { get; set; }
        public string CityName { get; set; }
        public string Remarks { get; set; }
    }

    public class GoogleMapDetail
    {
        public int labNo { get; set; }
        public int assignmentId { get; set; }
        public string trainingLocation { get; set; }
        public string googleMapAddress { get; set; }
        public string pdf { get; set; }
        public string buildingName { get; set; }
        public string urlLocationWise { get; set; }
        public int? Country { get; set; }
        public string TransportationDetails { get; set; }
    }


    public class DCType
    {
        public string DCId { get; set; }
        public string DC_Type { get; set; }
        public string Official { get; set; }
    }

    public class CityPDFDetails
    {
        public int Id { get; set; }
        public string AirportTransfers { get; set; }
        public string CheckInProcess { get; set; }
        public string AccommodationDetails { get; set; }
        public string Meals { get; set; }
        public string LaptopRequirement { get; set; }
        public string SimCard { get; set; }
        public string TravelToCentre { get; set; }
        public string SystemRequirement { get; set; }
        public string CenterManager { get; set; }
        public string Parking { get; set; }
        public string City { get; set; }
        public string Ratings { get; set; }
        public string AirportToHotel { get; set; }
        public string Trainingcenter { get; set; }
        public string SpecialDisconuts { get; set; }
        public string ComplimentaryShuttleService { get; set; }
    }





    public class StudentVoucherInput
    {
        public int SCID { get; set; }
        public string EName { get; set; }
        public bool IsExam { get; set; }
        public string ExamId { get; set; }
        public string Code { get; set; }
        public int VendorId { get; set; }
        public string Voucher_Series { get; set; }
        public bool IsAllocatedViaTCA { get; set; }
    }

    public class StudentVoucher
    {
        public string VNo { get; set; }
        public string VNo_Enc { get; set; }
        public string VSeries { get; set; }
        public DateTime ExpDt { get; set; }
        public string Email { get; set; }
        public string Name { get; set; }
        public int SCId { get; set; }
        public int Vendor_Id { get; set; }
        public bool IsAllocatedViaTCA { get; set; }
    }




    public class FilterTC
    {
        public bool DisplayFeedback { get; set; }
        public bool DisplayQubits { get; set; }
        public bool DisplayRecording { get; set; }
        public bool DisplayValuedClient { get; set; }
    }

    public class studentFeedbackModel
    {
        public string TextAnswer { get; set; }
        public string StdName { get; set; }
        public string TCEmail { get; set; }
        public int clientid { get; set; }
        public DateTime FeedbackDate { get; set; }
        public int? FeedbackNumber { get; set; }
        public string CompanyName { get; set; }
       
    }

    public class studentsQubitSummaryModel
    {
        public string TextAnswer { get; set; }
        public string StdName { get; set; }
        public string TCEmail { get; set; }

    }

    public class CourseMO
    {
        public string assignmentId { get; set; }
        public string Trainer { get; set; }
        public string Scid { get; set; }
        public string CCE { get; set; }
        public string duration { get; set; }
        public string mode { get; set; }   // ILT,ILO
        public string location { get; set; }
        public string totDate { get; set; }
        public string type { get; set; }
        public string CCENumber { get; set; }
        public string StHour { get; set; }
        public string EndHour { get; set; }

    }

    public class StudentEnq
    {
        public int StdId { get; set; }
        public string Name { get; set; }
        public int ID { get; set; }
        public string emailid { get; set; }
        public string countryid { get; set; }
        public string phone { get; set; }
        public string remarks { get; set; }
        public string VendorId { get; set; }
        public string VendorName { get; set; }
        public string VendorLogo { get; set; }
        public string TechId { get; set; }
        public string TechnologyName { get; set; }
        public string CName { get; set; }
        public string CCEID { get; set; }
        public string Country_ID { get; set; }
        public string CityID { get; set; }
        public string PageURL { get; set; }
        public Nullable<System.DateTime> EnquiryDate { get; set; }
        public string CoursePreRequisites { get; set; }
        public string SecondaryEmailId { get; set; }
        public string CourseUrl { get; set; }
        public string VendorUrl { get; set; }
        public string CourseDownloadContentUrl { get; set; }
        public string courseId { get; set; }
        public string infographic { get; set; }
        public string CCEName { get; set; }
        public string CCEPhone { get; set; }
        public string CCEWPNumber { get; set; }
        public string CCEEmail { get; set; }
        public string courseUrl { get; set; }
        public bool Course_IsILORecording { get; set; }
        public string Currency { get; set; }
        public int IsFreelancerCourse { get; set; }
        public decimal FlexiCost { get; set; }
        public string FlexiCurrency { get; set; }
        public bool IsQubitsAvailable { get; set; }
        public string ExamFee { get; set; }
        public string ExamFeeCurrency { get; set; }
        public string ExamCode { get; set; }
        public SimilarCourseModel similarCourseModel { get; set; }

        public int QubitsPaperSet { get; set; }
        public int CourseDuration { get; set; }
        public string ExamIncluded { get; set; }
        public string FlexiSampleUrl { get; set; }
        public string TelCode { get; set; } = "";
        public string TelNo { get; set; } = "";
        public Nullable<int> FormType { get; set; }
        public List<modules> Modules { get; set; }
        public string ManagerEmail { get; set; }
    }

    public class StudentWebinar
    {
        public int WebinarID { get; set; }
        public int TechnologyID { get; set; }
        public DateTime DATE { get; set; }
        public string TIME { get; set; }
        public string TimeZone { get; set; }
        public int TrainerID { get; set; }
        public string TrainerName { get; set; }
        public int CreatedBy { get; set; }
        public string WebinarUrl { get; set; }
        public string Topic { get; set; }
        public int CourseId { get; set; }
        public string WebsiteHtml { get; set; }
        public int Vid { get; set; }
        public string VName { get; set; }
        public string VURL { get; set; }
        public string VLogo { get; set; }
        public string Duration { get; set; }
        public string DateOfClicking { get; set; }
        public int CCEID { get; set; }
        public string CCEName { get; set; }
        public string CCEEmail { get; set; }
        public int Attendance { get; set; }
        public string CceContactNumber { get; set; }
        public string recLink { get; set; }

        public string DMOCCode { get; set; }
        public string ExpiryForCode { get; set; }
        public string AchievementURL { get; set; }
        public string Microsoft_Courseware_URL { get; set; }
        public string Course_learn_Num { get; set; }
        public string StudentFeedbackURL { get; set; }
        public int FeedbackId { get; set; }
        public string WebinarHandbookURL { get; set; }
        public string WebinarHandbookName { get; set; }
        public List<RedeemProcess> redeemProcess { get; set; }
        public List<SuggestedCourses> SuggestedCourses { get; set; }
        public bool IsPaidWebinar { get; set; }
        public string Price { get; set; }
        public string PriceCurrency { get; set; }
        public bool IsPaymentDone { get; set; }
        public string WebinarCredlyBadge { get; set; }
    }

    public class StudentBTB
    {
        public string CourseName { get; set; }
        public int CourseId { get; set; }
        public string MeetingLink { get; set; }
        public string TrainerName { get; set; }
        public int TrainerId { get; set; }
        public string TrainerEmail { get; set; }
        public string TrainerPhoneNo { get; set; }
        public DateTime sessionDate { get; set; }
        public string timezone { get; set; }
        public DateTime AvailableTime { get; set; }
        public DateTime AvailableDate { get; set; }
        public int Id { get; set; }
    }


    public class EnqWebinarList
    {
        public List<EnqWebinar> enqWebinar { get; set; }
    }
    public class EnqWebinar
    {
        public string WebinarUrl { get; set; }
        public string WebinarHtml { get; set; }
        public DateTime WebinarDate { get; set; }
        public string CName { get; set; }
        public string TimeZone { get; set; }
        public string TrainerName { get; set; }
        public string Topic { get; set; }
        public string Duration { get; set; }
    }

    public class WebinarTableModelNew
    {
        public int WebinarID { get; set; }
        public int? TrainerID { get; set; }
        public string KeyPoint { get; set; }
        public string WebinarUrl { get; set; }
        public int? CountryID { get; set; }
        public int? CityID { get; set; }
        public string WebsiteHtml { get; set; }
        public DateTime? Date { get; set; }
        public string CourseURL { get; set; }
        public string CName { get; set; }
        public string RecordedVideoLink { get; set; }
        public string Time { get; set; }
        public string TimeZone { get; set; }
        public string TrainerName { get; set; }
        public int EmpId { get; set; }
        public string Type { get; set; }
        public int CId { get; set; }
        public string Topic { get; set; }
        public decimal? Duration { get; set; }
        public int VendorId { get; set; }
    }

    public class WebinarTableListModelNew
    {
        public int WebinarID { get; set; }
        public int? TrainerID { get; set; }
        public string KeyPoint { get; set; }
        public string WebinarUrl { get; set; }
        public int? CountryID { get; set; }
        public int? CityID { get; set; }
        public string WebsiteHtml { get; set; }
        public DateTime? Date { get; set; }
        public string CourseURL { get; set; }
        public string CName { get; set; }
        public string RecordedVideoLink { get; set; }
        public string Time { get; set; }
        public string TimeZone { get; set; }
        public string TrainerName { get; set; }
        public int EmpId { get; set; }
        public string Type { get; set; }
        public int CId { get; set; }
        public string Topic { get; set; }
        public decimal? Duration { get; set; }
        public int VendorId { get; set; }
        public List<WebinarTableModelNew> WebinarTable { get; set; }
    }

    public class WebinarModelNew
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Name is required.")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Email is required.")]
        [DataType(DataType.EmailAddress, ErrorMessage = "E-mail is not valid.")]
        [RegularExpression(@"^([a-zA-Z0-9_\.\-])+\@(([a-zA-Z0-9\-])+\.)+([a-zA-Z0-9]{2,4})+$",
        ErrorMessage = "Please Enter Correct Email Address.")]
        public string Email { get; set; }
        [DataType(DataType.PhoneNumber)]
        [Required(ErrorMessage = "Phone Number is Required.")]
        [RegularExpression(@"^([0-9\(\)\/\+ \-\.]*)$", ErrorMessage = "Phone number must be a number.")]
        [MaxLength(20, ErrorMessage = "Phone number can not be greater than 15 characters.")]
        [MinLength(9, ErrorMessage = "Phone number can not be less than 9 characters.")]
        public string Phone { get; set; }
        [Required(ErrorMessage = "Select Country Name.")]
        public int CountryId { get; set; }
        [Required(ErrorMessage = "Select Country City.")]
        public int CityId { get; set; }
        public string CountryName { get; set; }
        public string City { get; set; }
        public SelectList ddlTimeZone { get; set; }
        public int ZoneId { get; set; }
        public string TimeZone { get; set; }
        public string Remark { get; set; }
        public string CertificationName { get; set; }
        public DateTime Date { get; set; }
        public int STId { get; set; }
    }


    public class EnqCourseMoList
    {
        public List<CourseMO> enqCourseMoList { get; set; }
    }

    public class EnqUpcomingAssignment
    {
        public DateTime cDate { get; set; }
        public string training { get; set; }
        public string duration { get; set; }
        public string startTime { get; set; }
        public string endTime { get; set; }
        public string TimeZone { get; set; }
    }

    public class EnqRelatedCourseList
    {
        public List<EnqRelatedCourse> enqRelatedCourse { get; set; }
    }

    public class ZoneAbb
    {
        public string zoneAbbreviation { get; set; }
    }

    public class coStudentDetailModel
    {
        public long StdId { get; set; }
        public int TrainerBatchId { get; set; }
        public string StudentName { get; set; }
        public string Email { get; set; }
        public string Country { get; set; }
        public int scType { get; set; }
    }

    public class EnqRelatedCourse
    {
        public string RelatedUrl { get; set; }
        public string RelatedCourseName { get; set; }
        public int StudentCount { get; set; }
    }


    public class VendorDetail
    {
        public string id { get; set; }   // vendor id
        public string txt { get; set; }  // vendor Name
    }

    public class courseDetail
    {
        public string id { get; set; }    // id
        public string txt { get; set; }   // txt
        public string url { get; set; }   // url
    }
    public class QubitScore
    {
        public string AssociatedAssignment { get; set; }
        public string TrainerId { get; set; }
        public string TrainerName { get; set; }
        public string OffEmailId { get; set; }
        public string clientid { get; set; }
        public string QuesCourseId { get; set; }
        public string enddate { get; set; }
        public int correctAnswer { get; set; }
        public int IncorrectAnswer { get; set; }
        public int totalQuestion { get; set; }
        public string stdName { get; set; }
        public string stdEmail { get; set; }
        public string iloMngr { get; set; }
        public string CName { get; set; }
        public int pendingQuestion { get; set; }
        public int correctPercentage { get; set; }
        public int InCorrectPercentage { get; set; }
        public int pendingPercentage { get; set; }
    }



    public class ExamPassDetail
    {
        public string Name { get; set; }
        public string TrainerBatchId { get; set; }
        public string client_id { get; set; }
        public string CName { get; set; }
        public string examid { get; set; }
        public string ExamCode { get; set; }
        public string ExamName { get; set; }
        public string CoursewareType { get; set; }
        public string UserName { get; set; }
        public string aliasName { get; set; }
        public string SCId { get; set; }
        public string confirmationDate { get; set; }
        public string Result { get; set; }
        public string CCEEmail { get; set; }
        public string CCELinkedIn { get; set; }
        public string StudentEmail { get; set; }
        public string StudentName { get; set; }
    }

    public class quibitFAQDetail
    {
        public string QuesCourseId { get; set; }
        public string Question { get; set; }
        public string Answer { get; set; }
        public int QuesId { get; set; }
        public int Id { get; set; }
        public int NoOfLikes { get; set; }
        public int NoOfDislikes { get; set; }
        public int NoOfShares { get; set; }
        public int Faq_QuesId { get; set; }


    }


    public class quibitFAQByClientDetail
    {
        public string QuesCourseId { get; set; }
        public string Question { get; set; }
        public string Answer { get; set; }
        public int QuesId { get; set; }
        public int Id { get; set; }
        public int NoOfLikes { get; set; }
        public int NoOfDislikes { get; set; }
        public int NoOfShares { get; set; }
        public int Faq_QuesId { get; set; }
        public string submittedByClient { get; set; }
    }



    public class quibitDetail
    {
        public string Email { get; set; }
        public string PaperType { get; set; }
        public string CId { get; set; }
        public string CName { get; set; }
        public string qDate { get; set; }
        public string paper_set { get; set; }
        public int correct { get; set; }
        public int incorrect { get; set; }
        public int notattempted { get; set; }
        public string t4h_client_id { get; set; }
        public string Name { get; set; }
        public string cordinator_id { get; set; }
        public string val { get; set; }
        public int Chapter_Id { get; set; }
        public int Sequence_No { get; set; }
        public string Chapter_Name { get; set; }
        public int IsTestGenerated { get; set; }
        public int per { get; set; }
        public DateTime cStartDate { get; set; }  // added for display of Pre test before assignment start date
        public int ActualTotalQuestion { get; set; }
        public int TotalQuestionInPaperSet { get; set; }
        public int TotalNoOfActiveQuestion { get; set; }
        public int TotalAttemptedQuestion { get; set; }
        public int TotalCorrectAttemptedQuestion { get; set; }
        public int leftQuestion { get; set; } // used and unused
        public int IsQubitsVideo { get; set; } = 0;// used and unused
    }

    public class quibitDetailFlexi
    {
        public string Email { get; set; }
        public string PaperType { get; set; }
        public string CId { get; set; }
        public string CName { get; set; }
        public string qDate { get; set; }
        public string paper_set { get; set; }
        public int correct { get; set; }
        public int incorrect { get; set; }
        public int notattempted { get; set; }
        public string t4h_client_id { get; set; }
        public string Name { get; set; }
        public string cordinator_id { get; set; }
        public string val { get; set; }
        public int Chapter_Id { get; set; }
        public int Sequence_No { get; set; }
        public string Chapter_Name { get; set; }
        public int IsTestGenerated { get; set; }
        public int per { get; set; }
        public int ActualTotalQuestion { get; set; }
    }





    public class QmsDetail
    {
        public string IsPublic { get; set; }
        public string ChildTechID { get; set; }
        public string QMSID { get; set; }
        public string trainername { get; set; }
        public string TypeName { get; set; }
        public string QMSType { get; set; }
        public string CName { get; set; }
        public string Picture { get; set; }
        public string Course { get; set; }
        public string AudioLink { get; set; }
        public string VideoLink { get; set; }
        public string Picture1 { get; set; }
        public string QMSPicturePath { get; set; }
        public string TrainerID { get; set; }
        public string EntryDate { get; set; }
        public string Description { get; set; }
        public string Title { get; set; }
        public string QMSType_ID { get; set; }
        public string OrderNo { get; set; }
        public string ShortedOrder { get; set; }
        public string EvangelistName { get; set; }
        public string EvangelistEmail { get; set; }
        public string CourseURL { get; set; }
        public string ShortDescription { get; set; }
        public string MetaDescription { get; set; }
        public string MetaTitle { get; set; }
        public int AssignmentId { get; set; } = 0;
        public string LabGuideName { get; set; } 
    }



    public class VMStatus
    {
        public string vm_date { get; set; }
    }

    public class ExamOnlySCs
    {
        public string SCId { get; set; }

        public string EName { get; set; }

        public string CreatedOn { get; set; }

        public string NoOfParticipants { get; set; }

        public string ClientId { get; set; }

        public string ExamId { get; set; }
    }

    public class VoucherProcess
    {
        public string Id { get; set; }
        public string HtmlContent { get; set; }
    }

    public class RedeemProcess
    {
        public string Id { get; set; }
        public string HtmlContent { get; set; }
    }

    public class LabAccessDetail
    {
        public string Email { get; set; }
        public string AssignmentId { get; set; }
        public string DATE { get; set; }
        public string endDate { get; set; }
        public string Name { get; set; }
        public string CName { get; set; }
        public string TrainerName { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string HostIP { get; set; }
        public string SERVER { get; set; }
        public string Url_Security { get; set; }
        public string Window10User { get; set; }
        public string WindowPassword { get; set; }
        public string GatewayIP_oracle { get; set; }
        public string GatewayUser_oracle { get; set; }
        public string GatewayPwd_oracle { get; set; }
        public string CloudName { get; set; }
        public string LodKey { get; set; }
        public string VM_Details { get; set; }
        public string OracleRemarks { get; set; }
        public string KitName { get; set; }
        public string LandingIP { get; set; }
        public string LabGuide { get; set; }
    }


    public class modules
    {
        public int chapter_id { get; set; }
        public string chapter_name { get; set; }
        public int sequence_number { get; set; }
        public int course_Id { get; set; }
        public List<topic> topic_list { get; set; }
    }

    public class topic
    {
        public int topic_sequence_number { get; set; }
        public string topic_name { get; set; }
    }

    public class StudentAssignmnetModel1
    {
        public long? RowId { get; set; }
        public string Video_link { get; set; }
        public string StudentName { get; set; }
        public string Zoomlink { get; set; }
        public string StudentTime { get; set; }
        public string Codes { get; set; }
        public int VoucherUsed { get; set; }
        public string VName { get; set; }
        public string ExpDt { get; set; }
        public int? VoucherId { get; set; }
        public int? FeedBackId { get; set; }
        public int TrainerId { get; set; }
        public string FirstName { get; set; }
        public string PerPhone { get; set; }
        public string UserEmail { get; set; }
        public int? SCID { get; set; }
        public int TrainerBatchId { get; set; }
        public string CName { get; set; }
        public string TrainerName { get; set; }
        public string CityName { get; set; }
        public int? RoomNo { get; set; }
        public string DeliveryName { get; set; }
        public string StartDate { get; set; }
        public string EndDate { get; set; }
        public string InvoiceUrl { get; set; }
        public string OffEmailId { get; set; }
        public string ReportingManager { get; set; }
        public string ManagerEmailId { get; set; }
        public string StudentEmail { get; set; }
    }

    public partial class StudentAssignmentModel
    {
        public int SequenceId { get; set; } = 0;
        public Nullable<int> CWId { get; set; }
        public int CourseId { get; set; }
        public string CName { get; set; }
        public string ExamName { get; set; }
        public Nullable<System.DateTime> StartDate { get; set; }
        public Nullable<System.DateTime> EndDate { get; set; }
        public string StartTime { get; set; }
        public string EndTime { get; set; }
        public int TrainerBatchId { get; set; }
        public string TrainerEmail { get; set; }
        public string TrainerName { get; set; }
        public Nullable<int> ClientId { get; set; }
        public Nullable<int> ilo_manager_id { get; set; }
        public string ILOManagerName { get; set; }
        public string ILOManagerEmail { get; set; }
        public string StdLoginId { get; set; }
        public string StdPwd { get; set; }
        public string StdEmail { get; set; }
        public string StdName { get; set; }
        public string SecondaryEmail { get; set; }
        public string KoeFBTaken { get; set; }
        public string CoursePreRequisites { get; set; }
        public string DeliveryName { get; set; }
        public string Mode { get; set; }
        public string TotalFee { get; set; }
        public int TotalFeeWhiteout { get; set; }
        public int FeePerPax { get; set; }
        public string FlexiCost { get; set; }
        public string Country { get; set; }
        public string TimeZone { get; set; }
        public string MittingLink { get; set; }
        public int TrainerEmpId { get; set; }
        public string CCEmail { get; set; }
        public string TrainerWhatAppNo { get; set; }
        public string TrainerType { get; set; }
        public string IloWhatsApp { get; set; }
        public long QuoteId { get; set; }
        public long SCID { get; set; }
        public string DMOCCode { get; set; }
        public Nullable<System.DateTime> DMOCCodeExpiryDate { get; set; }
        public string CCEName { get; set; }
        public List<ILORecordingModel> ILORecordingList { get; set; }
        public bool IsKoenigDc { get; set; }
        public bool IsFeedbackGiven { get; set; }
        public string CceContactNumber { get; set; }
        public Nullable<bool> is_affliate_required { get; set; }
        public Nullable<bool> isNonAssignmentScid { get; set; }
        public bool IsExamWithSC { get; set; }
        public List<StudentAttendance> stdAttendance { get; set; }
        public bool IsTC { get; set; } = false;
        public bool PrePostTest { get; set; } = false;
        public string searchkey { get; set; }
        public string abbre { get; set; }
        public int sno { get; set; }
        public int pax { get; set; }
        public string QubitsLiveLink { get; set; }
        public string Microsoft_Courseware_URL { get; set; }
        public string Course_learn_Num { get; set; }
        public string CourseCode { get; set; }
        public string CourseBookAccessURL { get; set; }
        public string AchievementURL { get; set; }
        public string redeemKey { get; set; }
        public int CWLeadTimeToBook { get; set; }
        public int DCLeadTimeToBook { get; set; }
        public bool IsAdditionalTrainer { get; set; } = false;
        public bool IsTeachingAssistant { get; set; } = false;
        public bool IsRecordingProhibited { get; set; } = false;
        public bool IsRecordingProhibitedFlexi { get; set; } = false;
        public string TelCode { get; set; } = "";
        public string TelNo { get; set; } = "";
        public string Day_DOB { get; set; } = "";
        public string Month_DOB { get; set; } = "";
        public string invoiceNo { get; set; } = "";
        public int TrainerId { get; set; } = 0;
        public string MTMFeedbackLink { get; set; } = "";
        public TrainerDetail TrainerDet { get; set; }
        public bool IsRepeatedStudent { get; set; }
        public int VendorId { get; set; }
        public bool IsAssignmentDownloaded { get; set; }
        public bool IsRevisionRequested { get; set; }
        public string SOLPath { get; set; }
        public string ManagerEmail { get; set; }
        public List<QmsDetail> CoursePptList { get; set; }
        public bool IsFirstTimeLogin { get; set; }
        public PreRequisiteMeetingModel CoursePreRequisiteMeetingModel {get;set;}
        public PreRequisiteMeetingModel GettingMoreTeamsMeetingModel {get;set;}
        public Attachments Attachments { get; set; }
        public bool IsAwsOfficial { get; set; }
        public bool IsOfficialCW { get; set; }

        public bool IsActiveTrainer { get; set; }
        public bool IsMSStudent { get; set; }
        public string VendorURL { get; set; }
        public bool PreReqNotOffered { get; set; }
    }

    public class Attachments
    {
        public string CWAttachment { get; set; }
        public string DCAttachment { get; set; }
        public string ExamAttachment { get; set; }
    }
    public class StudentAttendance
    {
        public int IsPresent { get; set; }
        public DateTime AttendanceDate { get; set; }
        public int assignmentId { get; set; }
        public int totalPresent { get; set; }
        public int BadgeIssued { get; set; }
    }

    public class QubitPrePostNormalTest
    {
        public string t4h_client_id { get; set; }
        public string paper_set { get; set; }
        public string cid { get; set; }
        public string tid { get; set; }
        public string paperType { get; set; }
    }


    public class LETEnquiryFormModel
    {
        [Required(ErrorMessage = "The Name is required.")]

        public string Name { get; set; }

        [Required(ErrorMessage = "The Email is required.")]
        [DataType(DataType.EmailAddress, ErrorMessage = "E-mail is not valid")]
        [RegularExpression(@"^([a-zA-Z0-9_\.\-])+\@(([a-zA-Z0-9\-])+\.)+([a-zA-Z0-9]{2,4})+$",
        ErrorMessage = "Please Enter Correct Email Address")]
        public string Email { get; set; }

        [DataType(DataType.PhoneNumber)]
        [Required(ErrorMessage = "Phone Number Required!")]
        //[RegularExpression(@"^\(?([0-9]{15})\)?[-.+]?([0-9]{15})[-.+ ]?([0-9]{15})$",
        //           ErrorMessage = "Entered phone format is not valid.")]

        [MaxLength(15, ErrorMessage = "Phone number can not be greater than 15 characters")]
        public string Phone { get; set; }


        [Required(ErrorMessage = "Select country name.")]
        public int CountryId { get; set; }

        [Required(ErrorMessage = "Select country name.")]
        public string Country { get; set; }

        //[RequiredIf("CountryId", 93,ErrorMessage = "Select city name")]
        //[Required(ErrorMessage = "Select city name.")]
        public int CityId { get; set; }
        public string City { get; set; }
        public string Remark { get; set; }

        public int CourseId { get; set; }
        public int TechId { get; set; }
        public int VendorId { get; set; }
        public SelectList ddlTimeZone { get; set; }
        public int ZoneId { get; set; }
        public string TimeZone { get; set; }
        public string TechName { get; set; }
        public bool IsCallBack { get; set; }
        public string SocialTracking { get; set; }

        public List<SelectListItem> ListCountry { get; set; }
        public string continent { get; set; }
        public List<SelectListItem> ListCity { get; set; }
        public int FormId { get; set; }
    }

    public class tcFilter
    {
        public string StdId { get; set; }
        public string StartDate { get; set; }
        public string endDate { get; set; }
        public string partnerId { get; set; }
        public string spoc { get; set; }
    }

    #region qubits class

    public class StudentQubitsRecord
    {
        public string studentName { get; set; }
        public string studentStdId { get; set; } = "";
        public string studentEmail { get; set; }
        public int assignmentId { get; set; } = 0;
        public int scid { get; set; } = 0;
        public int courseId { get; set; } = 0;
        public List<QubitsResult> qubitsResult { get; set; }
        public bool IsPrePostFlag { get; set; }
        public string Rank { get; set; }
        public string Percentage { get; set; }
    }

    public class QubitsResult
    {
        public string moduleName { get; set; }
        public string paperType { get; set; }
        public string paperResult { get; set; }
    }

    public class GetQubitsScoreDetails
    {
        public int AverageTimeTaken { get; set; }
        public int AverageScore { get; set; }
        public int AverageQuestionAttemptedByStudent { get; set; }
        public bool DisplayAvgTable { get; set; }
        public bool DisplayAvgGraph { get; set; }
    }

    // do not change it 
    public class QubitsReminder
    {
        public string clientid { get; set; }
        public string aid { get; set; }
        public string courseid { get; set; }
        public string scid { get; set; }
        public string nm { get; set; }    // name
        public string eml { get; set; }  //email
        public string CName { get; set; }  //Course Name
        public string tid { get; set; }  //Course Name
        public string tname { get; set; }
        public string tEmail { get; set; }
        public string cceName { get; set; }
        public string cceEmail { get; set; }
    }

    #endregion


    #region student attendance

    public class TC_StudentAttendanceDetail
    {
        public int clientid { get; set; }
        public string Email { get; set; }
        public string StudentName { get; set; }
        public int CoursewareType { get; set; }
        public string CoursewareIssued { get; set; }
        public bool IsPersonalize { get; set; }
        public bool IsExamPassing { get; set; }
        public decimal percentageAttendance { get; set; }
        public string RevisionDate { get; set; }
        public List<StudentAttendance> studentAttendance { get; set; }
        public List<ExamPassDetail> examPassDetail { get; set; }

    } 

    public class TC_MSAttendance
    {
        public int BadgeCount { get; set; }
        public int Attendance { get; set; }
    }

    public class TC_RecordingList
    {
        public int Id { get; set; }
        public string RecordingName { get; set; }
        public string URL { get; set; }
    }

    public class TC_ClientRecordingStatus
    {
        public int Id { get; set; }

        public string ClientName { get; set; }

        public string RecordingName { get; set; }

        public bool Status { get; set; }
        public string ClientId { get; set; }
    }


    
    public class TC_StudentPreReqRevisionDetail
    {
        public int clientid { get; set; }
        public string AssignmentId { get; set; }
        public string StudentName { get; set; }
        public string Email { get; set; }
        public bool IsRevision { get; set; }
        public bool IsPrerequisite { get; set; }

    }

    public class PersonalizeModel
    {
        public List<string> ModuleIds { get; set; }
        public string Remark { get; set; }
        public string OtherInfo { get; set; }
        public string PrimaryObjective { get; set; }
        public string StyleOfLearning { get; set; }
        public string IndustryName { get; set; }
        public int IndustryId { get; set; }
        public string ProjectDetails { get; set; }
        public string ProjectDetailsFilePath { get; set; }

    }


    public class AttendanceDateWiseCount
    {
        public DateTime aDate { get; set; }
        public int totalPresent { get; set; }
        public int assignmentId { get; set; }
        public int scid { get; set; }

    }


    public class TC_VoucherDetail
    {
        public int Id { get; set; }
        public string Voucher_No { get; set; }
        public int Vendor_Id { get; set; }
        public string Voucher_Series { get; set; }
        public DateTime ExpDt { get; set; }
        public string GeoValidity { get; set; }
        public int TransactionId { get; set; }
        public bool IsUsed { get; set; }
        public int BlockID { get; set; }
        public int Allocated_client_id { get; set; }
        public string Allocated_client_name { get; set; }
        public string Allocated_client_email { get; set; }
        public bool IsAllocated { get; set; } = false;
        public string qubits_per { get; set; } = "0";  // for diaply only qubits percentage
        public string Used { get; set; } = "";
        public string Passes { get; set; } = "";
        public DateTime IssueDate { get; set; }
        public DateTime ExamRegistrationDate { get; set; }
        public DateTime ExamDate { get; set; }
        public bool Appeared { get; set; } = false;
        public DateTime Voucher_allocatedOn { get; set; }        
    }


    //public class TC_VoucherDetail
    //{
    //    public int Id { get; set; }
    //    public string Voucher_No { get; set; }
    //    public int Vendor_Id { get; set; }
    //    public string Voucher_Series { get; set; }
    //    public DateTime ExpDt { get; set; }
    //    public string GeoValidity { get; set; }
    //    public int TransactionId { get; set; }
    //    public bool IsUsed { get; set; }
    //    public int BlockID { get; set; }
    //    public int Allocated_client_id { get; set; }
    //    public string Allocated_client_name { get; set; }
    //    public string Allocated_client_email { get; set; }
    //    public bool IsAllocated { get; set; } = false;
    //    public string qubits_per { get; set; } = "0";  // for diaply only qubits percentage
    //}


    #endregion



    public class UpdateTCVoucher
    {
        public string clientid { get; set; }
        public string aid { get; set; }
        public string courseid { get; set; }
        public string scid { get; set; }
        public string voucherId { get; set; }    // name
        public string stdEmail { get; set; }  //email
        public string CName { get; set; }
        public string tid { get; set; }
        public string tname { get; set; }
        public string tEmail { get; set; }
        public string cceName { get; set; }
        public string cceEmail { get; set; }
        public string tcEmail { get; set; }
    }


    public class TechCallDataModel1
    {
        public int Tech_Call_Id { get; set; }
        public string CourseType { get; set; }
        public string CName { get; set; }
        public int CId { get; set; }
        public string TECHNAME { get; set; }
        public string TECHID { get; set; }
        public DateTime SCStartDate { get; set; }
        public DateTime EndDate { get; set; }
        public List<TechCallDataResult1> TechData { get; set; }
    }


    public class TechCallDataResult1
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


    public class eedsInfo
    {
        public int Id { get; set; }          // Hiring Table
        public int StdId { get; set; }
        public string City { get; set; }
        public string Country { get; set; }
        public string Name { get; set; }
        public string EmailId { get; set; }
        public string Skill { get; set; }
        public string ResumePath { get; set; }
        public string MobileNo { get; set; }
        public string Qualification { get; set; }
        public DateTime DOJ { get; set; }
        public DateTime ExpectedJoiningDate { get; set; }
        public string flagStatus { get; set; }
        public string Position { get; set; }
        public string referer { get; set; }
        public List<InterviewDetail> interviewDetail{ get; set; }
    }

    public class InterviewDetail
    {
        public int CandidateId { get; set; }
        public int MeetingId { get; set; }
        public string MethodType { get; set; }
        public DateTime scheduleDateTime { get; set; }
        public decimal Duration { get; set; }
		public int PositionId { get; set; }
		public string EmpIds { get; set; }
    }

    public class WebinarDetailModel
    {
        public int WebinarId { get; set; }
        public string StudentName { get; set; }
        public string Topic { get; set; }
        public decimal Hours { get; set; } = 0;
        public string Time { get; set; }
        public DateTime Date { get; set; }
        public string TimeZone { get; set; }
    }

    public class TrainerDetail
    {
        public string MentorName { get; set; } = "";
        public string MentorEmail { get; set; } = "";
        public string MentorEmpId { get; set; } = "";

    }

    public class feedbackQuestion
    {



    }


    public class ModuleJsonModel
    {
        public string ChapterName { get; set; }
        public List<string> Topics { get; set; }

    }

    public class ChapterWiseVideoUrl
    {
        public string ChapterId { get; set; }
        public string topic { get; set; }
        public string VideoUrl { get; set; }
    }


    public class VideoPlayerModel
    {
        public List<string> VideoUrls { get; set; }
    }

    public class QubitsLive
    {
        public int Rank { get; set; }
        public int TestId { get; set; }
        public string ClientEmail { get; set; }
        public string TotalQuestion { get; set; }
        public string TotalAttemptedQuestion { get; set; }
        public string TotalCorrectAttemptedWithQuestionDetail { get; set; }
        public string TotalCorrectAttemptedQuestion { get; set; }
        public string TotalPartiallyCorrectAttemptedQuestion { get; set; }
        public string PartiallyCorrectAttemptedQuestion { get; set; }
        public string TotalInCorrectAttemptedQuestion { get; set; }
        public string TotalNotAttemptedQuestion { get; set; }
        public decimal Score { get; set; }
        public DateTime? TestDate { get; set; }
        public List<QubitsQuestionDetails> QubitsQuestions { get; set; }
        public string TestName { get; set; }
    }

    public class QubitsQuestionDetails
    {
        public int QuestionId { get; set; }
        public int TestId { get; set; }
        public string TestName { get; set; }
        public string ClientEmail { get; set; }
        public string Question { get; set; }
        public string Answer { get; set; }
        public bool IsCorrect { get; set; }
        public bool IsInCorrect { get; set; }
        public bool IsPartiallyCorrect { get; set; }
        public bool IsNotAttempted { get; set; }
        public bool IsAttempted { get; set; }
        public DateTime? TestDate { get; set; }
        public static List<QubitsQuestionDetails> ShallowCopyList(List<QubitsQuestionDetails> originalList)
        {
            List<QubitsQuestionDetails> newList = new List<QubitsQuestionDetails>();

            foreach (var item in originalList)
            {
                newList.Add(item.ShallowCopy());
            }

            return newList;
        }
        public QubitsQuestionDetails ShallowCopy()
        {
            return (QubitsQuestionDetails)this.MemberwiseClone();
        }
    }


    public class TrainingPictures
    {
        public int Id { get; set; }
        public int AssignmentId { get; set; }
        public bool IsActive { get; set; }
        public Nullable<int> ClientId { get; set; }
        public Nullable<int> EmpId { get; set; }
        public string FilePath { get; set; }
        public string FileName { get; set; }
        public string Remark { get; set; }
    }

    public class QubitsFAQResult
    {
        public int ClientId { get; set; }
        public string ClientName { get; set; }
        public int TotalQuestionsAttempted { get; set; }
        public int CorrectAnswers { get; set; }
        public int IncorrectAnswers { get; set; }
        public int TotalQuestions { get; set; }
        public bool IsAttempted { get; set; }
        public string AttemptStatus { get; set; }
    }

    public class FlexiRecordings
    {
        public int Id { get; set; }
        public string RecordingId { get; set; }
        public string Keyword { get; set; }
        public string StTime { get; set; }
        public string EdTime { get; set; }
        public string SourceTable { get; set; }
        public string Link { get; set; }
        public string RecordingName { get; set; }
        public string Timing { get; set; }
    }

    public class FlexiStudents
    {
        public int FeePerPax { get; set; }
        public string FlexiCost { get; set; }
        public string Country { get; set; }
        public int TotalFeeWhiteout { get; set; }
        public string TotalFee { get; set; }
        public int AssignmentId { get; set; }
        public long QuotationId { get; set; }
        public long SCID { get; set; }
        public string CName { get; set; }
        public string TCname { get; set; }

    }
    public class FlexiStudentsbyTC
    {
        public int Id { get; set; }
        public string ClientName { get; set; }
        public string ClientEmail { get; set; }
        public string Course { get; set; }
        public string Courseware { get; set; }
        public string DC { get; set; }
        public string TotalCost { get; set; }
    }

    public class PreRequisiteMeetingModel
    {
        public int Id { get; set; }
        public int PreRequisiteMeetingId { get; set; }
        public string AssignmentId { get; set; }
        public string CourseId { get; set; }
        public string ClientId { get; set; }
        public string TrainingLink { get; set; }
        public string SCID { get; set; }
        public int? TrainerId { get; set; }
        public string TrainerEmail { get; set; }
        public bool IsActive { get; set; }
        public string CCEEmail { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? TrainingDate { get; set; }
        public string MeetingDate { get; set; }
        public DateTime? MeetingEndDate { get; set; }
        public bool IsPreRequisiteMeeting { get; set; }
        public bool IsMeetingPossible { get; set; }
        public string ClientEmail { get; set; }
        public string MeetingId { get; set; }
    }
    public class MentionedUserData
    {
        public string name { get; set; }
        public string email { get; set; }
        public string message { get; set; }
    }
    public class UserDetail
    {
        public string UserName { get; set; }
        public string UserEmail { get; set; }
    }
    public class PushNotificationRequest
    {
        public string title { get; set; }
        public string body { get; set; }
        public Dictionary<string, string> notificationData { get; set; }
        public string deviceTokenId { get; set; }
        public Payload payload { get; set; }
        public string Remarks { get; set; }
        public int menuId { get; set; }
        public int targetId { get; set; }
    }
    public class Payload
    {
        public int SearchUserIdBy { get; set; }
        public string SearchUserSecretToken { get; set; }
    }

    public class PaymentDetails
    {
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Country { get; set; }
        public string CountryId { get; set; }
        public string Currency { get; set; }
    }

    public class TrainingRegistrationModel_Result
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Country { get; set; }
        public string ParticipantName { get; set; }
        public string ParticipantEmail { get; set; }
        public string ParticipantPhone { get; set; }
        public string Remark { get; set; }
        public bool IsPaymentEmployer { get; set; }
        public string CourseName { get; set; }
        public string VendorName { get; set; }
        public string TrainingType { get; set; }
        public string TrainingDuration { get; set; } // Assuming this is in days or weeks
        public string TrainingHours { get; set; }
        public string TraningDate { get; set; }
        public string TraningTime { get; set; } // If it's a string like "10:00 AM"
        public string TimeZone { get; set; }
        public string TrainingMethod { get; set; }
        public string TrainingLocation { get; set; }
        public string PageUrl { get; set; }
        public int EnquiryId { get; set; }

    }

    public class WebinarjoiningModel
    {
        [Required(ErrorMessage = "Email is required.")]
        [DataType(DataType.EmailAddress, ErrorMessage = "E-mail is not valid.")]
        [RegularExpression(@"^([a-zA-Z0-9_\.\-])+\@(([a-zA-Z0-9\-])+\.)+([a-zA-Z0-9]{2,4})+$",
          ErrorMessage = "Please Enter Correct Email Address.")]
        public string Email { get; set; }
        public int WebinarID { get; set; }
        public string CountryName { get; set; }
        public int CountryId { get; set; }
        public int STId { get; set; }
    }


}