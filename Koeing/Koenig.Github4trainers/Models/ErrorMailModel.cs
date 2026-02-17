using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Koenig.Github4trainers.Models
{
    public class ErrorMailModel
    {
        public string QuestionDetail { get; set; }
        public string Email { get; set; }
        public string Description { get; set; }
    }
}