using FluentAssertions;
using TaskManagement.Application.DTOs.Tasks;
using TaskManagement.Application.Validators;

namespace TaskManagement.UnitTests.Validators;

public class TaskQueryParametersValidatorTests
{
    private readonly TaskQueryParametersValidator _validator = new();

    [Fact]
    public void DefaultParameters_PassValidation()
    {
        var result = _validator.Validate(new TaskQueryParameters());

        result.IsValid.Should().BeTrue();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Page_LessThanOne_FailsValidation(int page)
    {
        var parameters = new TaskQueryParameters { Page = page };

        var result = _validator.Validate(parameters);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(x => x.PropertyName == nameof(TaskQueryParameters.Page));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(101)]
    public void PageSize_OutOfRange_FailsValidation(int pageSize)
    {
        var parameters = new TaskQueryParameters { PageSize = pageSize };

        var result = _validator.Validate(parameters);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(x => x.PropertyName == nameof(TaskQueryParameters.PageSize));
    }

    [Theory]
    [InlineData("invalid")]
    [InlineData("")]
    public void SortBy_UnknownField_FailsValidation(string sortBy)
    {
        var parameters = new TaskQueryParameters { SortBy = sortBy };

        var result = _validator.Validate(parameters);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(x => x.PropertyName == nameof(TaskQueryParameters.SortBy));
    }

    [Theory]
    [InlineData("title")]
    [InlineData("dueDate")]
    [InlineData("CREATEDAT")]
    public void SortBy_KnownField_PassesValidation(string sortBy)
    {
        var parameters = new TaskQueryParameters { SortBy = sortBy };

        var result = _validator.Validate(parameters);

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void SortDir_Invalid_FailsValidation()
    {
        var parameters = new TaskQueryParameters { SortDir = "up" };

        var result = _validator.Validate(parameters);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(x => x.PropertyName == nameof(TaskQueryParameters.SortDir));
    }

    [Fact]
    public void DueTo_BeforeDueFrom_FailsValidation()
    {
        var parameters = new TaskQueryParameters
        {
            DueFrom = new DateTime(2026, 11, 20),
            DueTo = new DateTime(2026, 11, 10)
        };

        var result = _validator.Validate(parameters);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(x => x.PropertyName == nameof(TaskQueryParameters.DueTo));
    }
}
