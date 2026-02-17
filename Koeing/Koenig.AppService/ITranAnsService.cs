using Koenig.AppService.Dto;
using System.Collections.Generic;

namespace Koenig.AppService
{
    public interface ITranAnsService
    {
        List<Tran_CCEAns> GetAnswerByQuestionId(int courseId);
    }
}
