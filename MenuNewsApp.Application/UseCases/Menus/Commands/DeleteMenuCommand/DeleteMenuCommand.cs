using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using MenuNewsApp.Application.Common.Interfaces;

namespace MenuNewsApp.Application.UseCases.Menus.Commands.DeleteMenuCommand
{
    public class DeleteMenuCommand : IRequest<bool>
    {
        public int Id { get; set; }
    }

    public class DeleteMenuCommandHandler : IRequestHandler<DeleteMenuCommand, bool>
    {
        private readonly IMenuRepository _menuRepository;

        public DeleteMenuCommandHandler(IMenuRepository menuRepository)
        {
            _menuRepository = menuRepository;
        }

        public async Task<bool> Handle(DeleteMenuCommand request, CancellationToken cancellationToken)
        {
            var menu = await _menuRepository.GetByIdAsync(request.Id, cancellationToken);
            if (menu == null) return false;

            _menuRepository.Delete(menu);
            await _menuRepository.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}
