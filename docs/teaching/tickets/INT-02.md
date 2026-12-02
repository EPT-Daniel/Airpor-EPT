# [INT-02] Responder a uma perturbação operacional e recuperar o serviço

**Equipa:** Integração  
**Etapa:** M3 Integração e entrega  
**Prioridade:** Alta  
**Responsável e revisor:** atribuir na reunião de trabalho.

## Necessidade do utilizador

A direção precisa de avaliar o comportamento das aplicações quando a operação e a comunicação mudam.

## Resultado esperado

Uma demonstração coordenada mostra o impacto de uma avaria ou atraso e a recuperação de uma falha.

## Âmbito do trabalho

- Coordenação de G1 com participação dos seis grupos.
- O docente ativa cenários e comunica os dados de teste acordados.
- Usar apenas as operações permitidas e manter propostas distintas de decisões confirmadas.

## Contratos e dados disponíveis

- Consultas REST dos módulos e eventos SignalR opcionais.
- Ativação de cenários no painel do docente, sem conceder administração aos alunos.

Consultar o Swagger, `docs/API_REFERENCE.md` e `docs/BUSINESS_RULES.md` para
campos, paginação, estados e permissões. Os endereços acima são caminhos de API;
o docente fornece a base da instalação e as contas em privado.

## Critérios de aceitação

- [ ] Manutenção identifica e regista uma situação que interessa às operações.
- [ ] Operações apresenta o impacto e submete uma decisão compatível.
- [ ] Passageiros e reservas consultam o estado atualizado e explicam consequências nas viagens.
- [ ] Embarque e bagagens mantêm listas e estados coerentes.
- [ ] Uma falha temporária não produz confirmação falsa nem duplicação de operação.
- [ ] A revisão conjunta regista o que funcionou, o que falhou e as próximas ações concretas.

## Dependências

`OPS-05`, `PAX-05`, `RES-05`, `BAG-05`, `MAN-05`, `EMB-05`, `INT-01`

Os identificadores do backlog não são números de issues. Depois da publicação,
relacionar as issues reais e as entregas dos repositórios envolvidos.

## Evidências para revisão

Roteiro com resultados esperados/obtidos e issues de correção ligadas à demonstração.

Relacionar o pull request ou a entrega, indicar como executar a aplicação e
apresentar os resultados esperados e obtidos. O colega revê antes da demonstração.

## Limites da tarefa

O resultado pertence à aplicação cliente ou à coordenação descrita neste ticket.
A API, a base central, as contas e o simulador são fornecidos pela infraestrutura.
As escolhas de implementação e os algoritmos pertencem à equipa. Usar dados
fictícios e preservar credenciais, tokens e configurações internas fora do Git.
