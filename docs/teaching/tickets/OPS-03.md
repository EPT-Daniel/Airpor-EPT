# [OPS-03] Confirmar atribuições de porta e aeronave com controlo de concorrência

**Equipa:** G1  
**Etapa:** M2 Decisão e operação  
**Prioridade:** Alta  
**Responsável e revisor:** atribuir na reunião de trabalho.

## Necessidade do utilizador

O operador precisa de registar uma decisão sem sobrepor recursos nem substituir dados entretanto alterados.

## Resultado esperado

Uma atribuição escolhida pelo operador é submetida à API e verificada por nova consulta.

## Âmbito do trabalho

- Usar a versão lida e enviar os dois campos de atribuição, incluindo valores anuláveis quando aplicável.
- Apresentar disponibilidade, companhia e conflitos da aeronave antes da confirmação.
- Tratar limitações do servidor, incluindo aeronaves de voos com reservas ativas.

## Contratos e dados disponíveis

- PUT /api/v1/flights/{id}/assignment
- GET /api/v1/flights/{id}/details
- GET /api/v1/aircraft
- GET /api/v1/aircraft-faults
- GET /api/v1/maintenance-records

Consultar o Swagger, `docs/API_REFERENCE.md` e `docs/BUSINESS_RULES.md` para
campos, paginação, estados e permissões. Os endereços acima são caminhos de API;
o docente fornece a base da instalação e as contas em privado.

## Critérios de aceitação

- [ ] Uma atribuição compatível fica confirmada no servidor e visível após nova consulta.
- [ ] Ao mudar apenas a porta, a aplicação preserva a aeronave existente se o operador não decidiu alterá-la.
- [ ] Uma aeronave indisponível ou incompatível não é apresentada como uma confirmação bem-sucedida.
- [ ] Um 409 por conflito ou versão desatualizada solicita atualização dos dados e nova decisão.
- [ ] A aplicação não substitui silenciosamente a escolha de outro operador.
- [ ] A tentativa e o resultado da demonstração identificam os recursos envolvidos sem credenciais.

## Dependências

`OPS-02`

Os identificadores do backlog não são números de issues. Depois da publicação,
relacionar as issues reais e as entregas dos repositórios envolvidos.

## Evidências para revisão

Demonstração com duas instâncias a disputar uma porta e com aeronave indisponível.

Relacionar o pull request ou a entrega, indicar como executar a aplicação e
apresentar os resultados esperados e obtidos. O colega revê antes da demonstração.

## Limites da tarefa

O resultado pertence à aplicação cliente ou à coordenação descrita neste ticket.
A API, a base central, as contas e o simulador são fornecidos pela infraestrutura.
As escolhas de implementação e os algoritmos pertencem à equipa. Usar dados
fictícios e preservar credenciais, tokens e configurações internas fora do Git.
