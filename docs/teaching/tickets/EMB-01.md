# [EMB-01] Consultar reservas e preparar a lista de um voo

**Equipa:** G6  
**Etapa:** M1 Consulta e compreensão dos dados  
**Prioridade:** Alta  
**Responsável e revisor:** atribuir na reunião de trabalho.

## Necessidade do utilizador

O operador precisa de localizar reservas confirmadas e preparar o atendimento dos passageiros.

## Resultado esperado

A aplicação apresenta os passageiros e segmentos do voo, com dados necessários ao check-in.

## Âmbito do trabalho

- Consumir a API pelo exemplo comum de autenticação e respeitar paginação.
- Relacionar reserva, segmento, passageiro e voo sem usar UUIDs fixos.
- Distinguir confirmação da reserva do estado de check-in e embarque.

## Contratos e dados disponíveis

- GET /api/v1/bookings
- GET /api/v1/bookings/{id}/details
- GET /api/v1/boarding/flights/{id}/manifest
- GET /api/v1/flights

Consultar o Swagger, `docs/API_REFERENCE.md` e `docs/BUSINESS_RULES.md` para
campos, paginação, estados e permissões. Os endereços acima são caminhos de API;
o docente fornece a base da instalação e as contas em privado.

## Critérios de aceitação

- [ ] O operador seleciona um voo e localiza uma reserva ou passageiro.
- [ ] São apresentados os identificadores e estados necessários à operação seguinte.
- [ ] Reserva cancelada, lista vazia e falha de rede são distinguíveis.
- [ ] A aplicação utiliza a informação confirmada da API, sem criar um segundo cadastro central.

## Dependências

`BASE-01`

Os identificadores do backlog não são números de issues. Depois da publicação,
relacionar as issues reais e as entregas dos repositórios envolvidos.

## Evidências para revisão

Consulta de voo, reserva confirmada e reserva indisponível para operação.

Relacionar o pull request ou a entrega, indicar como executar a aplicação e
apresentar os resultados esperados e obtidos. O colega revê antes da demonstração.

## Limites da tarefa

O resultado pertence à aplicação cliente ou à coordenação descrita neste ticket.
A API, a base central, as contas e o simulador são fornecidos pela infraestrutura.
As escolhas de implementação e os algoritmos pertencem à equipa. Usar dados
fictícios e preservar credenciais, tokens e configurações internas fora do Git.
