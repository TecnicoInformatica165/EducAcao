using EducAcao.Api.Data;
using EducAcao.Api.DTOs;
using EducAcao.Api.ExceptionsHandler;
using EducAcao.Api.Services;
using EducAcao.Core.Entidades;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

#region Database Configuration

var stringConexao = builder.Configuration.GetConnectionString("DefaultConnection") ??
                    throw new ArgumentException(
                        "A string de conexão com o banco de dados não foi configurada corretamente.");
builder.Services.AddDbContext<EducAcaoDbContext>(options => { options.UseMySQL(stringConexao); });

#endregion

#region Custom Services

builder.Services.AddScoped<UsuarioServices>();
builder.Services.AddScoped<CargoServices>();

#endregion

#region Global Exception Handling

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

#endregion

var app = builder.Build();

if (!app.Environment.IsDevelopment()) app.UseHttpsRedirection();

app.UseExceptionHandler();

#region Routes

app.MapGet("/", () => new { Message = "Running!" });

app.MapPost("/usuario", async (CreateUserDTO requestBody, CargoServices cService, UsuarioServices uService) =>
{
    var comunRole = await cService.FindByNameAsync("Comum");
    var newUser = new Usuario(requestBody.Nome, requestBody.Email, requestBody.Senha, requestBody.DataNascimento,
        comunRole!);
    await uService.AddAsync(newUser);
    return Results.Created();
});

#endregion

app.Run();