using JetBrains.Annotations;
using Koenig.AppService.Models;

namespace Koenig.AppService.UserContext
{
    public class RequestContext
    {
        [CanBeNull]
        public Customer User { get; set; }

        public string UserName
        {
            get
            {
                if (User != null)
                {
                    return User.Email;
                }
                return "unknown-user";
            }
        }

        public int? UserId
        {
            get
            {
                if (User != null)
                {
                    return User.CustomerId;
                }

                return null;
            }
        }
    }
}
