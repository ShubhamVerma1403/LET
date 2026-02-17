using Koenig.AppService.Dto;
using System.Collections.Generic;

namespace Koenig.AppService
{
    public interface ICaegoryListService
    {

        MST_CATEGOTY_LIST GetCategoryByTechId(int techId);
        MST_CATEGOTY_LIST GetCategoryByVendorId(int vendorId);
        List<MST_CATEGOTY_LIST> GetCategoryVendorList();

        MST_CATEGOTY_LIST GetVendorDetailByUrl(string strUrl);

    }
}
