using System.Net;
using EncurtadorLinks.Api.Aplicacao;

namespace EncurtadorLinks.Testes.Unitarios;

public sealed class VerificadorUrlHttpTestes
{
    [Theory]
    [InlineData("https://example.com", HttpStatusCode.OK)]
    [InlineData("http://example.com/sem-conteudo", HttpStatusCode.NoContent)]
    [InlineData("https://example.com/movido", HttpStatusCode.MovedPermanently)]
    [InlineData("http://localhost:5080/local", HttpStatusCode.Found)]
    public async Task UrlFuncionaAsync_QuandoHeadRetorna2xxOu3xx_DeveRetornarVerdadeiro(string url, HttpStatusCode statusCode)
    {
        var manipulador = new ManipuladorHttpFalso((requisicao, _) => Task.FromResult(new HttpResponseMessage(statusCode)));
        using var cliente = new HttpClient(manipulador);
        var verificador = new VerificadorUrlHttp(cliente);

        var funciona = await verificador.UrlFuncionaAsync(new Uri(url));

        Assert.True(funciona);
        Assert.Equal([HttpMethod.Head], manipulador.MetodosRecebidos);
    }

    [Theory]
    [InlineData(HttpStatusCode.MethodNotAllowed)]
    [InlineData(HttpStatusCode.NotImplemented)]
    public async Task UrlFuncionaAsync_QuandoHeadRetorna405Ou501EGetFunciona_DeveFazerFallbackParaGet(HttpStatusCode statusHead)
    {
        var manipulador = new ManipuladorHttpFalso((requisicao, _) =>
        {
            var status = requisicao.Method == HttpMethod.Head ? statusHead : HttpStatusCode.OK;
            return Task.FromResult(new HttpResponseMessage(status));
        });
        using var cliente = new HttpClient(manipulador);
        var verificador = new VerificadorUrlHttp(cliente);

        var funciona = await verificador.UrlFuncionaAsync(new Uri("https://example.com/recurso"));

        Assert.True(funciona);
        Assert.Equal([HttpMethod.Head, HttpMethod.Get], manipulador.MetodosRecebidos);
    }

    [Fact]
    public async Task UrlFuncionaAsync_QuandoHeadRetorna405EGetRetorna404_DeveRetornarFalso()
    {
        var manipulador = new ManipuladorHttpFalso((requisicao, _) =>
        {
            var status = requisicao.Method == HttpMethod.Head ? HttpStatusCode.MethodNotAllowed : HttpStatusCode.NotFound;
            return Task.FromResult(new HttpResponseMessage(status));
        });
        using var cliente = new HttpClient(manipulador);
        var verificador = new VerificadorUrlHttp(cliente);

        var funciona = await verificador.UrlFuncionaAsync(new Uri("https://example.com/inexistente"));

        Assert.False(funciona);
        Assert.Equal([HttpMethod.Head, HttpMethod.Get], manipulador.MetodosRecebidos);
    }

    [Theory]
    [InlineData(HttpStatusCode.BadRequest)]
    [InlineData(HttpStatusCode.NotFound)]
    [InlineData(HttpStatusCode.InternalServerError)]
    [InlineData(HttpStatusCode.ServiceUnavailable)]
    public async Task UrlFuncionaAsync_QuandoHeadRetornaErro4xxOu5xx_DeveRetornarFalsoSemTentarGet(HttpStatusCode statusCode)
    {
        var manipulador = new ManipuladorHttpFalso((_, _) => Task.FromResult(new HttpResponseMessage(statusCode)));
        using var cliente = new HttpClient(manipulador);
        var verificador = new VerificadorUrlHttp(cliente);

        var funciona = await verificador.UrlFuncionaAsync(new Uri("https://example.com/erro"));

        Assert.False(funciona);
        Assert.Equal([HttpMethod.Head], manipulador.MetodosRecebidos);
    }

    [Fact]
    public async Task UrlFuncionaAsync_QuandoOcorreFalhaDeRede_DeveRetornarFalso()
    {
        var manipulador = new ManipuladorHttpFalso((_, _) => throw new HttpRequestException("Conexão recusada."));
        using var cliente = new HttpClient(manipulador);
        var verificador = new VerificadorUrlHttp(cliente);

        var funciona = await verificador.UrlFuncionaAsync(new Uri("http://localhost:59999/offline"));

        Assert.False(funciona);
    }

    [Fact]
    public async Task UrlFuncionaAsync_QuandoOcorreTimeout_DeveRetornarFalso()
    {
        var manipulador = new ManipuladorHttpFalso((_, _) => throw new TaskCanceledException("Tempo esgotado."));
        using var cliente = new HttpClient(manipulador);
        var verificador = new VerificadorUrlHttp(cliente);

        var funciona = await verificador.UrlFuncionaAsync(new Uri("https://example.com/lento"));

        Assert.False(funciona);
    }

    [Fact]
    public async Task UrlFuncionaAsync_QuandoCanceladoPeloChamador_DevePropagarCancelamento()
    {
        using var fonteCancelamento = new CancellationTokenSource();
        fonteCancelamento.Cancel();

        var manipulador = new ManipuladorHttpFalso((_, ct) => Task.FromCanceled<HttpResponseMessage>(ct));
        using var cliente = new HttpClient(manipulador);
        var verificador = new VerificadorUrlHttp(cliente);

        await Assert.ThrowsAsync<TaskCanceledException>(
            () => verificador.UrlFuncionaAsync(new Uri("https://example.com"), fonteCancelamento.Token));
    }

    private sealed class ManipuladorHttpFalso : HttpMessageHandler
    {
        private readonly Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> _responder;

        public ManipuladorHttpFalso(Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> responder)
        {
            _responder = responder;
        }

        public List<HttpMethod> MetodosRecebidos { get; } = [];

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            MetodosRecebidos.Add(request.Method);
            return _responder(request, cancellationToken);
        }
    }
}
