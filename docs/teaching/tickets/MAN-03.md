# [MAN-03] Calcular médias, tendências e indicadores de anomalia

**Equipa:** G5  
**Etapa:** M2 Decisão e operação  
**Prioridade:** Alta  
**Responsável e revisor:** atribuir na reunião de trabalho.

## Necessidade do utilizador

O técnico precisa de distinguir variação normal, pico isolado e evolução progressiva.

## Resultado esperado

A aplicação calcula indicadores e explica as amostras e parâmetros usados.

## Âmbito do trabalho

- Desenvolver médias móveis e análise de tendências na aplicação.
- Definir janela, limites educativos, tratamento de duplicados e mínimo de dados.
- Manter o histórico bruto disponível e identificar resultados insuficientes ou incertos.

## Contratos e dados disponíveis

- GET /api/v1/iot/devices/{id}/readings
- GET /api/v1/iot/events
- GET /api/v1/sensor-types

Consultar o Swagger, `docs/API_REFERENCE.md` e `docs/BUSINESS_RULES.md` para
campos, paginação, estados e permissões. Os endereços acima são caminhos de API;
o docente fornece a base da instalação e as contas em privado.

## Critérios de aceitação

- [ ] Uma série fictícia pequena tem resultados de média esperados e calculados registados.
- [ ] Pico isolado e aumento progressivo produzem indicadores explicáveis e distintos.
- [ ] A janela e os limites aparecem com o resultado e podem ser configurados.
- [ ] Poucas amostras, lacunas e duplicados têm tratamento documentado.
- [ ] A interface indica que os limites são apenas de simulação educativa.

## Dependências

`MAN-02`

Os identificadores do backlog não são números de issues. Depois da publicação,
relacionar as issues reais e as entregas dos repositórios envolvidos.

## Evidências para revisão

Testes do algoritmo e demonstração dos cenários 12 e 13.

Relacionar o pull request ou a entrega, indicar como executar a aplicação e
apresentar os resultados esperados e obtidos. O colega revê antes da demonstração.

## Limites da tarefa

O resultado pertence à aplicação cliente ou à coordenação descrita neste ticket.
A API, a base central, as contas e o simulador são fornecidos pela infraestrutura.
As escolhas de implementação e os algoritmos pertencem à equipa. Usar dados
fictícios e preservar credenciais, tokens e configurações internas fora do Git.
