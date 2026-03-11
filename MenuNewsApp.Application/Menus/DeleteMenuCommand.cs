using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;

namespace MenuNewsApp.Application.Menus
{
    // 1. Command: Chỉ cần biết ID của Menu muốn xóa
    public class DeleteMenuCommand : IRequest<bool>
    {
        public int Id { get; set; }
    }

    // 2. Handler: Tìm và xóa
    public class DeleteMenuCommandHandler : IRequestHandler<DeleteMenuCommand, bool>
    {
        private readonly IAppDbContext _context;

        public DeleteMenuCommandHandler(IAppDbContext context)
        {
            _context = context;
        }

        public async Task<bool> Handle(DeleteMenuCommand request, CancellationToken cancellationToken)
        {
            var menu = await _context.Menus.FindAsync(new object[] { request.Id }, cancellationToken);

            if (menu == null) return false;

            // Xóa khỏi DB giống hệt cách bạn làm ở file LinhThu.cs cũ
            _context.Menus.Remove(menu);
            await _context.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}
