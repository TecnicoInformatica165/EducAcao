namespace EducAcao.Api.DTOs;

public class CadastrarAtividadeDto
{
    public string Titulo { get; set; } = string.Empty;
    public int VagasTotais { get; set; }
    public int IdadeMinima { get; set; }
}