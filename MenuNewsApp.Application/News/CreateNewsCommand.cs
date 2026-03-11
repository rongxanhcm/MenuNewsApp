using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MediatR;
using MenuNewsApp.Domain;

namespace MenuNewsApp.Application.News
{
    // 1. Command: Dữ liệu truyền vào
    public class CreateNewCommand : IRequest<int>
    {
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;

        public int MenuId { get; set; } // <--- ĐIỂM KHÁC BIỆT CHÍNH LÀ ĐÂY!
    }

    // 2. Handler: Xử lý logic lưu vào Database
    public class CreateNewCommandHandler : IRequestHandler<CreateNewCommand, int>
    {
        private readonly IAppDbContext _context;

        public CreateNewCommandHandler(IAppDbContext context)
        {
            _context = context;
        }

        public async Task<int> Handle(CreateNewCommand request, CancellationToken cancellationToken)
        {
            var news = new Domain.News
            {
                Title = request.Title,
                Content = request.Content,
                MenuId = request.MenuId // <--- Gán khóa ngoại để kết nối Cha - Con
            };

            _context.News.Add(news);
            await _context.SaveChangesAsync(cancellationToken);

            return news.Id; // Trả về ID của Menu vừa tạo
        }
    }
}
