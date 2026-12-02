# [OPS-02] Identificar conflitos e propor portas compatíveis

**Equipa:** G1  
**Etapa:** M2 Decisão e operação  
**Prioridade:** Alta  
**Responsável e revisor:** atribuir na reunião de trabalho.

## Necessidade do utilizador

O operador precisa de perceber quais os voos que disputam o mesmo recurso e que alternativas pode avaliar.

## Resultado esperado

A aplicação identifica sobreposições e apresenta propostas justificadas, antes de alterar dados.

## Âmbito do trabalho

- Calcular conflitos a partir de intervalos de ocupação e do estado dos voos.
- Considerar aeroporto de origem, terminal, porta ativa e capacidade.
- Documentar o critério de escolha e de desempate sem assumir que existe sempre uma solução.

## Contratos e dados disponíveis

- GET /api/v1/gate-occupancy
- GET /api/v1/flights
- GET /api/v1/gates
- GET /api/v1/terminals
- GET /api/v1/aircraft-models

Consultar o Swagger, `docs/API_REFERENCE.md` e `docs/BUSINESS_RULES.md` para
campos, paginação, estados e permissões. Os endereços acima são caminhos de API;
o docente fornece a base da instalação e as contas em privado.

## Critérios de aceitação

- [ ] O conflito identifica a porta, os dois voos e o intervalo relevante.
- [ ] Intervalos 09:00–10:00 e 10:00–11:00 não são classificados como sobreposição.
- [ ] Intervalos 09:00–10:00 e 09:59–11:00 na mesma porta são classificados como conflito.
- [ ] Uma porta desativada, de outro aeroporto ou sem capacidade não aparece como proposta válida.
- [ ] A aplicação explica o critério da proposta e indica quando não encontra alternativa.

## Dependências

`OPS-01`

Os identificadores do backlog não são números de issues. Depois da publicação,
relacionar as issues reais e as entregas dos repositórios envolvidos.

## Evidências para revisão

Casos de teste do algoritmo e demonstração dos voos preparados pelo cenário 3 do docente.

Relacionar o pull request ou a entrega, indicar como executar a aplicação e
apresentar os resultados esperados e obtidos. O colega revê antes da demonstração.

## Limites da tarefa

O resultado pertence à aplicação cliente ou à coordenação descrita neste ticket.
A API, a base central, as contas e o simulador são fornecidos pela infraestrutura.
As escolhas de implementação e os algoritmos pertencem à equipa. Usar dados
fictícios e preservar credenciais, tokens e configurações internas fora do Git.
