using Koenig.AppService.UserContext;
using Koenig.Common.Configuration;
using Microsoft.Practices.Unity;
using System;
using System.Collections.Generic;
using Segment;
using Segment.Model;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Koenig.AppService.ServiceImplementation
{
    public class UserTrackingService : IUserTrackingService
    {
        [Dependency]
        public IRequestContextFactory ContextFactory { get; set; }
        [Dependency]
        public IConfiguration Configuration { get; set; }

        private void LogExceptionsRaisedBy(string methodName, Action action)
        {
            try
            {
                action();
            }
            catch (Exception ex)
            {
               // Logger.Error("Error in User Tracking - " + methodName, ex);
            }
        }

        public void TrackEvent(string eventName, IDictionary<string, object> properties = null)
        {
            LogExceptionsRaisedBy("TrackEvent", () =>
            {
                RequestContext context = ContextFactory.GetCurrentContext();

                string userId = context.UserId.HasValue ? context.UserId.ToString() : "unknown-user";

                var segmentProperties = new Properties();

                //note this will be the email address or 'api'
                segmentProperties.Add("userName", context.UserName);

                if (properties != null)
                {
                    foreach (string key in properties.Keys)
                    {
                        segmentProperties.Add(key, properties[key]);
                    }
                }

                Analytics.Client.Track(userId, eventName, segmentProperties);
            });
        }

        public void TrackPageView(string pageName, HttpRequestBase request, IDictionary<string, object> properties = null)
        {
            if (!request.IsAuthenticated)
            {
                //don't bother tracking anything for anonymous users - we get normal page views via the JS tracker anyway
                return;
            }

            LogExceptionsRaisedBy("TrackPageView", () =>
            {
                RequestContext context = ContextFactory.GetCurrentContext();

                string userId = context.UserId.HasValue ? context.UserId.ToString() : "unknown-user";
                string eventName = "Viewed " + pageName;

            });
        }

        public void Initialise()
        {
            Analytics.Initialize(Configuration.GetAppSetting("SegmentWriteKey"));
        }

    }
}
