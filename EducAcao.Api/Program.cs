using EducAcao.Api.Data;
using EducAcao.Api.ExceptionsHandler;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

#region Database Configuration

var stringConexao = builder.Configuration.GetConnectionString("DefaultConnection") ??
                    throw new ArgumentException(
                        "A string de conexão com o banco de dados não foi configurada corretamente.");
builder.Services.AddDbContext<EducAcaoDbContext>(options => { options.UseMySQL(stringConexao); });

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

#endregion

app.Run();