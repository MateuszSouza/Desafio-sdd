using EncurtadorLinks.Api.Aplicacao;
using EncurtadorLinks.Api.Aplicacao.Abstracoes;
using EncurtadorLinks.Api.Aplicacao.Contratos;
using EncurtadorLinks.Api.Aplicacao.Resultados;
using EncurtadorLinks.Api.Dominio;

namespace EncurtadorLinks.Testes.Unitarios;

public sealed class LinkServicoExpiracaoTestes
{
    private static readonly DateTimeOffset AgoraFixoUtc = new(2026, 12, 13, 20, 0, 0, TimeSpan.Zero);

    [Fact]
    public async Task CriarAsync_ComExpiracaoNoPassado_DeveRetornarErroValidacaoSemPersistir()
    {
        var repositorio = new LinkRepositorioExpiracaoFalso();
        var servico = CriarServico(repositorio);
        var expiracaoPassada = AgoraFixoUtc.AddSeconds(-1);

        var resultado = await servico.CriarAsync(
            new CriarLinkRequisicao("https://example.com/passado", ExpiraEmUtc: expiracaoPassada),
            "http://localhost:5080");

        Assert.False(resultado.EhSucesso);
        Assert.Equal(TipoErroAplicacao.Validacao, resultado.TipoErro);
        Assert.Contains("futuro", resultado.MensagemErro);
        Assert.Empty(repositorio.LinksSalvos);
    }

    [Fact]
    public async Task CriarAsync_ComExpiracaoIgualAoInstanteAtual_DeveRetornarErroValidacaoSemPersistir()
    {
        var repositorio = new LinkRepositorioExpiracaoFalso();
        var servico = CriarServico(repositorio);

        var resultado = await servico.CriarAsync(
            new CriarLinkRequisicao("https://example.com/agora", ExpiraEmUtc: AgoraFixoUtc),
            "http://localhost:5080");

        Assert.False(resultado.EhSucesso);
        Assert.Equal(TipoErroAplicacao.Validacao, resultado.TipoErro);
        Assert.Empty(repositorio.LinksSalvos);
    }

    [Fact]
    public async Task CriarAsync_ComExpiracaoEmFusoHorarioLocal_DeveConverterEPersistirEmUtc()
    {
        var repositorio = new LinkRepositorioExpiracaoFalso();
        var servico = CriarServico(repositorio);
        var expiracaoBrasilia = new DateTimeOffset(2026, 12, 14, 18, 0, 0, TimeSpan.FromHours(-3));
        var esperadaUtc = new DateTimeOffset(2026, 12, 14, 21, 0, 0, TimeSpan.Zero);

        var resultado = await servico.CriarAsync(
            new CriarLinkRequisicao("https://example.com/fuso", ExpiraEmUtc: expiracaoBrasilia),
            "http://localhost:5080");

        Assert.True(resultado.EhSucesso);
        var salvo = Assert.Single(repositorio.LinksSalvos);
        Assert.NotNull(salvo.ExpiraEmUtc);
        Assert.Equal(esperadaUtc, salvo.ExpiraEmUtc.Value);
        Assert.Equal(TimeSpan.Zero, salvo.ExpiraEmUtc.Value.Offset);
    }

    [Fact]
    public async Task RedirecionarAsync_QuandoLinkEstaExpirado_DeveRetornarExpiradoSemIncrementarContador()
    {
        var link = new Link
        {
            Id = Guid.NewGuid(),
            Codigo = "EXPIRAD",
            UrlDestino = "https://example.com/expirado",
            CriadoEmUtc = AgoraFixoUtc.AddDays(-2),
            ExpiraEmUtc = AgoraFixoUtc.AddSeconds(-1),
            TotalAcessos = 4
        };
        var repositorio = new LinkRepositorioExpiracaoFalso(link);
        var servico = CriarServico(repositorio);

        var resultado = await servico.RedirecionarAsync("EXPIRAD");

        Assert.False(resultado.EhSucesso);
        Assert.Equal(TipoErroAplicacao.Expirado, resultado.TipoErro);
        Assert.Equal(0, repositorio.TotalChamadasIncremento);
        Assert.Equal(4L, link.TotalAcessos);
    }

    [Fact]
    public async Task RedirecionarAsync_NoExatoInstanteDaExpiracao_DeveRedirecionarEIncrementar()
    {
        var link = new Link
        {
            Id = Guid.NewGuid(),
            Codigo = "LIMITE1",
            UrlDestino = "https://example.com/limite",
            CriadoEmUtc = AgoraFixoUtc.AddHours(-1),
            ExpiraEmUtc = AgoraFixoUtc,
            TotalAcessos = 2
        };
        var repositorio = new LinkRepositorioExpiracaoFalso(link);
        var servico = CriarServico(repositorio);

        var resultado = await servico.RedirecionarAsync("LIMITE1");

        Assert.True(resultado.EhSucesso);
        Assert.Equal("https://example.com/limite", resultado.Valor);
        Assert.Equal(1, repositorio.TotalChamadasIncremento);
        Assert.Equal(3L, link.TotalAcessos);
    }

    [Fact]
    public async Task RedirecionarAsync_QuandoIncrementoAtomicoRejeitaPorExpiracaoConcorrente_DeveRetornarExpirado()
    {
        var link = new Link
        {
            Id = Guid.NewGuid(),
            Codigo = "COREXP1",
            UrlDestino = "https://example.com/corrida-expiracao",
            CriadoEmUtc = AgoraFixoUtc.AddHours(-1),
            ExpiraEmUtc = AgoraFixoUtc.AddSeconds(5),
            TotalAcessos = 1
        };
        var repositorio = new LinkRepositorioExpiracaoFalso(link, simularExpiracaoNoIncremento: true);
        var servico = CriarServico(repositorio);

        var resultado = await servico.RedirecionarAsync("COREXP1");

        Assert.False(resultado.EhSucesso);
        Assert.Equal(TipoErroAplicacao.Expirado, resultado.TipoErro);
        Assert.Equal(1, repositorio.TotalChamadasIncremento);
        Assert.Equal(1L, link.TotalAcessos);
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

    private sealed class LinkRepositorioExpiracaoFalso : ILinkRepositorio
    {
        private readonly bool _simularExpiracaoNoIncremento;

        public LinkRepositorioExpiracaoFalso(Link? linkInicial = null, bool simularExpiracaoNoIncremento = false)
        {
            _simularExpiracaoNoIncremento = simularExpiracaoNoIncremento;
            if (linkInicial is not null)
                LinksSalvos.Add(linkInicial);
        }

        public List<Link> LinksSalvos { get; } = [];
        public int TotalChamadasIncremento { get; private set; }

        public Task<bool> ExisteCodigoAsync(string codigo, CancellationToken cancellationToken = default) =>
            Task.FromResult(LinksSalvos.Any(l => l.Codigo == codigo));

        public Task<bool> AdicionarAsync(Link link, CancellationToken cancellationToken = default)
        {
            LinksSalvos.Add(link);
            return Task.FromResult(true);
        }

        public Task<Link?> ObterPorCodigoAsync(string codigo, CancellationToken cancellationToken = default) =>
            Task.FromResult(LinksSalvos.FirstOrDefault(l => l.Codigo == codigo));

        public Task<bool> IncrementarAcessoSeValidoAsync(Guid id, DateTimeOffset agoraUtc, CancellationToken cancellationToken = default)
        {
            TotalChamadasIncremento++;
            if (_simularExpiracaoNoIncremento)
                return Task.FromResult(false);

            var link = LinksSalvos.FirstOrDefault(l => l.Id == id);
            if (link is null || link.EstaExpirado(agoraUtc))
                return Task.FromResult(false);

            link.TotalAcessos++;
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
