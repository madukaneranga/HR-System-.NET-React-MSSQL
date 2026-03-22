using FluentValidation;
using HRManagement.API.Models.DTOs;

namespace HRManagement.API.Validators;

public class CreateDepartmentValidator : AbstractValidator<CreateDepartmentDto>
{
    public CreateDepartmentValidator()
    {
        RuleFor(x => x.DepartmentCode)
            .NotEmpty().WithMessage("Department Code is required.")
            .MaximumLength(20).WithMessage("Department Code must not exceed 20 characters.")
            .Matches(@"^[A-Z0-9_-]+$").WithMessage("Department Code must contain only uppercase letters, numbers, hyphens, or underscores.");

        RuleFor(x => x.DepartmentName)
            .NotEmpty().WithMessage("Department Name is required.")
            .MaximumLength(100).WithMessage("Department Name must not exceed 100 characters.");
    }
}

public class UpdateDepartmentValidator : AbstractValidator<UpdateDepartmentDto>
{
    public UpdateDepartmentValidator()
    {
        RuleFor(x => x.DepartmentCode)
            .NotEmpty().WithMessage("Department Code is required.")
            .MaximumLength(20).WithMessage("Department Code must not exceed 20 characters.")
            .Matches(@"^[A-Z0-9_-]+$").WithMessage("Department Code must contain only uppercase letters, numbers, hyphens, or underscores.");

        RuleFor(x => x.DepartmentName)
            .NotEmpty().WithMessage("Department Name is required.")
            .MaximumLength(100).WithMessage("Department Name must not exceed 100 characters.");
    }
}
