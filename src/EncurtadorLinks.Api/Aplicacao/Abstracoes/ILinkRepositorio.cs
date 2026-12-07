using EncurtadorLinks.Api.Dominio;

namespace EncurtadorLinks.Api.Aplicacao.Abstracoes;

public interface ILinkRepositorio
{
    Task<bool> ExisteCodigoAsync(string codigo, CancellationToken cancellationToken = default);
    Task<bool> AdicionarAsync(Link link, CancellationToken cancellationToken = default);
    Task<Link?> ObterPorCodigoAsync(string codigo, CancellationToken cancellationToken = default);
    Task<bool> IncrementarAcessoSeValidoAsync(Guid id, DateTimeOffset agoraUtc, CancellationToken cancellationToken = default);
}
