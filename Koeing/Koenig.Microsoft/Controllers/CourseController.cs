using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Koenig.Microsoft.Mapping;
using Koenig.Microsoft.Models;

namespace Koenig.Microsoft.Controllers
{
    public class CourseController : BaseController
    {
        // GET: Course
        [Route("Course/{course}")]
        public ActionResult Index(string course)
        {
            CourseViewModel model = new CourseViewModel();
            var vm = UnitOfWork.KoenigDB.ProcMicrosoftCourse().Where(x => x.CourseURL == course+".aspx").SingleOrDefault();//UnitOfWork.KoenigDB.ProcMicrosoftCourse().ToList();

            if(vm!=null)
            {
                model = new CourseViewModel()
                {
                    CourseId = vm.CourseId,
                    CourseName = vm.CourseName,
                    CourseURL = vm.CourseURL,
                    MetaTitle = vm.MetaTitle,
                    MetaKeyword = vm.MetaKeyword,
                    MetaDescription = vm.MetaDescription,
                    OldIndiaFee = vm.OldIndiaFee * 72,
                    IndiaFee = vm.IndiaFee * 72,
                    OldDubaiFee = vm.OldDubaiFee,
                    DubaiFee = vm.DubaiFee,
                    CourseIntro = vm.CourseIntro,
                    CouseAudience = vm.CouseAudience,
                    CoursePreRequisites = vm.CoursePreRequisites,
                    IsWorkshop = vm.IsWorkshop,
                    UploadFilePath = (vm.UploadFilePath == null ? "" : vm.UploadFilePath.Replace("~/Sync_data/Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("~/Sync_Data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("/Sync_data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("/Sync_data/Forms/CRM/Files/FreelancerCourseContent", "/CourseContent/custom/").Replace("../Sync_data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/Freelancer/", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("/Forms/CRM/Files/Freelancer/", "/CourseContent/custom/").Replace("/Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("../Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("../Forms/CRM/Files/FreelancerCourseContent", "/CourseContent/custom/").Replace("/Sync_data/NCP/Content", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/FreelancerCourseContent/", "/coursecontent/custom/")),
                    StDuration = vm.StDuration,
                    DateFees = UnitOfWork.KoenigDB.ProcMicrosoftSSTable1(vm.CourseId).Where(y => y.Location != "Dubai").Select(z => new CourseFeeViewModel()
                    {
                        CourseId = z.CourseId,
                        Duraion = z.Duraion,
                        Location = z.Location,
                        StartDate = z.StartDate ?? DateTime.Now,
                        EndDate = z.EndDate ?? DateTime.Now,
                    }).ToList()

                };

            }

           // var model = MappingHelper.Translate(UnitOfWork.KoenigDB.ProcMicrosoftCourse().Where(x => x.CourseURL == course).SingleOrDefault());

            return View(model);
        }

        [Route("DubaiCourse/{course}")]
        public ActionResult CourseDetail(string course)
        {
            CourseViewModel model = new CourseViewModel();
            var vm = UnitOfWork.KoenigDB.ProcMicrosoftCourse().Where(x => x.CourseURL == course + ".aspx").SingleOrDefault();//UnitOfWork.KoenigDB.ProcMicrosoftCourse().ToList();

            if (vm != null)
            {
                model = new CourseViewModel()
                {
                    CourseId = vm.CourseId,
                    CourseName = vm.CourseName,
                    CourseURL = vm.CourseURL,
                    MetaTitle = vm.MetaTitle,
                    MetaKeyword = vm.MetaKeyword,
                    MetaDescription = vm.MetaDescription,
                    OldIndiaFee = vm.OldIndiaFee * 72,
                    IndiaFee = vm.IndiaFee * 72,
                    OldDubaiFee = vm.OldDubaiFee,
                    DubaiFee = vm.DubaiFee,
                    CourseIntro = vm.CourseIntro,
                    CouseAudience = vm.CouseAudience,
                    CoursePreRequisites = vm.CoursePreRequisites,
                    IsWorkshop = vm.IsWorkshop,
                    UploadFilePath = (vm.UploadFilePath == null ? "" : vm.UploadFilePath.Replace("~/Sync_data/Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("~/Sync_Data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("/Sync_data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("/Sync_data/Forms/CRM/Files/FreelancerCourseContent", "/CourseContent/custom/").Replace("../Sync_data/Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/Freelancer/", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("/Forms/CRM/Files/Freelancer/", "/CourseContent/custom/").Replace("/Forms/CRM/Files/FreelancerCourseContent/", "/CourseContent/custom/").Replace("../Forms/CRM/Files/Freelancer", "/CourseContent/custom/").Replace("../Forms/CRM/Files/FreelancerCourseContent", "/CourseContent/custom/").Replace("/Sync_data/NCP/Content", "/CourseContent/custom/").Replace("~/Sync_data/Forms/CRM/Files/FreelancerCourseContent/", "/coursecontent/custom/")),
                    StDuration = vm.StDuration,
                    DateFees = UnitOfWork.KoenigDB.ProcMicrosoftSSTable1(vm.CourseId).Where(y => y.Location == "Dubai").Select(z => new CourseFeeViewModel()
                    {
                        CourseId = z.CourseId,
                        Duraion = z.Duraion,
                        Location = z.Location,
                        StartDate = z.StartDate ?? DateTime.Now,
                        EndDate = z.EndDate ?? DateTime.Now,
                    }).ToList()

                };

            }

            return View(model);
        }

    }
}