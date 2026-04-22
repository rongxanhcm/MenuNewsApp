using FluentValidation;

namespace MenuNewsApp.Application.UseCases.Menus.Commands.UpdateMenuCommand;

// Kế thừa AbstractValidator và chỉ định rõ cái class nó cần bảo vệ
public class UpdateMenuCommandValidator : AbstractValidator<UpdateMenuCommand>
{
    public UpdateMenuCommandValidator()
    {
        // Bắt lỗi cho cột Name
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Tên Menu không được để trống!")
            .MaximumLength(100).WithMessage("Tên Menu dưới 100 ký tự!");

        // Bắt lỗi cho cột Description
        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Mô tả không được để trống!");
    }
}