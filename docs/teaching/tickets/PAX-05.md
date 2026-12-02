# [PAX-05] Acompanhar ocupação, ocorrências e recuperação do atendimento

**Equipa:** G2  
**Etapa:** M3 Integração e entrega  
**Prioridade:** Normal  
**Responsável e revisor:** atribuir na reunião de trabalho.

## Necessidade do utilizador

O supervisor precisa de acompanhar pressão no terminal e registar situações que exigem intervenção.

## Resultado esperado

Um painel de atendimento reúne filas, indicadores de ocupação e ocorrências do departamento.

## Âmbito do trabalho

- Distinguir número de pessoas em fila, capacidade e leituras brutas dos contadores.
- Mostrar data e qualidade dos dados; não apresentar uma leitura antiga como ocupação exata atual.
- Registar ocorrências e recuperar a vista após falhas temporárias.

## Contratos e dados disponíveis

- GET /api/v1/terminal-occupancy
- GET /api/v1/terminals
- GET/POST /api/v1/incidents
- PUT /api/v1/incidents/{id}

Consultar o Swagger, `docs/API_REFERENCE.md` e `docs/BUSINESS_RULES.md` para
campos, paginação, estados e permissões. Os endereços acima são caminhos de API;
o docente fornece a base da instalação e as contas em privado.

## Critérios de aceitação

- [ ] O painel explica a origem dos indicadores apresentados.
- [ ] Uma ocorrência criada fica consultável e associada aos dados relevantes.
- [ ] Uma leitura antiga ou ausência de dados é identificada.
- [ ] Atualizações de outros departamentos aparecem após consulta sem perder registos da fila.
- [ ] A entrega inclui testes, README e revisão do colega.

## Dependências

`PAX-04`

Os identificadores do backlog não são números de issues. Depois da publicação,
relacionar as issues reais e as entregas dos repositórios envolvidos.

## Evidências para revisão

Demonstração dos cenários 5 e 6 e de recuperação de uma falha de rede.

Relacionar o pull request ou a entrega, indicar como executar a aplicação e
apresentar os resultados esperados e obtidos. O colega revê antes da demonstração.

## Limites da tarefa

O resultado pertence à aplicação cliente ou à coordenação descrita neste ticket.
A API, a base central, as contas e o simulador são fornecidos pela infraestrutura.
As escolhas de implementação e os algoritmos pertencem à equipa. Usar dados
fictícios e preservar credenciais, tokens e configurações internas fora do Git.
