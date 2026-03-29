using MediatR;
using MenuNewsApp.Application.Common.Exceptions;
using MenuNewsApp.Application.Common.Interfaces;
using MenuNewsApp.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MenuNewsApp.Application.UseCases.Menus.Commands.UpdateMenuCommand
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
        private readonly AutoMapper.IMapper _mapper;


        public UpdateMenuCommandHandler(IMenuRepository menuRepository, AutoMapper.IMapper mapper)
        {
            _menuRepository = menuRepository;
            _mapper = mapper;
        }

        public async Task<bool> Handle(UpdateMenuCommand request, CancellationToken cancellationToken)
        {
            var menu = await _menuRepository.GetByIdAsync(request.Id, cancellationToken);
            if (menu == null) throw new NotFoundException(nameof(Menu), request.Id);

            _mapper.Map(request, menu);

            _menuRepository.Update(menu);
            await _menuRepository.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}