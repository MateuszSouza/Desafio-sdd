# Plan | Encurtador de Links

**Versão:** 1.2.0  
**Referências:** [`constitution.md`](constitution.md), [`spec.md`](spec.md)  
**Estado inicial:** criação do projeto Vite iniciada e ESLint escolhido pelo usuário; instalação, execução e arquivos existentes ainda não verificados.

## 1. Estratégia

Implementar uma SPA React/TypeScript executada localmente, com serviços HTTP integrados à REST API existente. Entregar em incrementos pequenos para facilitar o treinamento. Separar preparação visual da integração real e evitar abstrações prematuras.

## 2. Arquitetura técnica

```mermaid
flowchart TD
    U[Usuário / navegador] --> R[React Router e layout]
    R --> P[Páginas da funcionalidade Links]
    P --> F[React Hook Form e componentes shadcn/ui]
    P --> Q[TanStack Query]
    Q --> S[Serviços de links e contratos TypeScript]
    S --> H[Cliente HTTP centralizado - fetch]
    H --> V[Proxy Vite opcional em desenvolvimento]
    V --> A[REST API existente]
    H --> A
```

O caminho direto ou via proxy depende da configuração do ambiente. O proxy de desenvolvimento não é parte do build estático. O backend permanece responsável pelas regras, dados e permissões.

### Decisões técnicas propostas

| Tema | Decisão |
|---|---|
| Transporte | `fetch` nativo; sem Axios inicialmente |
| Dados remotos | TanStack Query: queries de lista/detalhe e mutations de criação/alteração/exclusão |
| Formulários | React Hook Form com `required`, validações de campo e mensagens do backend; sem Zod |
| Navegação | React Router em modo SPA |
| Layout | Tailwind CSS + shadcn/ui + Lucide, tema claro/escuro |
| Estado local | Hooks React; sem Redux |
| Qualidade | ESLint, Prettier, build TypeScript/Vite e testes manuais |
| Exclusão | Diálogo de confirmação reutilizável |
| Testes | API de teste autorizada; sem mocks automáticos, Vitest ou Playwright |

## 3. Estrutura de pastas proposta

```text
<raiz-do-repositorio/
├── Front specs/                # documentos SDD na raiz
│   ├── constitution.md
│   ├── spec.md
│   ├── plan.md
│   └── tasks.md
├── ...                         # arquivos existentes da API, preservados
└── src/
    ├── ...                     # estrutura existente da API, preservada
    └── FrontEnd/               # raiz do projeto Vite/npm
        ├── public/
        ├── src/
        │   ├── app/
        │   │   ├── providers.tsx
        │   │   └── router.tsx
        │   ├── components/
        │   │   ├── ui/                    # componentes shadcn/ui
        │   │   └── layout/
        │   ├── features/
        │   │   └── links/
        │   │       ├── pages/
        │   │       │   ├── LinksListPage.tsx
        │   │       │   ├── LinkCreatePage.tsx
        │   │       │   ├── LinkSearchPage.tsx
        │   │       │   ├── LinkDetailsPage.tsx
        │   │       │   └── LinkEditPage.tsx
        │   │       ├── components/
        │   │       │   ├── LinkForm.tsx
        │   │       │   ├── LinkFilters.tsx
        │   │       │   ├── LinksList.tsx
        │   │       │   └── DeleteLinkDialog.tsx
        │   │       ├── hooks/
        │   │       ├── services/
        │   │       │   └── links.service.ts
        │   │       └── types/
        │   ├── lib/
        │   │   ├── http.ts
        │   │   ├── env.ts
        │   │   └── utils.ts
        │   ├── styles/
        │   ├── App.tsx
        │   └── main.tsx
        ├── .env.example
        ├── .gitignore
        ├── components.json
        ├── eslint.config.js             # preservar extensão real do scaffold
        ├── .prettierrc
        ├── package.json
        ├── package-lock.json
        ├── vite.config.ts
        ├── Iniciar.bat
        ├── index.html
        ├── tsconfig*.json         # arquivos TypeScript do scaffold
        ├── node_modules/          # gerado; não versionar
        ├── dist/                  # gerado; não versionar
        └── README.md
```

A árvore é ilustrativa: Os nomes e extensões dos arquivos do Vite devem respeitar o scaffold já gerado. Não recriar o frontend nem substituir configurações existentes sem inspeção. Criar subpastas conforme a necessidade de código real.

### 3.1. Isolamento e migração do scaffold

1. Identificar a raiz do repositório da API e localizar o scaffold React/Vite já iniciado. Verificar os arquivos existentes em `src/FrontEnd/` e os documentos existentes em `Front specs/` antes de qualquer alteração.
2. Caso o scaffold esteja fora do destino, mover somente os arquivos identificados como pertencentes ao frontend, preservando código, configurações, lockfile e alterações do usuário. Se o scaffold estiver em uma pasta dedicada, preservar seu conteúdo útil; nunca mover a raiz ou a pasta `src/` do backend por inteiro. Não transportar `.git/` de outro repositório, `node_modules/` ou `dist/`; reinstalar/regenerar apenas no destino quando necessário. Não apagar a origem antes de verificar a migração e eventuais conflitos.
3. Manter `constitution.md`, `spec.md`, `plan.md` e `tasks.md` exclusivamente em `Front specs/`, na raiz do repositório. Se houver documentos preexistentes, revisar e conciliar em vez de sobrescrevê-los. Migrar apenas os documentos SDD anteriores, caso estejam em outros locais, sem duplicar as versões oficiais. Os links entre os quatro documentos são relativos à própria pasta. O espaço em `Front specs` deve ser preservado; usar aspas quando referenciar o caminho em comandos.
4. Manter `package.json`, `package-lock.json`, `vite.config.ts`, `index.html`, `tsconfig*.json`, ESLint, Prettier, `components.json`, `public/`, `.env*`, `.gitignore`, `README.md` e `Iniciar.bat` dentro de `src/FrontEnd/`. Preservar o `src/` interno do Vite. Verificar caminhos relativos, aliases (por exemplo, `@/` apontando ao `src/` interno), escopo dos linters e saída de build local (`dist/`). Não instalar pacotes na raiz da API ou configurar workspaces globais.
5. Validar que não houve mudanças em arquivos da API, salvo a documentação SDD acordada em `Front specs/`; revisar o diff e o status do Git, quando disponível. Se o diretório de destino contiver arquivos conflitantes, não sobrescrever: registrar e resolver antes de concluir a migração.

## 4. Preparação do ambiente

A partir da raiz do repositório, entrar no projeto com `cd src/FrontEnd`. Nesse diretório, verificar `node -v`, `npm -v`, `package.json`, lockfile e configuração ESLint. Se as dependências ainda não estiverem instaladas, executar `npm install`; se já estiverem, não repetir desnecessariamente. Executar `npm run dev` e validar a URL informada no terminal.

Ordem de instalação/configuração planejada:

1. Validar React, Vite, TypeScript e ESLint existentes.
2. Instalar Tailwind CSS e configurar integração compatível com a versão instalada do Vite.
3. Inicializar shadcn/ui com seu CLI e configurar aliases e estilos conforme a versão utilizada.
4. Instalar TanStack Query, React Router, Lucide e React Hook Form.
5. Configurar Prettier sem conflito com ESLint.
6. Validar licenças, scripts e lockfile; executar lint e build.

Os comandos exatos de integração de Tailwind/shadcn/ui devem ser verificados na documentação oficial correspondente à versão instalada durante a execução das tarefas, evitando misturar tutoriais de gerações diferentes. Não escolher templates com Zod ou ferramentas excluídas.

## 5. Integração REST

### 5.1 Contrato a preencher antes de integrar

| Operação | Método | Caminho | Entrada | Saída | Erros |
|---|---|---|---|---|---|
| Criar | Pendente | Pendente | Pendente | Pendente | Pendente |
| Consultar individual | Pendente | Pendente | Pendente | Pendente | Pendente |
| Listar e filtrar | Pendente | Pendente | Pendente | Pendente | Pendente |
| Alterar | Pendente | Pendente | Pendente | Pendente | Pendente |
| Excluir | Pendente | Pendente | Pendente | Pendente | Pendente |

A tabela será preenchida com evidência da documentação e/ou requisições autorizadas. Não assumir PUT versus PATCH, ID versus slug, exclusão física versus lógica ou nomes de campos.

### 5.2 Configuração do ambiente

Exemplo conceitual de `.env.example`, não uma URL real:

```dotenv
VITE_API_BASE_URL=
```

Se houver proxy, documentar a rota relativa usada pelo cliente e o target do proxy configurado somente no ambiente de desenvolvimento. Validar a configuração ao iniciar a integração e apresentar erro compreensível quando ausente. Variáveis `VITE_*` são públicas no bundle. Segredos não podem ser enviados ao navegador; resolver o modelo de autenticação antes de iniciar operações protegidas.

O `http.ts` deverá centralizar montagem de URLs, cabeçalhos autorizados, cancelamento de consultas quando adequado, parsing de respostas (incluindo respostas sem corpo) e normalização de erros. Não presumir que toda resposta seja JSON.

### 5.3 Cache e mutações

Chaves conceituais:

```text
['links', 'list', filtrosNormalizados]
['links', 'detail', identificador]
```

As consultas de lista devem incluir todos os parâmetros relevantes na chave. Evitar exibir resultados antigos como novos durante mudanças de filtros. Após criação, invalidar listas relevantes; após alteração, revalidar lista e detalhe; após exclusão, invalidar listas e remover/inutilizar o detalhe afetado conforme o fluxo confirmado. Não aplicar atualização otimista na primeira versão. Não repetir mutações automaticamente sem garantia de idempotência. Bloquear envios simultâneos e tratar respostas de erro.

## 6. Plano de entregas

| Fase | Entrega | Tarefas |
|---|---|---|
| 1 | Ambiente local funcional e stack instalada | T-01 a T-08 |
| 2 | Contrato REST validado e integração HTTP | T-09 a T-11, T-16 |
| 3 | Layout, rotas e componentes comuns | T-12 a T-15 |
| 4 | CRUD e filtros | T-17 a T-25 |
| 5 | Revisão, documentação e aceite | T-26 a T-32 |


## 7. Estratégia de aceite

- Validar os cenários CA-01 a CA-14 de `FrontSpecs/spec.md` usando registros de teste autorizados.
- Testar cada tela em desktop e viewport mobile, teclado e temas.
- Confirmar requisições reais no painel Network do navegador, sem registrar segredos.
- Validar erros, estados vazios, carregamento e cancelamento de exclusão. Cenários não reproduzíveis ficam documentados como não verificados.
- Executar `npm run lint` e `npm run build` sem erros em `src/FrontEnd/`; confirmar saída em `src/FrontEnd/dist/`, dependências locais e ausência de alterações na estrutura da API.
- Registrar instruções e limitações no README e atualizar o estado de `FrontSpecs/tasks.md` com evidências reais.
