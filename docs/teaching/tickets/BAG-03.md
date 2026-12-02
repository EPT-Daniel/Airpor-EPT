# [BAG-03] Reconstruir percursos e sinalizar possíveis extravios

**Equipa:** G4  
**Etapa:** M2 Decisão e operação  
**Prioridade:** Normal  
**Responsável e revisor:** atribuir na reunião de trabalho.

## Necessidade do utilizador

O supervisor precisa de saber quais as bagagens que exigem investigação e porquê.

## Resultado esperado

A aplicação apresenta percursos e indicadores de inconsistência com critérios configuráveis.

## Âmbito do trabalho

- Relacionar eventos, locais, voo e reserva da bagagem.
- Explicar o percurso de referência e os limites temporais usados na análise.
- Separar suspeita calculada de confirmação operacional de extravio.

## Contratos e dados disponíveis

- GET /api/v1/baggage-tracking
- GET /api/v1/baggage-locations
- GET /api/v1/bookings/{id}/details
- POST /api/v1/incidents

Consultar o Swagger, `docs/API_REFERENCE.md` e `docs/BUSINESS_RULES.md` para
campos, paginação, estados e permissões. Os endereços acima são caminhos de API;
o docente fornece a base da instalação e as contas em privado.

## Critérios de aceitação

- [ ] O percurso identifica os locais, timestamps e eventos que sustentam a análise.
- [ ] Um encaminhamento inesperado ou ausência prolongada de leituras apresenta uma justificação.
- [ ] Poucos dados ou leituras antigas são identificados como limitação.
- [ ] Uma suspeita não altera automaticamente o estado confirmado da bagagem.
- [ ] O operador consegue registar uma ocorrência ligada à bagagem.

## Dependências

`BAG-02`

Os identificadores do backlog não são números de issues. Depois da publicação,
relacionar as issues reais e as entregas dos repositórios envolvidos.

## Evidências para revisão

Percurso coerente, rota incorreta e lacuna temporal; cenários 7 e 8.

Relacionar o pull request ou a entrega, indicar como executar a aplicação e
apresentar os resultados esperados e obtidos. O colega revê antes da demonstração.

## Limites da tarefa

O resultado pertence à aplicação cliente ou à coordenação descrita neste ticket.
A API, a base central, as contas e o simulador são fornecidos pela infraestrutura.
As escolhas de implementação e os algoritmos pertencem à equipa. Usar dados
fictícios e preservar credenciais, tokens e configurações internas fora do Git.
