using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using MenuNewsApp.Application.Common.Exceptions;
using MenuNewsApp.Application.Common.Interfaces;

namespace MenuNewsApp.Application.UseCases.News.Commands.DeleteNewsCommand
{
    public class DeleteNewCommand : IRequest<bool>
    {
        public int Id { get; set; }
    }

    public class DeleteNewCommandHandler : IRequestHandler<DeleteNewCommand, bool>
    {
        private readonly INewsRepository _newsRepository;

        public DeleteNewCommandHandler(INewsRepository newsRepository)
        {
            _newsRepository = newsRepository;
        }

        public async Task<bool> Handle(DeleteNewCommand request, CancellationToken cancellationToken)
        {
            var menu = await _newsRepository.GetByIdAsync(request.Id, cancellationToken);
            if (menu == null) throw new NotFoundException(nameof(News), request.Id);

            _newsRepository.Delete(menu);
            await _newsRepository.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}
