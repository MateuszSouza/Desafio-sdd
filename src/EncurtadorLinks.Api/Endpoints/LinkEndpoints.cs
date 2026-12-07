using EncurtadorLinks.Api.Aplicacao;
using EncurtadorLinks.Api.Aplicacao.Contratos;
using EncurtadorLinks.Api.Aplicacao.Resultados;
using EncurtadorLinks.Api.Infraestrutura.Configuracoes;

namespace EncurtadorLinks.Api.Endpoints;

public static class LinkEndpoints
{
    public static IEndpointRouteBuilder MapearEndpointsLink(this IEndpointRouteBuilder app)
    {
        app.MapPost("/api/links", CriarLinkAsync);
        app.MapGet("/api/links/{codigo}/stats", ObterEstatisticasAsync);
        app.MapGet("/{codigo}", RedirecionarAsync);

        return app;
    }

    private static async Task<IResult> CriarLinkAsync(
        CriarLinkRequisicao? requisicao,
        HttpContext httpContext,
        LinkServico servico,
        CancellationToken cancellationToken)
    {
        if (requisicao is null)
        {
            return Results.Problem(
                statusCode: StatusCodes.Status400BadRequest,
                title: "Erro de validação",
                detail: "O corpo da requisição é obrigatório.");
        }

        var urlBase = $"{httpContext.Request.Scheme}://{httpContext.Request.Host}";
        var resultado = await servico.CriarAsync(requisicao, urlBase, cancellationToken);

        if (!resultado.EhSucesso)
            return TraduzirErro(resultado);

        return Results.Created(resultado.Valor!.UrlCurta, resultado.Valor);
    }

    private static async Task<IResult> RedirecionarAsync(
        string codigo,
        LinkServico servico,
        CancellationToken cancellationToken)
    {
        var resultado = await servico.RedirecionarAsync(codigo, cancellationToken);

        if (!resultado.EhSucesso)
            return TraduzirErro(resultado);

        return Results.Redirect(resultado.Valor!, permanent: false);
    }

    private static async Task<IResult> ObterEstatisticasAsync(
        string codigo,
        HttpContext httpContext,
        LinkServico servico,
        CancellationToken cancellationToken)
    {
        var chaveInformada = httpContext.Request.Headers[OpcoesSeguranca.NomeHeaderChave].FirstOrDefault();
        var resultado = await servico.ObterEstatisticasAsync(codigo, chaveInformada, cancellationToken);

        if (!resultado.EhSucesso)
            return TraduzirErro(resultado);

        return Results.Ok(resultado.Valor);
    }

    private static IResult TraduzirErro<T>(ResultadoOperacao<T> resultado) =>
        resultado.TipoErro switch
        {
            TipoErroAplicacao.Validacao => Results.Problem(
                statusCode: StatusCodes.Status400BadRequest,
                title: "Erro de validação",
                detail: resultado.MensagemErro),
            TipoErroAplicacao.NaoAutorizado => Results.Problem(
                statusCode: StatusCodes.Status401Unauthorized,
                title: "Não autorizado",
                detail: resultado.MensagemErro),
            TipoErroAplicacao.NaoEncontrado => Results.Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "Link não encontrado",
                detail: resultado.MensagemErro),
            TipoErroAplicacao.Conflito => Results.Problem(
                statusCode: StatusCodes.Status409Conflict,
                title: "Conflito",
                detail: resultado.MensagemErro),
            TipoErroAplicacao.Expirado => Results.Problem(
                statusCode: StatusCodes.Status410Gone,
                title: "Link expirado",
                detail: resultado.MensagemErro),
            _ => Results.Problem(
                statusCode: StatusCodes.Status500InternalServerError,
                title: "Erro interno",
                detail: resultado.MensagemErro ?? "Ocorreu um erro interno ao processar a solicitação.")
        };
}
