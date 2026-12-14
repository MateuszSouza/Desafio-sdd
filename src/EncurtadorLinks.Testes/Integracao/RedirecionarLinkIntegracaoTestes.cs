using System.Net;
using System.Net.Http.Json;
using EncurtadorLinks.Api.Aplicacao.Contratos;
using EncurtadorLinks.Api.Infraestrutura.BancoDados;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace EncurtadorLinks.Testes.Integracao;

public sealed class RedirecionarLinkIntegracaoTestes : IClassFixture<AplicacaoWebFabrica>
{
    private readonly AplicacaoWebFabrica _fabrica;

    public RedirecionarLinkIntegracaoTestes(AplicacaoWebFabrica fabrica)
    {
        _fabrica = fabrica;
    }

    [Fact]
    public async Task GetCodigo_QuandoLinkExiste_DeveRetornar302ComLocationEIncrementarContador()
    {
        _fabrica.VerificadorUrlResposta = _ => true;
        using var cliente = _fabrica.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });
        string? codigoCriado = null;

        try
        {
            const string urlDestino = "https://example.com/redirecionamento-t07";
            var respostaCriacao = await cliente.PostAsJsonAsync("/api/links", new CriarLinkRequisicao(urlDestino));
            Assert.Equal(HttpStatusCode.Created, respostaCriacao.StatusCode);

            var criado = await respostaCriacao.Content.ReadFromJsonAsync<CriarLinkResposta>();
            Assert.NotNull(criado);
            codigoCriado = criado.Codigo;

            var respostaRedirect = await cliente.GetAsync($"/{criado.Codigo}");

            Assert.Equal(HttpStatusCode.Redirect, respostaRedirect.StatusCode);
            Assert.Equal(urlDestino, respostaRedirect.Headers.Location?.ToString());

            using var escopo = _fabrica.Services.CreateScope();
            var contexto = escopo.ServiceProvider.GetRequiredService<EncurtadorDbContext>();
            var linkPersistido = await contexto.Links.AsNoTracking().FirstOrDefaultAsync(l => l.Codigo == criado.Codigo);

            Assert.NotNull(linkPersistido);
            Assert.Equal(1L, linkPersistido.TotalAcessos);
        }
        finally
        {
            await RemoverLinkSeExistirAsync(codigoCriado);
        }
    }

    [Fact]
    public async Task GetCodigo_QuandoLinkNaoExiste_DeveRetornar404ComProblemDetails()
    {
        using var cliente = _fabrica.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

        var resposta = await cliente.GetAsync("/INEXISTENT99");

        Assert.Equal(HttpStatusCode.NotFound, resposta.StatusCode);
        Assert.Equal("application/problem+json", resposta.Content.Headers.ContentType?.MediaType);

        var problema = await resposta.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.NotNull(problema);
        Assert.Equal(404, problema.Status);
    }

    private async Task RemoverLinkSeExistirAsync(string? codigo)
    {
        if (string.IsNullOrEmpty(codigo))
            return;

        using var escopo = _fabrica.Services.CreateScope();
        var contexto = escopo.ServiceProvider.GetRequiredService<EncurtadorDbContext>();
        await contexto.Links.Where(l => l.Codigo == codigo).ExecuteDeleteAsync();
    }
}
