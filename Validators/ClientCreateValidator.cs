using ClientManagement.API.Data;
using ClientManagement.API.DTOs;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace ClientManagement.API.Validators;

public class ClientCreateValidator : AbstractValidator<ClientCreateDto>
{
    public ClientCreateValidator(AppDbContext context)
    {
        RuleFor(x => x.FullName)
            .NotEmpty().WithMessage("Ім'я обов'язкове")
            .Length(2, 100).WithMessage("Ім'я має містити від 2 до 100 символів");

        RuleFor(x => x.Email)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Email обов'язковий")
            .EmailAddress().WithMessage("Неправильний формат email")
            .MustAsync(async (email, ct) => !await context.Clients.AnyAsync(c => c.Email == email, ct))
            .WithMessage("Цей email уже зайнятий");

        RuleFor(x => x.Phone)
            .NotEmpty().WithMessage("Телефон обов'язковий")
            .Matches(@"^\+380\d{9}$").WithMessage("Телефон має бути у форматі +380XXXXXXXXX");
    }
}
