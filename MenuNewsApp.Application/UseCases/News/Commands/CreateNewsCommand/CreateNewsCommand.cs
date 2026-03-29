using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MediatR;
using MenuNewsApp.Application.Common.Interfaces;
using MenuNewsApp.Domain;

namespace MenuNewsApp.Application.UseCases.News.Commands.CreateNewsCommands
{
    public class CreateNewsCommand : IRequest<int>
    {
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;

        public int MenuId { get; set; }
    }

    public class CreateNewsCommandHandler : IRequestHandler<CreateNewsCommand, int>
    {
        private readonly INewsRepository _NewsRepository;

        public CreateNewsCommandHandler(INewsRepository NewsRepository)
        {
            _NewsRepository = NewsRepository;
        }

        public async Task<int> Handle(CreateNewsCommand request, CancellationToken cancellationToken)
        {
            var News = new Domain.News { Title = request.Title, Content = request.Content, MenuId = request.MenuId };
            await _NewsRepository.AddAsync(News, cancellationToken);
            await _NewsRepository.SaveChangesAsync(cancellationToken);
            return News.Id;
        }
    }
}