using Koenig.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;

namespace Koenig.Web.Controllers
{
    [RoutePrefix("api/Student")]
    public class StudentApiController : ApiController
    {
        [HttpGet,HttpPost]
        [Route("GetStudentLogin")]
        public async Task<IHttpActionResult> GetCourseDetail(string username, string password)
        {
            using (var db = new KoeingEntities())
            {
                var result = await Task.Run(() => db.MST_STUDENTDETAILS.Where(x => (x.StdLoginId == username || x.Email == username) && x.StdPwd == password).FirstOrDefault());
                if (result != null)
                {

                    return Ok(true);
                }
                else
                {
                    return Ok(false);

                }

            }

        }
    }
}
