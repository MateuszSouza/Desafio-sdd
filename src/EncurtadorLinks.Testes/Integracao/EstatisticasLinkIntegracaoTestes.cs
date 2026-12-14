using System.Net;
using System.Net.Http.Json;
using EncurtadorLinks.Api.Aplicacao.Contratos;
using EncurtadorLinks.Api.Infraestrutura.BancoDados;
using EncurtadorLinks.Api.Infraestrutura.Configuracoes;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace EncurtadorLinks.Testes.Integracao;

public sealed class EstatisticasLinkIntegracaoTestes : IClassFixture<AplicacaoWebFabrica>
{
    private readonly AplicacaoWebFabrica _fabrica;

    public EstatisticasLinkIntegracaoTestes(AplicacaoWebFabrica fabrica)
    {
        _fabrica = fabrica;
    }

    [Fact]
    public async Task GetStats_ComChaveValida_DeveRetornar200ComUrlDestinoTotalAcessosEExpiracao()
    {
        _fabrica.VerificadorUrlResposta = _ => true;
        using var cliente = _fabrica.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });
        string? codigoCriado = null;

        try
        {
            const string urlDestino = "https://example.com/estatisticas-t09";
            var expiracaoUtc = DateTimeOffset.UtcNow.AddDays(3);
            var expiracaoEsperada = new DateTimeOffset(expiracaoUtc.Ticks - (expiracaoUtc.Ticks % 10), TimeSpan.Zero);

            var respostaCriacao = await cliente.PostAsJsonAsync(
                "/api/links",
                new CriarLinkRequisicao(urlDestino, ExpiraEmUtc: expiracaoEsperada));
            Assert.Equal(HttpStatusCode.Created, respostaCriacao.StatusCode);

            var criado = await respostaCriacao.Content.ReadFromJsonAsync<CriarLinkResposta>();
            Assert.NotNull(criado);
            codigoCriado = criado.Codigo;

            using var acesso1 = await cliente.GetAsync($"/{criado.Codigo}");
            using var acesso2 = await cliente.GetAsync($"/{criado.Codigo}");
            Assert.Equal(HttpStatusCode.Redirect, acesso1.StatusCode);
            Assert.Equal(HttpStatusCode.Redirect, acesso2.StatusCode);

            using var requisicaoStats = new HttpRequestMessage(HttpMethod.Get, $"/api/links/{criado.Codigo}/stats");
            requisicaoStats.Headers.Add(OpcoesSeguranca.NomeHeaderChave, ObterChaveConfigurada());

            var respostaStats = await cliente.SendAsync(requisicaoStats);

            Assert.Equal(HttpStatusCode.OK, respostaStats.StatusCode);

            var estatisticas = await respostaStats.Content.ReadFromJsonAsync<EstatisticasLinkResposta>();
            Assert.NotNull(estatisticas);
            Assert.Equal(urlDestino, estatisticas.UrlDestino);
            Assert.Equal(2L, estatisticas.TotalAcessos);
            Assert.Equal(expiracaoEsperada, estatisticas.ExpiraEmUtc);
        }
        finally
        {
            await RemoverLinkSeExistirAsync(codigoCriado);
        }
    }

    [Fact]
    public async Task GetStats_SemHeaderDeChave_DeveRetornar401ComProblemDetails()
    {
        using var cliente = _fabrica.CreateClient();

        var resposta = await cliente.GetAsync("/api/links/ABC1234/stats");

        Assert.Equal(HttpStatusCode.Unauthorized, resposta.StatusCode);
        Assert.Equal("application/problem+json", resposta.Content.Headers.ContentType?.MediaType);

        var problema = await resposta.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.NotNull(problema);
        Assert.Equal(401, problema.Status);
    }

    [Fact]
    public async Task GetStats_ComChaveInvalida_DeveRetornar401ComProblemDetails()
    {
        using var cliente = _fabrica.CreateClient();
        using var requisicao = new HttpRequestMessage(HttpMethod.Get, "/api/links/ABC1234/stats");
        requisicao.Headers.Add(OpcoesSeguranca.NomeHeaderChave, "chave-totalmente-invalida");

        var resposta = await cliente.SendAsync(requisicao);

        Assert.Equal(HttpStatusCode.Unauthorized, resposta.StatusCode);
        Assert.Equal("application/problem+json", resposta.Content.Headers.ContentType?.MediaType);

        var problema = await resposta.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.NotNull(problema);
        Assert.Equal(401, problema.Status);
    }

    [Fact]
    public async Task GetStats_ComChaveValidaECodigoInexistente_DeveRetornar404ComProblemDetails()
    {
        using var cliente = _fabrica.CreateClient();
        using var requisicao = new HttpRequestMessage(HttpMethod.Get, "/api/links/INEXISTENT99/stats");
        requisicao.Headers.Add(OpcoesSeguranca.NomeHeaderChave, ObterChaveConfigurada());

        var resposta = await cliente.SendAsync(requisicao);

        Assert.Equal(HttpStatusCode.NotFound, resposta.StatusCode);
        Assert.Equal("application/problem+json", resposta.Content.Headers.ContentType?.MediaType);

        var problema = await resposta.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.NotNull(problema);
        Assert.Equal(404, problema.Status);
    }

    private string ObterChaveConfigurada() =>
        _fabrica.Services.GetRequiredService<IOptions<OpcoesSeguranca>>().Value.ChaveGerenciamento;

    private async Task RemoverLinkSeExistirAsync(string? codigo)
    {
        if (string.IsNullOrEmpty(codigo))
            return;

        using var escopo = _fabrica.Services.CreateScope();
        var contexto = escopo.ServiceProvider.GetRequiredService<EncurtadorDbContext>();
        await contexto.Links.Where(l => l.Codigo == codigo).ExecuteDeleteAsync();
    }
}
