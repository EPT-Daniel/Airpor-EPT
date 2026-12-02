# Aula de arranque do projeto Airport EPT

## Objetivo da aula

Conduzir uma reunião de arranque de projeto em que os alunos compreendem o
pedido do cliente, assumem a responsabilidade por uma aplicação e saem com uma
primeira tarefa de trabalho definida. O docente representa o responsável pelo
produto; os pares de alunos representam as equipas de desenvolvimento.

No final dos 50 minutos, cada equipa deve conseguir explicar quem vai utilizar
a sua aplicação, que problema resolve, que parte já é fornecida pela empresa,
qual é a primeira entrega e como vai demonstrar que essa entrega funciona.

## Preparação do docente

Disponibilizar o [briefing](BRIEFING_EMPRESA.md), o [guia técnico](../STUDENT_GUIDE.md)
e o [backlog](BACKLOG.md). Preparar a lista privada de contas e o endereço real
da instalação. Os documentos públicos usam o endereço fornecido pelo docente,
sem credenciais nem endereços internos fixos.

Antes da aula, verificar acesso ao Swagger a partir de um computador da sala,
login de uma conta de aluno e consulta de voos. Confirmar que há voos futuros
com lugares livres e dados adequados à demonstração. O seed usa datas relativas
ao momento em que foi gerado; uma instalação antiga pode precisar de novos
dados de teste. Qualquer preparação ou reposição deve ser planeada pelo docente
sem apagar trabalho em curso durante a aula.

Ter um plano alternativo com capturas sem segredos ou exemplos fictícios caso
a rede falhe. A aula deve conseguir explicar o projeto sem depender de todos os
alunos conseguirem autenticar-se ao mesmo tempo.

## Sequência dos 50 minutos

| Minutos | Ação do docente | Ação dos alunos | Resultado esperado |
|---|---|---|---|
| 0–5 | Apresentar o pedido da direção e o funcionamento da reunião. | Escutar o problema e identificar quem é o cliente. | Todos reconhecem o objetivo comum. |
| 5–12 | Mostrar um problema transversal: uma avaria afeta voos, passageiros e embarque. | Identificar decisões e departamentos envolvidos. | Perceção de que as aplicações têm de cooperar. |
| 12–20 | Apresentar a plataforma e demonstrar uma consulta na API. | Distinguir dados fornecidos, regras do servidor e lógica a desenvolver. | Fronteiras de responsabilidade compreendidas. |
| 20–30 | Apresentar as seis missões e distribuir as equipas. | Ler a missão atribuída e formular perguntas funcionais. | Um departamento e um utilizador principal por equipa. |
| 30–40 | Explicar como uma necessidade se transforma num ticket e circular pelas equipas. | Preencher o cartão de saída da reunião. | Primeira entrega e dependência identificadas. |
| 40–47 | Dar um minuto a cada equipa e reservar um minuto para ajustes. | Apresentar problema, primeira entrega e dependência. | Compromissos compreendidos pela turma. |
| 47–50 | Explicar o próximo passo no GitHub e verificar compreensão. | Responder às perguntas finais e consultar o primeiro ticket. | Cada equipa sabe o que fazer a seguir. |

## Abertura da reunião

Proposta de intervenção oral:

> A direção do aeroporto contratou as vossas equipas para desenvolver aplicações
> que apoiem seis departamentos. A plataforma central já está disponível.
> Precisamos de ferramentas que ajudem os operadores a consultar a situação,
> decidir o que fazer e registar as suas operações. Hoje vamos acordar a missão
> de cada equipa e a primeira entrega que será demonstrada.

Apresentar a simulação como um contexto de trabalho. Os alunos devem ouvir um
pedido de produto e fazer perguntas sobre o utilizador, os dados e o resultado
esperado. A implementação detalhada será organizada nos tickets.

## Situação para discussão entre os minutos 5 e 12

Apresentar esta situação fictícia:

> Uma aeronave fica indisponível antes da partida. O voo pode atrasar-se.
> Existem passageiros com ligações, pessoas nas filas, lugares reservados e
> bagagens já encaminhadas. Os operadores precisam de decidir o que fazer.

Perguntar quem precisa dessa informação, que decisões cada departamento toma
e que dados devem permanecer coerentes. Recolher duas ou três respostas e
associá-las às missões do briefing. Não pedir que resolvam já os algoritmos.

## Demonstração da plataforma entre os minutos 12 e 20

Mostrar o Swagger e explicar que documenta a API. Executar o login com uma conta
de demonstração sem projetar a palavra-passe. Colocar o token na autorização
sem o guardar num documento público e consultar uma página de voos.

Mostrar que a resposta contém dados estruturados e que uma aplicação pode
transformá-los numa lista, num mapa ou num indicador. Distinguir três operações:
a API fornece voos e portas; a aplicação calcula uma proposta; a API valida e
guarda a decisão submetida pelo operador.

Explicação oral da autenticação:

> O servidor já sabe verificar contas e dar acesso a cada departamento. A vossa
> aplicação utiliza esse serviço seguindo o exemplo comum. Aqui no Swagger
> estou a executar os pedidos manualmente para vermos o funcionamento; na
> aplicação, o código fará esses pedidos. Nenhuma equipa vai construir outro
> servidor de autenticação.

Se for útil, mostrar uma resposta 403 obtida por uma tentativa de escrita num
departamento diferente, sem alterar dados. Reservar a explicação detalhada de
JSON, headers e JWT para o guia e para uma aula técnica posterior.

## Transformar uma necessidade num ticket

Usar este exemplo na explicação dos minutos 30 a 40:

**Necessidade apresentada na reunião:** o responsável pelas operações precisa
de perceber quando dois voos disputam a mesma porta.

**Ticket de trabalho:** apresentar conflitos temporais na ocupação das portas.
O resultado deve identificar os voos, a porta e o intervalo em conflito; deve
também distinguir dois intervalos que apenas se tocam de dois intervalos que
se sobrepõem. A equipa apresenta exemplos e explica o seu critério.

Mostrar que o ticket permite verificar o resultado sem fornecer o código ou o
algoritmo. A implementação pertence à equipa. O corpo completo de `OPS-02`
contém os contratos e os critérios técnicos quando chegar a sua vez no backlog.

## Cartão de saída da reunião

Cada equipa regista estas respostas num comentário do primeiro ticket ou num
ficheiro de notas do seu repositório:

1. Qual é o nosso departamento e quem usa a nossa aplicação?
2. Que decisão ou operação queremos melhorar?
3. Qual é a primeira funcionalidade que conseguimos demonstrar?
4. Que dados precisamos de consultar na plataforma?
5. De que outro departamento dependemos e para quê?
6. Quem assume a primeira tarefa e quem a vai rever?

As respostas devem ser breves e específicas. Exemplo aceitável: «O operador de
reservas precisa de consultar voos por origem, destino e data; vamos demonstrar
uma lista obtida da API e dependemos das operações para ter voos publicados.»
Evitar respostas como «fazer a aplicação» ou «tratar da base de dados», que não
definem uma entrega nem respeitam a responsabilidade atribuída.

## Verificação final de compreensão

Pedir respostas curtas, distribuídas pela turma:

| Pergunta | Compreensão esperada |
|---|---|
| Quem guarda a informação partilhada? | A plataforma central através da API. |
| Quem calcula a proposta de uma porta ou de uma viagem? | A aplicação da equipa responsável. |
| Quem constrói o sistema de autenticação? | A infraestrutura já o fornece; as aplicações utilizam o login existente. |
| Um grupo pode escrever diretamente nos dados de outro departamento? | Consulta os dados autorizados e coordena as operações com a equipa responsável. |
| Como sabemos que um ticket está concluído? | Há uma demonstração e evidências que cumprem os critérios de aceitação. |

## Próxima sessão de trabalho

Cada equipa inicia o seu ticket `01`, usando os exemplos de consumo existentes.
Antes de desenvolver o algoritmo principal, deve conseguir executar a sua
aplicação, configurar o endereço da API e apresentar dados reais de teste.
O docente confirma calendário e critérios de avaliação com a turma; este guião
não estabelece percentagens de classificação ou prazos não acordados.
