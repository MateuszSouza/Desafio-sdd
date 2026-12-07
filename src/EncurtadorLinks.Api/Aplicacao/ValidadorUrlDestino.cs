using EncurtadorLinks.Api.Aplicacao.Abstracoes;

namespace EncurtadorLinks.Api.Aplicacao;

public sealed class ValidadorUrlDestino
{
    public const int TamanhoMaximoUrl = 2048;

    private readonly IVerificadorUrl _verificadorUrl;

    public ValidadorUrlDestino(IVerificadorUrl verificadorUrl)
    {
        _verificadorUrl = verificadorUrl;
    }

    public async Task<string?> ValidarAsync(string? urlDestino, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(urlDestino))
            return "A URL de destino é obrigatória.";

        if (urlDestino.Length > TamanhoMaximoUrl)
            return $"A URL de destino não pode exceder {TamanhoMaximoUrl} caracteres.";

        if (!Uri.TryCreate(urlDestino, UriKind.Absolute, out var uri))
            return "A URL de destino informada não é uma URL válida.";

        if (!string.Equals(uri.Scheme, Uri.UriSchemeHttp, StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(uri.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase))
        {
            return "A URL de destino deve utilizar o protocolo http ou https.";
        }

        if (string.IsNullOrWhiteSpace(uri.Host))
            return "A URL de destino deve informar um host válido.";

        var funciona = await _verificadorUrl.UrlFuncionaAsync(uri, cancellationToken);
        if (!funciona)
            return "A URL de destino não está acessível ou não respondeu com sucesso.";

        return null;
    }
}
