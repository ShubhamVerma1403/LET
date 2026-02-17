using dto = Koenig.AppService.Dto;
using Koenig.Web.Models;
using Koenig.AppService.Dto;
using System.Collections.Generic;

namespace Koenig.Web.Mapping
{
    public class MappingHelper
    {
        #region Vendor 

        public static List<VendorViewModel> Translate(List<dto.MST_VENDOR> items)
        {
            List<VendorViewModel> vendors = new List<VendorViewModel>();
            foreach (var item in items)
            {
                vendors.Add(Translate(item));
            }

            return vendors;
        }

        public static VendorViewModel Translate(MST_VENDOR vendors)
        {
            VendorViewModel vendor = new VendorViewModel();

            if (vendors == null)
            {
                return vendor;
            }

            vendor.VId = vendors.VId;
            vendor.VName = vendors.VName;
            vendor.VLogoPath = vendors.VLogoPath;
            vendor.frequency = vendors.frequency;

            return vendor;
        }


        #endregion


        #region Category  

        public static List<CategoryViewModel> Translate(List<dto.MST_CATEGOTY_LIST> items)
        {
            List<CategoryViewModel> categores = new List<CategoryViewModel>();
            foreach (var item in items)
            {
                categores.Add(Translate(item));
            }

            return categores;
        }

        public static CategoryViewModel Translate(MST_CATEGOTY_LIST cate)
        {
            CategoryViewModel category = new CategoryViewModel();

            if (cate == null)
            {
                return category;
            }

            category.Id = cate.Id;
            category.TechId = cate.TechId;
            category.VendorId = cate.VendorId;
            category.Headline = cate.Headline;
            category.TopText = cate.TopText;
            category.MetaTitle = cate.MetaTitle;
            category.MetaKeywords = cate.MetaKeywords;
            category.MetaDescription = cate.MetaDescription;
            category.CUrl = cate.CUrl;
            category.BottomText = cate.BottomText;

            return category;
        }


        #endregion


        #region Fee

        /// <summary>
        /// Given a list of DefectType data models, returns a list of DefectType ViewModels
        /// </summary>
        /// <param name="defectTypes"></param>
        /// <returns></returns>
        //public static List<CourseSsTable2> Translate(List<SS_table_2> ssTable2)
        //{
        //    List<CourseSsTable2> ssTableModels = new List<CourseSsTable2>();

        //    foreach (var item in ssTable2)
        //    {
        //        defectTypeModels.Add(Translate(item));
        //    }

        //    return defectTypeModels;
        //}

        /// <summary>
        /// Given a DefectType data model, returns a DefectType view model
        /// </summary>
        /// <param name="defectType"></param>
        /// <returns></returns>
        public static CourseSsTable2 Translate(SS_table_2 ssTable2)
        {
            CourseSsTable2 ssTable2Model = new CourseSsTable2();

            if (ssTable2 == null)
            {
                return ssTable2Model;
            }

            ssTable2Model.PsFee = ssTable2.PS_Fee;
            ssTable2Model.IndiaFee = ssTable2.India_Fee;
            ssTable2Model.DubaiFee = ssTable2.Dubai_Fee;
            ssTable2Model.IloFee = ssTable2.ILO_Fee;

            return ssTable2Model;
        }

        #endregion

        

    }
}