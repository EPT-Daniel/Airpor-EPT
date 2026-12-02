# [BAG-05] Relacionar bagagens com passageiros em falta e recuperar a sincronização

**Equipa:** G4  
**Etapa:** M3 Integração e entrega  
**Prioridade:** Normal  
**Responsável e revisor:** atribuir na reunião de trabalho.

## Necessidade do utilizador

O supervisor precisa de colaborar com o embarque e agir sobre bagagens de passageiros ausentes.

## Resultado esperado

A aplicação relaciona o manifesto com as bagagens e mantém um quadro recuperável após falhas.

## Âmbito do trabalho

- Consultar a lista do voo e relacionar reservas, passageiros e bagagens carregadas.
- Registar ocorrências e coordenar decisões com a equipa do embarque.
- Atualizar por REST, com eventos opcionais, sem perder a vista bruta.

## Contratos e dados disponíveis

- GET /api/v1/boarding/flights/{id}/manifest
- GET /api/v1/baggage
- GET/POST /api/v1/incidents
- Evento opcional BaggageTrackingUpdated

Consultar o Swagger, `docs/API_REFERENCE.md` e `docs/BUSINESS_RULES.md` para
campos, paginação, estados e permissões. Os endereços acima são caminhos de API;
o docente fornece a base da instalação e as contas em privado.

## Critérios de aceitação

- [ ] Cada aviso identifica passageiro em falta, reserva, bagagem e voo.
- [ ] Uma decisão de descarga usa o endpoint do departamento e não uma escrita no embarque.
- [ ] Após falha de rede, uma consulta recupera o estado confirmado.
- [ ] As aplicações de bagagens e embarque chegam aos mesmos identificadores na demonstração.
- [ ] Testes de interpretação, README e revisão acompanham a entrega.

## Dependências

`BAG-04`

Os identificadores do backlog não são números de issues. Depois da publicação,
relacionar as issues reais e as entregas dos repositórios envolvidos.

## Evidências para revisão

Cenário 15 e participação no percurso integrado de INT-01.

Relacionar o pull request ou a entrega, indicar como executar a aplicação e
apresentar os resultados esperados e obtidos. O colega revê antes da demonstração.

## Limites da tarefa

O resultado pertence à aplicação cliente ou à coordenação descrita neste ticket.
A API, a base central, as contas e o simulador são fornecidos pela infraestrutura.
As escolhas de implementação e os algoritmos pertencem à equipa. Usar dados
fictícios e preservar credenciais, tokens e configurações internas fora do Git.
