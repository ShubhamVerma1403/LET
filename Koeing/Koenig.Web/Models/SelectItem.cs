using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Koenig.Web.Models
{
    public class SelectItem
    {
        #region Properties

        /// <summary>
        /// Code
        /// </summary>      
        public string Code { get; set; }

        /// <summary>
        /// Select Id
        /// </summary>      
        public int Id { get; set; }

        /// <summary>
        /// Select Name
        /// </summary>      
        public string Name { get; set; }

        /// <summary>
        /// Is Selected
        /// </summary>      
        public bool Selected { get; set; }

        #endregion Properties
    }
}