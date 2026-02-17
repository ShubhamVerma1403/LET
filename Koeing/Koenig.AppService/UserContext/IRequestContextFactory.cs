using JetBrains.Annotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Koenig.AppService.UserContext
{
    public interface IRequestContextFactory
    {
        [NotNull]
        RequestContext GetCurrentContext();
    }
}
