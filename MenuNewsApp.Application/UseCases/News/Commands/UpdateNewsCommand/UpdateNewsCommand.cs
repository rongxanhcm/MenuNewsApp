using MediatR;
using MenuNewsApp.Application.Common.Exceptions;
using MenuNewsApp.Application.Common.Interfaces;
using MenuNewsApp.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MenuNewsApp.Application.UseCases.News.Commands.UpdateNewsCommand
{
    public class UpdateNewsCommand : IRequest<bool>
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
    }

    public class UpdateNewsCommandHandler : IRequestHandler<UpdateNewsCommand, bool>
    {
        private readonly INewsRepository _NewsRepository;
        private readonly AutoMapper.IMapper _mapper;

        public UpdateNewsCommandHandler(INewsRepository NewsRepository, AutoMapper.IMapper mapper)
        {
            _NewsRepository = NewsRepository;
            _mapper = mapper;
        }

        public async Task<bool> Handle(UpdateNewsCommand request, CancellationToken cancellationToken)
        {
            var News = await _NewsRepository.GetByIdAsync(request.Id, cancellationToken);
            if (News == null) throw new NotFoundException(nameof(News), request.Id);

            _mapper.Map(request, News);


            _NewsRepository.Update(News);
            await _NewsRepository.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}