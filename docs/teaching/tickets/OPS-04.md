# [OPS-04] Gerir atrasos, cancelamentos e histórico do voo

**Equipa:** G1  
**Etapa:** M2 Decisão e operação  
**Prioridade:** Normal  
**Responsável e revisor:** atribuir na reunião de trabalho.

## Necessidade do utilizador

O operador precisa de comunicar alterações do voo e perceber as consequências nos horários.

## Resultado esperado

A aplicação permite transições autorizadas e apresenta o histórico atualizado com motivo.

## Âmbito do trabalho

- Apresentar ações coerentes com o estado do voo e exigir o motivo da alteração.
- Mostrar os horários devolvidos pela API sem aplicar novamente o atraso aos valores já atualizados.
- Consultar informação meteorológica bruta como apoio à decisão, identificando origem e data.

## Contratos e dados disponíveis

- POST /api/v1/flights/{id}/transition
- GET /api/v1/flights/{id}/details
- GET /api/v1/weather

Consultar o Swagger, `docs/API_REFERENCE.md` e `docs/BUSINESS_RULES.md` para
campos, paginação, estados e permissões. Os endereços acima são caminhos de API;
o docente fornece a base da instalação e as contas em privado.

## Critérios de aceitação

- [ ] Um atraso válido altera o estado e os horários apresentados conforme a resposta confirmada.
- [ ] Um cancelamento e o respetivo motivo aparecem no histórico.
- [ ] Uma transição inválida ou um atraso que cria conflito é apresentado como rejeitado.
- [ ] A interface distingue uma leitura meteorológica recente de informação antiga.
- [ ] A equipa informa as equipas dependentes de como consultar a alteração na API.

## Dependências

`OPS-03`

Os identificadores do backlog não são números de issues. Depois da publicação,
relacionar as issues reais e as entregas dos repositórios envolvidos.

## Evidências para revisão

Roteiro com atraso, transição inválida e cancelamento num voo de teste preparado pelo docente.

Relacionar o pull request ou a entrega, indicar como executar a aplicação e
apresentar os resultados esperados e obtidos. O colega revê antes da demonstração.

## Limites da tarefa

O resultado pertence à aplicação cliente ou à coordenação descrita neste ticket.
A API, a base central, as contas e o simulador são fornecidos pela infraestrutura.
As escolhas de implementação e os algoritmos pertencem à equipa. Usar dados
fictícios e preservar credenciais, tokens e configurações internas fora do Git.
