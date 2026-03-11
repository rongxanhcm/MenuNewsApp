using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;

namespace MenuNewsApp.Application.News
{
    // 1. Command: Chỉ cần biết ID của New muốn xóa
    public class DeleteNewCommand : IRequest<bool>
    {
        public int Id { get; set; }
    }

    // 2. Handler: Tìm và xóa
    public class DeleteNewCommandHandler : IRequestHandler<DeleteNewCommand, bool>
    {
        private readonly IAppDbContext _context;

        public DeleteNewCommandHandler(IAppDbContext context)
        {
            _context = context;
        }

        public async Task<bool> Handle(DeleteNewCommand request, CancellationToken cancellationToken)
        {
            var New = await _context.News.FindAsync(new object[] { request.Id }, cancellationToken);

            if (New == null) return false;

            // Xóa khỏi DB giống hệt cách bạn làm ở file LinhThu.cs cũ
            _context.News.Remove(New);
            await _context.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}
