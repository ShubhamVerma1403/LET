using Koenig.AppService;
using Koenig.Web.Mapping;
using Koenig.Web.Models;
using Microsoft.Practices.Unity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Koenig.Web.Controllers
{
    public class NavigationController : BaseController
    {
        #region Dependency

        [Dependency]
        public ICourseService CourseService { get; set; }
        [Dependency]
        public IVendorService VendorService { get; set; }
        [Dependency]
        public ICaegoryListService CaegoryListService { get; set; }

        #endregion Dependency


        // GET: Navigation
        //[ChildActionOnly]
        //  [HttpGet]
        //[OutputCache(Duration = 8000)]
        public async Task<ActionResult> TopMenu()
        {
            return PartialView("~/Views/Shared/_TopMenu.cshtml");
        }

        [OutputCache(Duration = 8000, VaryByParam = "TopMenuSecond")]
        public ActionResult TopMenuSecond()
        {

            List<MenuViewModel> model = new List<MenuViewModel>();

            var categorylist = MappingHelper.Translate(CaegoryListService.GetCategoryVendorList());
            var vendorList = MappingHelper.Translate(VendorService.GetVendors().Where(x => x.IsActive == true).OrderByDescending(o => o.frequency).Take(10).ToList());
            var query = from cat in categorylist
                        join vendor in vendorList
                         on cat.VendorId
                         equals vendor.VId
                        select new
                        {
                            cat.VendorId,
                            cat.CUrl,
                            vendor.VName,
                            vendor.frequency
                        };
            model = query.Select(x => new MenuViewModel()
            {
                VendorName = x.VName,
                VendorUrl = x.CUrl.Replace(".aspx", ""),
                frequency = x.frequency,
                CourseUrl = CourseService.GetCourseListByVenderId(x.VendorId).OrderByDescending(z => z.Frequency).Take(15).Select(y => new MenuCourseModel()
                {
                    CourseName = y.CName,
                    CourseUrl = y.CourseURL.Replace(".aspx", "")

                }).ToList()
            }).OrderByDescending(d => d.frequency).ToList();
            return PartialView("~/Views/Shared/_TopMenu.cshtml", model);
        }
    }
}