using System.Text.RegularExpressions;
using EducAcao.Core.Exceptions;

namespace EducAcao.Core.Entidades;

public partial class Usuario
{
    private const int TamanhoMinimoCaracteresSenha = 8;
    private const int TamanhoMinimoCaracteresNome = 3;
    private const int IdadeMaxima = 120;

    protected Usuario()
    {
    }

    public Usuario(string nome, string email, string senha, DateOnly nascimento, Cargo cargo)
    {
        ValidarNome(nome);
        ValidarEmail(email);
        ValidarSenha(senha);
        ValidarNascimento(nascimento);

        Nome = nome.Trim();
        Email = email.Trim();
        Senha = senha.Trim();
        Nascimento = nascimento;
        Cargos.Add(cargo);
    }

    public int Id { get; private set; }
    public string Nome { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string Senha { get; private set; } = string.Empty;
    public DateOnly Nascimento { get; private set; }
    public ICollection<Cargo> Cargos { get; } = [];
    
    // Propriedades de Navegação
    public IReadOnlyCollection<Atividade> AtividadesProvedor { get; private set; }
    public IReadOnlyCollection<Atividade> AtividadesAdmin { get; private set; }

    private static void ValidarNascimento(DateOnly nascimento)
    {
        var hoje = DateOnly.FromDateTime(DateTime.Today);
        if (nascimento > hoje)
            throw new CoreException("A data de nascimento não pode ser uma data futura!");

        var anoMinimo = hoje.Year - IdadeMaxima;
        if (nascimento.Year < anoMinimo)
            throw new CoreException($"A data de nascimento parece incorreta. O ano deve ser maior que {anoMinimo}.");
    }

    private static void ValidarSenha(string senha)
    {
        if (string.IsNullOrWhiteSpace(senha))
            throw new CoreException("A senha do usuário não pode ficar em branco ou conter apenas espaços!");

        senha = senha.Trim();

        if (senha.Length < TamanhoMinimoCaracteresSenha)
            throw new CoreException(
                $"A senha do usuário deve conter no mínimo {TamanhoMinimoCaracteresSenha} caracteres!");
    }

    private static void ValidarEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new CoreException("O e-mail do usuário não pode ficar em branco ou conter apenas espaços!");

        email = email.Trim();

        if (!EmailRegex().IsMatch(email))
            throw new CoreException("O e-mail do usuário é inválido!");
    }

    private static void ValidarNome(string nome)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new CoreException("O nome do usuário não pode ficar em branco ou conter apenas espaços!");

        nome = nome.Trim();

        if (nome.Length < TamanhoMinimoCaracteresNome)
            throw new CoreException(
                $"O nome do usuário deve possuir no mínimo {TamanhoMinimoCaracteresNome} caracteres!");

        if (!NomeRegex().IsMatch(nome))
            throw new CoreException("O nome do usuário contém caracteres inválidos!");
    }

    [GeneratedRegex(@"[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}", RegexOptions.IgnoreCase, "pt-BR")]
    private static partial Regex EmailRegex();

    [GeneratedRegex(@"^[A-Za-zÀ-ÖØ-öø-ÿ\s]+$", RegexOptions.IgnoreCase, "pt-BR")]
    private static partial Regex NomeRegex();
}