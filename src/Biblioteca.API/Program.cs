using Biblioteca.Application.Services;
using Biblioteca.Domain.Repositories;
using Biblioteca.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddSingleton<LivroRepository>();
builder.Services.AddSingleton<ILivroRepository>(serviceProvider =>
    serviceProvider.GetRequiredService<LivroRepository>());
builder.Services.AddScoped<LivroService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
    app.MapOpenApi();

app.UseHttpsRedirection();
app.MapControllers();

app.Run();
