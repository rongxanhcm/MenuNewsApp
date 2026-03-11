using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MenuNewsApp.Domain;

namespace MenuNewsApp.Application
{
    // Create a contract (Hợp đồng) for the Database Context (AppDbContext)
    public interface IAppDbContext
    {
        DbSet<Menu> Menus { get; }

        DbSet<Domain.News> News { get; }
        Task<int> SaveChangesAsync(CancellationToken cancellationToken);
    }
}