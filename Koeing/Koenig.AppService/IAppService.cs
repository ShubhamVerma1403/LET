using Koenig.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Koenig.AppService
{
    public interface IAppService
    {
        IUnitOfWork GetUnitOfWork();
       // IEmailService GetEmailService();
    }
}
