# [PAX-04] Propor distribuição por balcões e identificar ligações em risco

**Equipa:** G2  
**Etapa:** M2 Decisão e operação  
**Prioridade:** Normal  
**Responsável e revisor:** atribuir na reunião de trabalho.

## Necessidade do utilizador

O supervisor precisa de distribuir o atendimento e reconhecer passageiros que merecem intervenção antes de perder uma ligação.

## Resultado esperado

A aplicação apresenta propostas por balcão e uma lista fundamentada de ligações em risco.

## Âmbito do trabalho

- Considerar balcões abertos e a carga de atendimento observada.
- Submeter redistribuição só após decisão do operador e com versão atual.
- Relacionar segmentos consecutivos e comparar chegada e partida efetivas; documentar a margem usada.

## Contratos e dados disponíveis

- GET /api/v1/service-counters
- PUT /api/v1/queue-entries/{id}
- GET /api/v1/passengers/transit
- GET /api/v1/booking-segments
- GET /api/v1/flights

Consultar o Swagger, `docs/API_REFERENCE.md` e `docs/BUSINESS_RULES.md` para
campos, paginação, estados e permissões. Os endereços acima são caminhos de API;
o docente fornece a base da instalação e as contas em privado.

## Critérios de aceitação

- [ ] Um balcão fechado não recebe novas propostas de distribuição.
- [ ] O critério de distribuição e de desempate está documentado.
- [ ] Uma redistribuição confirmada é verificada por consulta posterior.
- [ ] A ligação em risco identifica passageiro, voos, margem disponível e limite considerado.
- [ ] Um atraso do voo de chegada pode alterar a lista de risco sem criar outra reserva.

## Dependências

`PAX-03`

Os identificadores do backlog não são números de issues. Depois da publicação,
relacionar as issues reais e as entregas dos repositórios envolvidos.

## Evidências para revisão

Casos de balcão fechado, cargas diferentes e ligação afetada por atraso; cenário 14.

Relacionar o pull request ou a entrega, indicar como executar a aplicação e
apresentar os resultados esperados e obtidos. O colega revê antes da demonstração.

## Limites da tarefa

O resultado pertence à aplicação cliente ou à coordenação descrita neste ticket.
A API, a base central, as contas e o simulador são fornecidos pela infraestrutura.
As escolhas de implementação e os algoritmos pertencem à equipa. Usar dados
fictícios e preservar credenciais, tokens e configurações internas fora do Git.
