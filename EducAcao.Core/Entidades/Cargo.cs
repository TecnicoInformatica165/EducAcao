using EducAcao.Core.Exceptions;

namespace EducAcao.Core.Entidades;

public class Cargo
{
    private const int TamanhoMinimoNomeCargo = 3;

    protected Cargo()
    {
    }

    public Cargo(string nome)
    {
        ValidarNome(nome);
        Nome = nome;
    }

    public int Id { get; private set; }
    public string Nome { get; private set; } = string.Empty;

    // Propriedade de Navegação
    public IReadOnlyCollection<Usuario> Usuarios { get; private set; } = new List<Usuario>();

    private static void ValidarNome(string nome)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new CoreException("O nome do cargo é obrigatório.");

        if (nome.Length < TamanhoMinimoNomeCargo)
            throw new CoreException($"O nome do cargo deve possuir ao menos {TamanhoMinimoNomeCargo} caracteres.");
    }
}