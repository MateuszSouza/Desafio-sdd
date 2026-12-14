using Microsoft.Extensions.Configuration;

namespace EncurtadorLinks.Api.Infraestrutura.BancoDados;

public static class ResolvedorConexaoBanco
{
    public const string NomeChaveConexao = "EncurtadorConnection";

    public static string? ObterStringConexao(IConfiguration configuracao)
    {
        ArgumentNullException.ThrowIfNull(configuracao);

        var viaConnectionStrings = configuracao.GetConnectionString(NomeChaveConexao);
        if (!string.IsNullOrWhiteSpace(viaConnectionStrings))
            return viaConnectionStrings;

        var viaRaiz = configuracao[NomeChaveConexao];
        return string.IsNullOrWhiteSpace(viaRaiz) ? null : viaRaiz;
    }

    public static string ObterStringConexaoObrigatoria(IConfiguration configuracao) =>
        ObterStringConexao(configuracao)
        ?? throw new InvalidOperationException(
            $"A connection string '{NomeChaveConexao}' não foi configurada nos User Secrets.");
}
