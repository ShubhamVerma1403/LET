using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Koenig.Web.Models
{
    public class CostudentModel
    {
        public long StdId { get; set; }
        public int TrainerBatchId { get; set; }
        public string StudentName { get; set; }
        public string Email { get; set; }
        public string Country { get; set; }
    }
}