using FluentValidation;
using TaskManagement.Application.DTOs.Categories;

namespace TaskManagement.Application.Validators;

public class CreateCategoryRequestValidator : AbstractValidator<CreateCategoryRequest>
{
    public CreateCategoryRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Nama kategori wajib diisi.")
            .MaximumLength(100).WithMessage("Nama kategori maksimal 100 karakter.");

        RuleFor(x => x.Color)
            .Matches("^#([0-9A-Fa-f]{6})$")
            .WithMessage("Color harus berupa hex 6 digit, contoh #3B82F6.")
            .When(x => !string.IsNullOrWhiteSpace(x.Color));
    }
}

public class UpdateCategoryRequestValidator : AbstractValidator<UpdateCategoryRequest>
{
    public UpdateCategoryRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Nama kategori wajib diisi.")
            .MaximumLength(100).WithMessage("Nama kategori maksimal 100 karakter.");

        RuleFor(x => x.Color)
            .Matches("^#([0-9A-Fa-f]{6})$")
            .WithMessage("Color harus berupa hex 6 digit, contoh #3B82F6.")
            .When(x => !string.IsNullOrWhiteSpace(x.Color));
    }
}
