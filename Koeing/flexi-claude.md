
Current Routing Logic for TC login (in StudentController.cs:416-463):

if (model.StudentAssignment.IsTC == true)
{
    if (model.IsMSTC) return View("index", model);
    else return View("indexTC", model);
}
else return View("index", model);
Key Model Properties (in StudentAssignmnetModel.cs:928-980):
ClientId - Line 942
Mode - Line 954 (string type)
IsTC - Line 980
SCID - Line 968
TrainerBatchId - Line 939
Proposed Architecture (Non-Destructive)
Create all new files without modifying existing code:

NEW FILES TO CREATE:
├── Controllers/LearnovaController.cs
├── Views/Learnova/
│   ├── Index.cshtml
│   └── Partials/
│       ├── _Header.cshtml
│       ├── _CourseHeader.cshtml
│       ├── _ModuleList.cshtml
│       ├── _ProgressSidebar.cshtml
│       ├── _TabNavigation.cshtml
│       └── _QubitsSection.cshtml
├── Views/Shared/_LayoutLearnova.cshtml
├── Content/Learnova/
│   ├── learnova-main.css
│   ├── learnova-components.css
│   └── learnova-animations.css
├── Scripts/Learnova/
│   └── learnova-core.js
└── Models/Learnova/
    └── LearnovaViewModel.cs
Conditional Routing Strategy
For test user (ClientId = 7468047, Mode = 21):

// NEW: Koenig.Web/Helpers/LearnovaHelper.cs
public static bool ShouldUseLearnovaUI(int clientId, string mode)
{
    return clientId == 7468047 && mode == "21";
}