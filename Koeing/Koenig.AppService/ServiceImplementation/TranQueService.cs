using Koenig.AppService.Dto;
using Koenig.AppService.Mappers;
using Koenig.AppService.Mappers.Implementation;
using Koenig.Data;
using Microsoft.Practices.Unity;
using System.Collections.Generic;
using System.Linq;

namespace Koenig.AppService.ServiceImplementation
{
    public class TranQueService : DbFactoryHolder, ITranQueService
    {
        public ITranAnsMapper TranAnsMapper { get; set; }

        public TranQueService(IUnitOfWorkCreator dbFactory) : base(dbFactory)
        {
        }

        public List<Dto.Tran_CCEQue> GetQuestionByanswerId(int courseId)
        {
            throw new System.NotImplementedException();
        }
    }
}
