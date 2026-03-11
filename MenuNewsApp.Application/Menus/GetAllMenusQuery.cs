using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace MenuNewsApp.Application.Menus
{
    // 1. Dữ liệu trả về (Chỉ lấy những cột cần thiết)
    public class MenuDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }

    // 2. Query: Yêu cầu lấy danh sách Menu (trả về 1 list MenuDto)
    public class GetAllMenusQuery : IRequest<List<MenuDto>>
    {
    }

    // 3. Handler: Thực thi lấy dữ liệu từ DB
    public class GetAllMenusQueryHandler : IRequestHandler<GetAllMenusQuery, List<MenuDto>>
    {
        private readonly IAppDbContext _context;

        public GetAllMenusQueryHandler(IAppDbContext context)
        {
            _context = context;
        }

        public async Task<List<MenuDto>> Handle(GetAllMenusQuery request, CancellationToken cancellationToken)
        {
            // Keyword "LINQ" được sử dụng ở đây: .Select() và .ToListAsync()
            return await _context.Menus
                .Select(m => new MenuDto
                {
                    Id = m.Id,
                    Name = m.Name,
                    Description = m.Description
                })
                .ToListAsync(cancellationToken);
        }
    }
}
