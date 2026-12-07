using FluentAssertions;
using TaskManagement.Application.DTOs.Tasks;
using TaskManagement.Application.Validators;
using TaskManagement.Domain.Enums;

namespace TaskManagement.UnitTests.Validators;

public class CreateTaskRequestValidatorTests
{
    private readonly CreateTaskRequestValidator _validator = new();

    private static CreateTaskRequest ValidRequest() => new()
    {
        Title = "Tugas valid",
        Description = "Deskripsi",
        Priority = TaskPriority.Medium,
        DueDate = DateTime.UtcNow.Date.AddDays(1)
    };

    [Fact]
    public void ValidRequest_PassesValidation()
    {
        var result = _validator.Validate(ValidRequest());

        result.IsValid.Should().BeTrue();
    }

    [Theory]
    [InlineData("")]
    [InlineData("ab")]
    public void Title_TooShort_FailsValidation(string title)
    {
        var request = ValidRequest();
        request.Title = title;

        var result = _validator.Validate(request);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(x => x.PropertyName == nameof(CreateTaskRequest.Title));
    }

    [Fact]
    public void Title_TooLong_FailsValidation()
    {
        var request = ValidRequest();
        request.Title = new string('a', 201);

        var result = _validator.Validate(request);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(x => x.PropertyName == nameof(CreateTaskRequest.Title));
    }

    [Fact]
    public void Description_TooLong_FailsValidation()
    {
        var request = ValidRequest();
        request.Description = new string('a', 2001);

        var result = _validator.Validate(request);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(x => x.PropertyName == nameof(CreateTaskRequest.Description));
    }

    [Fact]
    public void DueDate_InThePast_FailsValidation()
    {
        var request = ValidRequest();
        request.DueDate = DateTime.UtcNow.Date.AddDays(-1);

        var result = _validator.Validate(request);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(x =>
            x.PropertyName == nameof(CreateTaskRequest.DueDate) &&
            x.ErrorMessage.Contains("masa lalu"));
    }

    [Fact]
    public void DueDate_Today_PassesValidation()
    {
        var request = ValidRequest();
        request.DueDate = DateTime.UtcNow.Date;

        var result = _validator.Validate(request);

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Priority_OutOfRange_FailsValidation()
    {
        var request = ValidRequest();
        request.Priority = (TaskPriority)99;

        var result = _validator.Validate(request);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(x => x.PropertyName == nameof(CreateTaskRequest.Priority));
    }

    [Fact]
    public void DueDate_Null_PassesValidation()
    {
        var request = ValidRequest();
        request.DueDate = null;

        var result = _validator.Validate(request);

        result.IsValid.Should().BeTrue();
    }
}
