using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Koenig.Web.Models
{
    public class ExamVoucherModels
    {
        public List<proc_GetExam> Exam { get; set; }
        public string CurrencySymbol { get; set; }
        public int CountryId { get; set; }
    }
    public class ExamDetails
    {
        public int ExamId { get; set; }
        public string Code { get; set; }
        public string EName { get; set; }
        public string CodeName { get; set; }
    }

}