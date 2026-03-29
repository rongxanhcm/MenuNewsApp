using MediatR;
using Microsoft.AspNetCore.Mvc;
using MenuNewsApp.Application.UseCases.News.Queries;
using MenuNewsApp.Application.UseCases.News.Commands.CreateNewsCommands;
using MenuNewsApp.Application.UseCases.News.Commands.DeleteNewsCommand;
using MenuNewsApp.Application.UseCases.News.Commands.UpdateNewsCommand;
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
        public async Task<IActionResult> GetAllNewss()
        {
            var query = new GetAllNewsQuery();
            var result = await _mediator.Send(query);
            return Ok(result);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateNews(int id, [FromBody] UpdateNewsCommand command)
        {
            // Ép ID từ URL vào command để đảm bảo tính nhất quán
            command.Id = id;
            var result = await _mediator.Send(command);

            if (!result) return NotFound("Không tìm thấy News để sửa");
            return Ok("Cập nhật thành công!");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteNews(int id)
        {
            var command = new DeleteNewCommand { Id = id };
            var result = await _mediator.Send(command);

            if (!result) return NotFound("Không tìm thấy News để xóa");
            return Ok("Xóa thành công!");
        }
    }

}