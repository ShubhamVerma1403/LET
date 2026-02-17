using Koenig.AppService.Dto;
using System.Collections.Generic;


namespace Koenig.AppService
{
    public interface ITranQueService
    {
        List<Tran_CCEQue> GetQuestionByanswerId(int courseId);
    }
}
