using JARVIS.Domain.Ports.Repositories;
using JARVIS.Infrastructure.MSSQL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JARVIS.Infrastructure.Repositories
{
    public class AssignmentRepository : IAssignmentRepository
    {
        /// <summary>
        /// DataContext
        /// </summary>
        private readonly DataContext _dataContext;


        /// <summary>
        /// OrderRepository
        /// </summary>
        /// <param name="_context"></param>
        public AssignmentRepository(DataContext _context) { _dataContext = _context; }

        public Task<IEnumerable<object>> GetAllAsync()
        {
            throw new NotImplementedException();
        }
    }
}
