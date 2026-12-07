namespace EncurtadorLinks.Api.Aplicacao.Contratos;

public sealed record CriarLinkResposta(
    string UrlCurta,
    string Codigo);
