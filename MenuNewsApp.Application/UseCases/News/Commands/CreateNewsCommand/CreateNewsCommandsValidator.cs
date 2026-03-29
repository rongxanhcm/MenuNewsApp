using FluentValidation;

namespace MenuNewsApp.Application.UseCases.News.Commands.CreateNewsCommands
{
    // Kế thừa AbstractValidator và chỉ định rõ cái class nó cần bảo vệ
    public class CreateMenuCommandValidator : AbstractValidator<CreateNewsCommand>
    {
        public CreateMenuCommandValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Title không được để trống!")
                .MaximumLength(50).WithMessage("Tên New dưới 50 ký tự!");

            RuleFor(x => x.Content)
                .NotEmpty().WithMessage("Content không được để trống!");
        }
    }
}