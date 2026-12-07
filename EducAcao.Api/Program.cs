using EducAcao.Api.Dados;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var stringConexao = builder.Configuration.GetConnectionString("DefaultConnection") ?? 
                    throw new ArgumentException("A string de conexão com o banco de dados não foi configurada corretamente.");
builder.Services.AddDbContext<EducAcaoDbContexto>(options =>
{
    options.UseMySQL(stringConexao);
});


var app = builder.Build();

if (!app.Environment.IsDevelopment()) app.UseHttpsRedirection();

app.MapGet("/", () => new { Message = "Running!" });

app.Run();