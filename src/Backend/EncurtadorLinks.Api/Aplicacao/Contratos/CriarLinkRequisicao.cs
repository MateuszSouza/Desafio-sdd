namespace EncurtadorLinks.Api.Aplicacao.Contratos;

public sealed record CriarLinkRequisicao(
    string? UrlDestino,
    string? Codigo = null,
    DateTimeOffset? ExpiraEmUtc = null);
