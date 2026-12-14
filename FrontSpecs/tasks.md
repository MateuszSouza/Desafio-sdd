# Tasks | Encurtador de Links

**Versão:** 1.2.0  
**Referências:** [`constitution.md`](constitution.md), [`spec.md`](spec.md), [`plan.md`](plan.md)

## Controle de execução

- `[ ]` Pendente; `[x]` concluída com evidência. Estados adicionais (em andamento, bloqueada, não aplicável) são registrados junto à tarefa.
- Não marcar tarefas como concluídas apenas por existir um plano ou arquivo de especificação.
- A criação do scaffold foi iniciada e o ESLint selecionado. A conclusão da instalação ainda precisa de verificação local.
- IDs `T-xx` são estáveis. Uma tarefa nova recebe o próximo ID disponível.

## Escopo de execução e isolamento

Todas as tarefas do frontend devem operar em `src/FrontEnd/`, inclusive instalação de pacotes, geração de componentes, configurações, README, testes manuais, lint e build. Os quatro documentos SDD são a única exceção: `constitution.md`, `spec.md`, `plan.md` e `tasks.md` ficam em `Front specs/`, na raiz do repositório. Atualizar o progresso exclusivamente em `Front specs/tasks.md`. Não alterar arquivos existentes da API; se a integração exigir uma mudança no backend, registrar o bloqueio e solicitar aprovação. Se já houver scaffold fora de `src/FrontEnd/`, migrar com inspeção e sem sobrescrita, conforme o plano. Os IDs originais permanecem estáveis.

## Fase 1 — Ambiente e dependências

| Tarefa | Atividade e critério de conclusão | Dependências | Rastreabilidade |
|---|---|---|---|
| [ ] T-01 | Inspecionar a raiz da API e o scaffold Vite existente; organizar/migrar exclusivamente os arquivos do frontend para `src/FrontEnd/`, sem sobrescritas; conferir os quatro documentos SDD em `Front specs/`, na raiz, sem duplicar versões ou sobrescrever arquivos preexistentes. Verificar Node/npm, React/TS e ESLint; confirmar instalação e execução local a partir de `src/FrontEnd/`. Registrar evidência de que a estrutura da API foi preservada. **Em andamento, seleção ESLint confirmada.** | — | RNF-01, RNF-02 |
| [ ] T-02 | Configurar Tailwind CSS com integração compatível; validar classe aplicada na tela. | T-01 | RNF-02, RNF-03 |
| [ ] T-03 | Inicializar shadcn/ui, estilos e aliases; validar componente renderizado. | T-02 | RNF-02, RNF-03 |
| [ ] T-04 | Instalar/configurar TanStack Query com provider; confirmar inicialização. | T-01 | RNF-02, RNF-04 |
| [ ] T-05 | Instalar React Router e validar navegação básica SPA. | T-01 | RF-13, RNF-02 |
| [ ] T-06 | Instalar Lucide React e React Hook Form; validar ícone e formulário simples sem Zod. | T-01 | RF-01, RNF-02 |
| [ ] T-07 | Configurar Prettier e revisar ESLint; preservar regras React/TS do scaffold, sem Oxlint. | T-01 | RNF-02, RNF-06 |
| [ ] T-08 | Revisar dependências, lockfile, licenças e configurações locais de `src/FrontEnd/`; confirmar scripts dev, build, preview e lint; validar `.gitignore` local e ausência de arquivos npm/Vite criados na raiz da API; documentar exclusões. | T-02 a T-07 | RNF-01, RNF-02, RNF-06 |

## Fase 2 — Contrato REST e infraestrutura

| Tarefa | Atividade e critério de conclusão | Dependências | Rastreabilidade |
|---|---|---|---|
| [ ] T-09 | Obter documentação da API e validar os cinco contratos (criar, consultar, listar, alterar, excluir), filtros, erros e campos. **Bloqueada: documentação ainda não fornecida.** | — | RN-01 a RN-13, RF-01 a RF-11 |
| [ ] T-10 | Configurar `.env.example`, ambiente de teste e CORS/proxy se necessário; validar acesso sem segredos públicos. | T-01, T-09 | RNF-05, RNF-08 |
| [ ] T-11 | Implementar cliente `fetch` centralizado, tipos de entrada/saída e normalização de erros a partir do contrato. Validar respostas com e sem corpo. | T-09, T-10 | RNF-04, RF-12 |

## Fase 3 — Estrutura visual

| Tarefa | Atividade e critério de conclusão | Dependências | Rastreabilidade |
|---|---|---|---|
| [ ] T-12 | Organizar arquitetura feature-based, componentes, serviços, hooks e páginas em `src/FrontEnd/src/`; conferir aliases e escopo TypeScript/ESLint; evitar arquivos vazios desnecessários. | T-08 | RNF-04 |
| [ ] T-13 | Implementar layout Mobile First, navegação, tema claro/escuro e elementos acessíveis. | T-03, T-06, T-12 | RF-17, RNF-03 |
| [ ] T-14 | Criar rotas da lista, criação, consulta, detalhes e edição; validar rota direta, retorno à lista e rota inexistente. | T-05, T-12, T-13 | RF-13 |
| [ ] T-15 | Criar componentes reutilizáveis de carregamento, vazio, erro, feedback de sucesso e confirmação; validar acessibilidade. | T-13 | RF-10, RF-12, RNF-03 |
| [ ] T-16 | Implementar integração de autenticação/autorização somente se o contrato exigir; validar acesso autorizado/negado. Caso não exista, registrar não aplicável com evidência. | T-09, T-10, T-11 | RN-11, RF-16, RNF-05 |

## Fase 4 — Funcionalidades

| Tarefa | Atividade e critério de conclusão | Dependências | Rastreabilidade |
|---|---|---|---|
| [ ] T-17 | Implementar serviço de links e hooks TanStack Query para consultas e mutações; incluir parâmetros nas chaves e evitar repetição automática de mutações. | T-04, T-11, T-16 | RN-12, RF-14, RNF-04 |
| [ ] T-18 | Criar formulário de novo link com validações e campos reais; integrar mutação e bloquear envio simultâneo. | T-06, T-14, T-15, T-17 | RN-01, RN-02, RN-13, RF-01, RF-15 |
| [ ] T-19 | Exibir resultado de criação e ação copiar endereço encurtado; tratar falha de cópia e revalidar lista após sucesso. | T-18 | RN-03, RN-12, RF-02, RF-14 |
| [ ] T-20 | Implementar tela de consulta específica e detalhes por identificador; distinguir não encontrado, carregamento e erro. | T-14, T-15, T-17 | RN-04, RF-03, RF-04 |
| [ ] T-21 | Implementar lista de links responsiva, registros reais e ações individuais permitidas. | T-14, T-15, T-17 | RN-05, RN-11, RF-05 |
| [ ] T-22 | Implementar filtros suportados, aplicação/limpeza, estado vazio, paginação e ordenação quando disponíveis; documentar limitações. | T-09, T-21 | RN-05, RF-06, RF-07 |
| [ ] T-23 | Implementar edição com valores carregados, campos autorizados, validação e tratamento de erros preservando dados. Revalidar lista e detalhes após sucesso. | T-18, T-20, T-21 | RN-06, RN-07, RN-10, RN-12, RF-08, RF-09, RF-14, RF-15 |
| [ ] T-24 | Implementar confirmação de exclusão na lista/detalhes e mutação; cancelar não envia requisição, sucesso revalida dados, erro não confirma exclusão. | T-20, T-21, T-15, T-17 | RN-08, RN-09, RN-12, RF-10, RF-11, RF-14, RF-15 |
| [ ] T-25 | Revisar estados de erro/carregamento, acesso negado, recuperação, sincronização de cache e prevenção de envios simultâneos em todos os fluxos. | T-18 a T-24 | RF-12, RF-14, RF-15, RF-16 |

## Fase 5 — Validação e entrega

| Tarefa | Atividade e critério de conclusão | Dependências | Rastreabilidade |
|---|---|---|---|
| [ ] T-26 | Validar manualmente criação e consulta com API de teste; registrar CA-01 a CA-04. | T-19, T-20 | RF-01 a RF-04, RNF-06 |
| [ ] T-27 | Validar listagem, filtros e ordenação/paginação aplicáveis; registrar CA-05 e CA-06. | T-22 | RF-05 a RF-07, RNF-06 |
| [ ] T-28 | Validar alteração, exclusão (inclusive cancelar), duplicidade de envio e atualização das consultas; registrar CA-07 a CA-11. | T-23, T-24, T-25 | RF-08 a RF-11, RF-14, RF-15, RNF-06 |
| [ ] T-29 | Validar autorização quando aplicável, responsividade, teclado, temas, navegação e tratamento de indisponibilidade; registrar CA-12 a CA-14. | T-13, T-14, T-16, T-25 | RF-12, RF-13, RF-16, RF-17, RNF-03, RNF-05, RNF-06 |
| [ ] T-30 | Executar lint e build em `src/FrontEnd/`, corrigir erros, verificar saída local `dist/` e preview com API configurada; revisar dependências/segredos e confirmar ausência de mudanças no backend. | T-25 | RNF-02, RNF-05, RNF-06, RNF-08 |
| [ ] T-31 | Criar README e `Iniciar.bat` em `src/FrontEnd/`; validar inicialização por duplo clique no Windows, instruções da API e configuração local. | T-08, T-10, T-30 | RNF-01, RNF-07 |
| [ ] T-32 | Revisar todos os RN/RF/RNF, evidências, pendências e documentos; aceitar somente requisitos efetivamente validados. | T-26 a T-31 | Constituição VII, todos os RF/RNF aplicáveis |

## Rastreabilidade resumida

| Requisitos | Implementação | Validação |
|---|---|---|
| RF-01, RF-02 | T-18, T-19 | T-26 |
| RF-03, RF-04 | T-20 | T-26 |
| RF-05, RF-06, RF-07 | T-21, T-22 | T-27 |
| RF-08, RF-09 | T-23 | T-28 |
| RF-10, RF-11 | T-24 | T-28 |
| RF-12 | T-15, T-25 | T-26, T-28, T-29 |
| RF-13 | T-14 | T-26, T-29 |
| RF-14, RF-15 | T-17 a T-25 | T-28 |
| RF-16 | T-16, T-25 | T-29 |
| RF-17 | T-13 | T-29 |

## Registro de evidências

Preencher durante a implementação (não há evidências de execução disponíveis na elaboração destes documentos).

| Tarefa / cenário | Estado | Evidência / limitação | Data |
|---|---|---|---|
| T-01 | Em andamento | Usuário informou seleção do ESLint; execução e localização/migração do scaffold ainda não comprovadas. | 13/12/2026 |
| T-09 | Bloqueada | Contrato da REST API não fornecido. | 13/12/2026 |

A conclusão de T-09 e a disponibilidade de ambiente de teste são condições para validar as operações reais. Não executar exclusões em registros de produção para satisfazer tarefas de treinamento.
