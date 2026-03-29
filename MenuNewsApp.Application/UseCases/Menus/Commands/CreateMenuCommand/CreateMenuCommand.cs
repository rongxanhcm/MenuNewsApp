using AutoMapper;
using MediatR;
using MenuNewsApp.Application.Common.Interfaces;
using MenuNewsApp.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MenuNewsApp.Application.UseCases.Menus.Commands.CreateMenuCommands
{
    public class CreateMenuCommand : IRequest<int>
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }

public class CreateMenuCommandHandler : IRequestHandler<CreateMenuCommand, int>
    {
        private readonly IMenuRepository _menuRepository;
        private readonly AutoMapper.IMapper _mapper; 

        public CreateMenuCommandHandler(IMenuRepository menuRepository, AutoMapper.IMapper mapper)
        {
            _menuRepository = menuRepository;
            _mapper = mapper;
        }

        public async Task<int> Handle(CreateMenuCommand request, CancellationToken cancellationToken)
        {
            // Thay vì gán từng dòng, giờ gọi đúng 1 lệnh này:
            var menu = _mapper.Map<Menu>(request); 
            
            await _menuRepository.AddAsync(menu, cancellationToken);
            await _menuRepository.SaveChangesAsync(cancellationToken);
            return menu.Id;
        }
    }
}