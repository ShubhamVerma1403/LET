using Koenig.AppService;
using Microsoft.Practices.Unity;
using Koenig.Data;
using Koenig.Github4trainers.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Koenig.Github4trainers
{

   
    public class SelectHelper
    {
        #region Fields
        /// <summary>_unit of work</summary>
        private static readonly UnitOfWork _unitOfWork = new UnitOfWork();

        //[Dependency]
        //public  IAppService AppService { get; set; }

        //private  IUnitOfWork _unitOfWorkSP;
        //public  IUnitOfWork UnitOfWork
        //{
        //    get
        //    {
        //        if (_unitOfWorkSP == null)
        //        {
        //            _unitOfWorkSP = AppService.GetUnitOfWork();
        //        }

        //        return _unitOfWorkSP;
        //    }
        //}

        #endregion Fields
        public static List<SelectListItem> SelectVendor()
        {
            var list = _unitOfWork.KoenigDB.ProcQmsMasterMvc(1,0,0,"").ToArray();
            return list.Select(x => new SelectListItem
            {
                Text = x.VendorName,
                Value = x.VendorId.ToString()
            }).ToList();
        }

        
    }
}