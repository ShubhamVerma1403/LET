using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Koenig.AppService.Dto
{
    public class MST_VENDOR
    {
        public int VId { get; set; }
        public string VName { get; set; }
        public string VLogoPath { get; set; }
        public string Cost1 { get; set; }
        public string Cost2 { get; set; }
        public string Cost3 { get; set; }
        public Nullable<int> CREATEDBY { get; set; }
        public Nullable<System.DateTime> CREATEDDATE { get; set; }
        public Nullable<int> UPDATEDBY { get; set; }
        public Nullable<System.DateTime> UPDATEDDATE { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public string DESCRIPTION { get; set; }
        public string VSignature { get; set; }
        public string AuthorizedForDubai { get; set; }
        public Nullable<bool> India { get; set; }
        public Nullable<bool> Dubai { get; set; }
        public Nullable<bool> International { get; set; }
        public string FileUrl { get; set; }
        public string pptUrl { get; set; }
        public string VideoUrl { get; set; }
        public Nullable<System.DateTime> FileupdationDate { get; set; }
        public Nullable<int> Fileupdationby { get; set; }
        public Nullable<bool> IsAuthorised { get; set; }
        public Nullable<decimal> frequency { get; set; }
        public string ClientID { get; set; }
        public string Url { get; set; }
        public string WebinarClientID { get; set; }
        public Nullable<int> DPartner { get; set; }
        public bool C_1Partner { get; set; }
        public bool NotPublish { get; set; }
    }
}
