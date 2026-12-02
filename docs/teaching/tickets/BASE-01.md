# [BASE-01] Confirmar equipas, contratos e dados de demonstração

**Equipa:** Coordenação  
**Etapa:** M1 Consulta e compreensão dos dados  
**Prioridade:** Alta  
**Responsável e revisor:** atribuir na reunião de trabalho.

## Necessidade do utilizador

As equipas precisam de saber o que vão entregar e de ter acesso aos mesmos contratos de integração.

## Resultado esperado

Registo da missão, repositório de código, responsáveis e primeira entrega de cada equipa.

## Âmbito do trabalho

- O docente distribui contas em privado e indica o endereço da API.
- Cada equipa preenche o cartão de saída da reunião e identifica uma dependência.
- Confirmar dados futuros e adequados aos testes antes de começar operações partilhadas.
- A autenticação do servidor está fornecida; o exemplo de consumo do guia é a base comum.

## Contratos e dados disponíveis

- GET /health
- POST /api/v1/auth/login
- GET /api/v1/resources

Consultar o Swagger, `docs/API_REFERENCE.md` e `docs/BUSINESS_RULES.md` para
campos, paginação, estados e permissões. Os endereços acima são caminhos de API;
o docente fornece a base da instalação e as contas em privado.

## Critérios de aceitação

- [ ] Existem seis equipas com dois elementos, missão, responsável inicial e revisor registados.
- [ ] Cada equipa identifica o seu utilizador principal e uma primeira funcionalidade demonstrável.
- [ ] Cada equipa confirma uma consulta autorizada sem publicar credenciais ou tokens.
- [ ] As dependências de dados e a data da primeira demonstração são acordadas com o docente.

## Dependências

Sem dependências de implementação.

Os identificadores do backlog não são números de issues. Depois da publicação,
relacionar as issues reais e as entregas dos repositórios envolvidos.

## Evidências para revisão

Cartões de saída das seis equipas e ligações aos respetivos destinos de código.

Relacionar o pull request ou a entrega, indicar como executar a aplicação e
apresentar os resultados esperados e obtidos. O colega revê antes da demonstração.

## Limites da tarefa

O resultado pertence à aplicação cliente ou à coordenação descrita neste ticket.
A API, a base central, as contas e o simulador são fornecidos pela infraestrutura.
As escolhas de implementação e os algoritmos pertencem à equipa. Usar dados
fictícios e preservar credenciais, tokens e configurações internas fora do Git.
