using MediatR;
using MenuNewsApp.Application.Common.Interfaces;
using MenuNewsApp.Application.Common.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MenuNewsApp.Application.UseCases.News.Queries
{
    public class NewsDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;

        public int MenuId { get; set; }

        public string MenuName { get; set; } = string.Empty;

        public string MenuDescription { get; set; } = string.Empty;
    }

    // Thêm 2 property vào query
    public class GetAllNewsQuery : IRequest<PaginatedList<NewsDto>>
    {
        public int PageNumber { get; init; } = 1;
        public int PageSize { get; init; } = 10;
    }


        public class GetAllNewsQueryHandler : IRequestHandler<GetAllNewsQuery, PaginatedList<NewsDto>>  
    {
        private readonly INewsRepository _newRepository;
        private readonly AutoMapper.IMapper _mapper;

        public GetAllNewsQueryHandler(INewsRepository newsRepository, AutoMapper.IMapper mapper)
        {
            _newRepository = newsRepository;
            _mapper = mapper;
        }

        public async Task<PaginatedList<NewsDto>> Handle(
            GetAllNewsQuery request, CancellationToken cancellationToken)
        {
            var news = await _newRepository.GetAllWithMenuAsync(cancellationToken);
            var mapped = _mapper.Map<List<NewsDto>>(news);

            var totalCount = mapped.Count;
            var items = mapped
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToList();

            return new PaginatedList<NewsDto>(items, totalCount, request.PageNumber, request.PageSize);
        }
    }
}
