# Plano técnico

## Contexto
Implementa a especificação do encurtador de links, respeitando a constituição
do projeto. Todo código, estrutura de projetos e testes fica dentro de `src/`.
Classes, arquivos, propriedades, contratos e mensagens de erro seguem em
português, mantendo o termo `Link` / `links`.

## Arquitetura
- API HTTP em Minimal API (`LinkEndpoints.cs`), um arquivo de endpoints por recurso
- Camada de aplicação com `LinkServico` e validadores dedicados, dona de todas as
  regras `RN-01` a `RN-06`
- Camada de dados com EF Core (`EncurtadorDbContext`) e repositório por agregado
  (`LinkRepositorio`)
- Endpoint não contém regra de negócio nem acessa o banco diretamente: apenas
  recebe a requisição, chama `LinkServico` e traduz o resultado em resposta HTTP
  (retornando `400` com `ProblemDetails` para erros de validação)

## Decisões
- D-01: PostgreSQL local via EF Core (`Npgsql`), porque o `RF-08` exige
  persistência entre reinícios e a constituição define PostgreSQL
- D-02: contador incrementado por `UPDATE` atômico no banco (`ExecuteUpdateAsync`
  condicionado à validade do link), e não lido e reescrito na aplicação, para
  atender `RN-03` e `RN-04` sob acesso concorrente
- D-03: código automático de 7 caracteres gerado com `RandomNumberGenerator`
  usando exatamente letras maiúsculas `A-Z` e dígitos `1-9` (sem o dígito `0`),
  conforme `RF-02` e `RN-05`, com até 10 tentativas em caso de colisão (`RN-06`)
- D-04: unicidade do código garantida por índice único no banco (`IX_links_codigo`),
  além da checagem no serviço, tratando violação de unicidade (`SqlState 23505`)
  para evitar condição de corrida
- D-05: acesso ao endpoint de estatísticas (`RF-07`) protegido por chave estática
  configurada em `Seguranca:ChaveGerenciamento`, enviada no header HTTP
  `X-Chave-Gerenciamento` e comparada em tempo constante
  (`CryptographicOperations.FixedTimeEquals`)
- D-06: validação ativa de acessibilidade da URL (`RN-02`) realizada por
  `VerificadorUrlHttp` (`IVerificadorUrl`) via requisição `HEAD` (com fallback
  para `GET` se retornar `405` ou `501`), aceitando respostas `2xx`/`3xx`,
  inclusive para URLs locais
- D-07: `urlCurta` montada dinamicamente com `Scheme + Host` da requisição atual
  no formato `{scheme}://{host}/{codigo}`

## Dependências justificadas
- `Npgsql.EntityFrameworkCore.PostgreSQL`: provedor EF Core para PostgreSQL
  (constituição e `D-01`)
- `Microsoft.EntityFrameworkCore.Design` e ferramenta local `dotnet-ef`: geração
  e aplicação de migrações EF Core (`T-02`)
- `Microsoft.NET.Test.Sdk`, `xunit`, `xunit.runner.visualstudio`: execução de
  testes unitários e de integração com xUnit (constituição)
- `Microsoft.AspNetCore.Mvc.Testing`: `WebApplicationFactory` para testes de
  integração HTTP dos endpoints da Minimal API (constituição)

## Modelo de dados
`Link` (tabela `links`)
- `Id` (`uuid`, chave primária)
- `Codigo` (`varchar(20)`, único)
- `UrlDestino` (`varchar(2048)`)
- `CriadoEmUtc` (`timestamptz`)
- `ExpiraEmUtc` (`timestamptz`, anulável)
- `TotalAcessos` (`bigint`, padrão `0`)

## Contratos
- `POST /api/links`
  - Entrada JSON: `{ "urlDestino": "...", "codigo": "...", "expiraEmUtc": "2026-12-31T23:59:59Z" }` (`codigo` e `expiraEmUtc` opcionais)
  - Saída `201 Created`: `{ "urlCurta": "https://host/ABC1234", "codigo": "ABC1234" }`
  - Erros: `400` (`ProblemDetails`) para dados inválidos; `409` (`ProblemDetails`) para código já em uso
- `GET /{codigo}`
  - Redireciona com `302 Found` para `urlDestino` e incrementa contador atomicamente
  - `404` (`ProblemDetails`) se não existe
  - `410` (`ProblemDetails`) se expirou (sem incrementar contador)
- `GET /api/links/{codigo}/stats`
  - Exige header `X-Chave-Gerenciamento` com a chave estática configurada
  - Saída `200 OK`: `{ "urlDestino": "...", "totalAcessos": 0, "expiraEmUtc": "2026-12-31T23:59:59Z" }`
  - Erros: `401` (`ProblemDetails`) se chave ausente ou inválida; `404` (`ProblemDetails`) se código não existe

## Riscos
- Concorrência na criação de código próprio, mitigada por `D-04`
- Indisponibilidade momentânea ou lentidão da URL de destino durante a criação,
  mitigada por timeout curto na verificação HTTP (`D-06`)
- Crescimento da tabela de links sem política de limpeza, fora de escopo por ora
