using Koenig.AppService.Dto;
using System.Collections.Generic;

namespace Koenig.AppService
{
    public interface IVendorService
    {
        List<MST_VENDOR> GetVendors();

        MST_VENDOR GetVendorByVendorId(int? vendorId);

    }
}
