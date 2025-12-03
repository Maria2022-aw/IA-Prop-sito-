using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;
using System;
using System.IO;

var builder = WebApplication.CreateBuilder(args);

// 🔹 Habilitar CORS
builder.Services.AddCors();

var app = builder.Build();

// 🔹 Middleware CORS (tem que vir antes dos endpoints)
app.UseCors(policy => policy
    .AllowAnyOrigin()
    .AllowAnyMethod()
    .AllowAnyHeader()
);

// 🔹 Endpoint para receber feedbacks
app.MapPost("/feedback", async context =>
{
    try
    {
        using var reader = new StreamReader(context.Request.Body);
        var body = await reader.ReadToEndAsync();

        string arquivo = "todas_requisicoes.csv";

        // Criar arquivo com cabeçalho se não existir
        if (!File.Exists(arquivo))
            File.WriteAllText(arquivo, "DataHora,Feedback\n");

        // Gravar nova linha
        File.AppendAllText(arquivo, $"{DateTime.Now:yyyy-MM-dd HH:mm:ss},{body}\n");

        await context.Response.WriteAsync("✅ Feedback recebido!");
    }
    catch (Exception ex)
    {
        await context.Response.WriteAsync($"❌ Erro ao processar: {ex.Message}");
    }
});

// 🔹 Rodar servidor na porta 7000
app.Run("http://localhost:5000");
