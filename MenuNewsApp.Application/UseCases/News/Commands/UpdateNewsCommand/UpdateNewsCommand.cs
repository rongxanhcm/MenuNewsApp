using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using MenuNewsApp.Application.Common.Interfaces;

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

        public UpdateNewsCommandHandler(INewsRepository NewsRepository)
        {
            _NewsRepository = NewsRepository;
        }

        public async Task<bool> Handle(UpdateNewsCommand request, CancellationToken cancellationToken)
        {
            var News = await _NewsRepository.GetByIdAsync(request.Id, cancellationToken);
            if (News == null) return false;

            News.Title = request.Title;
            News.Content = request.Content;

            _NewsRepository.Update(News);
            await _NewsRepository.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}