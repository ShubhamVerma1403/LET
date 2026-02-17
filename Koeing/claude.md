# Learning Enhancement Tool (LET) - Project Context for Claude Code

## 1. Project Overview

### Purpose and Goals
The Learning Enhancement Tool (LET) is a comprehensive training enablement platform developed by Koenig Solutions. It serves as a centralized system for managing IT certification training programs, providing:

- **Student Training Portal**: Access to training schedules, course materials, assessments, and progress tracking
- **Training Coordinator (TC) Dashboard**: Tools for monitoring student progress, managing assignments, and generating reports
- **Assessment System (Qubits)**: Quiz and examination functionality for evaluating student knowledge
- **Course Management**: Scheduling, enrollment, and delivery tracking across multiple training modes

### Key Problems Addressed
- Centralized access to training details and learning activities for students
- Progress monitoring and performance analytics for coordinators
- Streamlined assessment and evaluation workflows
- Multi-modal training delivery management (online, classroom, corporate, flexi)
- Certification tracking and exam voucher management

### Target Users and Stakeholders
- **Students/Trainees**: Individuals enrolled in IT certification courses
- **Training Coordinators (TC)**: Staff managing training programs and student progress
- **Corporate Clients**: Organizations sponsoring employee training
- **Microsoft ESI Partners**: Enterprise Skills Initiative participants
- **Administrators**: System administrators managing the platform

---

## 2. User Roles & Permissions

### Student Role
**Accessible Features:**
- Personal dashboard with training assignments and schedules
- Qubits quiz system for assessments
- Course materials and lab access
- Training recordings (ILO recordings)
- Webinar participation and access
- Certificate downloads
- Feedback submission
- Exam voucher management
- Progress tracking

**Data Visibility:**
- Own training assignments and history
- Personal assessment results and scores
- Scheduled training dates
- Course-specific materials

**Restrictions:**
- Cannot view other students' data
- Cannot modify training schedules
- Limited to assigned courses and assessments

### Coordinator/Admin (TC) Role
**Accessible Features:**
- TC Dashboard (`indexTC.cshtml`)
- Student progress monitoring
- Voucher allocation management (`pv_TCVoucherAllocation.cshtml`)
- Weekly reports (`pv_WeeklyReportTC.cshtml`)
- Recording track management (`pv_TC_RecordingTrack.cshtml`)
- PDF generation and downloads (`pv_TC_Download_PDF.cshtml`)
- Group training management
- Performance analytics

**Data Visibility:**
- All assigned students' data
- Training progress across multiple students
- Voucher utilization statistics
- Assessment results for supervised students

**Restrictions:**
- Access limited to assigned student groups
- Cannot modify core system configurations

---

## 3. Functional Modules

### Student Dashboard and Training Details
**Location:** `Koenig.Web/Views/Student/`

**Key Views:**
- `Index.cshtml` - Main student dashboard
- `indexTC.cshtml` - Training Coordinator view
- `pv_Assignment.cshtml` - Training assignments display
- `pv_UpcomingAssignment.cshtml` - Future training view
- `pv_TrainingSchedule.cshtml` - Training schedule management
- `pv_CoStudentDetail.cshtml` - Co-student details

**Controllers:**
- `StudentController.cs` - Primary student operations
- `StudentDetailController.cs` - Detailed student information
- `StudentApiController.cs` - API endpoints for student data
- `StudentTCController.cs` - Training coordinator functions

### Test and Assessment Flow (Qubits)
**Location:** `Koenig.Web/Views/Qubits/`, `Koenig.Web/Views/QubitsTest/`

**Key Components:**
- `QuizQuestionsAnswers.cshtml` - Quiz attempt interface
- `QubitsTestDetail.cshtml` - Test details view
- `QubitsTestList.cshtml` - List of available tests
- `QubitsResultSet.cshtml` - Results display
- `pv_Qubits_Feedback.cshtml` - Feedback after assessment

**Controllers:**
- `QubitsController.cs` - Main quiz controller
- `QubitsTestController.cs` - Test management

**JavaScript:**
- `QuizQuestionsAnswers.js` - Quiz interaction logic
- `SearchKeyQuizQuestionsAnswers.js` - Search functionality
- `QubitsListPage.js` - Quiz listing page logic
- `QubitsDetailPage.js` - Quiz detail logic
- `QubitsSearchPage.js` - Search page functionality

### Quiz Module Features
**Question Types Supported:**
- Multiple Choice Questions (MCQ)
- Long answer questions (`pv_QubitsLongAnswer.cshtml`)
- FAQ-style questions (`pv_QubitsFAQ.cshtml`)

**Assessment Flow:**
1. Student accesses available quizzes
2. Quiz questions presented
3. Student submits answers
4. System evaluates responses
5. Results displayed with feedback

### Result Evaluation and Scoring
**Data Models:**
- `proc_LET_QUIBITS_DETAIL_Result.cs` - Quiz detail results
- `proc_LET_QubitResultbyEmail_AssignmenttId_Result.cs` - Results by assignment
- `QubitsTestModel.cs` - Test model
- `QubitsTestViewModel.cs` - Test view model

**Views:**
- `pv_Qubits_Summary.cshtml` - Results summary
- `pv_Qubits_live_summary.cshtml` - Live results
- `QubitsAnswerStatus.cshtml` - Answer status display

### Coordinator Dashboard and Reports
**Location:** `Koenig.Web/Views/Student/` (TC-specific views)

**Key Views:**
- `indexTC.cshtml` - Main TC dashboard
- `pv_WeeklyReportTC.cshtml` - Weekly performance reports
- `pv_TCVoucherGraph.cshtml` - Voucher analytics visualization
- `pv_TC_VoucherAllDetail.cshtml` - Voucher allocation details
- `pv_TC_Download_PDF.cshtml` - Report generation
- `pv_TC_Download_Student_PDF.cshtml` - Student report PDFs

### Student Performance Analytics
**Tracking Features:**
- Attendance tracking (`pv_Student_Attendance.cshtml`)
- Module feedback (`pv_ModuleFeedback.cshtml`)
- Final feedback (`pv_FinalFeedback.cshtml`)
- MS Attendance feedback (`pv_MSAttendanceFeedbackData.cshtml`)

**Data Sources:**
- `ProcGetStudentFeedbackForTrainer_Result.cs`
- `Proc_Get_StudentAssignmen_Web_Result.cs` and versions (V1, V9)

---

## 4. Training Modes & Conditional Logic

### Supported Training Modes

#### 1. Online Training (ILO - Instructor-Led Online)
- Virtual classroom sessions
- Zoom integration (`ZoomAllocation.cs`)
- Recording access (`pv_ILO_Recording.cshtml`)
- Remote lab access

#### 2. Classroom Training (ILT - Instructor-Led Training)
- Physical classroom sessions
- Location-based scheduling
- In-person lab access
- `ClassRoomTraining.cshtml` view

#### 3. Corporate Training
- Enterprise-specific training programs
- Corporate header layouts (`_HeaderCorporate.cshtml`)
- Corporate IT training courses (`Corporate_IT_Training_Courses.cshtml`)
- Corporate data model (`MST_CORPORATES.cs`)

#### 4. Flexi Training
- Flexible scheduling
- Self-paced components
- `FlexiController.cs` - Flexi training controller
- `VendorFlexiController.cs` - Vendor flexi controller
- `FlexiModel.cs` - Flexi data model
- Mentor access (`pv_FlexiMentor.cshtml`)
- Participant management (`pv_FlexiAddParticipant.cshtml`)

#### 5. Micro Training
- Short-form training sessions
- `MicroTrainingController.cs`
- `MicroTrainingModel.cs`
- Registration dates tracking (`tblMicroTrainingRegistrationDate.cs`)

#### 6. Weekend Batch
- Weekend-only training schedules
- `WeekendBatchService.cs`
- `IWeekendBatchService.cs`
- `GetWeekendbatch_plus_Result.cs`

#### 7. One-on-One Training
- Personalized training sessions
- `OneOnOneTraining.cshtml`
- `pv_OneOnOneBookNow.cshtml`

### Mode-Based Feature Enablement
**UI Variations:**
- Different layouts per training mode (`_LayoutStudent.cshtml`, `_LayoutStudentNew.cshtml`)
- Mode-specific headers and footers
- Conditional view rendering

**Workflow Differences:**
- Student views (regular) vs TC views (coordinator)
- Microsoft-specific views (`_MS` suffix files)
- ESI-specific assets (`ESIassets/`)

---

## 5. System Architecture & Data Flow

### High-Level Architecture

┌─────────────────────────────────────────────────────────────────┐ │ Frontend Layer │ │ ┌─────────────────┬─────────────────┬─────────────────────┐ │ │ │ Koenig.Web │ Koenig.Microsoft│ Koenig.Github4trainers │ │ │ (Main Portal) │ (MS Partner) │ (Trainer Portal) │ │ │ └────────┬────────┴────────┬────────┴──────────┬──────────┘ │ │ │ │ │ │ │ ┌────────┴─────────────────┴────────────────────┴──────────┐ │ │ │ ASP.NET MVC Controllers │ │ │ └────────────────────────────┬─────────────────────────────┘ │ └───────────────────────────────┼─────────────────────────────────┘ │ ┌───────────────────────────────┼─────────────────────────────────┐ │ Service Layer │ │ ┌────────────────────────────┴─────────────────────────────┐ │ │ │ Koenig.AppService (Business Logic) │ │ │ │ ┌──────────────────────────────────────────────────────┐│ │ │ │ │ Services: Course, Vendor, TranAns, TranQue, etc. ││ │ │ │ │ Mappers: Entity-to-DTO transformations ││ │ │ │ └──────────────────────────────────────────────────────┘│ │ │ └────────────────────────────┬─────────────────────────────┘ │ │ ┌────────────────────────────┴─────────────────────────────┐ │ │ │ Koenig.AppService.Dto (Data Transfer) │ │ │ └──────────────────────────────────────────────────────────┘ │ └───────────────────────────────┼─────────────────────────────────┘ │ ┌───────────────────────────────┼─────────────────────────────────┐ │ Data Access Layer │ │ ┌────────────────────────────┴─────────────────────────────┐ │ │ │ Koenig.Dal (Data Access) + Koeing.Data (Entities) │ │ │ │ ┌──────────────────────────────────────────────────────┐│ │ │ │ │ Entity Framework Models (EDMX): ││ │ │ │ │ - KoenigDBModel.edmx (Main Database) ││ │ │ │ │ - CourseMasterDB.edmx (Course Database) ││ │ │ │ └──────────────────────────────────────────────────────┘│ │ │ └────────────────────────────┬─────────────────────────────┘ │ └───────────────────────────────┼─────────────────────────────────┘ │ ┌───────────────────────────────┴─────────────────────────────────┐ │ Database Layer │ │ SQL Server (Stored Procedures + Tables) │ └─────────────────────────────────────────────────────────────────┘


### Project Structure

Koeing/ ├── Koeing.sln # Solution file ├── Koenig.Web/ # Main web application │ ├── Controllers/ # MVC Controllers │ ├── Views/ # Razor views │ │ ├── Student/ # Student-specific views │ │ ├── Qubits/ # Quiz views │ │ ├── QubitsTest/ # Test views │ │ ├── Flexi/ # Flexi training views │ │ ├── Home/ # Public pages │ │ └── Shared/ # Layout templates │ ├── Models/ # View models │ ├── Helpers/ # Helper classes │ │ └── LET_Helper.cs # LET-specific helpers │ ├── Filter/ # Action filters │ ├── AppJs/ # JavaScript files │ └── assets/ # Static assets ├── Koenig.AppService/ # Business logic layer │ ├── ServiceImplementation/ # Service implementations │ ├── Mappers/ # Object mappers │ └── UserContext/ # User context handling ├── Koenig.AppService.Dto/ # Data Transfer Objects ├── Koenig.Dal/ # Data Access Layer │ └── CourseMasterDB.edmx # EF model for courses ├── Koeing.Data/ # Entity definitions │ ├── KoenigDBModel.edmx # Main EF model │ ├── Access/ # UnitOfWork pattern │ └── [Entity files] # Generated entities ├── Koenig.Common/ # Shared utilities │ └── IoC/ # Dependency injection ├── Koenig.Microsoft/ # Microsoft partner portal ├── Koenig.Github4trainers/ # Trainer portal ├── Koeing.Edds/ # EEDS module ├── DataTables.Mvc/ # DataTables integration └── packages/ # NuGet packages


### Key Services

| Service | Interface | Purpose |
|---------|-----------|---------|
| CourseService | ICourseService | Course management |
| VendorService | IVendorService | Vendor operations |
| WeekendBatchService | IWeekendBatchService | Weekend batch handling |
| TranAnsService | ITranAnsService | Transaction answers |
| TranQueService | ITranQueService | Transaction questions |
| ThirdPartyService | IThirdPartyService | Third-party integrations |
| UserTrackingService | IUserTrackingService | User activity tracking |
| TentativeBatchService | ITentativeBatchService | Tentative batch management |

### Data Flow

1. **User Request** → Controller receives HTTP request
2. **Controller** → Validates input, calls appropriate service
3. **Service Layer** → Executes business logic, uses mappers
4. **Data Access** → Entity Framework queries/updates database
5. **Response** → View model returned to view for rendering

---

## 6. Key Business Rules & Validations

### Enrollment and Access Rules
- Students access only assigned courses
- Course access tied to assignment records (`Lnk_StudentAssignment_VM.cs`)
- Training dates validated against schedule
- Corporate enrollments require corporate linkage

### Assessment Attempt Rules
- Qubits tests available based on assignment
- LET module checks (`proc_LET_GetModules_Result.cs`)
- Exam status verification (`LET_Check_Associated_Exam_Status_Result.cs`)
- SCID/TC validation (`proc_LET_Check_SCID_TC_Result.cs`)

### Quiz Creation Constraints
- Questions stored in paper sets (`qubits_paper_set.cs`)
- Questions linked to courses/topics
- Scoring logic applied per question type
- Results tracked per student and assignment

### Reporting and Visibility Conditions
- TC views restricted to assigned students
- Weekly reports generated from aggregate data
- Voucher utilization tracked per corporate
- Feedback visible post-completion

---

## 7. Edge Cases & Special Scenarios

### Partial Attendance
- Attendance tracked per module (`pv_Student_Attendance.cshtml`)
- Partial attendance recorded
- Impact on completion status

### Incomplete Assessments
- Draft states for quiz attempts
- Timeout handling
- Resume capability considerations

### Mode-Specific Exceptions
- Flexi mode allows flexible scheduling
- Corporate mode may have custom validations
- Microsoft ESI has partner-specific requirements

### Permission-Based Edge Cases
- Student viewing own data only
- TC viewing assigned students only
- Cross-corporate data isolation

---

## 8. Configuration & Environment Notes

### Environment-Specific Behaviors
- Web.config contains environment settings
- Connection strings for database access
- App settings for feature toggles

### Key Configuration Files
- `Web.config` - Main configuration
- `RouteConfig.cs` - URL routing
- `UnityMvcActivator.cs` - Dependency injection setup
- `Global.asax.cs` - Application lifecycle

### Static Assets Organization
- `assets/` - Main web assets
- `ESIassets/` - ESI-specific assets
- `msassets/` - Microsoft-specific assets
- `assets_TC/` - Training Coordinator assets

---

## 9. Assumptions & Constraints

### Design Assumptions
- SQL Server backend with Entity Framework
- ASP.NET MVC 5 framework
- Unity container for dependency injection
- Server-side rendering with Razor views
- jQuery and Bootstrap for frontend

### Known Limitations
- Legacy codebase with multiple versions of views
- Some duplicate code across portals
- Mixed naming conventions (Koeing vs Koenig)
- Heavy reliance on stored procedures

### Technical Constraints
- .NET Framework 4.8 target
- Entity Framework 6.x
- DataTables for grid functionality
- Bootstrap 3/4 for UI

---

## 10. Future Enhancements & Extensibility

### Areas Designed for Scalability
- Service layer abstraction allows easy extension
- Modular view organization
- Separate projects for different user types

### Suggested Improvements
- API layer standardization
- Frontend modernization (consider SPA framework)
- Unit test coverage
- Code consolidation across portals
- Consistent naming conventions

### Extension Points
- New training modes via controller/view additions
- Additional assessment types in Qubits
- Dashboard widget system
- Report generation framework

---

## 11. Glossary

| Term | Definition |
|------|------------|
| **LET** | Learning Enhancement Tool - The main training platform |
| **Qubits** | Quiz/assessment module within LET |
| **TC** | Training Coordinator - Staff managing training programs |
| **ILO** | Instructor-Led Online training |
| **ILT** | Instructor-Led Training (classroom) |
| **VILT** | Virtual Instructor-Led Training |
| **ESI** | Enterprise Skills Initiative (Microsoft program) |
| **Flexi** | Flexible scheduling training mode |
| **SCID** | Student Course ID - Unique identifier for enrollment |
| **Assignment** | Student's enrolled course/training session |
| **Voucher** | Exam voucher for certification tests |
| **EEDS** | External Employee Development System |
| **BTB** | Beyond The Book - Extended learning resources |
| **CAD** | Course Advice Desk - Support feature |
| **GHL** | Group Host Learning |
| **GSI** | Group Skills Initiative |
| **MOD** | Microsoft On-Demand training |
| **MOC** | Microsoft Official Curriculum |

---

## Quick Reference - Key Files

### Controllers (Primary)
- `StudentController.cs` - Main student operations
- `StudentTCController.cs` - Training coordinator functions
- `QubitsController.cs` - Quiz management
- `AccountController.cs` - Authentication
- `HomeController.cs` - Public pages

### Views (Critical Paths)
- `Views/Student/Index.cshtml` - Student dashboard
- `Views/Student/indexTC.cshtml` - TC dashboard
- `Views/Student/pv_Assignment.cshtml` - Assignments
- `Views/Qubits/QuizQuestionsAnswers.cshtml` - Quiz interface

### Helpers
- `Helpers/LET_Helper.cs` - LET-specific utilities
- `Helpers/SessionHelper.cs` - Session management
- `Helpers/clsCourseHelper.cs` - Course utilities

### Data Models
- `Koeing.Data/KoenigDBModel.edmx` - Main database model
- `Koenig.Dal/CourseMasterDB.edmx` - Course database model

---

*Last Updated: December 2024*
*Generated by Claude Code for ongoing development and AI-assisted coding*