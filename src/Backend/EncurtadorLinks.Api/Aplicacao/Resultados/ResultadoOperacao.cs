namespace EncurtadorLinks.Api.Aplicacao.Resultados;

public sealed class ResultadoOperacao<T>
{
    public bool EhSucesso => TipoErro == TipoErroAplicacao.Nenhum;
    public T? Valor { get; }
    public TipoErroAplicacao TipoErro { get; }
    public string? MensagemErro { get; }

    private ResultadoOperacao(T valor)
    {
        Valor = valor;
        TipoErro = TipoErroAplicacao.Nenhum;
    }

    private ResultadoOperacao(TipoErroAplicacao tipoErro, string mensagemErro)
    {
        TipoErro = tipoErro;
        MensagemErro = mensagemErro;
    }

    public static ResultadoOperacao<T> Sucesso(T valor) => new(valor);

    public static ResultadoOperacao<T> ErroValidacao(string mensagem) =>
        new(TipoErroAplicacao.Validacao, mensagem);

    public static ResultadoOperacao<T> ErroNaoAutorizado(string mensagem) =>
        new(TipoErroAplicacao.NaoAutorizado, mensagem);

    public static ResultadoOperacao<T> ErroNaoEncontrado(string mensagem) =>
        new(TipoErroAplicacao.NaoEncontrado, mensagem);

    public static ResultadoOperacao<T> ErroConflito(string mensagem) =>
        new(TipoErroAplicacao.Conflito, mensagem);

    public static ResultadoOperacao<T> ErroExpirado(string mensagem) =>
        new(TipoErroAplicacao.Expirado, mensagem);

    public static ResultadoOperacao<T> ErroInterno(string mensagem) =>
        new(TipoErroAplicacao.Interno, mensagem);
}
