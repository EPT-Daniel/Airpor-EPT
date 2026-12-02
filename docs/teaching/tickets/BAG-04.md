# [BAG-04] Confirmar operações de bagagem e acompanhar tapetes

**Equipa:** G4  
**Etapa:** M2 Decisão e operação  
**Prioridade:** Alta  
**Responsável e revisor:** atribuir na reunião de trabalho.

## Necessidade do utilizador

O operador precisa de confirmar receção, carregamento, descarga e entrega com consistência.

## Resultado esperado

A aplicação submete transições válidas e acompanha os tapetes de distribuição.

## Âmbito do trabalho

- Usar os estados e as transições documentados no contrato.
- Associar carregamento/descarga ao voo correto e enviar a versão atual.
- Acompanhar o estado dos tapetes e distinguir eventos RFID de confirmação humana.

## Contratos e dados disponíveis

- POST /api/v1/baggage/{id}/transition
- GET /api/v1/baggage
- GET /api/v1/baggage-belts
- PUT /api/v1/baggage-belts/{id}

Consultar o Swagger, `docs/API_REFERENCE.md` e `docs/BUSINESS_RULES.md` para
campos, paginação, estados e permissões. Os endereços acima são caminhos de API;
o docente fornece a base da instalação e as contas em privado.

## Critérios de aceitação

- [ ] Uma operação aceite aparece no estado devolvido por nova consulta.
- [ ] Um voo que não pertence à reserva e uma transição incompatível são rejeitados de forma clara.
- [ ] A descarga exige o voo carregado e não é inferida a partir de uma leitura RFID.
- [ ] Um conflito de versão solicita consulta antes de nova decisão.
- [ ] O estado de um tapete alterado pelo operador fica confirmado no servidor.

## Dependências

`BAG-03`

Os identificadores do backlog não são números de issues. Depois da publicação,
relacionar as issues reais e as entregas dos repositórios envolvidos.

## Evidências para revisão

Ciclo de estados permitido e duas tentativas inválidas preparadas com o docente.

Relacionar o pull request ou a entrega, indicar como executar a aplicação e
apresentar os resultados esperados e obtidos. O colega revê antes da demonstração.

## Limites da tarefa

O resultado pertence à aplicação cliente ou à coordenação descrita neste ticket.
A API, a base central, as contas e o simulador são fornecidos pela infraestrutura.
As escolhas de implementação e os algoritmos pertencem à equipa. Usar dados
fictícios e preservar credenciais, tokens e configurações internas fora do Git.
