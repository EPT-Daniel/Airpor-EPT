# [PAX-03] Organizar prioridades e estimar tempos de espera

**Equipa:** G2  
**Etapa:** M2 Decisão e operação  
**Prioridade:** Alta  
**Responsável e revisor:** atribuir na reunião de trabalho.

## Necessidade do utilizador

O supervisor precisa de perceber a ordem de atendimento e a espera provável de cada passageiro.

## Resultado esperado

A aplicação calcula uma ordem justificável e estimativas identificadas como valores calculados.

## Âmbito do trabalho

- Usar entradas da fila, prioridade, instante de entrada e atendimento concluído.
- Explicar prioridade e desempate; usar antiguidade quando a prioridade é igual.
- Definir uma estratégia documentada quando não existem tempos históricos suficientes.

## Contratos e dados disponíveis

- GET /api/v1/queue-entries
- GET /api/v1/service-counters
- GET /api/v1/passengers

Consultar o Swagger, `docs/API_REFERENCE.md` e `docs/BUSINESS_RULES.md` para
campos, paginação, estados e permissões. Os endereços acima são caminhos de API;
o docente fornece a base da instalação e as contas em privado.

## Critérios de aceitação

- [ ] Passageiros com igual prioridade respeitam a antiguidade segundo o critério definido.
- [ ] A interface explica o motivo de uma posição prioritária.
- [ ] A estimativa usa dados ou um parâmetro de simulação identificado e apresenta a unidade.
- [ ] Fila vazia, um único passageiro e falta de histórico têm resultados definidos.
- [ ] Os testes mostram entradas, ordem esperada e ordem obtida sem depender da rede.

## Dependências

`PAX-02`

Os identificadores do backlog não são números de issues. Depois da publicação,
relacionar as issues reais e as entregas dos repositórios envolvidos.

## Evidências para revisão

Testes do algoritmo e demonstração com o cenário 6 do docente.

Relacionar o pull request ou a entrega, indicar como executar a aplicação e
apresentar os resultados esperados e obtidos. O colega revê antes da demonstração.

## Limites da tarefa

O resultado pertence à aplicação cliente ou à coordenação descrita neste ticket.
A API, a base central, as contas e o simulador são fornecidos pela infraestrutura.
As escolhas de implementação e os algoritmos pertencem à equipa. Usar dados
fictícios e preservar credenciais, tokens e configurações internas fora do Git.
