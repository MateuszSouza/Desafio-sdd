# Encurtador de links

## Problema
Links longos quebram em mensagens, e-mails e materiais impressos, e não dá para
medir quantas pessoas clicaram neles.

## Objetivo
Permitir que uma pessoa transforme uma URL longa em um link curto, compartilhe
esse link e acompanhe quantos acessos ele recebeu.

## Usuários
- Criador do link: gera links curtos e acompanha os acessos
- Visitante: clica no link curto e chega ao destino

## Histórias
- Como criador, quero encurtar uma URL para compartilhar um link menor
- Como criador, quero escolher o código do link para usar um nome legível
- Como criador, quero ver quantos acessos meu link recebeu
- Como visitante, quero ser redirecionado ao destino sem passar por tela intermediária

## Requisitos funcionais
- RF-01: o sistema recebe uma URL de destino e devolve um link curto
- RF-02: o código do link tem 7 caracteres gerados automaticamente, usando apenas
  letras maiúsculas de A a Z e números de 1 a 9
- RF-03: o criador pode informar um código próprio de 4 a 20 caracteres, usando
  apenas letras maiúsculas de A a Z e números de 1 a 9, sem espaços
- RF-04: acessar um link curto existente redireciona para a URL de destino
- RF-05: cada acesso a um link válido incrementa o contador daquele link,
  incluindo acessos repetidos e automatizados
- RF-06: o criador pode definir uma data e hora de expiração para o link em UTC;
  o link permanece válido até o instante informado
- RF-07: o sistema devolve a URL de destino, o total de acessos e a expiração de
  um link mediante envio da chave estática de gerenciamento configurada na
  aplicação
- RF-08: os links e seus dados devem ser persistidos em banco de dados para que
  não se percam após reinício da aplicação

## Regras de negócio
- RN-01: o código do link é único em todo o sistema
- RN-02: a URL de destino precisa usar http ou https e responder a uma
  verificação HTTP ativa, inclusive quando for um endereço local
- RN-03: link expirado não redireciona e não conta acesso
- RN-04: o contador de acessos nunca diminui
- RN-05: códigos automáticos e personalizados aceitam somente A-Z maiúsculo e
  os dígitos de 1 a 9; o dígito 0, minúsculas, espaços e caracteres especiais
  não são permitidos
- RN-06: se um código gerado automaticamente já estiver em uso, o sistema tenta
  gerar outro código

## Casos de borda
- Código já em uso: recusar a criação e explicar o motivo
- Código gerado automaticamente já em uso: gerar outro código e tentar
  novamente
- Código inexistente no acesso: responder que o link não existe
- URL de destino com mais de 2048 caracteres: recusar
- URL de destino inacessível ou que não responde com sucesso/redirecionamento:
  recusar
- Data e hora de expiração no passado: recusar na criação
- Consulta de estatísticas sem chave ou com chave inválida: recusar com 401

## Fora de escopo
- Cadastro e login de usuários
- Domínio personalizado
- Relatório com origem geográfica do acesso
- Edição do destino de um link já criado

## Critérios de aceite
- Criar um link e acessá-lo redireciona para o destino informado
- Dois links não podem ter o mesmo código
- Link com data e hora de expiração vencida responde erro (410) e não incrementa
  o contador
- Um link ainda válido funciona até a data e hora de expiração informada em UTC
- A consulta de estatísticas retorna URL de destino, total de acessos e
  expiração apenas quando a chave estática de gerenciamento é válida
- Após reiniciar a aplicação, os links persistidos no banco continuam funcionando
