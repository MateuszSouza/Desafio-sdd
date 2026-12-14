using System.Net;
using System.Net.Http.Json;
using EncurtadorLinks.Api.Aplicacao.Contratos;
using EncurtadorLinks.Api.Infraestrutura.BancoDados;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace EncurtadorLinks.Testes.Integracao;

public sealed class ContadorConcorrenteIntegracaoTestes : IClassFixture<AplicacaoWebFabrica>
{
    private readonly AplicacaoWebFabrica _fabrica;

    public ContadorConcorrenteIntegracaoTestes(AplicacaoWebFabrica fabrica)
    {
        _fabrica = fabrica;
    }

    [Fact]
    public async Task GetCodigo_SobAcessosConcorrentes_DeveIncrementarContadorAtomicamenteSemPerderNenhumaContagem()
    {
        const int acessosConcorrentes = 50;
        const int acessosSequenciaisExtras = 5;

        _fabrica.VerificadorUrlResposta = _ => true;
        using var cliente = _fabrica.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });
        string? codigoCriado = null;

        try
        {
            const string urlDestino = "https://example.com/concorrencia-t08";
            var respostaCriacao = await cliente.PostAsJsonAsync("/api/links", new CriarLinkRequisicao(urlDestino));
            Assert.Equal(HttpStatusCode.Created, respostaCriacao.StatusCode);

            var criado = await respostaCriacao.Content.ReadFromJsonAsync<CriarLinkResposta>();
            Assert.NotNull(criado);
            codigoCriado = criado.Codigo;

            var tarefas = Enumerable.Range(0, acessosConcorrentes)
                .Select(_ => cliente.GetAsync($"/{criado.Codigo}"))
                .ToArray();

            var respostas = await Task.WhenAll(tarefas);

            Assert.All(respostas, resposta =>
            {
                Assert.Equal(HttpStatusCode.Redirect, resposta.StatusCode);
                Assert.Equal(urlDestino, resposta.Headers.Location?.ToString());
                resposta.Dispose();
            });

            var contagemAposConcorrencia = await ObterTotalAcessosNoBancoAsync(criado.Codigo);
            Assert.Equal(acessosConcorrentes, contagemAposConcorrencia);

            for (var i = 0; i < acessosSequenciaisExtras; i++)
            {
                using var respostaExtra = await cliente.GetAsync($"/{criado.Codigo}");
                Assert.Equal(HttpStatusCode.Redirect, respostaExtra.StatusCode);
            }

            var contagemFinal = await ObterTotalAcessosNoBancoAsync(criado.Codigo);
            Assert.Equal(acessosConcorrentes + acessosSequenciaisExtras, contagemFinal);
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

    private async Task<long> ObterTotalAcessosNoBancoAsync(string codigo)
    {
        using var escopo = _fabrica.Services.CreateScope();
        var contexto = escopo.ServiceProvider.GetRequiredService<EncurtadorDbContext>();
        var link = await contexto.Links.AsNoTracking().SingleAsync(l => l.Codigo == codigo);
        return link.TotalAcessos;
    }
}
