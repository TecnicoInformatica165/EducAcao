using EducAcao.Api.Dados;
using EducAcao.Core.Entidades;

namespace EducAcao.Api.Servicos;

public class AtividadeServico (DbContexto contexto)
{
    public async Task AdicionaAsync(Atividade atividade)
    {
        await contexto.Atividades.AddAsync(atividade);
        await contexto.SaveChangesAsync();
    }
}