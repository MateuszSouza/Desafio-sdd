namespace EncurtadorLinks.Api.Aplicacao.Contratos;

public sealed record EstatisticasLinkResposta(
    string UrlDestino,
    long TotalAcessos,
    DateTimeOffset? ExpiraEmUtc);
