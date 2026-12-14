using EncurtadorLinks.Api.Aplicacao;

namespace EncurtadorLinks.Testes.Unitarios;

public sealed class ValidadorCodigoLinkTestes
{
    private readonly ValidadorCodigoLink _validador = new();

    [Theory]
    [InlineData("ABCD")]
    [InlineData("MEULINK19")]
    [InlineData("123456789")]
    [InlineData("ABCDEFGHIJ123456789A")]
    public void Validar_QuandoCodigoPersonalizadoValido_DeveRetornarNulo(string codigo)
    {
        var erro = _validador.Validar(codigo);

        Assert.Null(erro);
    }

    [Fact]
    public void Validar_QuandoCodigoVazio_DeveRetornarErro()
    {
        var erro = _validador.Validar(string.Empty);

        Assert.NotNull(erro);
        Assert.Contains("vazio", erro);
    }

    [Theory]
    [InlineData("A")]
    [InlineData("ABC")]
    [InlineData("ABCDEFGHIJ123456789AB")]
    public void Validar_QuandoTamanhoForaDoIntervaloDe4A20_DeveRetornarErro(string codigo)
    {
        var erro = _validador.Validar(codigo);

        Assert.NotNull(erro);
        Assert.Contains("4", erro);
        Assert.Contains("20", erro);
    }

    [Theory]
    [InlineData("LINK0")]
    [InlineData("link1")]
    [InlineData("ABcD")]
    [InlineData("AB CD")]
    [InlineData("AB-CD")]
    [InlineData("AB_CD")]
    [InlineData("AB@CD")]
    [InlineData("ÁBCD")]
    public void Validar_QuandoContemCaractereProibido_DeveRetornarErro(string codigo)
    {
        var erro = _validador.Validar(codigo);

        Assert.NotNull(erro);
        Assert.Contains("A a Z", erro);
        Assert.Contains("1 a 9", erro);
    }
}
