using System.Security.Cryptography;
using EncurtadorLinks.Api.Aplicacao.Abstracoes;

namespace EncurtadorLinks.Api.Aplicacao;

public sealed class GeradorCodigoLink : IGeradorCodigoLink
{
    public const string Alfabeto = "ABCDEFGHIJKLMNOPQRSTUVWXYZ123456789";
    public const int TamanhoCodigoAutomatico = 7;

    public string Gerar() =>
        RandomNumberGenerator.GetString(Alfabeto, TamanhoCodigoAutomatico);
}
