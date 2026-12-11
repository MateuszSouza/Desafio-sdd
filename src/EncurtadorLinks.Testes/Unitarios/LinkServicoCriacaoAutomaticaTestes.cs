using EncurtadorLinks.Api.Aplicacao;
using EncurtadorLinks.Api.Aplicacao.Abstracoes;
using EncurtadorLinks.Api.Aplicacao.Contratos;
using EncurtadorLinks.Api.Aplicacao.Resultados;
using EncurtadorLinks.Api.Dominio;

namespace EncurtadorLinks.Testes.Unitarios;

public sealed class LinkServicoCriacaoAutomaticaTestes
{
    private static readonly DateTimeOffset AgoraFixoUtc = new(2026, 12, 10, 22, 0, 0, TimeSpan.Zero);

    [Theory]
    [InlineData("https://curto.local", "https://curto.local/ABC1234")]
    [InlineData("http://localhost:5080/", "http://localhost:5080/ABC1234")]
    public async Task CriarAsync_ComCodigoAutomatico_DevePersistirERetornarUrlCurtaComSchemeEHost(string urlBase, string urlCurtaEsperada)
    {
        var repositorio = new LinkRepositorioFalso();
        var gerador = new GeradorCodigoSequencial("ABC1234");
        var servico = CriarServico(repositorio, gerador);

        var resultado = await servico.CriarAsync(new CriarLinkRequisicao("https://example.com/destino"), urlBase);

        Assert.True(resultado.EhSucesso);
        Assert.NotNull(resultado.Valor);
        Assert.Equal("ABC1234", resultado.Valor.Codigo);
        Assert.Equal(urlCurtaEsperada, resultado.Valor.UrlCurta);

        var salvo = Assert.Single(repositorio.LinksSalvos);
        Assert.Equal("ABC1234", salvo.Codigo);
        Assert.Equal("https://example.com/destino", salvo.UrlDestino);
        Assert.Equal(AgoraFixoUtc, salvo.CriadoEmUtc);
        Assert.Null(salvo.ExpiraEmUtc);
        Assert.Equal(0L, salvo.TotalAcessos);
    }

    [Fact]
    public async Task CriarAsync_QuandoCodigoAutomaticoJaExiste_DeveGerarOutroCodigoETentarNovamente()
    {
        var repositorio = new LinkRepositorioFalso();
        repositorio.CodigosExistentes.Add("COLIDE1");
        repositorio.CodigosExistentes.Add("COLIDE2");
        var gerador = new GeradorCodigoSequencial("COLIDE1", "COLIDE2", "LIVRE99");
        var servico = CriarServico(repositorio, gerador);

        var resultado = await servico.CriarAsync(new CriarLinkRequisicao("https://example.com/retry"), "http://localhost:5080");

        Assert.True(resultado.EhSucesso);
        Assert.Equal("LIVRE99", resultado.Valor!.Codigo);
        Assert.Equal("http://localhost:5080/LIVRE99", resultado.Valor.UrlCurta);
        Assert.Equal(3, gerador.TotalChamadas);
        Assert.Single(repositorio.LinksSalvos);
    }

    [Fact]
    public async Task CriarAsync_QuandoOcorreCorridaNaInsercaoDoCodigoAutomatico_DeveTentarOutroCodigo()
    {
        var repositorio = new LinkRepositorioFalso();
        repositorio.CodigosComCorridaNaInsercao.Add("CORRIDA");
        var gerador = new GeradorCodigoSequencial("CORRIDA", "SUCESS1");
        var servico = CriarServico(repositorio, gerador);

        var resultado = await servico.CriarAsync(new CriarLinkRequisicao("https://example.com/corrida"), "http://localhost:5080");

        Assert.True(resultado.EhSucesso);
        Assert.Equal("SUCESS1", resultado.Valor!.Codigo);
        Assert.Equal(2, gerador.TotalChamadas);
        Assert.Single(repositorio.LinksSalvos);
    }

    [Fact]
    public async Task CriarAsync_QuandoTodasAsTentativasDeCodigoAutomaticoColidem_DeveRetornarErroInterno()
    {
        var repositorio = new LinkRepositorioFalso();
        repositorio.CodigosExistentes.Add("SEMPRE1");
        var gerador = new GeradorCodigoSequencial("SEMPRE1");
        var servico = CriarServico(repositorio, gerador);

        var resultado = await servico.CriarAsync(new CriarLinkRequisicao("https://example.com/esgotado"), "http://localhost:5080");

        Assert.False(resultado.EhSucesso);
        Assert.Equal(TipoErroAplicacao.Interno, resultado.TipoErro);
        Assert.Equal(LinkServico.MaximoTentativasGeracaoCodigo, gerador.TotalChamadas);
        Assert.Empty(repositorio.LinksSalvos);
    }

    [Fact]
    public async Task CriarAsync_QuandoUrlInvalida_DeveRetornarErroValidacaoSemGerarCodigo()
    {
        var repositorio = new LinkRepositorioFalso();
        var gerador = new GeradorCodigoSequencial("ABC1234");
        var servico = CriarServico(repositorio, gerador, urlFunciona: false);

        var resultado = await servico.CriarAsync(new CriarLinkRequisicao("https://inacessivel.local"), "http://localhost:5080");

        Assert.False(resultado.EhSucesso);
        Assert.Equal(TipoErroAplicacao.Validacao, resultado.TipoErro);
        Assert.Equal(0, gerador.TotalChamadas);
        Assert.Empty(repositorio.LinksSalvos);
    }

    private static LinkServico CriarServico(ILinkRepositorio repositorio, IGeradorCodigoLink gerador, bool urlFunciona = true)
    {
        var verificador = new VerificadorUrlFixo(urlFunciona);
        var validadorUrl = new ValidadorUrlDestino(verificador);
        var validadorCodigo = new ValidadorCodigoLink();
        var validadorChave = new ValidadorChaveFalso();
        var tempo = new ProvedorTempoFixo(AgoraFixoUtc);

        return new LinkServico(repositorio, gerador, validadorCodigo, validadorUrl, validadorChave, tempo);
    }

    private sealed class LinkRepositorioFalso : ILinkRepositorio
    {
        public HashSet<string> CodigosExistentes { get; } = new(StringComparer.Ordinal);
        public HashSet<string> CodigosComCorridaNaInsercao { get; } = new(StringComparer.Ordinal);
        public List<Link> LinksSalvos { get; } = [];

        public Task<bool> ExisteCodigoAsync(string codigo, CancellationToken cancellationToken = default) =>
            Task.FromResult(CodigosExistentes.Contains(codigo));

        public Task<bool> AdicionarAsync(Link link, CancellationToken cancellationToken = default)
        {
            if (CodigosComCorridaNaInsercao.Contains(link.Codigo) || CodigosExistentes.Contains(link.Codigo))
                return Task.FromResult(false);

            CodigosExistentes.Add(link.Codigo);
            LinksSalvos.Add(link);
            return Task.FromResult(true);
        }

        public Task<Link?> ObterPorCodigoAsync(string codigo, CancellationToken cancellationToken = default) =>
            Task.FromResult(LinksSalvos.FirstOrDefault(l => l.Codigo == codigo));

        public Task<bool> IncrementarAcessoSeValidoAsync(Guid id, DateTimeOffset agoraUtc, CancellationToken cancellationToken = default) =>
            Task.FromResult(false);
    }

    private sealed class GeradorCodigoSequencial : IGeradorCodigoLink
    {
        private readonly string[] _sequencia;

        public GeradorCodigoSequencial(params string[] sequencia)
        {
            _sequencia = sequencia;
        }

        public int TotalChamadas { get; private set; }

        public string Gerar()
        {
            var indice = Math.Min(TotalChamadas, _sequencia.Length - 1);
            TotalChamadas++;
            return _sequencia[indice];
        }
    }

    private sealed class VerificadorUrlFixo : IVerificadorUrl
    {
        private readonly bool _funciona;

        public VerificadorUrlFixo(bool funciona)
        {
            _funciona = funciona;
        }

        public Task<bool> UrlFuncionaAsync(Uri uri, CancellationToken cancellationToken = default) =>
            Task.FromResult(_funciona);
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
