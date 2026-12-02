# [MAN-02] Apresentar séries de sensores com contexto temporal

**Equipa:** G5  
**Etapa:** M2 Decisão e operação  
**Prioridade:** Normal  
**Responsável e revisor:** atribuir na reunião de trabalho.

## Necessidade do utilizador

O técnico precisa de consultar leituras sem confundir sensores, unidades e ordem de receção.

## Resultado esperado

A aplicação apresenta séries por dispositivo e sensor, com período de análise selecionável.

## Âmbito do trabalho

- Consultar dispositivos e leituras históricas com paginação e filtros de origem.
- Relacionar sensores com equipamento, unidade e timestamps.
- Apresentar ausência de dados, receções repetidas e estado offline de forma explícita.

## Contratos e dados disponíveis

- GET /api/v1/iot/devices
- GET /api/v1/iot/devices/{id}/readings
- GET /api/v1/iot/devices/{id}/latest
- GET /api/v1/iot/devices/{id}/status
- GET /api/v1/sensor-types

Consultar o Swagger, `docs/API_REFERENCE.md` e `docs/BUSINESS_RULES.md` para
campos, paginação, estados e permissões. Os endereços acima são caminhos de API;
o docente fornece a base da instalação e as contas em privado.

## Critérios de aceitação

- [ ] A vista distingue tipos de sensores e unidades sem misturar grandezas.
- [ ] O período selecionado determina as leituras consultadas e a paginação é respeitada.
- [ ] A origem e a receção são distinguíveis e as amostras usadas na análise são identificadas.
- [ ] Um dispositivo offline e uma série vazia não produzem valores inventados.
- [ ] A aplicação usa JWT para consultar; as chaves dos dispositivos ficam na infraestrutura.

## Dependências

`MAN-01`

Os identificadores do backlog não são números de issues. Depois da publicação,
relacionar as issues reais e as entregas dos repositórios envolvidos.

## Evidências para revisão

Demonstração de temperatura e outra grandeza, incluindo sensor indisponível do cenário 11.

Relacionar o pull request ou a entrega, indicar como executar a aplicação e
apresentar os resultados esperados e obtidos. O colega revê antes da demonstração.

## Limites da tarefa

O resultado pertence à aplicação cliente ou à coordenação descrita neste ticket.
A API, a base central, as contas e o simulador são fornecidos pela infraestrutura.
As escolhas de implementação e os algoritmos pertencem à equipa. Usar dados
fictícios e preservar credenciais, tokens e configurações internas fora do Git.
