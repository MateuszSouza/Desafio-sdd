namespace EncurtadorLinks.Api.Aplicacao.Abstracoes;

public interface IValidadorChaveGerenciamento
{
    bool EhValida(string? chaveInformada);
}
