# Constituição do projeto

## Stack
- .NET 10, C#, Minimal API
- Persistência em Postgresql via EF Core
- Testes com xUnit

## Arquitetura
- Endpoint não acessa banco diretamente, sempre via serviço de aplicação
- Regra de negócio não vive no endpoint nem no handler HTTP
- Nenhuma dependência nova entra sem justificativa escrita no plano

## Qualidade
- Toda regra de negócio precisa ter teste unitário
- Todo endpoint precisa ter ao menos um teste de integração de caminho feliz
- Erro de validação sempre retorna 400 com ProblemDetails

## Convenções
- Nomes de classe e arquivo em português, mensagens de erro em português
- Commit no formato: tipo(escopo): descrição, com o identificador do requisito

## Governança
- Se o plano contradiz a constituição, quem muda é o plano
- Se a constituição precisa mudar, muda em commit separado

## Agente de IA não é permitido dar commit ser ordem expressa