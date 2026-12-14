# Tarefas

| ID | Tarefa | Origem | Depende de | Concluída quando | Status |
|---|---|---|---|---|---|
| T-01 | Criar solução, projetos e estrutura de pastas em `src/` | Constituição | | Projeto compila | completed |
| T-02 | Modelar a entidade `Link` e criar a migração EF Core | RF-01, RF-08, D-01 | T-01 | Migração criada e aplicável no PostgreSQL | completed |
| T-03 | Gerar código aleatório de 7 caracteres (`A-Z` e `1-9`) | RF-02, RN-05, D-03 | T-01 | Teste unitário cobre formato e alfabeto | completed |
| T-04 | Validar URL de destino (esquema, tamanho 2048 e acessibilidade HTTP inclusive local) | RN-02, D-06, borda 2048 | T-01 | Teste cobre http, https, local, inacessível e inválidos | completed |
| T-05 | Criar link com código automático e retry em caso de colisão | RF-01, RN-06, D-03, D-07 | T-02, T-03, T-04 | Teste unitário cobre retry e integração cria retornando 201 | completed |
| T-06 | Aceitar código próprio com validação e unicidade | RF-03, RN-01, RN-05, D-04 | T-05 | Código inválido retorna 400 e duplicado retorna 409 | completed |
| T-07 | Redirecionar por código | RF-04 | T-05 | Teste de integração retorna 302 | completed |
| T-08 | Incrementar contador de forma atômica | RF-05, RN-04, D-02 | T-07 | Teste concorrente não perde contagem | completed |
| T-09 | Endpoint de estatísticas protegido por chave estática | RF-07, D-05 | T-05 | Chave errada retorna 401 e válida retorna URL, total e expiração | completed |
| T-10 | *(Stand-by)* Cache em memória dos links mais acessados | — | T-07 | Adiada até nova definição | |
| T-11 | Suportar data e hora de expiração em UTC (recusa no passado e retorno 410 sem incrementar) | RF-06, RN-03 | T-05, T-07, T-08 | Testes cobrem expiração no passado (400) e link expirado (410 sem incremento) | completed |
| T-12 | Configurar a connection string do banco lendo do User Secrets (`EncurtadorConnection`) | RF-08, D-01 | T-01 | Aplicação e migrações leem `EncurtadorConnection` via User Secrets sem credenciais no código | completed |
| T-13 | Reestruturação de pastas: Mover todos os arquivos da api para dentro da pasta 'Backend' | Organização | T-01 | Solução compila e todos os 132 testes passam em `src/Backend/` | completed |