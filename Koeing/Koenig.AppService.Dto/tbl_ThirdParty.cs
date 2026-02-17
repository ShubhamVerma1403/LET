using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Koenig.AppService.Dto
{
    public class tbl_ThirdParty
    {
        public int ID { get; set; }
        public Nullable<int> CCE { get; set; }
        public Nullable<int> COURSEID { get; set; }
        public Nullable<System.DateTimeOffset> STARTDATE { get; set; }
        public Nullable<System.DateTimeOffset> ENDDATE { get; set; }
        public Nullable<decimal> DURATION { get; set; }
        public Nullable<int> DELIVERYTYPE { get; set; }
        public Nullable<int> LOCATION { get; set; }
        public Nullable<int> CORPERATEID { get; set; }
        public string ASSIGNMENTID { get; set; }
        public Nullable<int> CURRENCY { get; set; }
        public Nullable<decimal> MRP { get; set; }
        public Nullable<decimal> KOENIGS_REBATE { get; set; }
        public string REMARKS { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<int> Modifiedby { get; set; }
        public Nullable<System.DateTime> ModifiedOn { get; set; }
        public Nullable<bool> isActive { get; set; }
        public string TimeZone { get; set; }
        public Nullable<decimal> Hours { get; set; }
        public string StartTime { get; set; }
        public string zone { get; set; }
    }
}
