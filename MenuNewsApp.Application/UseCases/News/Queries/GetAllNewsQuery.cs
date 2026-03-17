using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using Microsoft.EntityFrameworkCore;
using MenuNewsApp.Application.Common.Interfaces;

namespace MenuNewsApp.Application.UseCases.News.Queries
{
    public class NewsDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;

        public int MenuId { get; set; }
    }

    public class GetAllNewsQuery : IRequest<List<NewsDto>> { }

    public class GetAllNewsQueryHandler : IRequestHandler<GetAllNewsQuery, List<NewsDto>>
    {
        private readonly INewsRepository _newRepository;

        public GetAllNewsQueryHandler(INewsRepository newsRepository)
        {
            _newRepository = newsRepository;
        }

        public async Task<List<NewsDto>> Handle(GetAllNewsQuery request, CancellationToken cancellationToken)
        {
            var menus = await _newRepository.GetAllAsync(cancellationToken);
            return menus.Select(m => new NewsDto
            {
                Id = m.Id,
                Title = m.Title,
                Content = m.Content,
                MenuId = m.MenuId
            }).ToList();
        }
    }
}
