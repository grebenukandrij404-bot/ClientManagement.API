using ClientManagement.API.DTOs;
using FluentValidation;

namespace ClientManagement.API.Validators;

public class ClientQueryValidator : AbstractValidator<ClientQuery>
{
    private static readonly string[] SortFields = ["fullName", "email", "registrationDate"];
    private static readonly string[] SortDirections = ["asc", "desc"];

    public ClientQueryValidator()
    {
        RuleFor(x => x.Page)
            .GreaterThanOrEqualTo(1).WithMessage("Page має бути не менше 1");

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 50).WithMessage("PageSize має бути від 1 до 50");

        RuleFor(x => x.SortBy)
            .Must(v => SortFields.Contains(v, StringComparer.OrdinalIgnoreCase))
            .When(x => x.SortBy is not null)
            .WithMessage("SortBy може бути лише fullName, email або registrationDate");

        RuleFor(x => x.SortDir)
            .Must(v => SortDirections.Contains(v, StringComparer.OrdinalIgnoreCase))
            .When(x => x.SortDir is not null)
            .WithMessage("SortDir може бути лише asc або desc");

        RuleFor(x => x.RegisteredTo)
            .GreaterThanOrEqualTo(x => x.RegisteredFrom)
            .When(x => x.RegisteredFrom.HasValue && x.RegisteredTo.HasValue)
            .WithMessage("RegisteredTo не може бути раніше за RegisteredFrom");
    }
}
