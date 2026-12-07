using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Text.Json;
using TaskManagement.Application.Common.Exceptions;
using ValidationException = TaskManagement.Application.Common.Exceptions.ValidationException;

namespace TaskManagement.Api.Filters;

/// <summary>
/// Menjalankan FluentValidation untuk setiap argumen action yang memiliki validator.
/// Hasil yang gagal dilempar sebagai <see cref="ValidationException"/> agar dipetakan
/// menjadi ProblemDetails oleh middleware.
/// </summary>
public class ValidationFilter : IAsyncActionFilter
{
    private readonly IServiceProvider _serviceProvider;

    public ValidationFilter(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        foreach (var argument in context.ActionArguments.Values)
        {
            if (argument is null)
            {
                continue;
            }

            var argumentType = argument.GetType();
            var validatorType = typeof(IValidator<>).MakeGenericType(argumentType);

            if (_serviceProvider.GetService(validatorType) is not IValidator validator)
            {
                continue;
            }

            var validationContextType = typeof(ValidationContext<>).MakeGenericType(argumentType);
            if (Activator.CreateInstance(validationContextType, argument) is not IValidationContext validationContext)
            {
                continue;
            }

            var result = await validator.ValidateAsync(validationContext, context.HttpContext.RequestAborted);
            if (!result.IsValid)
            {
                throw new ValidationException(ToErrorDictionary(result));
            }
        }

        await next();
    }

    private static Dictionary<string, string[]> ToErrorDictionary(ValidationResult result) =>
        result.Errors
            .GroupBy(e => e.PropertyName)
            .ToDictionary(
                group => JsonNamingPolicy.CamelCase.ConvertName(group.Key),
                group => group.Select(e => e.ErrorMessage).Distinct().ToArray());
}
