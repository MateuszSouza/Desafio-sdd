# Spec | Encurtador de Links

**Versão:** 1.2.0  
**Status:** escopo funcional definido; contrato REST pendente  
**Referência:** [`constitution.md`](constitution.md) (pasta `FrontSpecs/` na raiz do repositório)

## 1. Objetivo e escopo

Aplicação web local para criar, consultar, listar, filtrar, alterar e excluir links por meio da REST API existente. Destinada a testes e treinamento. O usuário desta primeira versão é a pessoa que opera o frontend em um ambiente autorizado. Perfis, permissões e login dependem da API e não são presumidos.

**Dentro do escopo:** criação de link, consulta individual, lista com filtros, alteração, exclusão, navegação, validação e feedback de operações.

**Fora do escopo inicial:** construção ou modificação do backend, banco de dados, analytics, QR code, campanhas, gerenciamento de domínios e usuários, deploy público e recursos não comprovados no contrato da API.

### Isolamento no repositório existente

O frontend será um projeto independente dentro de `src/FrontEnd/`, incluindo código, configurações, dependências, README, scripts e artefatos gerados. Os quatro documentos SDD (`constitution.md`, `spec.md`, `plan.md` e `tasks.md`) ficam exclusivamente em `Front specs/`, na raiz do repositório. O backend existente não deverá sofrer alterações. Esta organização é obrigatória e não altera as rotas de navegação ou os contratos REST.

## 2. Telas

| Tela | Objetivo | Acesso proposto |
|---|---|---|
| Lista de links | Listar, buscar, filtrar e acessar ações | `/links` |
| Criação de link | Informar os dados e gerar um link | `/links/novo` |
| Consulta individual | Consultar por identificador e apresentar detalhes | `/links/consulta` e `/links/:identificador` |
| Alteração de link | Editar campos permitidos de um registro existente | `/links/:identificador/editar` |
| Exclusão de link | Confirmar e executar a exclusão | Modal de confirmação na lista ou nos detalhes |

Rotas são propostas de frontend, não endpoints REST. Os segmentos estáticos devem ter prioridade; identificadores com caracteres especiais precisam de codificação adequada. A lista será a tela inicial (`/` redireciona para `/links`). A exclusão será um modal, não uma página separada, como decisão de UX proposta.

## 3. Regras de negócio

| ID | Regra | Situação |
|---|---|---|
| RN-01 | Um link somente poderá ser considerado criado após confirmação de sucesso da API. | Definida |
| RN-02 | A criação exige uma URL de destino válida e os demais campos obrigatórios previstos no contrato REST. A validação do backend é soberana. | Definida; campos pendentes |
| RN-03 | O identificador e o endereço encurtado são obtidos conforme a API, sem geração independente pelo frontend. | Definida; representação pendente |
| RN-04 | A consulta individual deve localizar o registro pelo identificador aceito pela API; ausência do registro deve ser distinguida de erro técnico. | Definida; tipo de identificador pendente |
| RN-05 | A lista e os filtros devem refletir registros e critérios reais da API; combinações de filtros devem respeitar o contrato e sua semântica. | Definida; filtros pendentes |
| RN-06 | Somente campos cuja alteração seja permitida pela API podem ser modificados. Identificadores ou outros campos imutáveis devem ser protegidos. | Definida; campos editáveis pendentes |
| RN-07 | A alteração só será considerada concluída após confirmação da API; em caso de falha, preservar a entrada do usuário sempre que possível. | Definida |
| RN-08 | A exclusão requer confirmação explícita do usuário, identificando o link selecionado. Cancelar não pode disparar a operação. | Definida |
| RN-09 | A exclusão só será considerada concluída após confirmação da API. O frontend não presume exclusão física, lógica ou comportamento posterior do redirecionamento. | Definida; semântica pendente |
| RN-10 | Restrições de unicidade, expiração, status, alias personalizado e outros atributos somente serão exigidas se previstas pelo backend. | Condicional ao contrato |
| RN-11 | Consultas e alterações devem respeitar as regras de autenticação e autorização existentes, quando aplicáveis. | Condicional ao contrato |
| RN-12 | Os dados apresentados após criação, alteração ou exclusão devem refletir o estado confirmado pela API, incluindo revalidação do cache pertinente. | Definida |
| RN-13 | Regras de segurança da URL (protocolos, tamanho, normalização) devem ser validadas contra o contrato. Como proposta inicial, aceitar HTTP/HTTPS e rejeitar URLs malformadas, sem restringir domínios ou caminhos arbitrariamente. | Proposta a validar |

## 4. Requisitos funcionais

| ID | Requisito funcional | Regras relacionadas |
|---|---|---|
| RF-01 | Disponibilizar tela de criação com campos previstos pela API, validação e envio. | RN-01, RN-02, RN-03, RN-10, RN-13 |
| RF-02 | Exibir o resultado da criação, incluindo o endereço encurtado quando retornado ou definido pelo contrato, com ação de copiar. | RN-01, RN-03 |
| RF-03 | Disponibilizar uma tela de consulta específica com entrada do identificador e ação de consultar, inclusive sem passar pela lista. | RN-04 |
| RF-04 | Exibir os detalhes do link consultado, com os atributos disponibilizados pela API e estados de inexistência, erro e carregamento. | RN-04, RN-11 |
| RF-05 | Disponibilizar uma tela de listagem dos links, com ações para consultar, alterar e excluir um registro quando permitidas. | RN-05, RN-11 |
| RF-06 | Permitir aplicar, combinar e limpar filtros suportados pela API, apresentando o estado sem resultados. | RN-05 |
| RF-07 | Permitir navegação por páginas ou cursor e ordenação se o contrato disponibilizar esses recursos. Não paginar ou ordenar localmente uma amostra incompleta como se fosse a coleção inteira. | RN-05 |
| RF-08 | Disponibilizar tela de alteração com dados existentes preenchidos e somente campos editáveis habilitados. | RN-06, RN-10 |
| RF-09 | Validar e enviar alterações, exibir sucesso ou erro e atualizar os dados afetados. | RN-06, RN-07, RN-12, RN-13 |
| RF-10 | Disponibilizar ação de exclusão na lista e nos detalhes quando autorizada, com diálogo que identifica o registro e permite cancelar ou confirmar. | RN-08, RN-11 |
| RF-11 | Executar a exclusão confirmada, exibir seu resultado e atualizar as consultas afetadas. | RN-09, RN-12 |
| RF-12 | Exibir estados de carregamento, erros de comunicação, validação, sucesso, ausência de dados e opção de tentar novamente quando apropriado. | RN-01, RN-04, RN-07, RN-09 |
| RF-13 | Disponibilizar navegação entre as telas, acesso por rota direta e retorno à lista. | RN-04, RN-05 |
| RF-14 | Revalidar os dados da API após mutações bem-sucedidas, evitando inconsistências entre lista e detalhes. | RN-12 |
| RF-15 | Impedir submissões simultâneas acidentais do mesmo formulário ou confirmação enquanto a operação estiver em andamento. | RN-01, RN-07, RN-09 |
| RF-16 | Respeitar autenticação e autorização da API, quando exigidas, e apresentar feedback apropriado quando o acesso for negado. | RN-11 |
| RF-17 | Disponibilizar alternância entre tema claro e escuro, sem comprometer legibilidade. | Constituição V |

## 5. Filtros da lista

A necessidade de filtros é obrigatória (RF-06), mas os critérios efetivos não foram fornecidos. A tabela é um levantamento proposto, não um contrato definido.

| Critério candidato | Condição para implementar |
|---|---|
| Identificador/código do link | API suporta busca ou filtro correspondente |
| URL de destino ou URL curta | API suporta pesquisa por URL ou campo equivalente |
| Data inicial e final de criação | API expõe data de criação e filtro por intervalo |
| Status do link | API define status e permite filtragem |
| Ordenação e paginação | API fornece parâmetros e metadados ou cursores |

Priorizar filtragem no servidor. Se a API não fornecer um filtro necessário, registrar limitação e validar a alternativa: filtro local somente quando a coleção completa estiver disponível, sem indicar resultados parciais como globais. Não inventar campos de status, datas ou cliques.

## 6. Modelo de dados conceitual

| Dado | Uso | Contrato |
|---|---|---|
| Identificador | Consulta, alteração e exclusão | Nome e tipo a confirmar |
| URL de destino | Criação e detalhes | Nome e regras a confirmar |
| URL curta ou código retornado | Resultado e consulta | Representação a confirmar |
| Outros atributos | Detalhes, filtros e edição | Somente quando disponíveis na API |

Este modelo não constitui um schema JSON. Os tipos TypeScript definitivos devem ser derivados do contrato real.

## 7. Requisitos não funcionais

| ID | Requisito |
|---|---|
| RNF-01 | Executar localmente a partir de `src/FrontEnd/`, com Vite e Node.js compatível, sem hospedagem obrigatória. |
| RNF-02 | Usar somente a stack aprovada e ferramentas gratuitas, sem as dependências explicitamente excluídas. |
| RNF-03 | Layout responsivo, Mobile First, com acessibilidade básica: teclado, foco, contraste e rótulos. |
| RNF-04 | Centralizar transporte HTTP, tipos, consultas e mutações; manter arquitetura modular e isolamento de todos os arquivos do frontend em `src/FrontEnd/`, exceto os quatro documentos SDD em `Front specs/`, na raiz do repositório. Preservar a estrutura da API existente. |
| RNF-05 | Configurar a API por ambiente, documentar CORS/proxy e não expor segredos. |
| RNF-06 | Executar lint e build com sucesso; validar manualmente os fluxos. |
| RNF-07 | Oferecer README, `.env.example` e inicialização por `Iniciar.bat` no Windows, todos em `src/FrontEnd/`. |
| RNF-08 | Não registrar credenciais ou dados sensíveis em mensagens e logs. |

## 8. Cenários de aceitação

| ID | Cenário / resultado esperado | RF |
|---|---|---|
| CA-01 | Ao enviar dados válidos e receber sucesso, mostrar o link criado e permitir copiar o endereço disponível. | RF-01, RF-02 |
| CA-02 | Ao enviar dados inválidos, apresentar feedback e não disparar requisição se a validação local falhar. | RF-01, RF-12 |
| CA-03 | Ao consultar identificador existente diretamente ou pela lista, exibir o registro correspondente. | RF-03, RF-04, RF-13 |
| CA-04 | Identificador inexistente gera estado de não encontrado; indisponibilidade gera estado de erro distinto. | RF-04, RF-12 |
| CA-05 | A lista apresenta registros reais e os filtros suportados podem ser aplicados e limpos. | RF-05, RF-06 |
| CA-06 | Filtro sem correspondências apresenta estado vazio, não erro; paginação/ordenação respeitam o contrato quando disponíveis. | RF-06, RF-07 |
| CA-07 | Edição carrega dados existentes; alteração bem-sucedida atualiza detalhes e lista pertinentes. | RF-08, RF-09, RF-14 |
| CA-08 | Falha ao editar não confirma alteração e mantém os dados do formulário para correção. | RF-09, RF-12 |
| CA-09 | Cancelar exclusão não envia requisição; confirmar envia apenas uma operação e identifica seu resultado. | RF-10, RF-11, RF-15 |
| CA-10 | Exclusão bem-sucedida revalida a lista e invalida detalhes afetados; falha não remove o registro por conta própria. | RF-11, RF-14 |
| CA-11 | Durante uma mutação, múltiplos cliques não geram envios simultâneos pelo mesmo controle. | RF-15 |
| CA-12 | Se a API exigir autorização, acesso negado apresenta feedback e não tenta contornar o backend. | RF-16 |
| CA-13 | Rotas funcionam diretamente; interface é utilizável em desktop e mobile, com teclado e ambos os temas. | RF-13, RF-17 |
| CA-14 | API indisponível ou erro inesperado não trava a interface; apresenta opção de recuperação apropriada. | RF-12 |

## 9. Pendências para integração real

- URL base e ambiente de teste autorizado.
- Swagger/OpenAPI ou documentação dos cinco tipos de operação (criação, consulta individual, listagem, alteração, exclusão).
- Métodos HTTP, caminhos, identificador, parâmetros, schemas, headers, códigos de sucesso/erro e formato de erros.
- Campos obrigatórios, opcionais, editáveis e regras de validação; composição da URL curta, se aplicável.
- Critérios de filtros, paginação, ordenação e semântica de exclusão.
- Autenticação, permissões, CORS e configuração de rede.

Esses pontos bloqueiam a integração final, mas não a preparação do projeto, das rotas e do layout. Não se deve presumir login, endpoints, payloads nem suporte a operações antes da validação.
