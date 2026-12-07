using EncurtadorLinks.Api.Aplicacao;
using EncurtadorLinks.Api.Aplicacao.Abstracoes;
using EncurtadorLinks.Api.Endpoints;
using EncurtadorLinks.Api.Infraestrutura.BancoDados;
using EncurtadorLinks.Api.Infraestrutura.Configuracoes;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddUserSecrets<Program>(optional: true);

builder.Services.AddProblemDetails();

builder.Services.Configure<OpcoesSeguranca>(
    builder.Configuration.GetSection(OpcoesSeguranca.Secao));

builder.Services.AddDbContext<EncurtadorDbContext>((provedor, opcoes) =>
{
    var configuracao = provedor.GetRequiredService<IConfiguration>();
    var stringConexao =
        configuracao.GetConnectionString("EncurtadorConnection")
        ?? configuracao["EncurtadorConnection"];

    if (string.IsNullOrWhiteSpace(stringConexao))
    {
        if (EF.IsDesignTime)
        {
            opcoes.UseNpgsql();
            return;
        }

        throw new InvalidOperationException(
            "A connection string 'EncurtadorConnection' não foi configurada nos User Secrets.");
    }

    opcoes.UseNpgsql(stringConexao);
});

builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton<IGeradorCodigoLink, GeradorCodigoLink>();
builder.Services.AddSingleton<ValidadorCodigoLink>();
builder.Services.AddSingleton<IValidadorChaveGerenciamento, ValidadorChaveGerenciamento>();

builder.Services.AddHttpClient<IVerificadorUrl, VerificadorUrlHttp>(cliente =>
{
    cliente.Timeout = TimeSpan.FromSeconds(5);
});

builder.Services.AddScoped<ValidadorUrlDestino>();
builder.Services.AddScoped<ILinkRepositorio, LinkRepositorio>();
builder.Services.AddScoped<LinkServico>();

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();

app.MapearEndpointsLink();

app.Run();

public partial class Program;
