# [MAN-04] Registar alertas, avarias e decisões de disponibilidade

**Equipa:** G5  
**Etapa:** M2 Decisão e operação  
**Prioridade:** Alta  
**Responsável e revisor:** atribuir na reunião de trabalho.

## Necessidade do utilizador

O responsável precisa de transformar uma análise numa ocorrência operacional confirmada quando decide intervir.

## Resultado esperado

A aplicação permite registar alertas e avarias e gerir a disponibilidade conforme as regras.

## Âmbito do trabalho

- Apresentar a análise como proposta e pedir decisão do operador para escritas operacionais.
- Registar severidade educativa, mensagem e equipamento associado.
- Respeitar versões e as condições exigidas para voltar a disponibilizar uma aeronave.

## Contratos e dados disponíveis

- POST /api/v1/iot/alerts
- PUT /api/v1/iot/alerts/{id}
- POST /api/v1/aircraft-faults
- PUT /api/v1/aircraft-faults/{id}
- PUT /api/v1/aircraft/{id}/availability?available=...&version=...

Consultar o Swagger, `docs/API_REFERENCE.md` e `docs/BUSINESS_RULES.md` para
campos, paginação, estados e permissões. Os endereços acima são caminhos de API;
o docente fornece a base da instalação e as contas em privado.

## Critérios de aceitação

- [ ] Um alerta confirmado pode ser consultado e apresenta a sua justificação.
- [ ] Uma avaria criada torna visível a indisponibilidade confirmada pela API.
- [ ] A aplicação não afirma que pode repor disponibilidade enquanto existem impedimentos do servidor.
- [ ] Uma observação de sensor não altera silenciosamente o estado da aeronave.
- [ ] Uma conta de manutenção não atribui portas ou aeronaves a voos.

## Dependências

`MAN-03`

Os identificadores do backlog não são números de issues. Depois da publicação,
relacionar as issues reais e as entregas dos repositórios envolvidos.

## Evidências para revisão

Demonstração de alerta, avaria e coordenação com operações no cenário 4.

Relacionar o pull request ou a entrega, indicar como executar a aplicação e
apresentar os resultados esperados e obtidos. O colega revê antes da demonstração.

## Limites da tarefa

O resultado pertence à aplicação cliente ou à coordenação descrita neste ticket.
A API, a base central, as contas e o simulador são fornecidos pela infraestrutura.
As escolhas de implementação e os algoritmos pertencem à equipa. Usar dados
fictícios e preservar credenciais, tokens e configurações internas fora do Git.
