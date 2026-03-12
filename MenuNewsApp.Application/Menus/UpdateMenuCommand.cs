using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;

namespace MenuNewsApp.Application.Menus
{
    // 1. Command: Cần biết ID của Menu muốn sửa, và thông tin mới
    public class UpdateMenuCommand : IRequest<bool>
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

    }

    // 2. Handler: Tìm Menu trong DB và cập nhật
    public class UpdateMenuCommandHandler : IRequestHandler<UpdateMenuCommand, bool>
    {
        private readonly IAppDbContext _context;

        public UpdateMenuCommandHandler(IAppDbContext context)
        {
            _context = context;
        }

        public async Task<bool> Handle(UpdateMenuCommand request, CancellationToken cancellationToken)
        {
            // Tìm menu theo ID
            var menu = await _context.Menus.FindAsync(new object[] { request.Id }, cancellationToken);

            if (menu == null) return false; // Không tìm thấy thì báo lỗi

            // Cập nhật thông tin
            menu.Name = request.Name;
            menu.Description = request.Description;

            // Lưu thay đổi
            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}
