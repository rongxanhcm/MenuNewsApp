using MediatR;
using MenuNewsApp.Application.Common.Exceptions;
using MenuNewsApp.Application.Common.Interfaces;
using MenuNewsApp.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MenuNewsApp.Application.UseCases.Menus.Commands.DeleteMenuCommand
{
    public class DeleteMenuCommand : IRequest<bool>
    {
        public int Id { get; set; }
    }

    public class DeleteMenuCommandHandler : IRequestHandler<DeleteMenuCommand, bool>
    {
        private readonly IMenuRepository _menuRepository;
        private readonly INewsRepository _newsRepository;

        public DeleteMenuCommandHandler(IMenuRepository menuRepository, INewsRepository newsRepository)
        {
            _menuRepository = menuRepository;
            _newsRepository = newsRepository;
        }

        public async Task<bool> Handle(DeleteMenuCommand request, CancellationToken cancellationToken)
        {
            var menu = await _menuRepository.GetByIdAsync(request.Id, cancellationToken);
            if (menu == null) throw new NotFoundException(nameof(Menu), request.Id);
            bool hasNews = await _newsRepository.AnyAsync(n => n.MenuId == request.Id, cancellationToken);

            if (hasNews)
            {
                throw new BadRequestException("Không thể xóa menu này vì nó có chứa tin tức.");
            }
            _menuRepository.Delete(menu);
            await _menuRepository.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}
