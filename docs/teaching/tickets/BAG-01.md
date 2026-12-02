# [BAG-01] Registar bagagens e associar etiquetas às reservas

**Equipa:** G4  
**Etapa:** M1 Consulta e compreensão dos dados  
**Prioridade:** Alta  
**Responsável e revisor:** atribuir na reunião de trabalho.

## Necessidade do utilizador

O operador precisa de identificar cada bagagem e relacioná-la com uma reserva confirmada.

## Resultado esperado

A aplicação regista bagagens, apresenta peso e permite localizar uma etiqueta RFID.

## Âmbito do trabalho

- Utilizar o exemplo comum de ligação à API e dados fictícios.
- Associar a bagagem à reserva correta e converter unidades apenas na apresentação.
- Distinguir registo de bagagem de confirmação de carregamento.

## Contratos e dados disponíveis

- GET /api/v1/bookings
- GET /api/v1/bookings/{id}/details
- GET/POST /api/v1/baggage
- PUT /api/v1/baggage/{id}

Consultar o Swagger, `docs/API_REFERENCE.md` e `docs/BUSINESS_RULES.md` para
campos, paginação, estados e permissões. Os endereços acima são caminhos de API;
o docente fornece a base da instalação e as contas em privado.

## Critérios de aceitação

- [ ] Uma bagagem é associada a uma reserva confirmada selecionada pelo operador.
- [ ] O peso enviado respeita gramas inteiros e o limite do contrato.
- [ ] Uma etiqueta repetida produz conflito e não cria outra bagagem.
- [ ] A bagagem é encontrada por consulta posterior e apresenta o estado confirmado.

## Dependências

`BASE-01`

Os identificadores do backlog não são números de issues. Depois da publicação,
relacionar as issues reais e as entregas dos repositórios envolvidos.

## Evidências para revisão

Registo válido, peso inválido e etiqueta repetida.

Relacionar o pull request ou a entrega, indicar como executar a aplicação e
apresentar os resultados esperados e obtidos. O colega revê antes da demonstração.

## Limites da tarefa

O resultado pertence à aplicação cliente ou à coordenação descrita neste ticket.
A API, a base central, as contas e o simulador são fornecidos pela infraestrutura.
As escolhas de implementação e os algoritmos pertencem à equipa. Usar dados
fictícios e preservar credenciais, tokens e configurações internas fora do Git.
