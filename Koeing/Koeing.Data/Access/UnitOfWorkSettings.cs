using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Koenig.Data
{
    public class UnitOfWorkSettings
    {
        /// <summary>
        /// Command timeout in seconds
        /// </summary>
        public int? CommandTimeOut { get; set; }

        public string ConnectionString { get; set; }
    }
}
