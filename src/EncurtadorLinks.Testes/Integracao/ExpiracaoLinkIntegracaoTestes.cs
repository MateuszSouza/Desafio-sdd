using System.Net;
using System.Net.Http.Json;
using EncurtadorLinks.Api.Aplicacao;
using EncurtadorLinks.Api.Aplicacao.Contratos;
using EncurtadorLinks.Api.Dominio;
using EncurtadorLinks.Api.Infraestrutura.BancoDados;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace EncurtadorLinks.Testes.Integracao;

public sealed class ExpiracaoLinkIntegracaoTestes : IClassFixture<AplicacaoWebFabrica>
{
    private readonly AplicacaoWebFabrica _fabrica;
    private readonly GeradorCodigoLink _geradorSufixo = new();

    public ExpiracaoLinkIntegracaoTestes(AplicacaoWebFabrica fabrica)
    {
        _fabrica = fabrica;
    }

    [Fact]
    public async Task PostApiLinks_ComExpiracaoNoPassado_DeveRetornar400ComProblemDetails()
    {
        _fabrica.VerificadorUrlResposta = _ => true;
        using var cliente = _fabrica.CreateClient();
        var expiracaoPassada = DateTimeOffset.UtcNow.AddMinutes(-5);

        var resposta = await cliente.PostAsJsonAsync(
            "/api/links",
            new CriarLinkRequisicao("https://example.com/expirado-passado", ExpiraEmUtc: expiracaoPassada));

        Assert.Equal(HttpStatusCode.BadRequest, resposta.StatusCode);
        Assert.Equal("application/problem+json", resposta.Content.Headers.ContentType?.MediaType);

        var problema = await resposta.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.NotNull(problema);
        Assert.Equal(400, problema.Status);
        Assert.Contains("futuro", problema.Detail);
    }

    [Fact]
    public async Task GetCodigo_QuandoLinkExpirado_DeveRetornar410ComProblemDetailsENaoIncrementarContador()
    {
        using var cliente = _fabrica.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });
        var codigoExpirado = $"EXPIR{_geradorSufixo.Gerar()}";

        try
        {
            using (var escopo = _fabrica.Services.CreateScope())
            {
                var contexto = escopo.ServiceProvider.GetRequiredService<EncurtadorDbContext>();
                contexto.Links.Add(new Link
                {
                    Id = Guid.NewGuid(),
                    Codigo = codigoExpirado,
                    UrlDestino = "https://example.com/ja-expirado",
                    CriadoEmUtc = DateTimeOffset.UtcNow.AddDays(-2),
                    ExpiraEmUtc = DateTimeOffset.UtcNow.AddMinutes(-1),
                    TotalAcessos = 3
                });
                await contexto.SaveChangesAsync();
            }

            for (var tentativa = 0; tentativa < 2; tentativa++)
            {
                var resposta = await cliente.GetAsync($"/{codigoExpirado}");

                Assert.Equal(HttpStatusCode.Gone, resposta.StatusCode);
                Assert.Equal("application/problem+json", resposta.Content.Headers.ContentType?.MediaType);

                var problema = await resposta.Content.ReadFromJsonAsync<ProblemDetails>();
                Assert.NotNull(problema);
                Assert.Equal(410, problema.Status);
            }

            using (var escopo = _fabrica.Services.CreateScope())
            {
                var contexto = escopo.ServiceProvider.GetRequiredService<EncurtadorDbContext>();
                var linkPersistido = await contexto.Links.AsNoTracking().SingleAsync(l => l.Codigo == codigoExpirado);
                Assert.Equal(3L, linkPersistido.TotalAcessos);
            }
        }
        finally
        {
            await RemoverLinkSeExistirAsync(codigoExpirado);
        }
    }

    [Fact]
    public async Task GetCodigo_QuandoLinkValidoExpiraDepoisDeAcessos_DevePararDeRedirecionarEManterContagem()
    {
        _fabrica.VerificadorUrlResposta = _ => true;
        using var cliente = _fabrica.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });
        string? codigoCriado = null;

        try
        {
            var expiracaoBrasilia = DateTimeOffset.UtcNow.AddHours(2).ToOffset(TimeSpan.FromHours(-3));
            var respostaCriacao = await cliente.PostAsJsonAsync(
                "/api/links",
                new CriarLinkRequisicao("https://example.com/ciclo-expiracao", ExpiraEmUtc: expiracaoBrasilia));
            Assert.Equal(HttpStatusCode.Created, respostaCriacao.StatusCode);

            var criado = await respostaCriacao.Content.ReadFromJsonAsync<CriarLinkResposta>();
            Assert.NotNull(criado);
            codigoCriado = criado.Codigo;

            using var acesso1 = await cliente.GetAsync($"/{criado.Codigo}");
            using var acesso2 = await cliente.GetAsync($"/{criado.Codigo}");
            Assert.Equal(HttpStatusCode.Redirect, acesso1.StatusCode);
            Assert.Equal(HttpStatusCode.Redirect, acesso2.StatusCode);

            using (var escopo = _fabrica.Services.CreateScope())
            {
                var contexto = escopo.ServiceProvider.GetRequiredService<EncurtadorDbContext>();
                await contexto.Links
                    .Where(l => l.Codigo == criado.Codigo)
                    .ExecuteUpdateAsync(s => s.SetProperty(l => l.ExpiraEmUtc, DateTimeOffset.UtcNow.AddSeconds(-5)));
            }

            var respostaExpirada = await cliente.GetAsync($"/{criado.Codigo}");
            Assert.Equal(HttpStatusCode.Gone, respostaExpirada.StatusCode);

            using (var escopo = _fabrica.Services.CreateScope())
            {
                var contexto = escopo.ServiceProvider.GetRequiredService<EncurtadorDbContext>();
                var linkFinal = await contexto.Links.AsNoTracking().SingleAsync(l => l.Codigo == criado.Codigo);
                Assert.Equal(2L, linkFinal.TotalAcessos);
            }
        }
        finally
        {
            await RemoverLinkSeExistirAsync(codigoCriado);
        }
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
