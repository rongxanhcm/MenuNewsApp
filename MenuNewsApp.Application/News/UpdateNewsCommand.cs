using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;

namespace MenuNewsApp.Application.News
{
    // 1. Command: Cần biết ID của New muốn sửa, và thông tin mới
    public class UpdateNewCommand : IRequest<bool>
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
    }

    // 2. Handler: Tìm New trong DB và cập nhật
    public class UpdateNewCommandHandler : IRequestHandler<UpdateNewCommand, bool>
    {
        private readonly IAppDbContext _context;

        public UpdateNewCommandHandler(IAppDbContext context)
        {
            _context = context;
        }

        public async Task<bool> Handle(UpdateNewCommand request, CancellationToken cancellationToken)
        {
            // Tìm New theo ID
            var New = await _context.News.FindAsync(new object[] { request.Id }, cancellationToken);

            if (New == null) return false; // Không tìm thấy thì báo lỗi

            // Cập nhật thông tin
            New.Title = request.Title;
            New.Content = request.Content;
            // Lưu thay đổi
            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}
