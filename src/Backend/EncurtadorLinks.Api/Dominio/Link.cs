namespace EncurtadorLinks.Api.Dominio;

public sealed class Link
{
    public Guid Id { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string UrlDestino { get; set; } = string.Empty;
    public DateTimeOffset CriadoEmUtc { get; set; }
    public DateTimeOffset? ExpiraEmUtc { get; set; }
    public long TotalAcessos { get; set; }

    public bool EstaExpirado(DateTimeOffset agoraUtc) =>
        ExpiraEmUtc.HasValue && agoraUtc > ExpiraEmUtc.Value;
}
