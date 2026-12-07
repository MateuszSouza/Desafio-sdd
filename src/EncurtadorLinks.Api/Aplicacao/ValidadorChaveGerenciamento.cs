using System.Security.Cryptography;
using System.Text;
using EncurtadorLinks.Api.Aplicacao.Abstracoes;
using EncurtadorLinks.Api.Infraestrutura.Configuracoes;
using Microsoft.Extensions.Options;

namespace EncurtadorLinks.Api.Aplicacao;

public sealed class ValidadorChaveGerenciamento : IValidadorChaveGerenciamento
{
    private readonly OpcoesSeguranca _opcoes;

    public ValidadorChaveGerenciamento(IOptions<OpcoesSeguranca> opcoes)
    {
        _opcoes = opcoes.Value;
    }

    public bool EhValida(string? chaveInformada)
    {
        if (string.IsNullOrWhiteSpace(_opcoes.ChaveGerenciamento) ||
            string.IsNullOrWhiteSpace(chaveInformada))
        {
            return false;
        }

        var bytesEsperados = Encoding.UTF8.GetBytes(_opcoes.ChaveGerenciamento);
        var bytesInformados = Encoding.UTF8.GetBytes(chaveInformada);

        return CryptographicOperations.FixedTimeEquals(bytesEsperados, bytesInformados);
    }
}
