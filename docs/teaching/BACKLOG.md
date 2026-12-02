# Backlog de implementação das aplicações dos alunos

O backlog contém 33 tickets: uma tarefa de coordenação, cinco por
equipa e duas demonstrações de integração. Cada ficheiro contém o texto completo
de uma issue, incluindo resultado, contratos, critérios de aceitação e evidências.

Os tickets descrevem trabalho das aplicações C# e da coordenação. Não pedem aos
alunos que reconstruam a API ou o seu serviço de autenticação. O guia comum de
consumo apoia o arranque de todas as equipas.

## Etapas de entrega

| Etapa | Resultado |
|---|---|
| M1 Consulta e compreensão dos dados | A equipa executa a aplicação, configura o acesso e apresenta dados da plataforma. |
| M2 Decisão e operação | A equipa implementa algoritmos, explica propostas e confirma operações autorizadas. |
| M3 Integração e entrega | A aplicação recupera de falhas e participa numa demonstração entre departamentos. |

As etapas não fixam semanas ou datas. Atribuições individuais e calendário são
acordados pelo docente com a turma. Uma dependência indica capacidade necessária;
as equipas podem preparar interfaces e testes com dados fictícios enquanto
coordenam os dados reais de demonstração.

## Tickets

| ID | Equipa | Resultado | Etapa | Dependências |
|---|---|---|---|---|
| [BASE-01](tickets/BASE-01.md) | Coordenação | Confirmar equipas, contratos e dados de demonstração | M1 | — |
| [OPS-01](tickets/OPS-01.md) | G1 | Apresentar o quadro de voos e os recursos operacionais | M1 | BASE-01 |
| [OPS-02](tickets/OPS-02.md) | G1 | Identificar conflitos e propor portas compatíveis | M2 | OPS-01 |
| [OPS-03](tickets/OPS-03.md) | G1 | Confirmar atribuições de porta e aeronave com controlo de concorrência | M2 | OPS-02 |
| [OPS-04](tickets/OPS-04.md) | G1 | Gerir atrasos, cancelamentos e histórico do voo | M2 | OPS-03 |
| [OPS-05](tickets/OPS-05.md) | G1 | Sincronizar o quadro operacional e demonstrar a aplicação | M3 | OPS-04 |
| [PAX-01](tickets/PAX-01.md) | G2 | Consultar passageiros e respetivas viagens | M1 | BASE-01 |
| [PAX-02](tickets/PAX-02.md) | G2 | Registar passageiros e pedidos de assistência | M2 | PAX-01 |
| [PAX-03](tickets/PAX-03.md) | G2 | Organizar prioridades e estimar tempos de espera | M2 | PAX-02 |
| [PAX-04](tickets/PAX-04.md) | G2 | Propor distribuição por balcões e identificar ligações em risco | M2 | PAX-03 |
| [PAX-05](tickets/PAX-05.md) | G2 | Acompanhar ocupação, ocorrências e recuperação do atendimento | M3 | PAX-04 |
| [RES-01](tickets/RES-01.md) | G3 | Pesquisar voos e apresentar opções de viagem diretas | M1 | BASE-01 |
| [RES-02](tickets/RES-02.md) | G3 | Construir e comparar viagens com escalas | M2 | RES-01 |
| [RES-03](tickets/RES-03.md) | G3 | Apresentar o mapa de lugares por modelo de aeronave | M2 | RES-01 |
| [RES-04](tickets/RES-04.md) | G3 | Calcular a proposta de preço e criar reserva temporária | M2 | RES-02, RES-03 |
| [RES-05](tickets/RES-05.md) | G3 | Confirmar, cancelar e acompanhar reservas e listas de espera | M3 | RES-04 |
| [BAG-01](tickets/BAG-01.md) | G4 | Registar bagagens e associar etiquetas às reservas | M1 | BASE-01 |
| [BAG-02](tickets/BAG-02.md) | G4 | Interpretar RFID duplicado e fora de ordem | M2 | BAG-01 |
| [BAG-03](tickets/BAG-03.md) | G4 | Reconstruir percursos e sinalizar possíveis extravios | M2 | BAG-02 |
| [BAG-04](tickets/BAG-04.md) | G4 | Confirmar operações de bagagem e acompanhar tapetes | M2 | BAG-03 |
| [BAG-05](tickets/BAG-05.md) | G4 | Relacionar bagagens com passageiros em falta e recuperar a sincronização | M3 | BAG-04 |
| [MAN-01](tickets/MAN-01.md) | G5 | Consultar frota, modelos e historial de manutenção | M1 | BASE-01 |
| [MAN-02](tickets/MAN-02.md) | G5 | Apresentar séries de sensores com contexto temporal | M2 | MAN-01 |
| [MAN-03](tickets/MAN-03.md) | G5 | Calcular médias, tendências e indicadores de anomalia | M2 | MAN-02 |
| [MAN-04](tickets/MAN-04.md) | G5 | Registar alertas, avarias e decisões de disponibilidade | M2 | MAN-03 |
| [MAN-05](tickets/MAN-05.md) | G5 | Planear intervenções e apresentar prioridades justificadas | M3 | MAN-04 |
| [EMB-01](tickets/EMB-01.md) | G6 | Consultar reservas e preparar a lista de um voo | M1 | BASE-01 |
| [EMB-02](tickets/EMB-02.md) | G6 | Efetuar check-in e apresentar cartões com QR Code | M2 | EMB-01 |
| [EMB-03](tickets/EMB-03.md) | G6 | Ler cartões e confirmar embarques sem reutilização | M2 | EMB-02 |
| [EMB-04](tickets/EMB-04.md) | G6 | Comparar listas e identificar ausentes com bagagem carregada | M2 | EMB-03 |
| [EMB-05](tickets/EMB-05.md) | G6 | Recuperar operações após falhas temporárias de comunicação | M3 | EMB-04 |
| [INT-01](tickets/INT-01.md) | Integração | Demonstrar o percurso da reserva ao embarque | M3 | OPS-04, PAX-02, RES-05, BAG-04, EMB-04 |
| [INT-02](tickets/INT-02.md) | Integração | Responder a uma perturbação operacional e recuperar o serviço | M3 | OPS-05, PAX-05, RES-05, BAG-05, MAN-05, EMB-05, INT-01 |

## Publicação no GitHub

O destino indicado é [EPT-Daniel/Airpor-EPT](https://github.com/EPT-Daniel/Airpor-EPT).
As 33 issues estão publicadas. O [quadro Kanban](https://github.com/users/EPT-Daniel/projects/2/views/1) organiza as mesmas issues por estado.

- [BASE-01 — issue #1](https://github.com/EPT-Daniel/Airpor-EPT/issues/1)
- [OPS-01 — issue #2](https://github.com/EPT-Daniel/Airpor-EPT/issues/2)
- [OPS-02 — issue #3](https://github.com/EPT-Daniel/Airpor-EPT/issues/3)
- [OPS-03 — issue #4](https://github.com/EPT-Daniel/Airpor-EPT/issues/4)
- [OPS-04 — issue #5](https://github.com/EPT-Daniel/Airpor-EPT/issues/5)
- [OPS-05 — issue #6](https://github.com/EPT-Daniel/Airpor-EPT/issues/6)
- [PAX-01 — issue #7](https://github.com/EPT-Daniel/Airpor-EPT/issues/7)
- [PAX-02 — issue #8](https://github.com/EPT-Daniel/Airpor-EPT/issues/8)
- [PAX-03 — issue #9](https://github.com/EPT-Daniel/Airpor-EPT/issues/9)
- [PAX-04 — issue #10](https://github.com/EPT-Daniel/Airpor-EPT/issues/10)
- [PAX-05 — issue #11](https://github.com/EPT-Daniel/Airpor-EPT/issues/11)
- [RES-01 — issue #12](https://github.com/EPT-Daniel/Airpor-EPT/issues/12)
- [RES-02 — issue #13](https://github.com/EPT-Daniel/Airpor-EPT/issues/13)
- [RES-03 — issue #14](https://github.com/EPT-Daniel/Airpor-EPT/issues/14)
- [RES-04 — issue #15](https://github.com/EPT-Daniel/Airpor-EPT/issues/15)
- [RES-05 — issue #16](https://github.com/EPT-Daniel/Airpor-EPT/issues/16)
- [BAG-01 — issue #17](https://github.com/EPT-Daniel/Airpor-EPT/issues/17)
- [BAG-02 — issue #18](https://github.com/EPT-Daniel/Airpor-EPT/issues/18)
- [BAG-03 — issue #19](https://github.com/EPT-Daniel/Airpor-EPT/issues/19)
- [BAG-04 — issue #20](https://github.com/EPT-Daniel/Airpor-EPT/issues/20)
- [BAG-05 — issue #21](https://github.com/EPT-Daniel/Airpor-EPT/issues/21)
- [MAN-01 — issue #22](https://github.com/EPT-Daniel/Airpor-EPT/issues/22)
- [MAN-02 — issue #23](https://github.com/EPT-Daniel/Airpor-EPT/issues/23)
- [MAN-03 — issue #24](https://github.com/EPT-Daniel/Airpor-EPT/issues/24)
- [MAN-04 — issue #25](https://github.com/EPT-Daniel/Airpor-EPT/issues/25)
- [MAN-05 — issue #26](https://github.com/EPT-Daniel/Airpor-EPT/issues/26)
- [EMB-01 — issue #27](https://github.com/EPT-Daniel/Airpor-EPT/issues/27)
- [EMB-02 — issue #28](https://github.com/EPT-Daniel/Airpor-EPT/issues/28)
- [EMB-03 — issue #29](https://github.com/EPT-Daniel/Airpor-EPT/issues/29)
- [EMB-04 — issue #30](https://github.com/EPT-Daniel/Airpor-EPT/issues/30)
- [EMB-05 — issue #31](https://github.com/EPT-Daniel/Airpor-EPT/issues/31)
- [INT-01 — issue #32](https://github.com/EPT-Daniel/Airpor-EPT/issues/32)
- [INT-02 — issue #33](https://github.com/EPT-Daniel/Airpor-EPT/issues/33)

Usar etiquetas de equipa (`team:g1` a `team:g6`, `team:coordination` e
`team:integration`), tipo (`type:feature`, `type:algorithm`, `type:integration`,
`type:coordination`) e prioridade (`priority:high`, `priority:normal`). Os três
milestones têm os nomes das etapas acima. Não atribuir utilizadores por nomes
inventados; recolher as contas GitHub dos alunos na reunião.

O código das aplicações fica no destino indicado pelo docente. Tickets de
aplicações não autorizam alterações à infraestrutura ou às proteções de `main`.
Quando o trabalho está noutro repositório, ligar explicitamente a entrega à issue
central e registar a revisão e a aceitação.

O guião de [trabalho no GitHub](TRABALHO_NO_GITHUB.md) define o fluxo de revisão.
O conteúdo pode ser gerado novamente com
`python scripts/generate-teaching-backlog.py`; manter alterações permanentes
nas definições do gerador para não as perder na regeneração.
