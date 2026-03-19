using Microsoft.EntityFrameworkCore;
using ParcialJMR2026.DAO;
using ParcialJMR2026.Data;
using ParcialJMR2026.Interfaces;
using ParcialJMR2026.Services;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IPreguntaDAO, PreguntaDAO>();
builder.Services.AddScoped<IRespuestaDAO, RespuestaDAO>();
builder.Services.AddScoped<IPreguntaService, PreguntaService>();
builder.Services.AddScoped<IRespuestaService, RespuestaService>();

builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer((document, context, cancellationToken) =>
    {
        document.Info.Title = "Banco de Preguntas API";
        document.Info.Version = "v1";
        document.Info.Description = "API para registrar preguntas y respuestas.";
        return Task.CompletedTask;
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(options =>
    {
        options.WithTitle("Banco de Preguntas API");
    });
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();
