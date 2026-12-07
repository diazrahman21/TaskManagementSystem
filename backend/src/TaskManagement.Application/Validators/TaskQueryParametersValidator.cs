using FluentValidation;
using TaskManagement.Application.DTOs.Tasks;

namespace TaskManagement.Application.Validators;

public class TaskQueryParametersValidator : AbstractValidator<TaskQueryParameters>
{
    private static readonly string[] SortFields =
        { "title", "status", "priority", "duedate", "createdat" };

    private static readonly string[] SortDirections = { "asc", "desc" };

    public TaskQueryParametersValidator()
    {
        RuleFor(x => x.Page)
            .GreaterThanOrEqualTo(1).WithMessage("Page minimal 1.");

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 100).WithMessage("PageSize harus antara 1 dan 100.");

        RuleFor(x => x.SortBy)
            .Must(s => s is not null && SortFields.Contains(s.ToLowerInvariant()))
            .WithMessage("sortBy tidak valid.");

        RuleFor(x => x.SortDir)
            .Must(s => s is not null && SortDirections.Contains(s.ToLowerInvariant()))
            .WithMessage("sortDir harus asc atau desc.");

        RuleFor(x => x.Status)
            .IsInEnum().WithMessage("Status tidak valid.")
            .When(x => x.Status.HasValue);

        RuleFor(x => x.Priority)
            .IsInEnum().WithMessage("Priority tidak valid.")
            .When(x => x.Priority.HasValue);

        RuleFor(x => x.DueTo)
            .GreaterThanOrEqualTo(x => x.DueFrom)
            .When(x => x.DueFrom.HasValue && x.DueTo.HasValue)
            .WithMessage("DueTo harus lebih besar atau sama dengan DueFrom.");
    }
}
