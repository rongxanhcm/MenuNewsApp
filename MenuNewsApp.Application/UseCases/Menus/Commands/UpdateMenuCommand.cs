using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using MenuNewsApp.Application.Common.Interfaces;

namespace MenuNewsApp.Application.UseCases.Menus.Commands
{
    public class UpdateMenuCommand : IRequest<bool>
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }

    public class UpdateMenuCommandHandler : IRequestHandler<UpdateMenuCommand, bool>
    {
        private readonly IMenuRepository _menuRepository;

        public UpdateMenuCommandHandler(IMenuRepository menuRepository)
        {
            _menuRepository = menuRepository;
        }

        public async Task<bool> Handle(UpdateMenuCommand request, CancellationToken cancellationToken)
        {
            var menu = await _menuRepository.GetByIdAsync(request.Id, cancellationToken);
            if (menu == null) return false;

            menu.Name = request.Name;
            menu.Description = request.Description;

            _menuRepository.Update(menu);
            await _menuRepository.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}