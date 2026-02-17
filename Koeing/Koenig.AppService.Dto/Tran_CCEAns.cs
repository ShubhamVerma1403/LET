using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Koenig.AppService.Dto
{
    class Tran_CCEAns
    {
        public int AnsId { get; set; }
        public string Answer { get; set; }
        public Nullable<System.DateTimeOffset> AnsDate { get; set; }
        public Nullable<int> TrainerId { get; set; }
        public Nullable<int> QuestionId { get; set; }
        public Nullable<System.DateTimeOffset> CreatedOn { get; set; }
        public string CreatedBy { get; set; }
        public Nullable<System.DateTimeOffset> ModifiedOn { get; set; }
        public string ModifiedBy { get; set; }
        public Nullable<int> ManagerId { get; set; }
        public Nullable<int> ResourceId { get; set; }
        public Nullable<int> SCCEId { get; set; }
        public Nullable<bool> forWebsite { get; set; }
        public Nullable<int> EmpId { get; set; }
    }
}
