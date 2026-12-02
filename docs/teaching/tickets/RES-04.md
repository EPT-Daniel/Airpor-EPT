# [RES-04] Calcular a proposta de preço e criar reserva temporária

**Equipa:** G3  
**Etapa:** M2 Decisão e operação  
**Prioridade:** Alta  
**Responsável e revisor:** atribuir na reunião de trabalho.

## Necessidade do utilizador

O agente precisa de apresentar o custo completo e assegurar o lugar enquanto o passageiro decide.

## Resultado esperado

A aplicação apresenta uma proposta e cria um hold transacional com prazo de expiração.

## Âmbito do trabalho

- Calcular por segmento a tarifa da cabina ou base aplicável, o suplemento do lugar e serviços escolhidos.
- Enviar expectedTotalCents e uma Idempotency-Key por operação lógica.
- Guardar o identificador da operação para repetição após timeout; permitir a validação final da API.

## Contratos e dados disponíveis

- GET /api/v1/fares
- GET /api/v1/ancillary-services
- POST /api/v1/bookings
- GET /api/v1/bookings/{id}/details

Consultar o Swagger, `docs/API_REFERENCE.md` e `docs/BUSINESS_RULES.md` para
campos, paginação, estados e permissões. Os endereços acima são caminhos de API;
o docente fornece a base da instalação e as contas em privado.

## Critérios de aceitação

- [ ] O passageiro vê os componentes do preço antes da submissão.
- [ ] Uma proposta fictícia de 7000 cêntimos de tarifa, 2500 de suplemento e 2000 de serviço totaliza 11500.
- [ ] Um hold confirmado apresenta ID, estado e expiração recebidos do servidor.
- [ ] Dois clientes que tentam o mesmo lugar com chaves distintas tratam o 201 e o 409 sem duplicar a reserva.
- [ ] Um preço rejeitado ou timeout não produz uma confirmação falsa.

## Dependências

`RES-02`, `RES-03`

Os identificadores do backlog não são números de issues. Depois da publicação,
relacionar as issues reais e as entregas dos repositórios envolvidos.

## Evidências para revisão

Demonstração de preço divergente, reserva temporária e cenário 16 de concorrência.

Relacionar o pull request ou a entrega, indicar como executar a aplicação e
apresentar os resultados esperados e obtidos. O colega revê antes da demonstração.

## Limites da tarefa

O resultado pertence à aplicação cliente ou à coordenação descrita neste ticket.
A API, a base central, as contas e o simulador são fornecidos pela infraestrutura.
As escolhas de implementação e os algoritmos pertencem à equipa. Usar dados
fictícios e preservar credenciais, tokens e configurações internas fora do Git.
