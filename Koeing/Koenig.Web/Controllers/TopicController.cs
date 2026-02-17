using Koenig.AppService;
using Koenig.Data;
using Koenig.Web.Mapping;
using Koenig.Web.Models;
using Microsoft.Practices.Unity;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web.Mvc;
using System.Web.Script.Serialization;

namespace Koenig.Web.Controllers
{
    public class TopicController : BaseController
    {
        // GET: Topic
        public ActionResult Index(string courseUrl)
        {
            TopicModel model = new TopicModel();
           
            var vm = UnitOfWork.KoenigDB.GetTopicDetails(courseUrl).SingleOrDefault();
            if (vm != null)
            {
                model = new TopicModel()
                {
                    CName = vm.CName,
                    CID = vm.CID,
                    CourseURL = vm.CourseURL,
                    DisplayName = vm.DisplayName,
                    MetaTitle = vm.MetaTitle,
                    MetaKeyword = vm.MetaKeyword,
                    MetaDescription=vm.MetaDescription,
                    TBTFlag=vm.TBTFlag,
                    NoIndex=vm.NoIndex,
                    Description = vm.Description,

                    SubTopic = UnitOfWork.KoenigDB.GetSubTopic(vm.CID).Select(z => new SubTopic()
                    {
                        topicName=z.topicName
                    }).ToList(),
                };
            }
            return View("Index", model);
        }
    }
}