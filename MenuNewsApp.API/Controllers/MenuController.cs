using MediatR;
using Microsoft.AspNetCore.Mvc;
using MenuNewsApp.Application.UseCases.Menus.Commands;
using MenuNewsApp.Application.UseCases.Menus.Queries;
namespace MenuNewsApp.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MenuController : ControllerBase
    {
        private readonly IMediator _mediator;

        public MenuController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> CreateMenu([FromBody] CreateMenuCommand command)
        {
            var resultId = await _mediator.Send(command);
            return Ok(new { Message = "Tạo Menu thành công", MenuId = resultId });
        }

        [HttpGet]
        public async Task<IActionResult> GetAllMenus()
        {
            var query = new GetAllMenusQuery();
            var result = await _mediator.Send(query);
            return Ok(result);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateMenu(int id, [FromBody] UpdateMenuCommand command)
        {
            // Ép ID từ URL vào command để đảm bảo tính nhất quán
            command.Id = id;
            var result = await _mediator.Send(command);

            if (!result) return NotFound("Không tìm thấy Menu để sửa");
            return Ok("Cập nhật thành công!");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMenu(int id)
        {
            var command = new DeleteMenuCommand { Id = id };
            var result = await _mediator.Send(command);

            if (!result) return NotFound("Không tìm thấy Menu để xóa");
            return Ok("Xóa thành công!");
        }
    }

}