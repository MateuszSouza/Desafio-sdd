using EncurtadorLinks.Api.Aplicacao;
using EncurtadorLinks.Api.Infraestrutura.Configuracoes;
using Microsoft.Extensions.Options;

namespace EncurtadorLinks.Testes.Unitarios;

public sealed class ValidadorChaveGerenciamentoTestes
{
    [Fact]
    public void EhValida_QuandoChaveCorrespondeAConfigurada_DeveRetornarVerdadeiro()
    {
        var validador = CriarValidador("chave-secreta-123");

        Assert.True(validador.EhValida("chave-secreta-123"));
    }

    [Theory]
    [InlineData("chave-errada")]
    [InlineData("CHAVE-SECRETA-123")]
    [InlineData("chave-secreta-12")]
    [InlineData("chave-secreta-1234")]
    [InlineData(" chave-secreta-123")]
    public void EhValida_QuandoChaveInformadaEhDiferente_DeveRetornarFalso(string chaveInformada)
    {
        var validador = CriarValidador("chave-secreta-123");

        Assert.False(validador.EhValida(chaveInformada));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void EhValida_QuandoChaveInformadaNulaOuEmBranco_DeveRetornarFalso(string? chaveInformada)
    {
        var validador = CriarValidador("chave-secreta-123");

        Assert.False(validador.EhValida(chaveInformada));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void EhValida_QuandoChaveConfiguradaAusenteOuEmBranco_DeveRetornarFalso(string chaveConfigurada)
    {
        var validador = CriarValidador(chaveConfigurada);

        Assert.False(validador.EhValida("qualquer-chave"));
    }

    private static ValidadorChaveGerenciamento CriarValidador(string chaveConfigurada) =>
        new(Options.Create(new OpcoesSeguranca { ChaveGerenciamento = chaveConfigurada }));
}
