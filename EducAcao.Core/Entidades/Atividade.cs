using EducAcao.Core.Exceptions;

namespace EducAcao.Core.Entidades;

public class Atividade
{
    private const int TamanhoMinimoCaracteresTitulo = 10;
    private const int TamanhoMinimoCaracteresDescricao = 20;
    private const int LimiteMinimoIdade = 6;
    private const int LimiteMinimoVagas = 1;

    protected Atividade()
    {
    }

    public Atividade(string titulo, string descricao, int vagasTotais, int idadeMinima, Usuario provedor, Usuario admin)
    {
        ValidarTitulo(titulo);
        ValidarDescricao(descricao);
        ValidarVagasTotais(vagasTotais);
        ValidarIdadeMinima(idadeMinima);

        Titulo = titulo.Trim();
        Descricao = descricao.Trim();
        VagasTotais = vagasTotais;
        IdadeMinima = idadeMinima;
        Provedor = provedor;
        Admin = admin;
    }

    public int Id { get; private set; }
    public string Titulo { get; private set; } = string.Empty;
    public string Descricao { get; private set; } = string.Empty;
    public int VagasTotais { get; private set; }
    public int IdadeMinima { get; private set; }

    // Chaves estrangeiras e propriedades de navegação
    public int ProvedorId { get; private set; }
    public Usuario Provedor { get; private set; } = null!;
    public int AdminId { get; private set; }
    public Usuario Admin { get; private set; } = null!;

    private static void ValidarDescricao(string descricao)
    {
        if (string.IsNullOrWhiteSpace(descricao))
            throw new CoreException("A descrição da atividade é obrigatória.");

        descricao = descricao.Trim();

        if (descricao.Length < TamanhoMinimoCaracteresDescricao)
            throw new CoreException(
                $"A descrição da atividade precisa conter ao menos {TamanhoMinimoCaracteresDescricao} caracteres!.");
    }

    private static void ValidarIdadeMinima(int idadeMinima)
    {
        if (idadeMinima < LimiteMinimoIdade)
            throw new CoreException($"A idade mínima não pode ser inferior a {LimiteMinimoIdade} anos!");
    }

    private static void ValidarVagasTotais(int vagasTotais)
    {
        if (vagasTotais < LimiteMinimoVagas)
            throw new CoreException($"O número de vagas não pode ser inferior a {LimiteMinimoVagas}!");
    }

    private static void ValidarTitulo(string titulo)
    {
        if (string.IsNullOrWhiteSpace(titulo))
            throw new CoreException("O título da atividade não pode ficar em branco ou conter apenas espaços!");

        titulo = titulo.Trim();

        if (titulo.Length < TamanhoMinimoCaracteresTitulo)
            throw new CoreException(
                $"O título da atividade deve conter no mínimo {TamanhoMinimoCaracteresTitulo} caracteres!");
    }
}