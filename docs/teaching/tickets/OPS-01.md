# [OPS-01] Apresentar o quadro de voos e os recursos operacionais

**Equipa:** G1  
**Etapa:** M1 Consulta e compreensão dos dados  
**Prioridade:** Alta  
**Responsável e revisor:** atribuir na reunião de trabalho.

## Necessidade do utilizador

O operador precisa de consultar horários, estados, portas e aeronaves numa vista coerente.

## Resultado esperado

Uma primeira versão executável da aplicação apresenta dados obtidos da API e permite pesquisar voos.

## Âmbito do trabalho

- Configurar endereço e consumir o login existente usando o exemplo comum.
- Relacionar identificadores com os nomes de aeroportos, companhias, portas e aeronaves.
- Percorrer paginação e distinguir carregamento, lista vazia e erro de comunicação.

## Contratos e dados disponíveis

- GET /api/v1/flights
- GET /api/v1/airports
- GET /api/v1/airlines
- GET /api/v1/gates
- GET /api/v1/aircraft
- GET /api/v1/flights/{id}/details

Consultar o Swagger, `docs/API_REFERENCE.md` e `docs/BUSINESS_RULES.md` para
campos, paginação, estados e permissões. Os endereços acima são caminhos de API;
o docente fornece a base da instalação e as contas em privado.

## Critérios de aceitação

- [ ] A aplicação inicia com configuração local e apresenta voos reais de teste.
- [ ] Uma lista com várias páginas é consultada sem perder registos.
- [ ] O operador filtra ou pesquisa por critérios apresentados na interface.
- [ ] Datas têm indicação de fuso e os estados são apresentados de forma compreensível.
- [ ] Uma resposta vazia ou uma falha de ligação produz uma indicação útil.

## Dependências

`BASE-01`

Os identificadores do backlog não são números de issues. Depois da publicação,
relacionar as issues reais e as entregas dos repositórios envolvidos.

## Evidências para revisão

Demonstração de uma pesquisa, de várias páginas e de uma falha controlada.

Relacionar o pull request ou a entrega, indicar como executar a aplicação e
apresentar os resultados esperados e obtidos. O colega revê antes da demonstração.

## Limites da tarefa

O resultado pertence à aplicação cliente ou à coordenação descrita neste ticket.
A API, a base central, as contas e o simulador são fornecidos pela infraestrutura.
As escolhas de implementação e os algoritmos pertencem à equipa. Usar dados
fictícios e preservar credenciais, tokens e configurações internas fora do Git.
