using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using Koenig.AppService;
using Koenig.Github4trainers.Models;
using Microsoft.Practices.Unity;

namespace Koenig.Github4trainers.Controllers
{
    public class AccountController : Controller
    {
        #region Dependency
        //[Dependency]
        //public IStudentDetailsService StudentDetailsService { get; set; }

        #endregion

        // GET: Accont Login
        [HttpGet]
        public ActionResult Login(string returnUr)
        {
            ViewBag.ReturnUrl = returnUr;
            return View();
        }

        // POST: /Account/Login
        //////[HttpPost]
        //////[AllowAnonymous]
        //////[ValidateAntiForgeryToken]
        //////public async Task<ActionResult> Login(LoginViewModel model, string returnUrl)
        //////{
        //////    if (!ModelState.IsValid)
        //////    {
        //////        return View(model);
        //////    }

        //////    // This doesn't count login failures towards account lockout
        //////    // To enable password failures to trigger account lockout, change to shouldLockout: true
        //////    var result = await SignInManager.PasswordSignInAsync(model.Email, model.Password, model.RememberMe, shouldLockout: false);
        //////    switch (result)
        //////    {
        //////        case SignInStatus.Success:
        //////            {
        //////             //   UpdateUserLogin_Result _uUser = _customContext.UpdateUserLogin(model.Email).First(); Session["LoginUserPic"] = _uUser.ProfileImage;
        //////                HttpContext.Session["UserLastLoginTime"] = string.Format("{0:dd MMMM H:mm}", _uUser.LoginDate);
        //////                HttpContext.Session["UserId"] = _uUser.Id;
        //////                HttpContext.Session["UserName"] = _uUser.FirstName + " " + Convert.ToString(_uUser.LastName);
        //////                HttpContext.Session["Designation"] = _uUser.Designation;
        //////                var _userNotifications = _customContext.UserNotifications.Where(f => f.UserId == _uUser.Id || f.UserId == null && f.ExpireDate > DateTime.Now);
        //////                HttpContext.Session["UserNotificationCount"] = _userNotifications.Count();
        //////                HttpContext.Session["UserNotifications"] = _userNotifications;
        //////                return RedirectToLocal(returnUrl == null ? "/home/dashboard" : returnUrl);
        //////            }
        //////        case SignInStatus.LockedOut:
        //////            return View("Lockout");
        //////        case SignInStatus.RequiresVerification:
        //////            return RedirectToAction("SendCode", new { ReturnUrl = returnUrl, RememberMe = model.RememberMe });
        //////        case SignInStatus.Failure:
        //////        default:
        //////            {
        //////                //Noty.Add(new Notification() { Message = "Password is not matched. try again", Timeout = 4500, Type = "error" });
        //////                //TempData["Notification"] = Noty;
        //////                return View(@"~\\Views\\Home\\Index.cshtml", new LoginViewModel { Email = model.Email, Password = model.Password });
        //////            }
        //////    }
        //////}




        /// <summary>
        ///  // GET: /Account/Register
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public ActionResult Register()
        {
            return View();
        }

    }
}