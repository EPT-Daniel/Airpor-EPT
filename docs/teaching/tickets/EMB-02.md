# [EMB-02] Efetuar check-in e apresentar cartões com QR Code

**Equipa:** G6  
**Etapa:** M2 Decisão e operação  
**Prioridade:** Alta  
**Responsável e revisor:** atribuir na reunião de trabalho.

## Necessidade do utilizador

O operador precisa de validar a reserva e emitir um cartão que possa ser lido no embarque.

## Resultado esperado

A aplicação confirma check-in e gera a representação QR do identificador devolvido pela API.

## Âmbito do trabalho

- Definir e justificar a organização dos grupos de prioridade.
- Usar Idempotency-Key por operação e respeitar estado do voo e reserva.
- Codificar no QR o identificador do cartão, sem passwords ou tokens.

## Contratos e dados disponíveis

- POST /api/v1/boarding/check-in
- GET /api/v1/boarding-passes
- GET /api/v1/check-ins
- GET /api/v1/boarding/validate/{identifier}

Consultar o Swagger, `docs/API_REFERENCE.md` e `docs/BUSINESS_RULES.md` para
campos, paginação, estados e permissões. Os endereços acima são caminhos de API;
o docente fornece a base da instalação e as contas em privado.

## Critérios de aceitação

- [ ] Reserva confirmada num voo CheckIn permite uma operação válida.
- [ ] O cartão usa o identificador devolvido pelo servidor e o QR permite recuperá-lo.
- [ ] A prioridade apresentada corresponde ao critério da equipa e ao valor enviado.
- [ ] Repetir a mesma operação após timeout com a mesma chave não cria outro check-in.
- [ ] Check-in já existente, reserva inválida ou estado incompatível produzem indicação clara.

## Dependências

`EMB-01`

Os identificadores do backlog não são números de issues. Depois da publicação,
relacionar as issues reais e as entregas dos repositórios envolvidos.

## Evidências para revisão

Check-in, leitura do QR e teste de repetição idempotente.

Relacionar o pull request ou a entrega, indicar como executar a aplicação e
apresentar os resultados esperados e obtidos. O colega revê antes da demonstração.

## Limites da tarefa

O resultado pertence à aplicação cliente ou à coordenação descrita neste ticket.
A API, a base central, as contas e o simulador são fornecidos pela infraestrutura.
As escolhas de implementação e os algoritmos pertencem à equipa. Usar dados
fictícios e preservar credenciais, tokens e configurações internas fora do Git.
