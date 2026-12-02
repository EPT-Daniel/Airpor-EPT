# [EMB-03] Ler cartões e confirmar embarques sem reutilização

**Equipa:** G6  
**Etapa:** M2 Decisão e operação  
**Prioridade:** Alta  
**Responsável e revisor:** atribuir na reunião de trabalho.

## Necessidade do utilizador

O agente precisa de confirmar que o cartão pertence ao voo e ainda pode ser utilizado.

## Resultado esperado

A aplicação interpreta o QR e regista um único embarque confirmado por cartão.

## Âmbito do trabalho

- Separar leitura do identificador, consulta de validação e confirmação de embarque.
- Confirmar apenas em voo Boarding e tratar a decisão final do servidor.
- Permitir introdução manual do identificador como alternativa de teste ao leitor.

## Contratos e dados disponíveis

- GET /api/v1/boarding/validate/{identifier}
- POST /api/v1/boarding/board

Consultar o Swagger, `docs/API_REFERENCE.md` e `docs/BUSINESS_RULES.md` para
campos, paginação, estados e permissões. Os endereços acima são caminhos de API;
o docente fornece a base da instalação e as contas em privado.

## Critérios de aceitação

- [ ] Um cartão do voo correto é confirmado e aparece como utilizado.
- [ ] Um cartão de outro voo, desconhecido ou já utilizado é identificado.
- [ ] Uma nova tentativa com chave distinta para cartão já usado recebe tratamento de conflito.
- [ ] A interface distingue leitura efetuada de embarque efetivamente confirmado.
- [ ] A ordem de atendimento respeita os grupos de prioridade e o desempate definidos pela equipa.

## Dependências

`EMB-02`

Os identificadores do backlog não são números de issues. Depois da publicação,
relacionar as issues reais e as entregas dos repositórios envolvidos.

## Evidências para revisão

Casos de cartão válido, errado e duplicado; cenário 17 do docente.

Relacionar o pull request ou a entrega, indicar como executar a aplicação e
apresentar os resultados esperados e obtidos. O colega revê antes da demonstração.

## Limites da tarefa

O resultado pertence à aplicação cliente ou à coordenação descrita neste ticket.
A API, a base central, as contas e o simulador são fornecidos pela infraestrutura.
As escolhas de implementação e os algoritmos pertencem à equipa. Usar dados
fictícios e preservar credenciais, tokens e configurações internas fora do Git.
