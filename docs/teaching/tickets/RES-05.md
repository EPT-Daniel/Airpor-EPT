# [RES-05] Confirmar, cancelar e acompanhar reservas e listas de espera

**Equipa:** G3  
**Etapa:** M3 Integração e entrega  
**Prioridade:** Normal  
**Responsável e revisor:** atribuir na reunião de trabalho.

## Necessidade do utilizador

O agente precisa de concluir a compra e conhecer o resultado após expiração, cancelamento ou falha.

## Resultado esperado

A aplicação gere o ciclo da reserva e permite registar uma intenção na lista de espera.

## Âmbito do trabalho

- Confirmar ou cancelar com a versão atual e consultar bilhetes e segmentos.
- Tratar hold expirado e limitações após check-in.
- Consultar e registar lista de espera sem atribuir automaticamente um lugar já ocupado.

## Contratos e dados disponíveis

- POST /api/v1/bookings/{id}/confirm
- POST /api/v1/bookings/{id}/cancel
- GET /api/v1/bookings/{id}/details
- GET/POST /api/v1/waitlist

Consultar o Swagger, `docs/API_REFERENCE.md` e `docs/BUSINESS_RULES.md` para
campos, paginação, estados e permissões. Os endereços acima são caminhos de API;
o docente fornece a base da instalação e as contas em privado.

## Critérios de aceitação

- [ ] A confirmação apresenta os bilhetes emitidos pela API.
- [ ] Um cancelamento permitido liberta o lugar segundo nova consulta.
- [ ] Uma reserva expirada ou com check-in respeita a decisão do servidor.
- [ ] A lista de espera identifica passageiro e voo sem criar uma reserva paralela.
- [ ] README, testes de preço/itinerários e demonstração integrada acompanham a entrega.

## Dependências

`RES-04`

Os identificadores do backlog não são números de issues. Depois da publicação,
relacionar as issues reais e as entregas dos repositórios envolvidos.

## Evidências para revisão

Ciclo hold, confirmação, cancelamento e expiração; participação em INT-01.

Relacionar o pull request ou a entrega, indicar como executar a aplicação e
apresentar os resultados esperados e obtidos. O colega revê antes da demonstração.

## Limites da tarefa

O resultado pertence à aplicação cliente ou à coordenação descrita neste ticket.
A API, a base central, as contas e o simulador são fornecidos pela infraestrutura.
As escolhas de implementação e os algoritmos pertencem à equipa. Usar dados
fictícios e preservar credenciais, tokens e configurações internas fora do Git.
