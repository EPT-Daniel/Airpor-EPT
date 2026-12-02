# [BAG-02] Interpretar RFID duplicado e fora de ordem

**Equipa:** G4  
**Etapa:** M2 Decisão e operação  
**Prioridade:** Alta  
**Responsável e revisor:** atribuir na reunião de trabalho.

## Necessidade do utilizador

O operador precisa de consultar os eventos originais e compreender a sequência provável de passagem.

## Resultado esperado

A aplicação distingue receção e origem e apresenta uma vista interpretada sem apagar o histórico bruto.

## Âmbito do trabalho

- Relacionar tracking e receções IoT pelos identificadores disponíveis.
- Para eventos IoT, identificar duplicação por DeviceId e EventId externo, não pelo ID único da receção.
- Tratar eventos manuais sem identificador IoT sem presumir que timestamps iguais são duplicados.

## Contratos e dados disponíveis

- GET /api/v1/baggage-tracking
- GET /api/v1/iot/events
- GET /api/v1/baggage-locations

Consultar o Swagger, `docs/API_REFERENCE.md` e `docs/BUSINESS_RULES.md` para
campos, paginação, estados e permissões. Os endereços acima são caminhos de API;
o docente fornece a base da instalação e as contas em privado.

## Critérios de aceitação

- [ ] A interface distingue SourceTimestamp de CreatedAt.
- [ ] Uma receção duplicada continua visível no histórico bruto e é identificada na análise.
- [ ] Um evento recebido tarde é colocado segundo o critério temporal explicado pela equipa.
- [ ] O algoritmo não conclui que a última mensagem recebida representa sempre a posição atual.
- [ ] Existem testes com duplicados, eventos atrasados, fora de ordem e sem referência IoT.

## Dependências

`BAG-01`

Os identificadores do backlog não são números de issues. Depois da publicação,
relacionar as issues reais e as entregas dos repositórios envolvidos.

## Evidências para revisão

Comparação das vistas bruta e interpretada e cenários 9 e 10 do docente.

Relacionar o pull request ou a entrega, indicar como executar a aplicação e
apresentar os resultados esperados e obtidos. O colega revê antes da demonstração.

## Limites da tarefa

O resultado pertence à aplicação cliente ou à coordenação descrita neste ticket.
A API, a base central, as contas e o simulador são fornecidos pela infraestrutura.
As escolhas de implementação e os algoritmos pertencem à equipa. Usar dados
fictícios e preservar credenciais, tokens e configurações internas fora do Git.
