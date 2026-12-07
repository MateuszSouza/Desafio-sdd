using EncurtadorLinks.Api.Aplicacao.Abstracoes;
using EncurtadorLinks.Api.Dominio;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace EncurtadorLinks.Api.Infraestrutura.BancoDados;

public sealed class LinkRepositorio : ILinkRepositorio
{
    private const string CodigoViolacaoUnicidadePostgres = "23505";

    private readonly EncurtadorDbContext _contexto;

    public LinkRepositorio(EncurtadorDbContext contexto)
    {
        _contexto = contexto;
    }

    public Task<bool> ExisteCodigoAsync(string codigo, CancellationToken cancellationToken = default) =>
        _contexto.Links
            .AsNoTracking()
            .AnyAsync(l => l.Codigo == codigo, cancellationToken);

    public async Task<bool> AdicionarAsync(Link link, CancellationToken cancellationToken = default)
    {
        _contexto.Links.Add(link);

        try
        {
            await _contexto.SaveChangesAsync(cancellationToken);
            return true;
        }
        catch (DbUpdateException ex) when (EhViolacaoUnicidade(ex))
        {
            _contexto.Entry(link).State = EntityState.Detached;
            return false;
        }
    }

    public Task<Link?> ObterPorCodigoAsync(string codigo, CancellationToken cancellationToken = default) =>
        _contexto.Links
            .AsNoTracking()
            .FirstOrDefaultAsync(l => l.Codigo == codigo, cancellationToken);

    public async Task<bool> IncrementarAcessoSeValidoAsync(
        Guid id,
        DateTimeOffset agoraUtc,
        CancellationToken cancellationToken = default)
    {
        var linhasAfetadas = await _contexto.Links
            .Where(l => l.Id == id && (l.ExpiraEmUtc == null || l.ExpiraEmUtc >= agoraUtc))
            .ExecuteUpdateAsync(
                atualizacoes => atualizacoes.SetProperty(l => l.TotalAcessos, l => l.TotalAcessos + 1),
                cancellationToken);

        return linhasAfetadas > 0;
    }

    private static bool EhViolacaoUnicidade(DbUpdateException excecao) =>
        excecao.InnerException is PostgresException pgEx &&
        pgEx.SqlState == CodigoViolacaoUnicidadePostgres;
}
