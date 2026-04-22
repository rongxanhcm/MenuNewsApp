using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MenuNewsApp.Application;
using MenuNewsApp.Domain;

namespace MenuNewsApp.Application.Common.Interfaces
{
    public interface INewsRepository : IRepository<News> {
        Task<List<News>> GetAllWithMenuAsync(CancellationToken cancellationToken);

    }

}
