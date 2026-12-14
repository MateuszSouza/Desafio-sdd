# Constitution | Encurtador de Links

**Versão:** 1.2.0  
**Status:** baseline do projeto  
**Data:** 13/12/2026

## Agente de IA não é permitido dar commit ser ordem expressa

## 1. Propósito

Construir um frontend web para uma REST API de encurtamento de links já existente, destinado a testes, treinamento e evolução de conhecimentos em desenvolvimento frontend. A aplicação deverá funcionar na máquina do desenvolvedor, sem depender de hospedagem externa ou de serviços pagos adicionais.

## 2. Princípios obrigatórios

### I. Stack acordada

| Tecnologia | Responsabilidade |
|---|---|
| React | Interface e componentes |
| Vite | Servidor de desenvolvimento, HMR e build |
| TypeScript | Tipagem estática e contratos de dados |
| Tailwind CSS | Estilos e responsividade |
| shadcn/ui | Componentes de interface reutilizáveis |
| TanStack Query | Consultas, mutações e cache de dados da API |
| React Router | Rotas e navegação SPA |
| Lucide (lucide-react) | Ícones |
| React Hook Form | Estado e validação de formulários |
| ESLint | Qualidade estática do código; opção escolhida na criação do projeto |
| Prettier | Formatação consistente |

Node.js LTS compatível com o Vite e npm são as ferramentas de execução e instalação. VS Code, Git (opcional) e ferramentas de desenvolvimento do navegador são recursos auxiliares gratuitos. Fixar as dependências resolvidas por meio de `package-lock.json`; não prescrever versões sem verificar a compatibilidade no projeto instalado.

### II. Gratuidade e simplicidade

- Utilizar bibliotecas gratuitas e de código aberto e ferramentas sem assinatura obrigatória.
- Não adicionar MSW, Vitest, Playwright, Zod ou Oxlint como ferramentas/dependências intencionais do projeto. Utilizar React Hook Form para validação, sem Zod; testes funcionais serão manuais.
- Não introduzir Next.js, Redux, Docker, Electron, Kubernetes, microfrontends, backend novo ou banco local sem nova decisão explícita.
- Priorizar dependências essenciais e evitar sobreposição de responsabilidades. Dependências transitivas inevitáveis de bibliotecas aprovadas devem ser avaliadas, sem prometer ausência de qualquer pacote transitivo antes de inspecionar o lockfile.
- A gratuidade desta baseline refere-se ao frontend e às ferramentas; custos e limites da REST API existente não são determinados aqui.

### III. Execução local e autonomia

- A raiz do repositório existente da API mantém sua estrutura. A única exceção para arquivos do frontend fora de `src/FrontEnd/` é a documentação de governança SDD, concentrada em `Front specs/`, diretamente na raiz do repositório: `constitution.md`, `spec.md`, `plan.md` e `tasks.md`. Se já existirem documentos nesse diretório, preservar seu conteúdo e integrar as diretrizes do frontend somente após revisão de conflitos; não sobrescrever arquivos existentes automaticamente.
- `src/FrontEnd/` é a raiz independente do projeto Vite/npm. Todos os arquivos da aplicação devem permanecer nesse diretório, inclusive código-fonte, assets, configurações, manifests, lockfile, arquivos de ambiente, README, scripts, dependências instaladas e saída de build. Apenas os quatro documentos SDD ficam em `Front specs/`. Preservar exatamente a grafia e o espaço no nome dessa pasta.
- Preservar exatamente a grafia `src/FrontEnd`. A pasta interna `src/FrontEnd/src/` é a pasta de código-fonte convencional do Vite; não confundi-la com a pasta `src/` do repositório da API.
- Não criar arquivos npm/Vite na raiz da API, não alterar a estrutura, configurações, dependências ou código do backend, e não criar outro repositório Git aninhado. Antes de mover um scaffold já criado, inspecionar a origem e o destino, preservar arquivos existentes e impedir sobrescritas. Se houver conflito ou necessidade de alterar o backend, registrar o bloqueio e obter aprovação.
- Executar instalações, CLI de componentes, lint, build, preview e desenvolvimento a partir de `src/FrontEnd/`. Configurar aliases, inclusão TypeScript/ESLint, diretórios públicos e saída do build com escopo local ao frontend. Manter `.gitignore` próprio nessa pasta, sem modificar as regras globais da API.

- O projeto deve executar com `npm run dev`, normalmente em `http://localhost:5173` (ou porta informada pelo Vite).
- Disponibilizar `npm run build`, `npm run preview` e `npm run lint`.
- Oferecer `Iniciar.bat` para execução simplificada no Windows, após instalação das dependências.
- Preservar HMR durante o desenvolvimento; acesso pela rede local deve ser optativo, em rede confiável.
- Documentar instalação, configuração da API e execução. Não depender de deploy ou conta em plataforma externa.

### IV. REST API como fonte de verdade

- O frontend não implementa a lógica de encurtamento, geração de identificadores, persistência, redirecionamento ou autorização que compete ao backend.
- Mapear endpoints, métodos, campos, respostas, erros e autenticação a partir da documentação e do comportamento real da API. Não inventar contratos.
- Centralizar o transporte HTTP e os contratos TypeScript; componentes visuais não devem construir URLs de endpoints espalhadas pelo código.
- Utilizar TanStack Query para estado remoto e React Hook Form para estado de formulário. Estado visual local permanece no React.
- Operações de escrita devem respeitar a resposta da API; não apresentar confirmação falsa, nem dados fictícios como persistidos.

### V. UI/UX e acessibilidade

- Mobile First, layout responsivo, aparência consistente e componentes reutilizáveis.
- Adotar padrões de shadcn/ui, Tailwind CSS e Lucide. Prever temas claro e escuro.
- Garantir rótulos, navegação por teclado, foco visível, contraste adequado e feedback de carregamento, sucesso, ausência de resultados e erro.
- Ações destrutivas exigem confirmação explícita. Controles somente com ícones devem ter nome acessível.
- Não adicionar funcionalidades fora da especificação sem aprovação (analytics, campanhas, QR codes, domínios e administração de usuários não fazem parte da primeira entrega).

### VI. Segurança e configuração

- Configurar a URL da API por ambiente, sem gravar segredos em código, logs, localStorage ou variáveis públicas `VITE_*`.
- Versionar `.env.example` sem credenciais; manter arquivos locais sensíveis fora do Git.
- Respeitar a autenticação/autorização existentes quando aplicáveis. Se a API exigir segredo de servidor, interromper a integração direta até definir alternativa segura aprovada; o proxy do Vite não torna uma chave exposta ao navegador segura.
- Utilizar ambiente de testes autorizado para alterações e deleções. Não contornar CORS, TLS ou controles de autorização; o proxy local pode encaminhar requisições legítimas de desenvolvimento.

### VII. Engenharia e qualidade

- Arquitetura modular orientada a funcionalidades, separando páginas, componentes, hooks, serviços e tipos.
- Usar nomes claros, sem abreviações desnecessárias; evitar `any` sem justificativa.
- Manter `npm run lint` e `npm run build` funcionais; validar os fluxos por testes manuais documentados.
- Tratar erros sem expor dados sensíveis. Não silenciar erros de integração para obter um resultado visual aparentemente correto.

## 3. Governança

- Se o plano contradiz a constituição, quem muda é o plano
- Se a constituição precisa mudar, muda em commit separado


- `FrontSpecs/constitution.md`: princípios e limites do projeto.
- `FrontSpecs/spec.md`: escopo, regras de negócio `RN-xx`, requisitos funcionais `RF-xx` e não funcionais `RNF-xx`.
- `FrontSpecs/plan.md`: estratégia técnica, arquitetura e ordem de implementação.
- `FrontSpecs/tasks.md`: tarefas `T-xx`, dependências, rastreabilidade e evidências de conclusão.

IDs são únicos e estáveis; requisitos removidos devem ser marcados como descontinuados, sem reutilizar identificadores. Mudanças de escopo ou stack exigem aprovação, atualização dos documentos afetados e revisão da rastreabilidade. A constituição prevalece sobre decisões técnicas do plano; os contratos reais da API determinam a viabilidade dos requisitos. Conflitos devem ser registrados, não resolvidos com hipóteses silenciosas.

## 4. Critério geral de conclusão

Uma entrega é concluída quando os requisitos aplicáveis são implementados, integrados à API de teste, revisados manualmente, aprovados em lint/build e documentados. Funcionalidades bloqueadas por limitações da API devem permanecer identificadas como pendentes, não como concluídas.
