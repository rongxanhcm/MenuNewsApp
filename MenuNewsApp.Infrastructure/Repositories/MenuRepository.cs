using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MenuNewsApp.Application.Common.Interfaces;
using MenuNewsApp.Domain;
using MenuNewsApp.Infrastructure.GeneratedDbFirst;
using Microsoft.EntityFrameworkCore;

namespace MenuNewsApp.Infrastructure.Repositories
{
    public class MenuRepository : Repository<MenuNewsApp.Domain.Menu>, IMenuRepository
    {
        public MenuRepository(AppDbContext context) : base(context) { }
    }
}
