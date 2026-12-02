# [RES-03] Apresentar o mapa de lugares por modelo de aeronave

**Equipa:** G3  
**Etapa:** M2 Decisão e operação  
**Prioridade:** Normal  
**Responsável e revisor:** atribuir na reunião de trabalho.

## Necessidade do utilizador

O agente precisa de perceber a configuração e a disponibilidade dos lugares antes da escolha.

## Resultado esperado

Um mapa permite selecionar um lugar disponível para cada segmento.

## Âmbito do trabalho

- Ler a configuração do modelo e não assumir que todas as aeronaves têm a mesma capacidade.
- Distinguir cabina, suplemento e disponibilidade.
- Atualizar disponibilidade após operações ou alterações de outro operador.

## Contratos e dados disponíveis

- GET /api/v1/flights/{id}/seats
- GET /api/v1/aircraft-seats
- GET /api/v1/aircraft
- GET /api/v1/aircraft-models

Consultar o Swagger, `docs/API_REFERENCE.md` e `docs/BUSINESS_RULES.md` para
campos, paginação, estados e permissões. Os endereços acima são caminhos de API;
o docente fornece a base da instalação e as contas em privado.

## Critérios de aceitação

- [ ] Dois modelos distintos são apresentados segundo os dados recebidos.
- [ ] Um lugar ocupado não pode ser escolhido como livre.
- [ ] A seleção indica voo, lugar, cabina e suplemento.
- [ ] Voo sem aeronave atribuída e falha de leitura têm mensagens úteis.
- [ ] Uma nova consulta reflete a ocupação criada por outra instância.

## Dependências

`RES-01`

Os identificadores do backlog não são números de issues. Depois da publicação,
relacionar as issues reais e as entregas dos repositórios envolvidos.

## Evidências para revisão

Demonstração de configurações distintas e alteração concorrente de disponibilidade.

Relacionar o pull request ou a entrega, indicar como executar a aplicação e
apresentar os resultados esperados e obtidos. O colega revê antes da demonstração.

## Limites da tarefa

O resultado pertence à aplicação cliente ou à coordenação descrita neste ticket.
A API, a base central, as contas e o simulador são fornecidos pela infraestrutura.
As escolhas de implementação e os algoritmos pertencem à equipa. Usar dados
fictícios e preservar credenciais, tokens e configurações internas fora do Git.
