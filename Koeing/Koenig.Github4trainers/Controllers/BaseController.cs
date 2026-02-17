using Koenig.AppService;
using Koenig.AppService.Dto;
using Koenig.Data;
using Microsoft.Practices.Unity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Koenig.Github4trainers.Controllers
{
    public class BaseController : Controller
    {
       [Dependency]
        public IAppService AppService { get; set; }

        private IUnitOfWork _unitOfWork;
        public IUnitOfWork UnitOfWork
        {
            get
            {
                if (_unitOfWork == null)
                {
                    _unitOfWork = AppService.GetUnitOfWork();
                }

                return _unitOfWork;
            }
        }
        public string GetBaseUrl()
        {
            var request = HttpContext.Request;
            var appUrl = HttpRuntime.AppDomainAppVirtualPath;

            if (!string.IsNullOrWhiteSpace(appUrl)) appUrl += "/";

            var baseUrl = string.Format("{0}://{1}{2}", request.Url.Scheme, request.Url.Authority, appUrl);

            return baseUrl.TrimEnd('/') + '/';
        }
    }
}