namespace EncurtadorLinks.Api.Aplicacao.Resultados;

public enum TipoErroAplicacao
{
    Nenhum = 0,
    Validacao = 1,
    NaoAutorizado = 2,
    NaoEncontrado = 3,
    Conflito = 4,
    Expirado = 5,
    Interno = 6
}
