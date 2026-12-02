# [PAX-01] Consultar passageiros e respetivas viagens

**Equipa:** G2  
**Etapa:** M1 Consulta e compreensão dos dados  
**Prioridade:** Alta  
**Responsável e revisor:** atribuir na reunião de trabalho.

## Necessidade do utilizador

O agente precisa de encontrar um passageiro e compreender a sua situação de viagem.

## Resultado esperado

A aplicação apresenta pesquisa paginada, detalhe do passageiro e histórico de viagens.

## Âmbito do trabalho

- Configurar acesso com o exemplo comum e carregar dados sem ligar à base de dados.
- Relacionar passageiro, reservas e segmentos sem confundir passageiros com contas de acesso.
- Tratar ausência de resultados e dados ainda sem viagens.

## Contratos e dados disponíveis

- GET /api/v1/passengers
- GET /api/v1/passengers/{id}/trips
- GET /api/v1/flights

Consultar o Swagger, `docs/API_REFERENCE.md` e `docs/BUSINESS_RULES.md` para
campos, paginação, estados e permissões. Os endereços acima são caminhos de API;
o docente fornece a base da instalação e as contas em privado.

## Critérios de aceitação

- [ ] É possível localizar um passageiro por um critério apresentado na interface.
- [ ] A pesquisa percorre as páginas necessárias e não depende de um UUID fixo do seed.
- [ ] O detalhe apresenta as viagens e os estados dos voos associados.
- [ ] Um passageiro sem viagens e uma falha de comunicação têm apresentações distintas.

## Dependências

`BASE-01`

Os identificadores do backlog não são números de issues. Depois da publicação,
relacionar as issues reais e as entregas dos repositórios envolvidos.

## Evidências para revisão

Demonstração de pesquisa, detalhe e consulta sem resultados.

Relacionar o pull request ou a entrega, indicar como executar a aplicação e
apresentar os resultados esperados e obtidos. O colega revê antes da demonstração.

## Limites da tarefa

O resultado pertence à aplicação cliente ou à coordenação descrita neste ticket.
A API, a base central, as contas e o simulador são fornecidos pela infraestrutura.
As escolhas de implementação e os algoritmos pertencem à equipa. Usar dados
fictícios e preservar credenciais, tokens e configurações internas fora do Git.
