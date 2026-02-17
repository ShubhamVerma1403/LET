using Koenig.Dal;
using Koenig.Data.GenericRepository;
using System;

namespace Koenig.Data
{
    public interface IUnitOfWork : IDisposable
    {

        KoeingEntities KoenigDB { get; }
        CourseMasterDBEntities CourseMasterDB { get; }

        /// <summary>
        /// Save method.
        /// </summary>
        void Save();
        GenericRepository<MST_VENDOR> VendorRepository { get; }
        GenericRepository<LNK_COURSE_CERTIFICATION> LinkCourseCertificationRepository { get; }
        GenericRepository<MST_CATEGOTY_LIST> CaegoryListRepository { get; }
        GenericRepository<MST_Course> CourseRepository { get; }
        GenericRepository<SS_table_1> Sstable1Repository { get; }
        GenericRepository<SS_table_2> Sstable2Repository { get; }
        GenericRepository<tbl_ThirdParty> ThirdPartyRepository { get; }
        GenericRepository<tblMrgOpportCours> MrgOpportCoursRepository { get; }
        GenericRepository<TentativeBatch> TentativeBatchRepository { get; }
        GenericRepository<Weekend_batch> WeekendBatchRepository { get; }
        GenericRepository<Tran_CCEAns> TranAnsRepository { get; }
        GenericRepository<Tran_CCEQue> TranQueRepository { get; }
        GenericRepository<MST_COUNTRY> CountryRepository { get; }
        GenericRepository<tblCityList> CityRepository { get; }

    }
}
