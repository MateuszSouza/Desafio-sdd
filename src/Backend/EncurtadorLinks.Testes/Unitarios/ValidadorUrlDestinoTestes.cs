using EncurtadorLinks.Api.Aplicacao;
using EncurtadorLinks.Api.Aplicacao.Abstracoes;

namespace EncurtadorLinks.Testes.Unitarios;

public sealed class ValidadorUrlDestinoTestes
{
    [Theory]
    [InlineData("http://example.com")]
    [InlineData("https://example.com/artigo?id=42")]
    [InlineData("http://localhost:5080/saude")]
    [InlineData("http://127.0.0.1:8080/teste")]
    public async Task ValidarAsync_QuandoUrlHttpHttpsOuLocalAcessivel_DeveRetornarNulo(string url)
    {
        var verificador = new VerificadorUrlFalso(resultado: true);
        var validador = new ValidadorUrlDestino(verificador);

        var erro = await validador.ValidarAsync(url);

        Assert.Null(erro);
        Assert.Equal(1, verificador.TotalChamadas);
        Assert.Equal(new Uri(url), verificador.UltimaUriVerificada);
    }

    [Fact]
    public async Task ValidarAsync_QuandoUrlPossuiExatamente2048CaracteresEAcessivel_DeveAceitar()
    {
        const string prefixo = "https://example.com/";
        var url = prefixo + new string('a', ValidadorUrlDestino.TamanhoMaximoUrl - prefixo.Length);
        var verificador = new VerificadorUrlFalso(resultado: true);
        var validador = new ValidadorUrlDestino(verificador);

        var erro = await validador.ValidarAsync(url);

        Assert.Equal(2048, url.Length);
        Assert.Null(erro);
        Assert.Equal(1, verificador.TotalChamadas);
    }

    [Fact]
    public async Task ValidarAsync_QuandoUrlExcede2048Caracteres_DeveRecusarSemChamarVerificador()
    {
        const string prefixo = "https://example.com/";
        var url = prefixo + new string('a', ValidadorUrlDestino.TamanhoMaximoUrl - prefixo.Length + 1);
        var verificador = new VerificadorUrlFalso(resultado: true);
        var validador = new ValidadorUrlDestino(verificador);

        var erro = await validador.ValidarAsync(url);

        Assert.Equal(2049, url.Length);
        Assert.NotNull(erro);
        Assert.Contains("2048", erro);
        Assert.Equal(0, verificador.TotalChamadas);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task ValidarAsync_QuandoUrlNulaVaziaOuEspacos_DeveRecusarSemChamarVerificador(string? url)
    {
        var verificador = new VerificadorUrlFalso(resultado: true);
        var validador = new ValidadorUrlDestino(verificador);

        var erro = await validador.ValidarAsync(url);

        Assert.NotNull(erro);
        Assert.Contains("obrigatória", erro);
        Assert.Equal(0, verificador.TotalChamadas);
    }

    [Theory]
    [InlineData("nao-e-uma-url")]
    [InlineData("/caminho/relativo")]
    [InlineData("example.com/sem-protocolo")]
    public async Task ValidarAsync_QuandoUrlMalformadaOuRelativa_DeveRecusarSemChamarVerificador(string url)
    {
        var verificador = new VerificadorUrlFalso(resultado: true);
        var validador = new ValidadorUrlDestino(verificador);

        var erro = await validador.ValidarAsync(url);

        Assert.NotNull(erro);
        Assert.Equal(0, verificador.TotalChamadas);
    }

    [Theory]
    [InlineData("ftp://example.com/arquivo.zip")]
    [InlineData("javascript:alert(1)")]
    [InlineData("file:///c:/dados/arquivo.txt")]
    [InlineData("mailto:contato@example.com")]
    public async Task ValidarAsync_QuandoProtocoloNaoEhHttpNemHttps_DeveRecusarSemChamarVerificador(string url)
    {
        var verificador = new VerificadorUrlFalso(resultado: true);
        var validador = new ValidadorUrlDestino(verificador);

        var erro = await validador.ValidarAsync(url);

        Assert.NotNull(erro);
        Assert.Contains("http ou https", erro);
        Assert.Equal(0, verificador.TotalChamadas);
    }

    [Theory]
    [InlineData("https://site-fora-do-ar.example")]
    [InlineData("http://localhost:59999/inexistente")]
    public async Task ValidarAsync_QuandoUrlInacessivel_DeveRecusarComMensagemEmPortugues(string url)
    {
        var verificador = new VerificadorUrlFalso(resultado: false);
        var validador = new ValidadorUrlDestino(verificador);

        var erro = await validador.ValidarAsync(url);

        Assert.NotNull(erro);
        Assert.Contains("acessível", erro);
        Assert.Equal(1, verificador.TotalChamadas);
    }

    private sealed class VerificadorUrlFalso : IVerificadorUrl
    {
        private readonly bool _resultado;

        public VerificadorUrlFalso(bool resultado)
        {
            _resultado = resultado;
        }

        public int TotalChamadas { get; private set; }
        public Uri? UltimaUriVerificada { get; private set; }

        public Task<bool> UrlFuncionaAsync(Uri uri, CancellationToken cancellationToken = default)
        {
            TotalChamadas++;
            UltimaUriVerificada = uri;
            return Task.FromResult(_resultado);
        }
    }
}
