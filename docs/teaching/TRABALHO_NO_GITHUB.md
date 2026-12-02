# Trabalho com tickets e revisão no GitHub

## Papéis e organização

O docente representa o responsável pelo produto: esclarece necessidades,
prioriza trabalho e aceita as demonstrações. Cada par organiza o desenvolvimento
da sua aplicação e alterna a responsabilidade pela implementação e revisão.

Uma issue representa uma unidade concreta de trabalho, chamada ticket neste
projeto. Um ticket tem um resultado esperado, critérios de aceitação,
dependências e evidências de conclusão. A aplicação da equipa pode exigir vários
tickets; fechar o primeiro não significa terminar todo o módulo.

O docente indica o repositório ou a pasta destinados ao código da aplicação.
O repositório da infraestrutura pode funcionar como quadro central de trabalho;
isso não transforma os tickets dos alunos em pedidos para alterar a API.

## Estados do trabalho

| Estado | Significado e condição de passagem |
|---|---|
| Backlog | Trabalho identificado, ainda sem início. |
| Pronto | Objetivo compreendido, dados disponíveis e dependências essenciais resolvidas. |
| Em desenvolvimento | Um responsável está a implementar; a equipa mantém uma tarefa principal em curso. |
| Em revisão | Existe pull request ou entrega equivalente, com evidências ligadas ao ticket. |
| Concluído | Critérios verificados, revisão feita e demonstração aceite. |

Estes estados são a organização proposta para o quadro. A criação efetiva de
um GitHub Project e das suas colunas depende da configuração do repositório;
etiquetas ou comentários podem representar o mesmo fluxo.

## Sequência de trabalho de cada equipa

1. Ler o ticket e esclarecer o que não está definido antes de implementar.
2. Registar o responsável e o revisor, respeitando a alternância entre colegas.
3. Confirmar dependências e dados de teste. Se faltar uma decisão ou operação de
   outra equipa, indicar o bloqueio com o identificador do ticket relacionado.
4. Criar uma branch de trabalho a partir de `develop` no repositório da aplicação,
   por exemplo `feature/123-mapa-lugares`, usando o número real da issue.
5. Implementar uma alteração que se consiga demonstrar e fazer commits com
   mensagens que descrevam o resultado.
6. Abrir pull request para `develop`, relacionar a issue e indicar como testar.
7. O colega revê e pede correções concretas quando necessário. O docente aceita
   a demonstração segundo os critérios.
8. Integrar segundo as regras do repositório e registar a conclusão do ticket.

Não fazer push ou merge direto para `main`, alterar proteções ou modificar
CODEOWNERS. Quando o código e a issue estiverem em repositórios diferentes,
usar uma ligação explícita entre ambos e confirmar manualmente o fecho da issue
central, em vez de assumir que o GitHub a fechará automaticamente.

## O que apresentar numa revisão

A descrição da entrega deve explicar o problema resolvido, o comportamento
observável e a forma de reproduzir a demonstração. Incluir os testes relevantes,
os resultados esperados e as limitações que ainda impedem um critério.

Para um algoritmo, apresentar entradas fictícias, resultado esperado e resultado
obtido. Explicar a escolha dos critérios e os casos limite sem colocar passwords,
tokens, chaves API ou endereços internos em capturas, commits ou comentários.

Para uma operação de escrita, mostrar a resposta da API e confirmar o estado
através de nova consulta. Uma mensagem de sucesso desenhada pela interface não
prova, por si só, que a operação foi confirmada no servidor.

## Base técnica comum

Todos podem reutilizar os exemplos de `HttpClient`, JSON e JWT existentes no
guia técnico. Integrar o login existente na aplicação é uma tarefa comum de
consumo da API. Criar outro serviço de contas, guardar passwords ou emitir
tokens pertence à infraestrutura e não é um trabalho atribuído a um grupo.

Os dados persistentes partilhados são consultados e alterados através da API.
A aplicação pode guardar preferências locais e, quando o seu ticket o exige,
operações pendentes de sincronização. Credenciais e tokens não acompanham esses
ficheiros nem entram no Git.

Usar REST e atualização periódica é suficiente para cumprir os tickets. SignalR
pode melhorar a atualização, mas não substitui a consulta de recuperação após
desconexão. Respeitar paginação, UTC, cêntimos inteiros, controlo de versões e
idempotência conforme o contrato de cada operação.

## Acordo para considerar uma tarefa concluída

- A aplicação executa segundo as instruções do README da equipa.
- Os critérios do ticket foram demonstrados com dados identificados.
- Os testes relevantes ou o roteiro de verificação estão registados.
- As permissões e as regras da API são respeitadas.
- O colega fez a revisão e as observações relevantes foram tratadas.
- O ticket contém ligação à entrega e ao resultado da demonstração.

Os templates em `.github/ISSUE_TEMPLATE/student_feature.yml` e
`.github/pull_request_template.md` ajudam a manter este registo consistente.
