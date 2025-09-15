using FluentValidation;
using System.Text.RegularExpressions;

namespace Usuario.Domain.Dto.Request;

public class AtualizarUsuarioRequest
{
    public string Nome { get; set; } = string.Empty;
    public DateTime DataNascimento { get; set; }
    public string Cpf { get; set; } = string.Empty; 
    public string? Sexo { get; set; }
    public string? Email { get; set; }
    public string? Naturalidade { get; set; }
    public string? Nacionalidade { get; set; }
    public DateTime DataCadastro { get; set; }
    public DateTime DataAtualizacao { get; set; }
}

public class AtualizarUsuarioRequestValidator : AbstractValidator<AtualizarUsuarioRequest>
{
    public AtualizarUsuarioRequestValidator()
    {

        RuleFor(x => x.Nome)
            .NotEmpty().WithMessage("Nome é obrigatório.")
            .MaximumLength(150).WithMessage("Nome deve ter no máximo 150 caracteres.");

        RuleFor(x => x.DataNascimento)
            .NotEmpty().WithMessage("Data de Nascimento é obrigatória.")
            .Must(d => d != default).WithMessage("Data de Nascimento é inválida.")
            .LessThanOrEqualTo(DateTime.Today).WithMessage("Data de Nascimento não pode ser no futuro.")
            .GreaterThan(new DateTime(1900, 1, 1)).WithMessage("Data de Nascimento deve ser após 01/01/1900.");

        RuleFor(x => x.Cpf)
            .NotEmpty().WithMessage("CPF é obrigatório.")
            .Matches(new Regex(@"^\d{11}$|^\d{3}\.\d{3}\.\d{3}-\d{2}$"))
                .WithMessage("CPF inválido. Use apenas 11 dígitos ou o formato 000.000.000-00.");
    }
}
