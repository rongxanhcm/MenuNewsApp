using FluentValidation;

namespace MenuNewsApp.Application.UseCases.News.Commands.UpdateNewsCommand;

// Kế thừa AbstractValidator và chỉ định rõ cái class nó cần bảo vệ
public class UpdateNewsCommandValidator : AbstractValidator<UpdateNewsCommand>
{
    public UpdateNewsCommandValidator()
    {
        // Bắt lỗi cho cột Name
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Tên Menu không được để trống!")
            .MaximumLength(100).WithMessage("Tên Menu dưới 100 ký tự!");

        // Bắt lỗi cho cột Description
        RuleFor(x => x.Content)
            .NotEmpty().WithMessage("Mô tả không được để trống!");
    }
}