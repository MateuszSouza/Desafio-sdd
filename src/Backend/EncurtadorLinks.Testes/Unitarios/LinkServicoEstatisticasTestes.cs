using EncurtadorLinks.Api.Aplicacao;
using EncurtadorLinks.Api.Aplicacao.Abstracoes;
using EncurtadorLinks.Api.Aplicacao.Resultados;
using EncurtadorLinks.Api.Dominio;

namespace EncurtadorLinks.Testes.Unitarios;

public sealed class LinkServicoEstatisticasTestes
{
    private static readonly DateTimeOffset AgoraFixoUtc = new(2026, 12, 13, 20, 0, 0, TimeSpan.Zero);

    [Fact]
    public async Task ObterEstatisticasAsync_QuandoChaveInvalida_DeveRetornarNaoAutorizadoSemConsultarRepositorio()
    {
        var repositorio = new LinkRepositorioEstatisticasFalso(null);
        var servico = CriarServico(repositorio, chaveValida: false);

        var resultado = await servico.ObterEstatisticasAsync("ABC1234", "chave-errada");

        Assert.False(resultado.EhSucesso);
        Assert.Equal(TipoErroAplicacao.NaoAutorizado, resultado.TipoErro);
        Assert.Equal(0, repositorio.TotalConsultas);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task ObterEstatisticasAsync_QuandoChaveValidaECodigoEmBranco_DeveRetornarNaoEncontrado(string codigo)
    {
        var repositorio = new LinkRepositorioEstatisticasFalso(null);
        var servico = CriarServico(repositorio, chaveValida: true);

        var resultado = await servico.ObterEstatisticasAsync(codigo, "chave-correta");

        Assert.False(resultado.EhSucesso);
        Assert.Equal(TipoErroAplicacao.NaoEncontrado, resultado.TipoErro);
        Assert.Equal(0, repositorio.TotalConsultas);
    }

    [Fact]
    public async Task ObterEstatisticasAsync_QuandoChaveValidaELinkNaoExiste_DeveRetornarNaoEncontrado()
    {
        var repositorio = new LinkRepositorioEstatisticasFalso(null);
        var servico = CriarServico(repositorio, chaveValida: true);

        var resultado = await servico.ObterEstatisticasAsync("NAOEXST", "chave-correta");

        Assert.False(resultado.EhSucesso);
        Assert.Equal(TipoErroAplicacao.NaoEncontrado, resultado.TipoErro);
        Assert.Equal(1, repositorio.TotalConsultas);
    }

    [Fact]
    public async Task ObterEstatisticasAsync_QuandoChaveValidaELinkExisteComExpiracao_DeveRetornarUrlTotalEExpiracao()
    {
        var expiracao = AgoraFixoUtc.AddDays(7);
        var link = new Link
        {
            Id = Guid.NewGuid(),
            Codigo = "STATS12",
            UrlDestino = "https://example.com/metricas",
            CriadoEmUtc = AgoraFixoUtc.AddHours(-2),
            ExpiraEmUtc = expiracao,
            TotalAcessos = 42
        };
        var repositorio = new LinkRepositorioEstatisticasFalso(link);
        var servico = CriarServico(repositorio, chaveValida: true);

        var resultado = await servico.ObterEstatisticasAsync("STATS12", "chave-correta");

        Assert.True(resultado.EhSucesso);
        Assert.NotNull(resultado.Valor);
        Assert.Equal("https://example.com/metricas", resultado.Valor.UrlDestino);
        Assert.Equal(42L, resultado.Valor.TotalAcessos);
        Assert.Equal(expiracao, resultado.Valor.ExpiraEmUtc);
    }

    [Fact]
    public async Task ObterEstatisticasAsync_QuandoLinkNaoPossuiExpiracao_DeveRetornarExpiraEmUtcNulo()
    {
        var link = new Link
        {
            Id = Guid.NewGuid(),
            Codigo = "SEMEXP1",
            UrlDestino = "https://example.com/sem-expiracao",
            CriadoEmUtc = AgoraFixoUtc.AddHours(-2),
            ExpiraEmUtc = null,
            TotalAcessos = 7
        };
        var repositorio = new LinkRepositorioEstatisticasFalso(link);
        var servico = CriarServico(repositorio, chaveValida: true);

        var resultado = await servico.ObterEstatisticasAsync("SEMEXP1", "chave-correta");

        Assert.True(resultado.EhSucesso);
        Assert.NotNull(resultado.Valor);
        Assert.Equal("https://example.com/sem-expiracao", resultado.Valor.UrlDestino);
        Assert.Equal(7L, resultado.Valor.TotalAcessos);
        Assert.Null(resultado.Valor.ExpiraEmUtc);
    }

    private static LinkServico CriarServico(ILinkRepositorio repositorio, bool chaveValida)
    {
        var validadorUrl = new ValidadorUrlDestino(new VerificadorUrlFalso());
        var tempo = new ProvedorTempoFixo(AgoraFixoUtc);

        return new LinkServico(
            repositorio,
            new GeradorCodigoLink(),
            new ValidadorCodigoLink(),
            validadorUrl,
            new ValidadorChaveFixo(chaveValida),
            tempo);
    }

    private sealed class LinkRepositorioEstatisticasFalso : ILinkRepositorio
    {
        private readonly Link? _link;

        public LinkRepositorioEstatisticasFalso(Link? link)
        {
            _link = link;
        }

        public int TotalConsultas { get; private set; }

        public Task<bool> ExisteCodigoAsync(string codigo, CancellationToken cancellationToken = default) =>
            Task.FromResult(false);

        public Task<bool> AdicionarAsync(Link link, CancellationToken cancellationToken = default) =>
            Task.FromResult(true);

        public Task<Link?> ObterPorCodigoAsync(string codigo, CancellationToken cancellationToken = default)
        {
            TotalConsultas++;
            return Task.FromResult(_link is not null && _link.Codigo == codigo ? _link : null);
        }

        public Task<bool> IncrementarAcessoSeValidoAsync(Guid id, DateTimeOffset agoraUtc, CancellationToken cancellationToken = default) =>
            Task.FromResult(false);
    }

    private sealed class VerificadorUrlFalso : IVerificadorUrl
    {
        public Task<bool> UrlFuncionaAsync(Uri uri, CancellationToken cancellationToken = default) =>
            Task.FromResult(true);
    }

    private sealed class ValidadorChaveFixo : IValidadorChaveGerenciamento
    {
        private readonly bool _valida;

        public ValidadorChaveFixo(bool valida)
        {
            _valida = valida;
        }

        public bool EhValida(string? chaveInformada) => _valida;
    }

    private sealed class ProvedorTempoFixo : TimeProvider
    {
        private readonly DateTimeOffset _agoraUtc;

        public ProvedorTempoFixo(DateTimeOffset agoraUtc)
        {
            _agoraUtc = agoraUtc;
        }

        public override DateTimeOffset GetUtcNow() => _agoraUtc;
    }
}
