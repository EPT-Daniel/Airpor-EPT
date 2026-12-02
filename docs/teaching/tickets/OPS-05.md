# [OPS-05] Sincronizar o quadro operacional e demonstrar a aplicação

**Equipa:** G1  
**Etapa:** M3 Integração e entrega  
**Prioridade:** Normal  
**Responsável e revisor:** atribuir na reunião de trabalho.

## Necessidade do utilizador

O operador precisa de reconhecer dados desatualizados e de recuperar depois de uma falha.

## Resultado esperado

A aplicação recupera o estado por REST e demonstra o seu papel numa perturbação entre departamentos.

## Âmbito do trabalho

- Atualização manual e periódica configurável; SignalR é uma alternativa opcional.
- Mostrar última atualização, preservar a escolha ainda não confirmada e tratar expiração de sessão.
- Preparar instruções de execução, testes do algoritmo e demonstração integrada.

## Contratos e dados disponíveis

- GET /api/v1/flights
- GET /api/v1/gate-occupancy
- Eventos opcionais FlightUpdated, FlightDelayed, FlightCancelled, GateChanged e AircraftUnavailable

Consultar o Swagger, `docs/API_REFERENCE.md` e `docs/BUSINESS_RULES.md` para
campos, paginação, estados e permissões. Os endereços acima são caminhos de API;
o docente fornece a base da instalação e as contas em privado.

## Critérios de aceitação

- [ ] Uma alteração de outro operador aparece após atualização.
- [ ] Falha de rede ou 503 mantém clara a distinção entre dados em cache e estado confirmado.
- [ ] Após recuperação, uma nova consulta restabelece o quadro sem duplicar operações.
- [ ] Os testes incluem sobreposição, intervalo tangente e ausência de alternativa.
- [ ] README, evidências e revisão do colega acompanham a entrega.

## Dependências

`OPS-04`

Os identificadores do backlog não são números de issues. Depois da publicação,
relacionar as issues reais e as entregas dos repositórios envolvidos.

## Evidências para revisão

Demonstração de recuperação e participação na perturbação de INT-02.

Relacionar o pull request ou a entrega, indicar como executar a aplicação e
apresentar os resultados esperados e obtidos. O colega revê antes da demonstração.

## Limites da tarefa

O resultado pertence à aplicação cliente ou à coordenação descrita neste ticket.
A API, a base central, as contas e o simulador são fornecidos pela infraestrutura.
As escolhas de implementação e os algoritmos pertencem à equipa. Usar dados
fictícios e preservar credenciais, tokens e configurações internas fora do Git.
