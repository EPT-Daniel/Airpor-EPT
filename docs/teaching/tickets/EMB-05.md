# [EMB-05] Recuperar operações após falhas temporárias de comunicação

**Equipa:** G6  
**Etapa:** M3 Integração e entrega  
**Prioridade:** Normal  
**Responsável e revisor:** atribuir na reunião de trabalho.

## Necessidade do utilizador

O operador precisa de retomar trabalho sem duplicar check-ins ou embarques quando desconhece o resultado de um pedido.

## Resultado esperado

A aplicação distingue operações pendentes e confirmadas e reconcilia o estado com a API.

## Âmbito do trabalho

- Conservar dados da operação lógica e a mesma Idempotency-Key para repetição.
- Consultar o estado do servidor e tratar 401, 409, 429 e 503 com mensagens e tentativas limitadas.
- Se persistir pendências localmente, excluir credenciais e tokens desses ficheiros.

## Contratos e dados disponíveis

- POST /api/v1/boarding/check-in
- POST /api/v1/boarding/board
- GET /api/v1/boarding/validate/{identifier}
- GET /api/v1/boarding/flights/{id}/manifest

Consultar o Swagger, `docs/API_REFERENCE.md` e `docs/BUSINESS_RULES.md` para
campos, paginação, estados e permissões. Os endereços acima são caminhos de API;
o docente fornece a base da instalação e as contas em privado.

## Critérios de aceitação

- [ ] Uma operação sem resposta é apresentada como pendente, não como embarque confirmado.
- [ ] Uma repetição conserva a chave e o corpo da operação original.
- [ ] A reconciliação após recuperação não cria dois embarques.
- [ ] A aplicação evita ciclos de tentativas sem limite e recupera a sessão quando necessário.
- [ ] README, roteiro de falhas e revisão do colega acompanham a entrega.

## Dependências

`EMB-04`

Os identificadores do backlog não são números de issues. Depois da publicação,
relacionar as issues reais e as entregas dos repositórios envolvidos.

## Evidências para revisão

Cenários 18 e 19 configurados pelo docente, incluindo perda de resposta após confirmação.

Relacionar o pull request ou a entrega, indicar como executar a aplicação e
apresentar os resultados esperados e obtidos. O colega revê antes da demonstração.

## Limites da tarefa

O resultado pertence à aplicação cliente ou à coordenação descrita neste ticket.
A API, a base central, as contas e o simulador são fornecidos pela infraestrutura.
As escolhas de implementação e os algoritmos pertencem à equipa. Usar dados
fictícios e preservar credenciais, tokens e configurações internas fora do Git.
