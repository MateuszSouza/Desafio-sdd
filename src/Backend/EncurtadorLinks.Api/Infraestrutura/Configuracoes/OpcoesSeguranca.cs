namespace EncurtadorLinks.Api.Infraestrutura.Configuracoes;

public sealed class OpcoesSeguranca
{
    public const string Secao = "Seguranca";
    public const string NomeHeaderChave = "X-Chave-Gerenciamento";

    public string ChaveGerenciamento { get; set; } = string.Empty;
}
