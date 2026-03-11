using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MediatR;
using MenuNewsApp.Domain;

namespace MenuNewsApp.Application.Menus
{
    // 1. Command: Dữ liệu truyền vào
    public class CreateMenuCommand : IRequest<int>
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }

    // 2. Handler: Xử lý logic lưu vào Database
    public class CreateMenuCommandHandler : IRequestHandler<CreateMenuCommand, int>
    {
        private readonly IAppDbContext _context;

        public CreateMenuCommandHandler(IAppDbContext context)
        {
            _context = context;
        }

        public async Task<int> Handle(CreateMenuCommand request, CancellationToken cancellationToken)
        {
            var menu = new Menu
            {
                Name = request.Name,
                Description = request.Description
            };

            _context.Menus.Add(menu);
            await _context.SaveChangesAsync(cancellationToken);

            return menu.Id; // Trả về ID của Menu vừa tạo
        }
    }
}
