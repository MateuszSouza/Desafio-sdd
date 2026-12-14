using EncurtadorLinks.Api.Aplicacao;
using EncurtadorLinks.Api.Aplicacao.Abstracoes;
using EncurtadorLinks.Api.Aplicacao.Contratos;
using EncurtadorLinks.Api.Aplicacao.Resultados;
using EncurtadorLinks.Api.Dominio;

namespace EncurtadorLinks.Testes.Unitarios;

public sealed class LinkServicoCodigoProprioTestes
{
    private static readonly DateTimeOffset AgoraFixoUtc = new(2026, 12, 13, 20, 0, 0, TimeSpan.Zero);

    [Fact]
    public async Task CriarAsync_ComCodigoProprioValido_DevePersistirERetornarUrlCurtaSemUsarGerador()
    {
        var repositorio = new LinkRepositorioCodigoProprioFalso();
        var gerador = new GeradorCodigoEspiao();
        var servico = CriarServico(repositorio, gerador);

        var resultado = await servico.CriarAsync(
            new CriarLinkRequisicao("https://example.com/proprio", Codigo: "MEULINK1"),
            "https://curto.local");

        Assert.True(resultado.EhSucesso);
        Assert.NotNull(resultado.Valor);
        Assert.Equal("MEULINK1", resultado.Valor.Codigo);
        Assert.Equal("https://curto.local/MEULINK1", resultado.Valor.UrlCurta);
        Assert.Equal(0, gerador.TotalChamadas);

        var salvo = Assert.Single(repositorio.LinksSalvos);
        Assert.Equal("MEULINK1", salvo.Codigo);
        Assert.Equal("https://example.com/proprio", salvo.UrlDestino);
    }

    [Theory]
    [InlineData("")]
    [InlineData("ABC")]
    [InlineData("LINK0")]
    [InlineData("minusculo")]
    [InlineData("COM ESPACO")]
    public async Task CriarAsync_ComCodigoProprioInvalido_DeveRetornarErroValidacaoSemConsultarRepositorio(string codigoInvalido)
    {
        var repositorio = new LinkRepositorioCodigoProprioFalso();
        var gerador = new GeradorCodigoEspiao();
        var servico = CriarServico(repositorio, gerador);

        var resultado = await servico.CriarAsync(
            new CriarLinkRequisicao("https://example.com/invalido", Codigo: codigoInvalido),
            "http://localhost:5080");

        Assert.False(resultado.EhSucesso);
        Assert.Equal(TipoErroAplicacao.Validacao, resultado.TipoErro);
        Assert.Equal(0, repositorio.TotalChecagensExistencia);
        Assert.Equal(0, gerador.TotalChamadas);
        Assert.Empty(repositorio.LinksSalvos);
    }

    [Fact]
    public async Task CriarAsync_ComCodigoProprioJaEmUsoNaChecagem_DeveRetornarConflitoComMotivo()
    {
        var repositorio = new LinkRepositorioCodigoProprioFalso();
        repositorio.CodigosExistentes.Add("OCUPADO1");
        var gerador = new GeradorCodigoEspiao();
        var servico = CriarServico(repositorio, gerador);

        var resultado = await servico.CriarAsync(
            new CriarLinkRequisicao("https://example.com/duplicado", Codigo: "OCUPADO1"),
            "http://localhost:5080");

        Assert.False(resultado.EhSucesso);
        Assert.Equal(TipoErroAplicacao.Conflito, resultado.TipoErro);
        Assert.Contains("OCUPADO1", resultado.MensagemErro);
        Assert.Equal(0, gerador.TotalChamadas);
        Assert.Empty(repositorio.LinksSalvos);
    }

    [Fact]
    public async Task CriarAsync_QuandoOcorreCorridaNaInsercaoDoCodigoProprio_DeveRetornarConflito()
    {
        var repositorio = new LinkRepositorioCodigoProprioFalso();
        repositorio.CodigosComCorridaNaInsercao.Add("CORRIDA1");
        var gerador = new GeradorCodigoEspiao();
        var servico = CriarServico(repositorio, gerador);

        var resultado = await servico.CriarAsync(
            new CriarLinkRequisicao("https://example.com/corrida", Codigo: "CORRIDA1"),
            "http://localhost:5080");

        Assert.False(resultado.EhSucesso);
        Assert.Equal(TipoErroAplicacao.Conflito, resultado.TipoErro);
        Assert.Contains("CORRIDA1", resultado.MensagemErro);
        Assert.Equal(0, gerador.TotalChamadas);
        Assert.Empty(repositorio.LinksSalvos);
    }

    private static LinkServico CriarServico(ILinkRepositorio repositorio, IGeradorCodigoLink gerador)
    {
        var validadorUrl = new ValidadorUrlDestino(new VerificadorUrlFalso());
        var tempo = new ProvedorTempoFixo(AgoraFixoUtc);

        return new LinkServico(
            repositorio,
            gerador,
            new ValidadorCodigoLink(),
            validadorUrl,
            new ValidadorChaveFalso(),
            tempo);
    }

    private sealed class LinkRepositorioCodigoProprioFalso : ILinkRepositorio
    {
        public HashSet<string> CodigosExistentes { get; } = new(StringComparer.Ordinal);
        public HashSet<string> CodigosComCorridaNaInsercao { get; } = new(StringComparer.Ordinal);
        public List<Link> LinksSalvos { get; } = [];
        public int TotalChecagensExistencia { get; private set; }

        public Task<bool> ExisteCodigoAsync(string codigo, CancellationToken cancellationToken = default)
        {
            TotalChecagensExistencia++;
            return Task.FromResult(CodigosExistentes.Contains(codigo));
        }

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

    private sealed class GeradorCodigoEspiao : IGeradorCodigoLink
    {
        public int TotalChamadas { get; private set; }

        public string Gerar()
        {
            TotalChamadas++;
            return "GERADO1";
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
