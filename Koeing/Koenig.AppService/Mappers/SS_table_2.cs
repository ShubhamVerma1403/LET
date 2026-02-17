using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Koenig.AppService.Mappers
{
    public class SS_table_2
    {
        public Nullable<int> Course_id { get; set; }
        public Nullable<int> Certificate_id { get; set; }
        public Nullable<int> Duraion { get; set; }
        public Nullable<decimal> PS_Fee { get; set; }
        public Nullable<decimal> Dubai_Fee { get; set; }
        public Nullable<decimal> ILO_Fee { get; set; }
        public Nullable<decimal> India_Fee { get; set; }
        public Nullable<bool> PS_Exam { get; set; }
        public Nullable<bool> ExamIncluded { get; set; }
        public string Remarks { get; set; }
        public Nullable<bool> Dubai_Exam { get; set; }
        public Nullable<bool> ILO_Exam { get; set; }
        public Nullable<bool> India_Exam { get; set; }
        public Nullable<int> city { get; set; }
        public Nullable<int> currency { get; set; }
        public Nullable<int> fee { get; set; }
        public Nullable<System.DateTime> Createdate { get; set; }
        public Nullable<int> IsILOCountryPrice { get; set; }
        public Nullable<decimal> ILO_ME { get; set; }
        public Nullable<decimal> ILO_Africa { get; set; }
        public Nullable<decimal> ILO_Asia { get; set; }
        public Nullable<decimal> TotalNR { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public int Id { get; set; }
    }
}
