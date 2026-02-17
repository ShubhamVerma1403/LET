using Koenig.Web.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Koenig.Web.Controllers
{
    public class FeedbackController : BaseController
    {
        // GET: Feedback
        public ActionResult Index()
        {
            List<FeedbackModel> model = UnitOfWork.KoenigDB.get_FeedBack_All().Select(x => new FeedbackModel()
            {
                StdId = x.StdId,
                StudentName = x.StudentName,
                CountryName = x.CountryName,
                TextAnswer = x.TextAnswer,
                CourseSDate = x.CourseSDate,
                CName = x.CName,
                displaydate = x.displaydate,
                CreatedOn = x.CreatedOn,
                star = x.star
            }).ToList();

            return View(model);
        }
    }
}