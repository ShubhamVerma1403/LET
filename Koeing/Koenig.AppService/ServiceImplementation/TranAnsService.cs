using Koenig.AppService.Dto;
using Koenig.AppService.Mappers;
using Koenig.AppService.Mappers.Implementation;
using Koenig.Data;
using Microsoft.Practices.Unity;
using System.Collections.Generic;
using System.Linq;

namespace Koenig.AppService.ServiceImplementation
{
    public class TranAnsService : DbFactoryHolder, ITranAnsService
    {
         public ITranAnsMapper TranAnsMapper { get; set; }

        public TranAnsService(IUnitOfWorkCreator dbFactory) : base(dbFactory)
        {
        }

        public List<Dto.Tran_CCEAns> GetAnswerByQuestionId(int QuestionId)
        {
            var items =
            DbFactory.Execute(uow => uow.TranAnsRepository.Gets(x => x.QuestionId == QuestionId)).MapToDto();
            return items;
        }
    }

}
