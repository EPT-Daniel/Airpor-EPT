# [RES-02] Construir e comparar viagens com escalas

**Equipa:** G3  
**Etapa:** M2 Decisão e operação  
**Prioridade:** Alta  
**Responsável e revisor:** atribuir na reunião de trabalho.

## Necessidade do utilizador

O passageiro precisa de comparar alternativas por duração, preço e número de ligações.

## Resultado esperado

A aplicação constrói itinerários a partir de voos brutos e explica a comparação.

## Âmbito do trabalho

- Desenvolver a pesquisa de ligações na aplicação, com um limite de segmentos documentado.
- Respeitar continuidade de aeroportos, horários e margem mínima do contrato.
- Comparar preço e duração totais, incluindo espera, e evitar repetição de voos.

## Contratos e dados disponíveis

- GET /api/v1/flights
- GET /api/v1/airports
- GET /api/v1/fares

Consultar o Swagger, `docs/API_REFERENCE.md` e `docs/BUSINESS_RULES.md` para
campos, paginação, estados e permissões. Os endereços acima são caminhos de API;
o docente fornece a base da instalação e as contas em privado.

## Critérios de aceitação

- [ ] Um itinerário só liga chegada e partida no mesmo aeroporto.
- [ ] Uma ligação com margem inferior a 30 minutos não é proposta como reservável.
- [ ] A duração inclui o tempo de espera entre segmentos.
- [ ] O utilizador consegue ordenar alternativas por preço ou duração.
- [ ] Os testes incluem viagem direta, ligação válida, ligação impossível e nenhuma solução.

## Dependências

`RES-01`

Os identificadores do backlog não são números de issues. Depois da publicação,
relacionar as issues reais e as entregas dos repositórios envolvidos.

## Evidências para revisão

Dados de teste e resultados esperados da pesquisa, sem fornecer a implementação do algoritmo.

Relacionar o pull request ou a entrega, indicar como executar a aplicação e
apresentar os resultados esperados e obtidos. O colega revê antes da demonstração.

## Limites da tarefa

O resultado pertence à aplicação cliente ou à coordenação descrita neste ticket.
A API, a base central, as contas e o simulador são fornecidos pela infraestrutura.
As escolhas de implementação e os algoritmos pertencem à equipa. Usar dados
fictícios e preservar credenciais, tokens e configurações internas fora do Git.
