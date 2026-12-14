using System.Net;
using System.Net.Http.Json;
using EncurtadorLinks.Api.Aplicacao;
using EncurtadorLinks.Api.Aplicacao.Contratos;
using EncurtadorLinks.Api.Infraestrutura.BancoDados;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace EncurtadorLinks.Testes.Integracao;

public sealed class CriarLinkCodigoProprioIntegracaoTestes : IClassFixture<AplicacaoWebFabrica>
{
    private readonly AplicacaoWebFabrica _fabrica;
    private readonly GeradorCodigoLink _geradorSufixo = new();

    public CriarLinkCodigoProprioIntegracaoTestes(AplicacaoWebFabrica fabrica)
    {
        _fabrica = fabrica;
    }

    [Fact]
    public async Task PostApiLinks_ComCodigoProprioValido_DeveCriarRetornar201EPersistirNoBanco()
    {
        _fabrica.VerificadorUrlResposta = _ => true;
        using var cliente = _fabrica.CreateClient();
        var codigoProprio = $"PROPRIO{_geradorSufixo.Gerar()}";

        try
        {
            const string urlDestino = "https://example.com/codigo-proprio-t06";
            var resposta = await cliente.PostAsJsonAsync(
                "/api/links",
                new CriarLinkRequisicao(urlDestino, Codigo: codigoProprio));

            Assert.Equal(HttpStatusCode.Created, resposta.StatusCode);

            var corpo = await resposta.Content.ReadFromJsonAsync<CriarLinkResposta>();
            Assert.NotNull(corpo);
            Assert.Equal(codigoProprio, corpo.Codigo);
            Assert.Equal($"http://localhost/{codigoProprio}", corpo.UrlCurta);
            Assert.Equal(corpo.UrlCurta, resposta.Headers.Location?.ToString());

            using var escopo = _fabrica.Services.CreateScope();
            var contexto = escopo.ServiceProvider.GetRequiredService<EncurtadorDbContext>();
            var linkPersistido = await contexto.Links.AsNoTracking().FirstOrDefaultAsync(l => l.Codigo == codigoProprio);

            Assert.NotNull(linkPersistido);
            Assert.Equal(urlDestino, linkPersistido.UrlDestino);
        }
        finally
        {
            await RemoverLinkSeExistirAsync(codigoProprio);
        }
    }

    [Theory]
    [InlineData("")]
    [InlineData("ABC")]
    [InlineData("LINK0")]
    [InlineData("minusculo")]
    [InlineData("COM ESPACO")]
    [InlineData("ABCDEFGHIJ123456789AB")]
    public async Task PostApiLinks_ComCodigoProprioInvalido_DeveRetornar400ComProblemDetails(string codigoInvalido)
    {
        _fabrica.VerificadorUrlResposta = _ => true;
        using var cliente = _fabrica.CreateClient();

        var resposta = await cliente.PostAsJsonAsync(
            "/api/links",
            new CriarLinkRequisicao("https://example.com/invalido", Codigo: codigoInvalido));

        Assert.Equal(HttpStatusCode.BadRequest, resposta.StatusCode);
        Assert.Equal("application/problem+json", resposta.Content.Headers.ContentType?.MediaType);

        var problema = await resposta.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.NotNull(problema);
        Assert.Equal(400, problema.Status);
    }

    [Fact]
    public async Task PostApiLinks_ComCodigoProprioDuplicado_DeveRetornar409ComProblemDetails()
    {
        _fabrica.VerificadorUrlResposta = _ => true;
        using var cliente = _fabrica.CreateClient();
        var codigoDuplicado = $"DUPLIC{_geradorSufixo.Gerar()}";

        try
        {
            var primeira = await cliente.PostAsJsonAsync(
                "/api/links",
                new CriarLinkRequisicao("https://example.com/primeiro", Codigo: codigoDuplicado));
            Assert.Equal(HttpStatusCode.Created, primeira.StatusCode);

            var segunda = await cliente.PostAsJsonAsync(
                "/api/links",
                new CriarLinkRequisicao("https://example.com/segundo", Codigo: codigoDuplicado));

            Assert.Equal(HttpStatusCode.Conflict, segunda.StatusCode);
            Assert.Equal("application/problem+json", segunda.Content.Headers.ContentType?.MediaType);

            var problema = await segunda.Content.ReadFromJsonAsync<ProblemDetails>();
            Assert.NotNull(problema);
            Assert.Equal(409, problema.Status);
            Assert.Contains(codigoDuplicado, problema.Detail);
        }
        finally
        {
            await RemoverLinkSeExistirAsync(codigoDuplicado);
        }
    }

    [Fact]
    public async Task PostApiLinks_ComCodigoProprioDuplicadoConcorrente_DeveCriarApenasUmERetornar409ParaDemais()
    {
        const int requisicoesSimultaneas = 5;

        _fabrica.VerificadorUrlResposta = _ => true;
        using var cliente = _fabrica.CreateClient();
        var codigoConcorrente = $"CONCOR{_geradorSufixo.Gerar()}";

        try
        {
            var tarefas = Enumerable.Range(0, requisicoesSimultaneas)
                .Select(indice => cliente.PostAsJsonAsync(
                    "/api/links",
                    new CriarLinkRequisicao($"https://example.com/corrida/{indice}", Codigo: codigoConcorrente)))
                .ToArray();

            var respostas = await Task.WhenAll(tarefas);

            var criadas = respostas.Count(r => r.StatusCode == HttpStatusCode.Created);
            var conflitos = respostas.Count(r => r.StatusCode == HttpStatusCode.Conflict);

            foreach (var resposta in respostas)
                resposta.Dispose();

            Assert.Equal(1, criadas);
            Assert.Equal(requisicoesSimultaneas - 1, conflitos);
        }
        finally
        {
            await RemoverLinkSeExistirAsync(codigoConcorrente);
        }
    }

    private async Task RemoverLinkSeExistirAsync(string codigo)
    {
        using var escopo = _fabrica.Services.CreateScope();
        var contexto = escopo.ServiceProvider.GetRequiredService<EncurtadorDbContext>();
        await contexto.Links.Where(l => l.Codigo == codigo).ExecuteDeleteAsync();
    }
}
