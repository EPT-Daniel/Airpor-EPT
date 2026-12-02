# [INT-01] Demonstrar o percurso da reserva ao embarque

**Equipa:** Integração  
**Etapa:** M3 Integração e entrega  
**Prioridade:** Alta  
**Responsável e revisor:** atribuir na reunião de trabalho.

## Necessidade do utilizador

A direção precisa de confirmar que as aplicações cooperam com os mesmos dados.

## Resultado esperado

Uma demonstração conjunta acompanha um passageiro fictício e a sua bagagem numa viagem.

## Âmbito do trabalho

- Coordenação da equipa G3; participação de G1, G2, G4 e G6.
- O docente prepara voo futuro, aeronave, porta e estados adequados.
- Cada equipa executa apenas as operações do seu departamento.

## Contratos e dados disponíveis

- Contratos de reservas, passageiros, operações, bagagens e embarque já usados nos tickets relacionados.

Consultar o Swagger, `docs/API_REFERENCE.md` e `docs/BUSINESS_RULES.md` para
campos, paginação, estados e permissões. Os endereços acima são caminhos de API;
o docente fornece a base da instalação e as contas em privado.

## Critérios de aceitação

- [ ] A reserva confirmada é consultável pela aplicação do embarque.
- [ ] A bagagem associada à reserva aparece na aplicação responsável.
- [ ] Operações coloca o voo nos estados necessários e as aplicações atualizam a consulta.
- [ ] Check-in e embarque referem o mesmo passageiro, segmento e voo.
- [ ] A turma apresenta evidências relacionadas por identificadores e regista problemas como tickets.

## Dependências

`OPS-04`, `PAX-02`, `RES-05`, `BAG-04`, `EMB-04`

Os identificadores do backlog não são números de issues. Depois da publicação,
relacionar as issues reais e as entregas dos repositórios envolvidos.

## Evidências para revisão

Roteiro conjunto, identificadores fictícios da execução e ligações às entregas de cada equipa.

Relacionar o pull request ou a entrega, indicar como executar a aplicação e
apresentar os resultados esperados e obtidos. O colega revê antes da demonstração.

## Limites da tarefa

O resultado pertence à aplicação cliente ou à coordenação descrita neste ticket.
A API, a base central, as contas e o simulador são fornecidos pela infraestrutura.
As escolhas de implementação e os algoritmos pertencem à equipa. Usar dados
fictícios e preservar credenciais, tokens e configurações internas fora do Git.
