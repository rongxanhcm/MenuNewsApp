using MediatR;
using MenuNewsApp.Application.Common.Models;
using MenuNewsApp.Application.UseCases.News.Commands.CreateNewsCommands;
using MenuNewsApp.Application.UseCases.News.Commands.DeleteNewsCommand;
using MenuNewsApp.Application.UseCases.News.Commands.UpdateNewsCommand;
using MenuNewsApp.Application.UseCases.News.Queries;
using Microsoft.AspNetCore.Mvc;
namespace MenuNewsApp.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NewsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public NewsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> CreateNews([FromBody] CreateNewsCommand command)
        {
            var resultId = await _mediator.Send(command);
            return Ok(new { Message = "Tạo News thành công", NewsId = resultId });
        }

        [HttpGet]
        public async Task<ActionResult<PaginatedList<NewsDto>>> GetAll(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10)
        {
            return Ok(await _mediator.Send(new GetAllNewsQuery
            {
                PageNumber = pageNumber,
                PageSize = pageSize
            }));
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateNews(int id, [FromBody] UpdateNewsCommand command)
        {
            // Ép ID từ URL vào command để đảm bảo tính nhất quán
            command.Id = id;
            var result = await _mediator.Send(command);

            return Ok(await _mediator.Send(command));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteNews(int id)
        {
            var command = new DeleteNewCommand { Id = id };
            var result = await _mediator.Send(command);

            return Ok(result); // ✅ đúng

        }
    }

}