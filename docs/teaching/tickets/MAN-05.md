# [MAN-05] Planear intervenções e apresentar prioridades justificadas

**Equipa:** G5  
**Etapa:** M3 Integração e entrega  
**Prioridade:** Normal  
**Responsável e revisor:** atribuir na reunião de trabalho.

## Necessidade do utilizador

O responsável precisa de organizar o trabalho técnico e justificar a ordem de intervenção.

## Resultado esperado

A aplicação apresenta prioridades calculadas e regista intervenções e tarefas decididas pelo operador.

## Âmbito do trabalho

- Definir um critério educativo de prioridade com informação disponível e desempate documentado.
- Associar tarefas e plano à aeronave e acompanhar a conclusão.
- Respeitar conflitos com voos atribuídos e recuperar dados depois de falhas.

## Contratos e dados disponíveis

- GET/POST /api/v1/maintenance-records
- PUT /api/v1/maintenance-records/{id}
- GET/POST /api/v1/maintenance-tasks
- PUT /api/v1/maintenance-tasks/{id}
- GET /api/v1/flights

Consultar o Swagger, `docs/API_REFERENCE.md` e `docs/BUSINESS_RULES.md` para
campos, paginação, estados e permissões. Os endereços acima são caminhos de API;
o docente fornece a base da instalação e as contas em privado.

## Critérios de aceitação

- [ ] A prioridade é acompanhada dos fatores e limites usados no cálculo.
- [ ] Uma intervenção com tarefas fica confirmada e consultável.
- [ ] Planeamento incompatível com voos atribuídos é tratado como rejeição e exige coordenação.
- [ ] A conclusão e as condições de disponibilidade são apresentadas separadamente.
- [ ] A entrega inclui testes, README e demonstração com operações.

## Dependências

`MAN-04`

Os identificadores do backlog não são números de issues. Depois da publicação,
relacionar as issues reais e as entregas dos repositórios envolvidos.

## Evidências para revisão

Casos de prioridade e participação na perturbação de INT-02.

Relacionar o pull request ou a entrega, indicar como executar a aplicação e
apresentar os resultados esperados e obtidos. O colega revê antes da demonstração.

## Limites da tarefa

O resultado pertence à aplicação cliente ou à coordenação descrita neste ticket.
A API, a base central, as contas e o simulador são fornecidos pela infraestrutura.
As escolhas de implementação e os algoritmos pertencem à equipa. Usar dados
fictícios e preservar credenciais, tokens e configurações internas fora do Git.
