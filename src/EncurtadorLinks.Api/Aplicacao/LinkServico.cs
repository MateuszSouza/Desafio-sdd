using EncurtadorLinks.Api.Aplicacao.Abstracoes;
using EncurtadorLinks.Api.Aplicacao.Contratos;
using EncurtadorLinks.Api.Aplicacao.Resultados;
using EncurtadorLinks.Api.Dominio;

namespace EncurtadorLinks.Api.Aplicacao;

public sealed class LinkServico
{
    public const int MaximoTentativasGeracaoCodigo = 10;

    private readonly ILinkRepositorio _repositorio;
    private readonly IGeradorCodigoLink _geradorCodigo;
    private readonly ValidadorCodigoLink _validadorCodigo;
    private readonly ValidadorUrlDestino _validadorUrl;
    private readonly IValidadorChaveGerenciamento _validadorChave;
    private readonly TimeProvider _provedorTempo;

    public LinkServico(
        ILinkRepositorio repositorio,
        IGeradorCodigoLink geradorCodigo,
        ValidadorCodigoLink validadorCodigo,
        ValidadorUrlDestino validadorUrl,
        IValidadorChaveGerenciamento validadorChave,
        TimeProvider provedorTempo)
    {
        _repositorio = repositorio;
        _geradorCodigo = geradorCodigo;
        _validadorCodigo = validadorCodigo;
        _validadorUrl = validadorUrl;
        _validadorChave = validadorChave;
        _provedorTempo = provedorTempo;
    }

    public async Task<ResultadoOperacao<CriarLinkResposta>> CriarAsync(CriarLinkRequisicao requisicao, string urlBase, CancellationToken cancellationToken = default)
    {
        var erroUrl = await _validadorUrl.ValidarAsync(requisicao.UrlDestino, cancellationToken);
        if (erroUrl is not null)
        {
            return ResultadoOperacao<CriarLinkResposta>.ErroValidacao(erroUrl);
        }

        var agoraUtc = _provedorTempo.GetUtcNow();
        DateTimeOffset? expiraEmUtc = null;

        if (requisicao.ExpiraEmUtc.HasValue)
        {
            expiraEmUtc = requisicao.ExpiraEmUtc.Value.ToUniversalTime();
            if (expiraEmUtc.Value <= agoraUtc)
            {
                return ResultadoOperacao<CriarLinkResposta>.ErroValidacao("A data e hora de expiração deve estar no futuro (UTC).");
            }
        }

        if (requisicao.Codigo is not null)
        {
            var erroCodigo = _validadorCodigo.Validar(requisicao.Codigo);
            if (erroCodigo is not null)
                return ResultadoOperacao<CriarLinkResposta>.ErroValidacao(erroCodigo);

            if (await _repositorio.ExisteCodigoAsync(requisicao.Codigo, cancellationToken))
                return ResultadoOperacao<CriarLinkResposta>.ErroConflito($"O código '{requisicao.Codigo}' já está em uso.");

            var linkPersonalizado = CriarEntidade(requisicao.Codigo, requisicao.UrlDestino!, agoraUtc, expiraEmUtc);
            var inserido = await _repositorio.AdicionarAsync(linkPersonalizado, cancellationToken);
            if (!inserido)
                return ResultadoOperacao<CriarLinkResposta>.ErroConflito($"O código '{requisicao.Codigo}' já está em uso.");

            return ResultadoOperacao<CriarLinkResposta>.Sucesso(
                new CriarLinkResposta(MontarUrlCurta(urlBase, linkPersonalizado.Codigo), linkPersonalizado.Codigo));
        }

        for (var tentativa = 0; tentativa < MaximoTentativasGeracaoCodigo; tentativa++)
        {
            var codigoGerado = _geradorCodigo.Gerar();

            if (await _repositorio.ExisteCodigoAsync(codigoGerado, cancellationToken))
                continue;

            var linkAutomatico = CriarEntidade(codigoGerado, requisicao.UrlDestino!, agoraUtc, expiraEmUtc);
            var inserido = await _repositorio.AdicionarAsync(linkAutomatico, cancellationToken);
            if (inserido)
            {
                return ResultadoOperacao<CriarLinkResposta>.Sucesso(
                    new CriarLinkResposta(MontarUrlCurta(urlBase, linkAutomatico.Codigo), linkAutomatico.Codigo));
            }
        }

        return ResultadoOperacao<CriarLinkResposta>.ErroInterno(
            "Não foi possível gerar um código único para o link. Tente novamente.");
    }

    public async Task<ResultadoOperacao<string>> RedirecionarAsync(
        string codigo,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(codigo))
            return ResultadoOperacao<string>.ErroNaoEncontrado("Link não encontrado.");

        var link = await _repositorio.ObterPorCodigoAsync(codigo, cancellationToken);
        if (link is null)
            return ResultadoOperacao<string>.ErroNaoEncontrado("Link não encontrado.");

        var agoraUtc = _provedorTempo.GetUtcNow();
        if (link.EstaExpirado(agoraUtc))
            return ResultadoOperacao<string>.ErroExpirado("Este link expirou e não está mais disponível.");

        var incrementou = await _repositorio.IncrementarAcessoSeValidoAsync(link.Id, agoraUtc, cancellationToken);
        if (!incrementou)
            return ResultadoOperacao<string>.ErroExpirado("Este link expirou e não está mais disponível.");

        return ResultadoOperacao<string>.Sucesso(link.UrlDestino);
    }

    public async Task<ResultadoOperacao<EstatisticasLinkResposta>> ObterEstatisticasAsync(
        string codigo,
        string? chaveGerenciamento,
        CancellationToken cancellationToken = default)
    {
        if (!_validadorChave.EhValida(chaveGerenciamento))
            return ResultadoOperacao<EstatisticasLinkResposta>.ErroNaoAutorizado("Chave de gerenciamento ausente ou inválida.");

        if (string.IsNullOrWhiteSpace(codigo))
            return ResultadoOperacao<EstatisticasLinkResposta>.ErroNaoEncontrado("Link não encontrado.");

        var link = await _repositorio.ObterPorCodigoAsync(codigo, cancellationToken);
        if (link is null)
            return ResultadoOperacao<EstatisticasLinkResposta>.ErroNaoEncontrado("Link não encontrado.");

        var estatisticas = new EstatisticasLinkResposta(
            link.UrlDestino,
            link.TotalAcessos,
            link.ExpiraEmUtc);

        return ResultadoOperacao<EstatisticasLinkResposta>.Sucesso(estatisticas);
    }

    private static Link CriarEntidade(
        string codigo,
        string urlDestino,
        DateTimeOffset criadoEmUtc,
        DateTimeOffset? expiraEmUtc) =>
        new()
        {
            Id = Guid.NewGuid(),
            Codigo = codigo,
            UrlDestino = urlDestino,
            CriadoEmUtc = criadoEmUtc,
            ExpiraEmUtc = expiraEmUtc,
            TotalAcessos = 0
        };

    private static string MontarUrlCurta(string urlBase, string codigo) =>
        $"{urlBase.TrimEnd('/')}/{codigo}";
}
