using Koenig.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Koenig.AppService
{
    public static class UnitOfWorkCreatorExtensions
    {
        /// <summary>
        /// Executes a query on UnitOfWork. Be aware of lazyloading is not supported. use Include("") clause.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="dbFactory"></param>
        /// <param name="func"></param>
        /// <returns></returns>
        public static T Execute<T>(this IUnitOfWorkCreator dbFactory, Func<IUnitOfWork, T> func)
        {
            using (var ctx = dbFactory.CreateUnitOfWork())
            {
                return func(ctx);
            }
        }

        public static void ExecuteCommand(this IUnitOfWorkCreator dbFactory, Action<IUnitOfWork> action)
        {
            using (var ctx = dbFactory.CreateUnitOfWork())
            {
                action(ctx);
            }
        }
    }
}
