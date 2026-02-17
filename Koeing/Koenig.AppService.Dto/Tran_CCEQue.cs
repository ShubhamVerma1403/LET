using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Koenig.AppService.Dto
{
    public class Tran_CCEQue
    {
        public int QuestionId { get; set; }
        public string TechId { get; set; }
        public string CourseId { get; set; }
        public Nullable<System.DateTimeOffset> QuesDate { get; set; }
        public string Question { get; set; }
        public string CType { get; set; }
        public Nullable<System.DateTimeOffset> UpdatedAnsDate { get; set; }
        public Nullable<bool> QueryClosed { get; set; }
        public Nullable<System.DateTimeOffset> CreatedOn { get; set; }
        public string CreatedBy { get; set; }
        public Nullable<System.DateTimeOffset> ModifiedOn { get; set; }
        public string ModifiedBy { get; set; }
        public Nullable<bool> forWebsite { get; set; }
        public Nullable<int> EmpId { get; set; }
        public Nullable<int> RoleId { get; set; }
        public Nullable<int> VendorId { get; set; }
        public Nullable<int> Priority { get; set; }
        public string filePath { get; set; }
    }
}
