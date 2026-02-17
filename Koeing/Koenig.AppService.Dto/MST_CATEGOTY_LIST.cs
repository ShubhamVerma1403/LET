using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Koenig.AppService.Dto
{
    public class MST_CATEGOTY_LIST
    {
        public int Id { get; set; }
        public Nullable<int> TechId { get; set; }
        public Nullable<int> VendorId { get; set; }
        public string Headline { get; set; }
        public string TopText { get; set; }
        public string MetaTitle { get; set; }
        public string MetaKeywords { get; set; }
        public string MetaDescription { get; set; }
        public string CUrl { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedOn { get; set; }
        public Nullable<bool> NoIndex { get; set; }
        public string BottomText { get; set; }
        public Nullable<System.DateTime> LastCltCreationDt { get; set; }
        public Nullable<int> IsTopic { get; set; }
    }
}
