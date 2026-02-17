using Microsoft.Practices.Unity;
using Koenig.AppService;
using Koenig.Common;
using Koenig.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Koenig.Edds.Controllers
{
    public class EedsController : BaseController
    {
        #region Dependency

        [Dependency]
        public IHiringRequirementService HiringRequirementService { get; set; }

        #endregion
        // GET: Eeds
        [HttpGet]
        public ActionResult Index()
        {
            //var Jobs = HiringRequirementService.GetJob();

            var JobDetails = UnitOfWork.KoenigDB.ProcJobsOnline().ToList().OrderByDescending(x=>x.Id);
         
            return View(JobDetails);
        }

        public ActionResult Details(int? id)
        {
            var JobDetails = UnitOfWork.KoenigDB.ProcGetJobDetails(id).SingleOrDefault();

            return View(JobDetails);
        }
    }
}