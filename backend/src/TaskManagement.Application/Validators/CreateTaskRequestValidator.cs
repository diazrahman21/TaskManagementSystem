using FluentValidation;
using TaskManagement.Application.DTOs.Tasks;

namespace TaskManagement.Application.Validators;

public class CreateTaskRequestValidator : AbstractValidator<CreateTaskRequest>
{
    public CreateTaskRequestValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Title wajib diisi.")
            .Length(3, 200).WithMessage("Title harus 3-200 karakter.");

        RuleFor(x => x.Description)
            .MaximumLength(2000).WithMessage("Description maksimal 2000 karakter.");

        RuleFor(x => x.Priority)
            .IsInEnum().WithMessage("Priority tidak valid.");

        RuleFor(x => x.DueDate)
            .Must(d => d is null || d.Value.Date >= DateTime.UtcNow.Date)
            .WithMessage("Due date tidak boleh di masa lalu.");
    }
}
