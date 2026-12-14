namespace EncurtadorLinks.Api.Aplicacao.Abstracoes;

public interface IVerificadorUrl
{
    Task<bool> UrlFuncionaAsync(Uri uri, CancellationToken cancellationToken = default);
}
