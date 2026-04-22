using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using Microsoft.EntityFrameworkCore;
using MenuNewsApp.Application.Common.Interfaces;

namespace MenuNewsApp.Application.UseCases.Menus.Queries
{
    public class MenuDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;


    }

    public class GetAllMenusQuery : IRequest<List<MenuDto>> { }



    public class GetAllMenusQueryHandler : IRequestHandler<GetAllMenusQuery, List<MenuDto>>
    {
        private readonly IMenuRepository _menuRepository;
        private readonly AutoMapper.IMapper _mapper;

        public GetAllMenusQueryHandler(IMenuRepository menuRepository, AutoMapper.IMapper mapper)
        {
            _menuRepository = menuRepository;
            _mapper = mapper;
        }

        public async Task<List<MenuDto>> Handle(GetAllMenusQuery request, CancellationToken cancellationToken)
        {
            var menus = await _menuRepository.GetAllAsync(cancellationToken);

            var result = _mapper.Map<List<MenuDto>>(menus);

            return result;
        }
    }
}
