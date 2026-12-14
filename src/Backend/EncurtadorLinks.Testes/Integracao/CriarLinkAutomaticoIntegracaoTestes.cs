using System.Net;
using System.Net.Http.Json;
using EncurtadorLinks.Api.Aplicacao;
using EncurtadorLinks.Api.Aplicacao.Contratos;
using EncurtadorLinks.Api.Infraestrutura.BancoDados;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace EncurtadorLinks.Testes.Integracao;

public sealed class CriarLinkAutomaticoIntegracaoTestes : IClassFixture<AplicacaoWebFabrica>
{
    private readonly AplicacaoWebFabrica _fabrica;

    public CriarLinkAutomaticoIntegracaoTestes(AplicacaoWebFabrica fabrica)
    {
        _fabrica = fabrica;
    }

    [Fact]
    public async Task PostApiLinks_ComUrlValida_DeveCriarLinkAutomaticoRetornar201EPersistirNoBanco()
    {
        _fabrica.VerificadorUrlResposta = _ => true;
        using var cliente = _fabrica.CreateClient();
        string? codigoCriado = null;

        try
        {
            const string urlDestino = "https://example.com/teste-integracao-t05";
            var resposta = await cliente.PostAsJsonAsync("/api/links", new CriarLinkRequisicao(urlDestino));

            Assert.Equal(HttpStatusCode.Created, resposta.StatusCode);

            var corpo = await resposta.Content.ReadFromJsonAsync<CriarLinkResposta>();
            Assert.NotNull(corpo);
            codigoCriado = corpo.Codigo;

            Assert.Equal(GeradorCodigoLink.TamanhoCodigoAutomatico, corpo.Codigo.Length);
            Assert.All(corpo.Codigo, caractere => Assert.Contains(caractere, GeradorCodigoLink.Alfabeto));
            Assert.Equal($"http://localhost/{corpo.Codigo}", corpo.UrlCurta);
            Assert.Equal(corpo.UrlCurta, resposta.Headers.Location?.ToString());

            using var escopo = _fabrica.Services.CreateScope();
            var contexto = escopo.ServiceProvider.GetRequiredService<EncurtadorDbContext>();
            var linkPersistido = await contexto.Links.AsNoTracking().FirstOrDefaultAsync(l => l.Codigo == corpo.Codigo);

            Assert.NotNull(linkPersistido);
            Assert.Equal(urlDestino, linkPersistido.UrlDestino);
            Assert.Equal(0L, linkPersistido.TotalAcessos);
            Assert.Null(linkPersistido.ExpiraEmUtc);
        }
        finally
        {
            if (!string.IsNullOrEmpty(codigoCriado))
            {
                using var escopo = _fabrica.Services.CreateScope();
                var contexto = escopo.ServiceProvider.GetRequiredService<EncurtadorDbContext>();
                await contexto.Links.Where(l => l.Codigo == codigoCriado).ExecuteDeleteAsync();
            }
        }
    }

    [Fact]
    public async Task PostApiLinks_ComUrlInvalida_DeveRetornar400ComProblemDetails()
    {
        _fabrica.VerificadorUrlResposta = _ => true;
        using var cliente = _fabrica.CreateClient();

        var resposta = await cliente.PostAsJsonAsync("/api/links", new CriarLinkRequisicao("ftp://example.com/invalido"));

        Assert.Equal(HttpStatusCode.BadRequest, resposta.StatusCode);
        Assert.Equal("application/problem+json", resposta.Content.Headers.ContentType?.MediaType);

        var problema = await resposta.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.NotNull(problema);
        Assert.Equal(400, problema.Status);
        Assert.Contains("http ou https", problema.Detail);
    }
}
