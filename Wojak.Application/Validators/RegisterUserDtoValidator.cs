using FluentValidation;
using System.Text.RegularExpressions;
using Wojak.Application.Dtos.User;

namespace Wojak.Application.Validators;
public class RegisterUserDtoValidator : AbstractValidator<RegisterUserDto>
{
    private bool ContainsDigit(string password)
    {
        return Regex.IsMatch(password, "[0-9]");
    }
    private bool ContainsLowerCase(string password)
    {
        return Regex.IsMatch(password, "[a-z]");
    }
    private bool ContainsUpperCase(string password)
    {
        return Regex.IsMatch(password, "[A-Z]");
    }
    private bool ContainsSpecial(string password)
    {
        return Regex.IsMatch(password, "[^a-zA-Z0-9]");
    }
    public RegisterUserDtoValidator()
    {
        RuleFor(dto => dto.Password)
            .Length(6, 20)
            .Must(ContainsDigit).WithMessage("Password must contain digit")
            .Must(ContainsSpecial).WithMessage("Password must contain special character")
            .Must(ContainsLowerCase).WithMessage("Password must contain lower case character")
            .Must(ContainsUpperCase).WithMessage("Password must contain upper case character");

        RuleFor(dto => dto.Email).EmailAddress();
        RuleFor(dto => dto.UserName).Length(3, 20);


    }
}
