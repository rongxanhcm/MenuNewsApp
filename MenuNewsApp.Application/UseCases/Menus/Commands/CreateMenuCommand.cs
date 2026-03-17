using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MediatR;
using MenuNewsApp.Application.Common.Interfaces;
using MenuNewsApp.Domain;

namespace MenuNewsApp.Application.UseCases.Menus.Commands
{
    public class CreateMenuCommand : IRequest<int>
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }

    public class CreateMenuCommandHandler : IRequestHandler<CreateMenuCommand, int>
    {
        private readonly IMenuRepository _menuRepository;

        public CreateMenuCommandHandler(IMenuRepository menuRepository)
        {
            _menuRepository = menuRepository;
        }

        public async Task<int> Handle(CreateMenuCommand request, CancellationToken cancellationToken)
        {
            var menu = new Menu { Name = request.Name, Description = request.Description };
            await _menuRepository.AddAsync(menu, cancellationToken);
            await _menuRepository.SaveChangesAsync(cancellationToken);
            return menu.Id;
        }
    }
}