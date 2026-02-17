using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Koenig.AppService
{
    public interface IUserTrackingService
    {
        void TrackEvent(string eventName, IDictionary<string, object> properties = null);
        void TrackPageView(string pageName, HttpRequestBase request, IDictionary<string, object> properties = null);
        void Initialise();
    }
}
