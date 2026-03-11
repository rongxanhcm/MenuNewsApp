using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace MenuNewsApp.Application.News
{
    // 1. Dữ liệu trả về (Chỉ lấy những cột cần thiết)
    public class NewDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;

        public int MenuId { get; set; } // <--- ĐIỂM KHÁC BIỆT CHÍNH LÀ ĐÂY!
    }

    // 2. Query: Yêu cầu lấy danh sách New (trả về 1 list NewDto)
    public class GetAllNewsQuery : IRequest<List<NewDto>>
    {
    }

    // 3. Handler: Thực thi lấy dữ liệu từ DB
    public class GetAllNewsQueryHandler : IRequestHandler<GetAllNewsQuery, List<NewDto>>
    {
        private readonly IAppDbContext _context;

        public GetAllNewsQueryHandler(IAppDbContext context)
        {
            _context = context;
        }

        public async Task<List<NewDto>> Handle(GetAllNewsQuery request, CancellationToken cancellationToken)
        {
            // Keyword "LINQ" được sử dụng ở đây: .Select() và .ToListAsync()
            return await _context.News
                .Select(m => new NewDto
                {
                    Id = m.Id,
                    Title = m.Title,
                    Content = m.Content,
                    MenuId = m.MenuId
                })
                .ToListAsync(cancellationToken);
        }
    }
}
