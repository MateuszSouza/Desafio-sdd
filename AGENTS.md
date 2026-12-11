# Regras de Estilo de Código

## Assinaturas de métodos e construtores

- Escreva assinaturas de métodos, construtores e records com **até 5 parâmetros em uma única linha**.
  - Exemplo:
    ```csharp
    private static async Task<IResult> CriarLinkAsync(CriarLinkRequisicao? requisicao, HttpContext httpContext, LinkServico servico, CancellationToken cancellationToken)
    ```
- Só faça quebra de linha nos parâmetros quando a assinatura tiver **mais de 5 parâmetros** (6 ou mais).
