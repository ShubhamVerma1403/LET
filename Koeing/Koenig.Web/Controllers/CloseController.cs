using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Microsoft.Practices.Unity;
using Koenig.Web.Utility;
using Koenig.AppService;
using System.Globalization;
using Koenig.Web.Models;
using Koenig.Web.Helpers;

namespace Koenig.Web.Controllers
{
    public class CloseController : BaseController
    {
        string MacIp = "";
        string IP = "";
        #region Dependency

        public CloseController()
        {
            MacIp = SelectHelper.GetMacAddress();
            IP = SelectHelper.GetIP();
        }
        [Dependency]
        public ICourseService CourseService { get; set; }

        [Dependency]
        public ISsTable2Service SsTable2Service { get; set; }
        [Dependency]
        public IVendorService VendorService { get; set; }
        [Dependency]
        public ICaegoryListService CaegoryListService { get; set; }

        #endregion Dependency

        public ActionResult RequestTrialClassILO(RequestTrialClassILOModel model)
        {
            TextInfo textInfo1 = new CultureInfo("en-US", false).TextInfo;
            String Paymenturl = "";
            String country = "india";
            String City = null;
            string gclid = "";
            if (TempData["gclid"] != null)
            {
                gclid = "?" + Convert.ToString(TempData["gclid"]);
                TempData.Keep("gclid");
            }
            string gclid_Session = "";
            if (Session["gclid"] != null)
            {
                gclid_Session = " , " + Session["gclid"].ToString();
            }

            if (model.Country != null)
            {
                country = textInfo1.ToTitleCase(model.Country);
            }
            if (model.City != null)
            {
                if (model.CountryId == 93)
                    City = textInfo1.ToTitleCase(model.City);

            }
            else
            {
                City = null;
            }


            try
            {


                string pageurl = string.Empty;
                string _pageurl = Request.UrlReferrer.ToString();//GetCurrentUrl();
                if (_pageurl.Contains("?"))
                {
                    pageurl = _pageurl.Split('?')[0];
                }
                else
                {
                    pageurl = _pageurl;
                }
                pageurl = pageurl + gclid + gclid_Session;

                var remark = "Time Zone:-" + model.TimeZone + ": its is close by client";
                var VendorId = UnitOfWork.CourseMasterDB.MST_Course.Where(x => x.CId == model.CourseId).Select(x => x.VendorId).FirstOrDefault();
                string IsUrlReferrer = string.Empty;
                if (Session["IsUrlReferrer"] != null)
                {
                    IsUrlReferrer = Convert.ToString(Session["IsUrlReferrer"]);
                }
                var a = clsEnquiry.InsertIntoEnquiry_Result(model.Name, model.Email, model.Phone, model.Country, pageurl, model.City, remark, VendorId, null, null, model.CountryId, model.CityId, false, IP, MacIp, 0);
                var _pageurl2 = Request.UrlReferrer.ToString().Split('?').FirstOrDefault();
                if (a.IsVerified)
                {
                    MailUtility.send_email_toinfo_forTrialClassILO(model, country, City, _pageurl2);
                }

            }
            catch (Exception ex)
            {


            }

            return Json(model);

        }
        public ActionResult CloseBuyNow(BookNowModel model)
        {
            TextInfo textInfo1 = new CultureInfo("en-US", false).TextInfo;
            String Paymenturl = "";
            String country = "india";
            String City = null;
            string gclid = "";
            if (TempData["gclid"] != null)
            {
                gclid = "?" + Convert.ToString(TempData["gclid"]);
                TempData.Keep("gclid");
            }
            string gclid_Session = "";
            if (Session["gclid"] != null)
            {
                gclid_Session = " , " + Session["gclid"].ToString();
            }

            if (model.Country != null)
            {
                country = textInfo1.ToTitleCase(model.Country);
            }
            if (model.City != null)
            {
                if (model.CountryId == 93)
                    City = textInfo1.ToTitleCase(model.City);

            }
            else
            {
                City = null;
            }


            try
            {


                string pageurl = string.Empty;
                string _pageurl = Request.UrlReferrer.ToString();//GetCurrentUrl();
                if (_pageurl.Contains("?"))
                {
                    pageurl = _pageurl.Split('?')[0];
                }
                else
                {
                    pageurl = _pageurl;
                }
                pageurl = pageurl + gclid + gclid_Session;

                var remark = "Time Zone:-" + model.TimeZone + ": its is close by client";
                var VendorId = UnitOfWork.CourseMasterDB.MST_Course.Where(x => x.CId == model.CourseId).Select(x => x.VendorId).FirstOrDefault();
                string IsUrlReferrer = string.Empty;
                if (Session["IsUrlReferrer"] != null)
                {
                    IsUrlReferrer = Convert.ToString(Session["IsUrlReferrer"]);
                }
                var a = clsEnquiry.InsertIntoEnquiry_Result(model.Name, model.Email, model.Phone, model.Country, pageurl, model.City, remark, VendorId, null, null, model.CountryId, model.CityId, false, IP, MacIp, 0);
                var _pageurl2 = Request.UrlReferrer.ToString().Split('?').FirstOrDefault();
                if (a.IsVerified)
                {
                    MailUtility.send_email_toinfo_forBookNow(model, country, City, _pageurl2, 0);
                }

            }
            catch (Exception ex)
            {


            }

            return Json(model);

        }

    }
}