# [EMB-04] Comparar listas e identificar ausentes com bagagem carregada

**Equipa:** G6  
**Etapa:** M2 Decisão e operação  
**Prioridade:** Normal  
**Responsável e revisor:** atribuir na reunião de trabalho.

## Necessidade do utilizador

O supervisor precisa de conhecer os passageiros em falta e as consequências para a operação das bagagens.

## Resultado esperado

A aplicação apresenta listas e contadores coerentes, com ocorrências fundamentadas.

## Âmbito do trabalho

- Comparar passageiros esperados e embarques confirmados por identificadores.
- Relacionar bagagens com reserva e passageiro e distinguir estado Loaded.
- Registar ocorrências do embarque e coordenar ações de bagagem com a equipa responsável.

## Contratos e dados disponíveis

- GET /api/v1/boarding/flights/{id}/manifest
- GET /api/v1/baggage
- GET /api/v1/bookings/{id}/details
- POST /api/v1/incidents

Consultar o Swagger, `docs/API_REFERENCE.md` e `docs/BUSINESS_RULES.md` para
campos, paginação, estados e permissões. Os endereços acima são caminhos de API;
o docente fornece a base da instalação e as contas em privado.

## Critérios de aceitação

- [ ] As listas de esperados, embarcados e ausentes permitem explicar os contadores apresentados.
- [ ] Um embarque novo reduz a lista de ausentes após consulta.
- [ ] O aviso identifica a bagagem carregada de um passageiro ausente e o respetivo voo.
- [ ] A aplicação de embarque não tenta executar uma descarga com permissões de outro departamento.
- [ ] Os testes incluem nenhum embarcado, todos embarcados e passageiro ausente com bagagem.

## Dependências

`EMB-03`

Os identificadores do backlog não são números de issues. Depois da publicação,
relacionar as issues reais e as entregas dos repositórios envolvidos.

## Evidências para revisão

Testes de comparação e demonstração conjunta com bagagens no cenário 15.

Relacionar o pull request ou a entrega, indicar como executar a aplicação e
apresentar os resultados esperados e obtidos. O colega revê antes da demonstração.

## Limites da tarefa

O resultado pertence à aplicação cliente ou à coordenação descrita neste ticket.
A API, a base central, as contas e o simulador são fornecidos pela infraestrutura.
As escolhas de implementação e os algoritmos pertencem à equipa. Usar dados
fictícios e preservar credenciais, tokens e configurações internas fora do Git.
