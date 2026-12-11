using EncurtadorLinks.Api.Infraestrutura.BancoDados;
using Microsoft.Extensions.Configuration;

namespace EncurtadorLinks.Testes.Unitarios;

public sealed class ResolvedorConexaoBancoTestes
{
    [Fact]
    public void ObterStringConexao_QuandoDefinidaEmConnectionStrings_DeveRetornarValor()
    {
        const string esperada = "Host=localhost;Database=encurtador;Username=postgres;Password=segredo";
        var configuracao = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:EncurtadorConnection"] = esperada
            })
            .Build();

        var resultado = ResolvedorConexaoBanco.ObterStringConexao(configuracao);

        Assert.Equal(esperada, resultado);
    }

    [Fact]
    public void ObterStringConexao_QuandoDefinidaNaRaiz_DeveRetornarValor()
    {
        const string esperada = "Host=localhost;Database=encurtador_raiz;Username=postgres;Password=segredo";
        var configuracao = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["EncurtadorConnection"] = esperada
            })
            .Build();

        var resultado = ResolvedorConexaoBanco.ObterStringConexao(configuracao);

        Assert.Equal(esperada, resultado);
    }

    [Fact]
    public void ObterStringConexao_QuandoDefinidaNosDoisLocais_DevePriorizarConnectionStrings()
    {
        const string viaConnectionStrings = "Host=localhost;Database=prioritaria";
        const string viaRaiz = "Host=localhost;Database=secundaria";
        var configuracao = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:EncurtadorConnection"] = viaConnectionStrings,
                ["EncurtadorConnection"] = viaRaiz
            })
            .Build();

        var resultado = ResolvedorConexaoBanco.ObterStringConexao(configuracao);

        Assert.Equal(viaConnectionStrings, resultado);
    }

    [Fact]
    public void ObterStringConexao_QuandoConnectionStringsEstiverEmBranco_DeveUsarChaveDaRaiz()
    {
        const string viaRaiz = "Host=localhost;Database=fallback";
        var configuracao = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:EncurtadorConnection"] = "   ",
                ["EncurtadorConnection"] = viaRaiz
            })
            .Build();

        var resultado = ResolvedorConexaoBanco.ObterStringConexao(configuracao);

        Assert.Equal(viaRaiz, resultado);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void ObterStringConexao_QuandoAusenteOuEmBranco_DeveRetornarNulo(string? valor)
    {
        var configuracao = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:EncurtadorConnection"] = valor,
                ["EncurtadorConnection"] = valor
            })
            .Build();

        var resultado = ResolvedorConexaoBanco.ObterStringConexao(configuracao);

        Assert.Null(resultado);
    }

    [Fact]
    public void ObterStringConexaoObrigatoria_QuandoAusente_DeveLancarExcecaoComMensagemEmPortugues()
    {
        var configuracao = new ConfigurationBuilder().Build();

        var excecao = Assert.Throws<InvalidOperationException>(
            () => ResolvedorConexaoBanco.ObterStringConexaoObrigatoria(configuracao));

        Assert.Contains("EncurtadorConnection", excecao.Message);
        Assert.Contains("User Secrets", excecao.Message);
    }
}
