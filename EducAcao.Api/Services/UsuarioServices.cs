using EducAcao.Api.Data;
using EducAcao.Api.Exceptions;
using EducAcao.Core.Entidades;
using Microsoft.EntityFrameworkCore;

namespace EducAcao.Api.Services;

public class UsuarioServices(EducAcaoDbContext context)
{
    public async Task AddAsync(Usuario usuario)
    {
        if (context.Usuarios.Any(u => u.Email == usuario.Email))
            throw new ResourceAlreadyExistsException($"O e-mail '{usuario.Email}' já consta cadastrado no sistema.");
        
        await context.Usuarios.AddAsync(usuario);
        await context.SaveChangesAsync();
    }

    public async Task<Usuario?> FindByEmailAsync(string email)
    {
        return await context.Usuarios.FirstOrDefaultAsync(u => u.Email == email);
    }
    
    public async Task<Usuario?> FindByIdAsync(int userId)
    {
        return await context.Usuarios.FindAsync(userId);
    }
}