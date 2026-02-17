using Koenig.Dal;
using Koenig.Data.GenericRepository;
using System;
using System.Collections.Generic;
using System.Data.Entity.Validation;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Koenig.Data
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly KoeingEntities _context = null;
        private readonly CourseMasterDBEntities _Cocontext = null;

        #region Private member variables...

        private GenericRepository<MST_VENDOR> _vendorRepository;
        private GenericRepository<LNK_COURSE_CERTIFICATION> _linkCourseCertification;
        private GenericRepository<MST_CATEGOTY_LIST> _caegoryListRepository;
        private GenericRepository<MST_Course> _courseRepository;
        private GenericRepository<SS_table_1> _sstable1Repository;
        private GenericRepository<SS_table_2> _sstable2Repository;
        private GenericRepository<tbl_ThirdParty> _thirdPartyRepository;
        private GenericRepository<tblMrgOpportCours> _mrgOpportCoursRepository;
        private GenericRepository<TentativeBatch> _tentativeBatchRepository;
        private GenericRepository<Weekend_batch> _weekendBatchRepository;
        private GenericRepository<Tran_CCEAns> _tranAnsRepository;
        private GenericRepository<Tran_CCEQue> _tranQueRepository;
        private GenericRepository<MST_COUNTRY> _countryRepository;
        private GenericRepository<tblCityList> _cityRepository;


        #endregion

        public UnitOfWork()
        {
            _context = new KoeingEntities();
            _Cocontext = new CourseMasterDBEntities();
        }

        public KoeingEntities KoenigDB
        {
            get
            {
                return _context;
            }
        }
        public CourseMasterDBEntities CourseMasterDB
        {
            get
            {
                return _Cocontext;
            }
        }



        #region Properties

        public GenericRepository<MST_VENDOR> VendorRepository
        {
            get
            {
                if (this._vendorRepository == null)
                {
                    this._vendorRepository = new GenericRepository<MST_VENDOR>(_context);
                }
                return _vendorRepository;
            }

        }

        public GenericRepository<LNK_COURSE_CERTIFICATION> LinkCourseCertificationRepository
        {
            get
            {
                if (this._linkCourseCertification == null)
                {
                    this._linkCourseCertification = new GenericRepository<LNK_COURSE_CERTIFICATION>(_context);
                }
                return _linkCourseCertification;
            }

        }

        public GenericRepository<MST_CATEGOTY_LIST> CaegoryListRepository
        {
            get
            {
                if (this._caegoryListRepository == null)
                {
                    this._caegoryListRepository = new GenericRepository<MST_CATEGOTY_LIST>(_context);
                }
                return _caegoryListRepository;
            }
        }

        public GenericRepository<MST_Course> CourseRepository
        {
            get
            {
                if (this._courseRepository == null)
                {
                    this._courseRepository = new GenericRepository<MST_Course>(_context);
                }
                return _courseRepository;
            }
        }

        public GenericRepository<SS_table_1> Sstable1Repository
        {
            get
            {
                if (this._sstable1Repository == null)
                {
                    this._sstable1Repository = new GenericRepository<SS_table_1>(_context);
                }
                return _sstable1Repository;
            }
        }
        public GenericRepository<SS_table_2> Sstable2Repository
        {
            get
            {
                if (this._sstable2Repository == null)
                {
                    this._sstable2Repository = new GenericRepository<SS_table_2>(_context);
                }
                return _sstable2Repository;
            }
        }

        public GenericRepository<tbl_ThirdParty> ThirdPartyRepository
        {
            get
            {
                if (this._thirdPartyRepository == null)
                {
                    this._thirdPartyRepository = new GenericRepository<tbl_ThirdParty>(_context);
                }
                return _thirdPartyRepository;
            }
        }

        public GenericRepository<tblMrgOpportCours> MrgOpportCoursRepository
        {
            get
            {
                if (this._mrgOpportCoursRepository == null)
                {
                    this._mrgOpportCoursRepository = new GenericRepository<tblMrgOpportCours>(_context);
                }
                return _mrgOpportCoursRepository;
            }
        }

        public GenericRepository<TentativeBatch> TentativeBatchRepository
        {
            get
            {
                if (this._tentativeBatchRepository == null)
                {
                    this._tentativeBatchRepository = new GenericRepository<TentativeBatch>(_context);
                }
                return _tentativeBatchRepository;
            }
        }

        public GenericRepository<Weekend_batch> WeekendBatchRepository
        {
            get
            {
                if (this._weekendBatchRepository == null)
                {
                    this._weekendBatchRepository = new GenericRepository<Weekend_batch>(_context);
                }
                return _weekendBatchRepository;
            }
        }

        public GenericRepository<Tran_CCEAns> TranAnsRepository
        {
            get
            {
                if (this._tranAnsRepository == null)
                {
                    this._tranAnsRepository = new GenericRepository<Tran_CCEAns>(_context);
                }
                return _tranAnsRepository;
            }
        }

        public GenericRepository<Tran_CCEQue> TranQueRepository
        {
            get
            {
                if (this._tranQueRepository == null)
                {
                    this._tranQueRepository = new GenericRepository<Tran_CCEQue>(_context);
                }
                return _tranQueRepository;
            }
        }

        public GenericRepository<MST_COUNTRY> CountryRepository
        {
            get
            {
                if(this._countryRepository == null)
                {
                    this._countryRepository = new GenericRepository<MST_COUNTRY>(_context);
                }

                return _countryRepository;
            }
        }

        public GenericRepository<tblCityList> CityRepository
        {
            get
            {
                if(this._cityRepository == null)
                {
                    this._cityRepository = new GenericRepository<tblCityList>(_context);
                }

                return _cityRepository;
            }
        }

        #endregion

        #region Public member methods...

        /// <summary>
        /// Save method.
        /// </summary>
        public void Save()
        {
            try
            {
                _context.SaveChanges();
            }
            catch (DbEntityValidationException e)
            {
                var outputLines = new List<string>();
                foreach (var eve in e.EntityValidationErrors)
                {
                    outputLines.Add(string.Format("{0}: Entity of type \"{1}\" in state \"{2}\" has the following validation errors:", DateTime.Now, eve.Entry.Entity.GetType().Name, eve.Entry.State));
                    foreach (var ve in eve.ValidationErrors)
                    {
                        outputLines.Add(string.Format("- Property: \"{0}\", Error: \"{1}\"", ve.PropertyName, ve.ErrorMessage));
                    }
                }
                System.IO.File.AppendAllLines(@"C:\errors.txt", outputLines);

                throw e;
            }
        }

        #endregion Public member methods...

        #region Implementing IDiosposable...

        #region private dispose variable declaration...

        private bool disposed = false;

        #endregion private dispose variable declaration...

        /// <summary>
        /// Protected Virtual Dispose method
        /// </summary>
        /// <param name="disposing"></param>
        protected virtual void Dispose(bool disposing)
        {
            if (!this.disposed)
            {
                if (disposing)
                {
                    Debug.WriteLine("UnitOfWork is being disposed");
                    _context.Dispose();
                }
            }
            this.disposed = true;
        }

        /// <summary>
        /// Dispose method
        /// </summary>
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        #endregion Implementing IDiosposable...

    }
}
