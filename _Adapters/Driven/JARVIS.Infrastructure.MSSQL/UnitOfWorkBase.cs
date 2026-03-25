using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JARVIS.Infrastructure.MSSQL
{

    /// <summary>
    /// UnitOfWorkBase
    /// </summary>
    public class UnitOfWorkBase
    {
        /// <summary>
        /// _context
        /// </summary>
        private readonly DataContext _context;

        /// <summary>
        /// UnitOfWork
        /// </summary>
        /// <param name="context"></param>
        public UnitOfWorkBase(DataContext context)
        {
            _context = context;

        }

        /// <summary>
        /// BeginTransaction
        /// </summary>
        /// <returns></returns>
        public async Task BeginTransaction()
        {
            await _context.BeginTransaction();
        }

        /// <summary>
        /// Commit
        /// </summary>
        /// <returns></returns>
        public async Task Commit()
        {
            await _context.Commit();
        }

        /// <summary>
        /// Rollback
        /// </summary>
        /// <returns></returns>
        public async Task Rollback()
        {
            await _context.Rollback();
        }


        /// <summary>
        /// DisposeAsync
        /// </summary>
        /// <returns></returns>
        public async ValueTask DisposeAsync()
        {
            await _context.DisposeAsync();
        }


    }

}
