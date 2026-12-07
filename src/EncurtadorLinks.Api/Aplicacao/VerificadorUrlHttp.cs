using System.Net;
using EncurtadorLinks.Api.Aplicacao.Abstracoes;

namespace EncurtadorLinks.Api.Aplicacao;

public sealed class VerificadorUrlHttp : IVerificadorUrl
{
    private readonly HttpClient _httpClient;

    public VerificadorUrlHttp(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<bool> UrlFuncionaAsync(Uri uri, CancellationToken cancellationToken = default)
    {
        try
        {
            using var requisicaoHead = new HttpRequestMessage(HttpMethod.Head, uri);
            using var respostaHead = await _httpClient.SendAsync(
                requisicaoHead,
                HttpCompletionOption.ResponseHeadersRead,
                cancellationToken);

            if (EhStatusValido(respostaHead.StatusCode))
                return true;

            if (respostaHead.StatusCode is HttpStatusCode.MethodNotAllowed or HttpStatusCode.NotImplemented)
            {
                using var requisicaoGet = new HttpRequestMessage(HttpMethod.Get, uri);
                using var respostaGet = await _httpClient.SendAsync(
                    requisicaoGet,
                    HttpCompletionOption.ResponseHeadersRead,
                    cancellationToken);

                return EhStatusValido(respostaGet.StatusCode);
            }

            return false;
        }
        catch (HttpRequestException)
        {
            return false;
        }
        catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return false;
        }
    }

    private static bool EhStatusValido(HttpStatusCode statusCode)
    {
        var codigo = (int)statusCode;
        return codigo >= 200 && codigo < 400;
    }
}
