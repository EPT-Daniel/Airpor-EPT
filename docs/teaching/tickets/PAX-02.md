# [PAX-02] Registar passageiros e pedidos de assistência

**Equipa:** G2  
**Etapa:** M2 Decisão e operação  
**Prioridade:** Normal  
**Responsável e revisor:** atribuir na reunião de trabalho.

## Necessidade do utilizador

O agente precisa de manter os dados fictícios do passageiro e os pedidos de assistência associados ao voo.

## Resultado esperado

A aplicação cria e atualiza passageiros e acompanha pedidos de assistência.

## Âmbito do trabalho

- Validar campos e apresentar erros da API sem inventar confirmação local.
- Associar o pedido ao passageiro e ao voo e permitir indicar a sua conclusão.
- Usar dados fictícios e controlo de versões nas alterações.

## Contratos e dados disponíveis

- POST /api/v1/passengers
- PUT /api/v1/passengers/{id}
- GET/POST /api/v1/assistance-requests
- PUT /api/v1/assistance-requests/{id}

Consultar o Swagger, `docs/API_REFERENCE.md` e `docs/BUSINESS_RULES.md` para
campos, paginação, estados e permissões. Os endereços acima são caminhos de API;
o docente fornece a base da instalação e as contas em privado.

## Critérios de aceitação

- [ ] Um passageiro válido pode ser criado e encontrado por nova consulta.
- [ ] Um documento repetido é apresentado como conflito e não cria uma segunda pessoa.
- [ ] Um pedido fica associado ao passageiro e voo escolhidos.
- [ ] A conclusão de assistência fica visível após atualização.
- [ ] Uma edição com versão antiga pede nova consulta e decisão do operador.

## Dependências

`PAX-01`

Os identificadores do backlog não são números de issues. Depois da publicação,
relacionar as issues reais e as entregas dos repositórios envolvidos.

## Evidências para revisão

Casos de registo válido, duplicado, assistência concluída e conflito de versão.

Relacionar o pull request ou a entrega, indicar como executar a aplicação e
apresentar os resultados esperados e obtidos. O colega revê antes da demonstração.

## Limites da tarefa

O resultado pertence à aplicação cliente ou à coordenação descrita neste ticket.
A API, a base central, as contas e o simulador são fornecidos pela infraestrutura.
As escolhas de implementação e os algoritmos pertencem à equipa. Usar dados
fictícios e preservar credenciais, tokens e configurações internas fora do Git.
