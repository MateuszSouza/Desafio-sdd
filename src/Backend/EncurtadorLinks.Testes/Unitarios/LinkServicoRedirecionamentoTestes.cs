using EncurtadorLinks.Api.Aplicacao;
using EncurtadorLinks.Api.Aplicacao.Abstracoes;
using EncurtadorLinks.Api.Aplicacao.Resultados;
using EncurtadorLinks.Api.Dominio;

namespace EncurtadorLinks.Testes.Unitarios;

public sealed class LinkServicoRedirecionamentoTestes
{
    private static readonly DateTimeOffset AgoraFixoUtc = new(2026, 12, 13, 20, 0, 0, TimeSpan.Zero);

    [Fact]
    public async Task RedirecionarAsync_QuandoLinkExisteESemExpiracao_DeveRetornarUrlDestinoEIncrementarAcesso()
    {
        var link = new Link
        {
            Id = Guid.NewGuid(),
            Codigo = "REDIR12",
            UrlDestino = "https://example.com/destino",
            CriadoEmUtc = AgoraFixoUtc.AddHours(-1),
            ExpiraEmUtc = null,
            TotalAcessos = 0
        };
        var repositorio = new LinkRepositorioRedirecionamentoFalso(link);
        var servico = CriarServico(repositorio);

        var resultado = await servico.RedirecionarAsync("REDIR12");

        Assert.True(resultado.EhSucesso);
        Assert.Equal("https://example.com/destino", resultado.Valor);
        Assert.Equal(1, repositorio.TotalChamadasIncremento);
        Assert.Equal(link.Id, repositorio.UltimoIdIncrementado);
        Assert.Equal(AgoraFixoUtc, repositorio.UltimoInstanteIncremento);
    }

    [Fact]
    public async Task RedirecionarAsync_QuandoLinkPossuiExpiracaoFutura_DeveRetornarUrlDestinoEIncrementarAcesso()
    {
        var link = new Link
        {
            Id = Guid.NewGuid(),
            Codigo = "VALIDO1",
            UrlDestino = "https://example.com/valido",
            CriadoEmUtc = AgoraFixoUtc.AddHours(-1),
            ExpiraEmUtc = AgoraFixoUtc.AddMinutes(30),
            TotalAcessos = 3
        };
        var repositorio = new LinkRepositorioRedirecionamentoFalso(link);
        var servico = CriarServico(repositorio);

        var resultado = await servico.RedirecionarAsync("VALIDO1");

        Assert.True(resultado.EhSucesso);
        Assert.Equal("https://example.com/valido", resultado.Valor);
        Assert.Equal(1, repositorio.TotalChamadasIncremento);
    }

    [Fact]
    public async Task RedirecionarAsync_EmAcessosRepetidos_DeveIncrementarACadaAcessoSemDiminuirContador()
    {
        var link = new Link
        {
            Id = Guid.NewGuid(),
            Codigo = "CONTA99",
            UrlDestino = "https://example.com/contagem",
            CriadoEmUtc = AgoraFixoUtc.AddHours(-1),
            TotalAcessos = 0
        };
        var repositorio = new LinkRepositorioRedirecionamentoFalso(link);
        var servico = CriarServico(repositorio);

        for (var acesso = 1; acesso <= 5; acesso++)
        {
            var resultado = await servico.RedirecionarAsync("CONTA99");
            Assert.True(resultado.EhSucesso);
            Assert.Equal(acesso, repositorio.TotalChamadasIncremento);
            Assert.Equal(acesso, link.TotalAcessos);
        }
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task RedirecionarAsync_QuandoCodigoEmBranco_DeveRetornarNaoEncontradoSemConsultarRepositorio(string codigo)
    {
        var repositorio = new LinkRepositorioRedirecionamentoFalso(null);
        var servico = CriarServico(repositorio);

        var resultado = await servico.RedirecionarAsync(codigo);

        Assert.False(resultado.EhSucesso);
        Assert.Equal(TipoErroAplicacao.NaoEncontrado, resultado.TipoErro);
        Assert.Equal(0, repositorio.TotalConsultas);
        Assert.Equal(0, repositorio.TotalChamadasIncremento);
    }

    [Fact]
    public async Task RedirecionarAsync_QuandoCodigoNaoExiste_DeveRetornarNaoEncontradoSemIncrementar()
    {
        var repositorio = new LinkRepositorioRedirecionamentoFalso(null);
        var servico = CriarServico(repositorio);

        var resultado = await servico.RedirecionarAsync("NAOEXST");

        Assert.False(resultado.EhSucesso);
        Assert.Equal(TipoErroAplicacao.NaoEncontrado, resultado.TipoErro);
        Assert.Equal(1, repositorio.TotalConsultas);
        Assert.Equal(0, repositorio.TotalChamadasIncremento);
    }

    private static LinkServico CriarServico(ILinkRepositorio repositorio)
    {
        var validadorUrl = new ValidadorUrlDestino(new VerificadorUrlFalso());
        var tempo = new ProvedorTempoFixo(AgoraFixoUtc);

        return new LinkServico(
            repositorio,
            new GeradorCodigoLink(),
            new ValidadorCodigoLink(),
            validadorUrl,
            new ValidadorChaveFalso(),
            tempo);
    }

    private sealed class LinkRepositorioRedirecionamentoFalso : ILinkRepositorio
    {
        private readonly Link? _link;

        public LinkRepositorioRedirecionamentoFalso(Link? link)
        {
            _link = link;
        }

        public int TotalConsultas { get; private set; }
        public int TotalChamadasIncremento { get; private set; }
        public Guid? UltimoIdIncrementado { get; private set; }
        public DateTimeOffset? UltimoInstanteIncremento { get; private set; }

        public Task<bool> ExisteCodigoAsync(string codigo, CancellationToken cancellationToken = default) =>
            Task.FromResult(_link is not null && _link.Codigo == codigo);

        public Task<bool> AdicionarAsync(Link link, CancellationToken cancellationToken = default) =>
            Task.FromResult(true);

        public Task<Link?> ObterPorCodigoAsync(string codigo, CancellationToken cancellationToken = default)
        {
            TotalConsultas++;
            return Task.FromResult(_link is not null && _link.Codigo == codigo ? _link : null);
        }

        public Task<bool> IncrementarAcessoSeValidoAsync(Guid id, DateTimeOffset agoraUtc, CancellationToken cancellationToken = default)
        {
            TotalChamadasIncremento++;
            UltimoIdIncrementado = id;
            UltimoInstanteIncremento = agoraUtc;

            if (_link is null || _link.Id != id)
                return Task.FromResult(false);

            _link.TotalAcessos++;
            return Task.FromResult(true);
        }
    }

    private sealed class VerificadorUrlFalso : IVerificadorUrl
    {
        public Task<bool> UrlFuncionaAsync(Uri uri, CancellationToken cancellationToken = default) =>
            Task.FromResult(true);
    }

    private sealed class ValidadorChaveFalso : IValidadorChaveGerenciamento
    {
        public bool EhValida(string? chaveInformada) => true;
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
