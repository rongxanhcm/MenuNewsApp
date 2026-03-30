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
        private readonly AutoMapper.IMapper _mapper;

        public CreateNewsCommandHandler(INewsRepository NewsRepository, AutoMapper.IMapper mapper)
        {
            _NewsRepository = NewsRepository;
            _mapper = mapper;
        }

        public async Task<int> Handle(CreateNewsCommand request, CancellationToken cancellationToken)
        {
            var News = _mapper.Map<Domain.News>(request);
            await _NewsRepository.AddAsync(News, cancellationToken);
            await _NewsRepository.SaveChangesAsync(cancellationToken);
            return News.Id;
        }
    }
}