# [RES-01] Pesquisar voos e apresentar opções de viagem diretas

**Equipa:** G3  
**Etapa:** M1 Consulta e compreensão dos dados  
**Prioridade:** Alta  
**Responsável e revisor:** atribuir na reunião de trabalho.

## Necessidade do utilizador

O agente de reservas precisa de encontrar voos disponíveis para uma origem, destino e data.

## Resultado esperado

A aplicação consulta voos e apresenta opções diretas com horário, duração e preço de referência.

## Âmbito do trabalho

- Configurar a ligação e utilizar o login existente pelo exemplo comum.
- Obter todas as páginas necessárias e relacionar aeroportos e companhias.
- Distinguir data/hora de apresentação, UTC e valores em cêntimos.

## Contratos e dados disponíveis

- GET /api/v1/flights
- GET /api/v1/airports
- GET /api/v1/airlines
- GET /api/v1/fares

Consultar o Swagger, `docs/API_REFERENCE.md` e `docs/BUSINESS_RULES.md` para
campos, paginação, estados e permissões. Os endereços acima são caminhos de API;
o docente fornece a base da instalação e as contas em privado.

## Critérios de aceitação

- [ ] O agente seleciona origem, destino e data com dados da API.
- [ ] A lista apresenta voos compatíveis e distingue ausência de opções de erro de rede.
- [ ] Voos cancelados ou já encerrados não são apresentados como reserváveis.
- [ ] Preços e duração são apresentados com unidades e conversões corretas.

## Dependências

`BASE-01`

Os identificadores do backlog não são números de issues. Depois da publicação,
relacionar as issues reais e as entregas dos repositórios envolvidos.

## Evidências para revisão

Pesquisa com resultados, sem resultados e com várias páginas.

Relacionar o pull request ou a entrega, indicar como executar a aplicação e
apresentar os resultados esperados e obtidos. O colega revê antes da demonstração.

## Limites da tarefa

O resultado pertence à aplicação cliente ou à coordenação descrita neste ticket.
A API, a base central, as contas e o simulador são fornecidos pela infraestrutura.
As escolhas de implementação e os algoritmos pertencem à equipa. Usar dados
fictícios e preservar credenciais, tokens e configurações internas fora do Git.
