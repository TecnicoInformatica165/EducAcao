using EducAcao.Api.Dados;
using EducAcao.Api.ExceptionHandlers;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

#region Database Configuration 
var stringConexao = builder.Configuration.GetConnectionString("DefaultConnection") ??
                    throw new ArgumentException(
                        "A string de conexão com o banco de dados não foi configurada corretamente.");
builder.Services.AddDbContext<EducAcaoDbContexto>(options => { options.UseMySQL(stringConexao); });
#endregion

#region Global Exception Handling
builder.Services.AddExceptionHandler<ManipuladorGlobalExcecoes>();
builder.Services.AddProblemDetails();
#endregion

var app = builder.Build();

if (!app.Environment.IsDevelopment()) app.UseHttpsRedirection();

app.UseExceptionHandler();

app.MapGet("/", () => new { Message = "Running!" });

app.Run();