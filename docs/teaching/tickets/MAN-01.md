# [MAN-01] Consultar frota, modelos e historial de manutenção

**Equipa:** G5  
**Etapa:** M1 Consulta e compreensão dos dados  
**Prioridade:** Alta  
**Responsável e revisor:** atribuir na reunião de trabalho.

## Necessidade do utilizador

O técnico precisa de compreender a configuração e a disponibilidade de cada aeronave.

## Resultado esperado

A aplicação apresenta frota, avarias e intervenções relacionadas.

## Âmbito do trabalho

- Utilizar o exemplo comum para consumir a API com o perfil de manutenção.
- Relacionar aeronaves, modelos, companhias, avarias e tarefas.
- Distinguir disponibilidade confirmada, avaria em aberto e intervenção planeada.

## Contratos e dados disponíveis

- GET /api/v1/aircraft
- GET /api/v1/aircraft-models
- GET /api/v1/aircraft-faults
- GET /api/v1/maintenance-records
- GET /api/v1/maintenance-tasks

Consultar o Swagger, `docs/API_REFERENCE.md` e `docs/BUSINESS_RULES.md` para
campos, paginação, estados e permissões. Os endereços acima são caminhos de API;
o docente fornece a base da instalação e as contas em privado.

## Critérios de aceitação

- [ ] Uma aeronave pode ser localizada e consultada com os seus registos relacionados.
- [ ] A listagem percorre páginas e diferencia estados operacionais.
- [ ] Histórico concluído e trabalho pendente são apresentados de forma distinta.
- [ ] A aplicação trata ausência de histórico e erro de comunicação.

## Dependências

`BASE-01`

Os identificadores do backlog não são números de issues. Depois da publicação,
relacionar as issues reais e as entregas dos repositórios envolvidos.

## Evidências para revisão

Demonstração com aeronave disponível e com avaria em aberto.

Relacionar o pull request ou a entrega, indicar como executar a aplicação e
apresentar os resultados esperados e obtidos. O colega revê antes da demonstração.

## Limites da tarefa

O resultado pertence à aplicação cliente ou à coordenação descrita neste ticket.
A API, a base central, as contas e o simulador são fornecidos pela infraestrutura.
As escolhas de implementação e os algoritmos pertencem à equipa. Usar dados
fictícios e preservar credenciais, tokens e configurações internas fora do Git.
