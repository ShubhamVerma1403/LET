using DataTables.Mvc;
using System.Web.Mvc;

namespace Koenig.Web.App_Start
{
    public class ModelBinderConfig
    {
        public static void RegisterModelBinders()
        {
            ModelBinders.Binders.Add(typeof(IDataTablesRequest), new DataTablesBinder());
           
        }
    }
}