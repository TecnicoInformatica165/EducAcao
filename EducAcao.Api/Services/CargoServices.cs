using EducAcao.Api.Data;
using EducAcao.Api.Exceptions;
using EducAcao.Core.Entidades;
using Microsoft.EntityFrameworkCore;

namespace EducAcao.Api.Services;

public class CargoServices(EducAcaoDbContext context)
{
    public async Task AddAsync(Cargo cargo)
    {
        if (await context.Cargos.AnyAsync(c => c.Nome == cargo.Nome))
            throw new ResourceAlreadyExistsException($"O cargo '{cargo.Nome}' já consta no sistema.");

        await context.Cargos.AddAsync(cargo);
        await context.SaveChangesAsync();
    }

    public async Task<Cargo?> FindByNameAsync(string cargo)
    {
        return await context.Cargos.FirstOrDefaultAsync(c => c.Nome == cargo);
    }

    public async Task<Cargo?> FindByIdAsync(int cargoId)
    {
        return await context.Cargos.FindAsync(cargoId);
    }
}