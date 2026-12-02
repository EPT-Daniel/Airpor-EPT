"""Generate GitHub issue bodies from the agreed teaching backlog.

No HTTP calls, publication, credentials or student algorithms are performed here.
Run from any directory: python scripts/generate-teaching-backlog.py
"""
from pathlib import Path
import json

ROOT = Path(__file__).resolve().parent.parent
DEST = ROOT / 'docs' / 'teaching'
TICKETS = []


def ticket(key, team, title, need, outcome, scope, api, acceptance, evidence,
           depends=(), stage=2, kind='feature', priority='normal'):
    TICKETS.append(dict(key=key, team=team, title=title, need=need, outcome=outcome,
                        scope=scope, api=api, acceptance=acceptance, evidence=evidence,
                        depends=list(depends), stage=stage, kind=kind, priority=priority))


ticket('BASE-01', 'Coordenação', 'Confirmar equipas, contratos e dados de demonstração',
       'As equipas precisam de saber o que vão entregar e de ter acesso aos mesmos contratos de integração.',
       'Registo da missão, repositório de código, responsáveis e primeira entrega de cada equipa.',
       ['O docente distribui contas em privado e indica o endereço da API.',
        'Cada equipa preenche o cartão de saída da reunião e identifica uma dependência.',
        'Confirmar dados futuros e adequados aos testes antes de começar operações partilhadas.',
        'A autenticação do servidor está fornecida; o exemplo de consumo do guia é a base comum.'],
       ['GET /health', 'POST /api/v1/auth/login', 'GET /api/v1/resources'],
       ['Existem seis equipas com dois elementos, missão, responsável inicial e revisor registados.',
        'Cada equipa identifica o seu utilizador principal e uma primeira funcionalidade demonstrável.',
        'Cada equipa confirma uma consulta autorizada sem publicar credenciais ou tokens.',
        'As dependências de dados e a data da primeira demonstração são acordadas com o docente.'],
       'Cartões de saída das seis equipas e ligações aos respetivos destinos de código.',
       stage=1, kind='coordination', priority='high')

ticket('OPS-01', 'G1', 'Apresentar o quadro de voos e os recursos operacionais',
       'O operador precisa de consultar horários, estados, portas e aeronaves numa vista coerente.',
       'Uma primeira versão executável da aplicação apresenta dados obtidos da API e permite pesquisar voos.',
       ['Configurar endereço e consumir o login existente usando o exemplo comum.',
        'Relacionar identificadores com os nomes de aeroportos, companhias, portas e aeronaves.',
        'Percorrer paginação e distinguir carregamento, lista vazia e erro de comunicação.'],
       ['GET /api/v1/flights', 'GET /api/v1/airports', 'GET /api/v1/airlines',
        'GET /api/v1/gates', 'GET /api/v1/aircraft', 'GET /api/v1/flights/{id}/details'],
       ['A aplicação inicia com configuração local e apresenta voos reais de teste.',
        'Uma lista com várias páginas é consultada sem perder registos.',
        'O operador filtra ou pesquisa por critérios apresentados na interface.',
        'Datas têm indicação de fuso e os estados são apresentados de forma compreensível.',
        'Uma resposta vazia ou uma falha de ligação produz uma indicação útil.'],
       'Demonstração de uma pesquisa, de várias páginas e de uma falha controlada.',
       depends=['BASE-01'], stage=1, priority='high')

ticket('OPS-02', 'G1', 'Identificar conflitos e propor portas compatíveis',
       'O operador precisa de perceber quais os voos que disputam o mesmo recurso e que alternativas pode avaliar.',
       'A aplicação identifica sobreposições e apresenta propostas justificadas, antes de alterar dados.',
       ['Calcular conflitos a partir de intervalos de ocupação e do estado dos voos.',
        'Considerar aeroporto de origem, terminal, porta ativa e capacidade.',
        'Documentar o critério de escolha e de desempate sem assumir que existe sempre uma solução.'],
       ['GET /api/v1/gate-occupancy', 'GET /api/v1/flights', 'GET /api/v1/gates',
        'GET /api/v1/terminals', 'GET /api/v1/aircraft-models'],
       ['O conflito identifica a porta, os dois voos e o intervalo relevante.',
        'Intervalos 09:00–10:00 e 10:00–11:00 não são classificados como sobreposição.',
        'Intervalos 09:00–10:00 e 09:59–11:00 na mesma porta são classificados como conflito.',
        'Uma porta desativada, de outro aeroporto ou sem capacidade não aparece como proposta válida.',
        'A aplicação explica o critério da proposta e indica quando não encontra alternativa.'],
       'Casos de teste do algoritmo e demonstração dos voos preparados pelo cenário 3 do docente.',
       depends=['OPS-01'], kind='algorithm', priority='high')

ticket('OPS-03', 'G1', 'Confirmar atribuições de porta e aeronave com controlo de concorrência',
       'O operador precisa de registar uma decisão sem sobrepor recursos nem substituir dados entretanto alterados.',
       'Uma atribuição escolhida pelo operador é submetida à API e verificada por nova consulta.',
       ['Usar a versão lida e enviar os dois campos de atribuição, incluindo valores anuláveis quando aplicável.',
        'Apresentar disponibilidade, companhia e conflitos da aeronave antes da confirmação.',
        'Tratar limitações do servidor, incluindo aeronaves de voos com reservas ativas.'],
       ['PUT /api/v1/flights/{id}/assignment', 'GET /api/v1/flights/{id}/details',
        'GET /api/v1/aircraft', 'GET /api/v1/aircraft-faults', 'GET /api/v1/maintenance-records'],
       ['Uma atribuição compatível fica confirmada no servidor e visível após nova consulta.',
        'Ao mudar apenas a porta, a aplicação preserva a aeronave existente se o operador não decidiu alterá-la.',
        'Uma aeronave indisponível ou incompatível não é apresentada como uma confirmação bem-sucedida.',
        'Um 409 por conflito ou versão desatualizada solicita atualização dos dados e nova decisão.',
        'A aplicação não substitui silenciosamente a escolha de outro operador.',
        'A tentativa e o resultado da demonstração identificam os recursos envolvidos sem credenciais.'],
       'Demonstração com duas instâncias a disputar uma porta e com aeronave indisponível.',
       depends=['OPS-02'], priority='high')

ticket('OPS-04', 'G1', 'Gerir atrasos, cancelamentos e histórico do voo',
       'O operador precisa de comunicar alterações do voo e perceber as consequências nos horários.',
       'A aplicação permite transições autorizadas e apresenta o histórico atualizado com motivo.',
       ['Apresentar ações coerentes com o estado do voo e exigir o motivo da alteração.',
        'Mostrar os horários devolvidos pela API sem aplicar novamente o atraso aos valores já atualizados.',
        'Consultar informação meteorológica bruta como apoio à decisão, identificando origem e data.'],
       ['POST /api/v1/flights/{id}/transition', 'GET /api/v1/flights/{id}/details', 'GET /api/v1/weather'],
       ['Um atraso válido altera o estado e os horários apresentados conforme a resposta confirmada.',
        'Um cancelamento e o respetivo motivo aparecem no histórico.',
        'Uma transição inválida ou um atraso que cria conflito é apresentado como rejeitado.',
        'A interface distingue uma leitura meteorológica recente de informação antiga.',
        'A equipa informa as equipas dependentes de como consultar a alteração na API.'],
       'Roteiro com atraso, transição inválida e cancelamento num voo de teste preparado pelo docente.',
       depends=['OPS-03'])

ticket('OPS-05', 'G1', 'Sincronizar o quadro operacional e demonstrar a aplicação',
       'O operador precisa de reconhecer dados desatualizados e de recuperar depois de uma falha.',
       'A aplicação recupera o estado por REST e demonstra o seu papel numa perturbação entre departamentos.',
       ['Atualização manual e periódica configurável; SignalR é uma alternativa opcional.',
        'Mostrar última atualização, preservar a escolha ainda não confirmada e tratar expiração de sessão.',
        'Preparar instruções de execução, testes do algoritmo e demonstração integrada.'],
       ['GET /api/v1/flights', 'GET /api/v1/gate-occupancy',
        'Eventos opcionais FlightUpdated, FlightDelayed, FlightCancelled, GateChanged e AircraftUnavailable'],
       ['Uma alteração de outro operador aparece após atualização.',
        'Falha de rede ou 503 mantém clara a distinção entre dados em cache e estado confirmado.',
        'Após recuperação, uma nova consulta restabelece o quadro sem duplicar operações.',
        'Os testes incluem sobreposição, intervalo tangente e ausência de alternativa.',
        'README, evidências e revisão do colega acompanham a entrega.'],
       'Demonstração de recuperação e participação na perturbação de INT-02.',
       depends=['OPS-04'], stage=3, kind='integration')

ticket('PAX-01', 'G2', 'Consultar passageiros e respetivas viagens',
       'O agente precisa de encontrar um passageiro e compreender a sua situação de viagem.',
       'A aplicação apresenta pesquisa paginada, detalhe do passageiro e histórico de viagens.',
       ['Configurar acesso com o exemplo comum e carregar dados sem ligar à base de dados.',
        'Relacionar passageiro, reservas e segmentos sem confundir passageiros com contas de acesso.',
        'Tratar ausência de resultados e dados ainda sem viagens.'],
       ['GET /api/v1/passengers', 'GET /api/v1/passengers/{id}/trips', 'GET /api/v1/flights'],
       ['É possível localizar um passageiro por um critério apresentado na interface.',
        'A pesquisa percorre as páginas necessárias e não depende de um UUID fixo do seed.',
        'O detalhe apresenta as viagens e os estados dos voos associados.',
        'Um passageiro sem viagens e uma falha de comunicação têm apresentações distintas.'],
       'Demonstração de pesquisa, detalhe e consulta sem resultados.',
       depends=['BASE-01'], stage=1, priority='high')

ticket('PAX-02', 'G2', 'Registar passageiros e pedidos de assistência',
       'O agente precisa de manter os dados fictícios do passageiro e os pedidos de assistência associados ao voo.',
       'A aplicação cria e atualiza passageiros e acompanha pedidos de assistência.',
       ['Validar campos e apresentar erros da API sem inventar confirmação local.',
        'Associar o pedido ao passageiro e ao voo e permitir indicar a sua conclusão.',
        'Usar dados fictícios e controlo de versões nas alterações.'],
       ['POST /api/v1/passengers', 'PUT /api/v1/passengers/{id}',
        'GET/POST /api/v1/assistance-requests', 'PUT /api/v1/assistance-requests/{id}'],
       ['Um passageiro válido pode ser criado e encontrado por nova consulta.',
        'Um documento repetido é apresentado como conflito e não cria uma segunda pessoa.',
        'Um pedido fica associado ao passageiro e voo escolhidos.',
        'A conclusão de assistência fica visível após atualização.',
        'Uma edição com versão antiga pede nova consulta e decisão do operador.'],
       'Casos de registo válido, duplicado, assistência concluída e conflito de versão.',
       depends=['PAX-01'])

ticket('PAX-03', 'G2', 'Organizar prioridades e estimar tempos de espera',
       'O supervisor precisa de perceber a ordem de atendimento e a espera provável de cada passageiro.',
       'A aplicação calcula uma ordem justificável e estimativas identificadas como valores calculados.',
       ['Usar entradas da fila, prioridade, instante de entrada e atendimento concluído.',
        'Explicar prioridade e desempate; usar antiguidade quando a prioridade é igual.',
        'Definir uma estratégia documentada quando não existem tempos históricos suficientes.'],
       ['GET /api/v1/queue-entries', 'GET /api/v1/service-counters', 'GET /api/v1/passengers'],
       ['Passageiros com igual prioridade respeitam a antiguidade segundo o critério definido.',
        'A interface explica o motivo de uma posição prioritária.',
        'A estimativa usa dados ou um parâmetro de simulação identificado e apresenta a unidade.',
        'Fila vazia, um único passageiro e falta de histórico têm resultados definidos.',
        'Os testes mostram entradas, ordem esperada e ordem obtida sem depender da rede.'],
       'Testes do algoritmo e demonstração com o cenário 6 do docente.',
       depends=['PAX-02'], kind='algorithm', priority='high')

ticket('PAX-04', 'G2', 'Propor distribuição por balcões e identificar ligações em risco',
       'O supervisor precisa de distribuir o atendimento e reconhecer passageiros que merecem intervenção antes de perder uma ligação.',
       'A aplicação apresenta propostas por balcão e uma lista fundamentada de ligações em risco.',
       ['Considerar balcões abertos e a carga de atendimento observada.',
        'Submeter redistribuição só após decisão do operador e com versão atual.',
        'Relacionar segmentos consecutivos e comparar chegada e partida efetivas; documentar a margem usada.'],
       ['GET /api/v1/service-counters', 'PUT /api/v1/queue-entries/{id}',
        'GET /api/v1/passengers/transit', 'GET /api/v1/booking-segments', 'GET /api/v1/flights'],
       ['Um balcão fechado não recebe novas propostas de distribuição.',
        'O critério de distribuição e de desempate está documentado.',
        'Uma redistribuição confirmada é verificada por consulta posterior.',
        'A ligação em risco identifica passageiro, voos, margem disponível e limite considerado.',
        'Um atraso do voo de chegada pode alterar a lista de risco sem criar outra reserva.'],
       'Casos de balcão fechado, cargas diferentes e ligação afetada por atraso; cenário 14.',
       depends=['PAX-03'], kind='algorithm')

ticket('PAX-05', 'G2', 'Acompanhar ocupação, ocorrências e recuperação do atendimento',
       'O supervisor precisa de acompanhar pressão no terminal e registar situações que exigem intervenção.',
       'Um painel de atendimento reúne filas, indicadores de ocupação e ocorrências do departamento.',
       ['Distinguir número de pessoas em fila, capacidade e leituras brutas dos contadores.',
        'Mostrar data e qualidade dos dados; não apresentar uma leitura antiga como ocupação exata atual.',
        'Registar ocorrências e recuperar a vista após falhas temporárias.'],
       ['GET /api/v1/terminal-occupancy', 'GET /api/v1/terminals',
        'GET/POST /api/v1/incidents', 'PUT /api/v1/incidents/{id}'],
       ['O painel explica a origem dos indicadores apresentados.',
        'Uma ocorrência criada fica consultável e associada aos dados relevantes.',
        'Uma leitura antiga ou ausência de dados é identificada.',
        'Atualizações de outros departamentos aparecem após consulta sem perder registos da fila.',
        'A entrega inclui testes, README e revisão do colega.'],
       'Demonstração dos cenários 5 e 6 e de recuperação de uma falha de rede.',
       depends=['PAX-04'], stage=3, kind='integration')

ticket('RES-01', 'G3', 'Pesquisar voos e apresentar opções de viagem diretas',
       'O agente de reservas precisa de encontrar voos disponíveis para uma origem, destino e data.',
       'A aplicação consulta voos e apresenta opções diretas com horário, duração e preço de referência.',
       ['Configurar a ligação e utilizar o login existente pelo exemplo comum.',
        'Obter todas as páginas necessárias e relacionar aeroportos e companhias.',
        'Distinguir data/hora de apresentação, UTC e valores em cêntimos.'],
       ['GET /api/v1/flights', 'GET /api/v1/airports', 'GET /api/v1/airlines', 'GET /api/v1/fares'],
       ['O agente seleciona origem, destino e data com dados da API.',
        'A lista apresenta voos compatíveis e distingue ausência de opções de erro de rede.',
        'Voos cancelados ou já encerrados não são apresentados como reserváveis.',
        'Preços e duração são apresentados com unidades e conversões corretas.'],
       'Pesquisa com resultados, sem resultados e com várias páginas.',
       depends=['BASE-01'], stage=1, priority='high')

ticket('RES-02', 'G3', 'Construir e comparar viagens com escalas',
       'O passageiro precisa de comparar alternativas por duração, preço e número de ligações.',
       'A aplicação constrói itinerários a partir de voos brutos e explica a comparação.',
       ['Desenvolver a pesquisa de ligações na aplicação, com um limite de segmentos documentado.',
        'Respeitar continuidade de aeroportos, horários e margem mínima do contrato.',
        'Comparar preço e duração totais, incluindo espera, e evitar repetição de voos.'],
       ['GET /api/v1/flights', 'GET /api/v1/airports', 'GET /api/v1/fares'],
       ['Um itinerário só liga chegada e partida no mesmo aeroporto.',
        'Uma ligação com margem inferior a 30 minutos não é proposta como reservável.',
        'A duração inclui o tempo de espera entre segmentos.',
        'O utilizador consegue ordenar alternativas por preço ou duração.',
        'Os testes incluem viagem direta, ligação válida, ligação impossível e nenhuma solução.'],
       'Dados de teste e resultados esperados da pesquisa, sem fornecer a implementação do algoritmo.',
       depends=['RES-01'], kind='algorithm', priority='high')

ticket('RES-03', 'G3', 'Apresentar o mapa de lugares por modelo de aeronave',
       'O agente precisa de perceber a configuração e a disponibilidade dos lugares antes da escolha.',
       'Um mapa permite selecionar um lugar disponível para cada segmento.',
       ['Ler a configuração do modelo e não assumir que todas as aeronaves têm a mesma capacidade.',
        'Distinguir cabina, suplemento e disponibilidade.',
        'Atualizar disponibilidade após operações ou alterações de outro operador.'],
       ['GET /api/v1/flights/{id}/seats', 'GET /api/v1/aircraft-seats',
        'GET /api/v1/aircraft', 'GET /api/v1/aircraft-models'],
       ['Dois modelos distintos são apresentados segundo os dados recebidos.',
        'Um lugar ocupado não pode ser escolhido como livre.',
        'A seleção indica voo, lugar, cabina e suplemento.',
        'Voo sem aeronave atribuída e falha de leitura têm mensagens úteis.',
        'Uma nova consulta reflete a ocupação criada por outra instância.'],
       'Demonstração de configurações distintas e alteração concorrente de disponibilidade.',
       depends=['RES-01'])

ticket('RES-04', 'G3', 'Calcular a proposta de preço e criar reserva temporária',
       'O agente precisa de apresentar o custo completo e assegurar o lugar enquanto o passageiro decide.',
       'A aplicação apresenta uma proposta e cria um hold transacional com prazo de expiração.',
       ['Calcular por segmento a tarifa da cabina ou base aplicável, o suplemento do lugar e serviços escolhidos.',
        'Enviar expectedTotalCents e uma Idempotency-Key por operação lógica.',
        'Guardar o identificador da operação para repetição após timeout; permitir a validação final da API.'],
       ['GET /api/v1/fares', 'GET /api/v1/ancillary-services',
        'POST /api/v1/bookings', 'GET /api/v1/bookings/{id}/details'],
       ['O passageiro vê os componentes do preço antes da submissão.',
        'Uma proposta fictícia de 7000 cêntimos de tarifa, 2500 de suplemento e 2000 de serviço totaliza 11500.',
        'Um hold confirmado apresenta ID, estado e expiração recebidos do servidor.',
        'Dois clientes que tentam o mesmo lugar com chaves distintas tratam o 201 e o 409 sem duplicar a reserva.',
        'Um preço rejeitado ou timeout não produz uma confirmação falsa.'],
       'Demonstração de preço divergente, reserva temporária e cenário 16 de concorrência.',
       depends=['RES-02', 'RES-03'], priority='high')

ticket('RES-05', 'G3', 'Confirmar, cancelar e acompanhar reservas e listas de espera',
       'O agente precisa de concluir a compra e conhecer o resultado após expiração, cancelamento ou falha.',
       'A aplicação gere o ciclo da reserva e permite registar uma intenção na lista de espera.',
       ['Confirmar ou cancelar com a versão atual e consultar bilhetes e segmentos.',
        'Tratar hold expirado e limitações após check-in.',
        'Consultar e registar lista de espera sem atribuir automaticamente um lugar já ocupado.'],
       ['POST /api/v1/bookings/{id}/confirm', 'POST /api/v1/bookings/{id}/cancel',
        'GET /api/v1/bookings/{id}/details', 'GET/POST /api/v1/waitlist'],
       ['A confirmação apresenta os bilhetes emitidos pela API.',
        'Um cancelamento permitido liberta o lugar segundo nova consulta.',
        'Uma reserva expirada ou com check-in respeita a decisão do servidor.',
        'A lista de espera identifica passageiro e voo sem criar uma reserva paralela.',
        'README, testes de preço/itinerários e demonstração integrada acompanham a entrega.'],
       'Ciclo hold, confirmação, cancelamento e expiração; participação em INT-01.',
       depends=['RES-04'], stage=3, kind='integration')

ticket('BAG-01', 'G4', 'Registar bagagens e associar etiquetas às reservas',
       'O operador precisa de identificar cada bagagem e relacioná-la com uma reserva confirmada.',
       'A aplicação regista bagagens, apresenta peso e permite localizar uma etiqueta RFID.',
       ['Utilizar o exemplo comum de ligação à API e dados fictícios.',
        'Associar a bagagem à reserva correta e converter unidades apenas na apresentação.',
        'Distinguir registo de bagagem de confirmação de carregamento.'],
       ['GET /api/v1/bookings', 'GET /api/v1/bookings/{id}/details',
        'GET/POST /api/v1/baggage', 'PUT /api/v1/baggage/{id}'],
       ['Uma bagagem é associada a uma reserva confirmada selecionada pelo operador.',
        'O peso enviado respeita gramas inteiros e o limite do contrato.',
        'Uma etiqueta repetida produz conflito e não cria outra bagagem.',
        'A bagagem é encontrada por consulta posterior e apresenta o estado confirmado.'],
       'Registo válido, peso inválido e etiqueta repetida.',
       depends=['BASE-01'], stage=1, priority='high')

ticket('BAG-02', 'G4', 'Interpretar RFID duplicado e fora de ordem',
       'O operador precisa de consultar os eventos originais e compreender a sequência provável de passagem.',
       'A aplicação distingue receção e origem e apresenta uma vista interpretada sem apagar o histórico bruto.',
       ['Relacionar tracking e receções IoT pelos identificadores disponíveis.',
        'Para eventos IoT, identificar duplicação por DeviceId e EventId externo, não pelo ID único da receção.',
        'Tratar eventos manuais sem identificador IoT sem presumir que timestamps iguais são duplicados.'],
       ['GET /api/v1/baggage-tracking', 'GET /api/v1/iot/events', 'GET /api/v1/baggage-locations'],
       ['A interface distingue SourceTimestamp de CreatedAt.',
        'Uma receção duplicada continua visível no histórico bruto e é identificada na análise.',
        'Um evento recebido tarde é colocado segundo o critério temporal explicado pela equipa.',
        'O algoritmo não conclui que a última mensagem recebida representa sempre a posição atual.',
        'Existem testes com duplicados, eventos atrasados, fora de ordem e sem referência IoT.'],
       'Comparação das vistas bruta e interpretada e cenários 9 e 10 do docente.',
       depends=['BAG-01'], kind='algorithm', priority='high')

ticket('BAG-03', 'G4', 'Reconstruir percursos e sinalizar possíveis extravios',
       'O supervisor precisa de saber quais as bagagens que exigem investigação e porquê.',
       'A aplicação apresenta percursos e indicadores de inconsistência com critérios configuráveis.',
       ['Relacionar eventos, locais, voo e reserva da bagagem.',
        'Explicar o percurso de referência e os limites temporais usados na análise.',
        'Separar suspeita calculada de confirmação operacional de extravio.'],
       ['GET /api/v1/baggage-tracking', 'GET /api/v1/baggage-locations',
        'GET /api/v1/bookings/{id}/details', 'POST /api/v1/incidents'],
       ['O percurso identifica os locais, timestamps e eventos que sustentam a análise.',
        'Um encaminhamento inesperado ou ausência prolongada de leituras apresenta uma justificação.',
        'Poucos dados ou leituras antigas são identificados como limitação.',
        'Uma suspeita não altera automaticamente o estado confirmado da bagagem.',
        'O operador consegue registar uma ocorrência ligada à bagagem.'],
       'Percurso coerente, rota incorreta e lacuna temporal; cenários 7 e 8.',
       depends=['BAG-02'], kind='algorithm')

ticket('BAG-04', 'G4', 'Confirmar operações de bagagem e acompanhar tapetes',
       'O operador precisa de confirmar receção, carregamento, descarga e entrega com consistência.',
       'A aplicação submete transições válidas e acompanha os tapetes de distribuição.',
       ['Usar os estados e as transições documentados no contrato.',
        'Associar carregamento/descarga ao voo correto e enviar a versão atual.',
        'Acompanhar o estado dos tapetes e distinguir eventos RFID de confirmação humana.'],
       ['POST /api/v1/baggage/{id}/transition', 'GET /api/v1/baggage',
        'GET /api/v1/baggage-belts', 'PUT /api/v1/baggage-belts/{id}'],
       ['Uma operação aceite aparece no estado devolvido por nova consulta.',
        'Um voo que não pertence à reserva e uma transição incompatível são rejeitados de forma clara.',
        'A descarga exige o voo carregado e não é inferida a partir de uma leitura RFID.',
        'Um conflito de versão solicita consulta antes de nova decisão.',
        'O estado de um tapete alterado pelo operador fica confirmado no servidor.'],
       'Ciclo de estados permitido e duas tentativas inválidas preparadas com o docente.',
       depends=['BAG-03'], priority='high')

ticket('BAG-05', 'G4', 'Relacionar bagagens com passageiros em falta e recuperar a sincronização',
       'O supervisor precisa de colaborar com o embarque e agir sobre bagagens de passageiros ausentes.',
       'A aplicação relaciona o manifesto com as bagagens e mantém um quadro recuperável após falhas.',
       ['Consultar a lista do voo e relacionar reservas, passageiros e bagagens carregadas.',
        'Registar ocorrências e coordenar decisões com a equipa do embarque.',
        'Atualizar por REST, com eventos opcionais, sem perder a vista bruta.'],
       ['GET /api/v1/boarding/flights/{id}/manifest', 'GET /api/v1/baggage',
        'GET/POST /api/v1/incidents', 'Evento opcional BaggageTrackingUpdated'],
       ['Cada aviso identifica passageiro em falta, reserva, bagagem e voo.',
        'Uma decisão de descarga usa o endpoint do departamento e não uma escrita no embarque.',
        'Após falha de rede, uma consulta recupera o estado confirmado.',
        'As aplicações de bagagens e embarque chegam aos mesmos identificadores na demonstração.',
        'Testes de interpretação, README e revisão acompanham a entrega.'],
       'Cenário 15 e participação no percurso integrado de INT-01.',
       depends=['BAG-04'], stage=3, kind='integration')

ticket('MAN-01', 'G5', 'Consultar frota, modelos e historial de manutenção',
       'O técnico precisa de compreender a configuração e a disponibilidade de cada aeronave.',
       'A aplicação apresenta frota, avarias e intervenções relacionadas.',
       ['Utilizar o exemplo comum para consumir a API com o perfil de manutenção.',
        'Relacionar aeronaves, modelos, companhias, avarias e tarefas.',
        'Distinguir disponibilidade confirmada, avaria em aberto e intervenção planeada.'],
       ['GET /api/v1/aircraft', 'GET /api/v1/aircraft-models', 'GET /api/v1/aircraft-faults',
        'GET /api/v1/maintenance-records', 'GET /api/v1/maintenance-tasks'],
       ['Uma aeronave pode ser localizada e consultada com os seus registos relacionados.',
        'A listagem percorre páginas e diferencia estados operacionais.',
        'Histórico concluído e trabalho pendente são apresentados de forma distinta.',
        'A aplicação trata ausência de histórico e erro de comunicação.'],
       'Demonstração com aeronave disponível e com avaria em aberto.',
       depends=['BASE-01'], stage=1, priority='high')

ticket('MAN-02', 'G5', 'Apresentar séries de sensores com contexto temporal',
       'O técnico precisa de consultar leituras sem confundir sensores, unidades e ordem de receção.',
       'A aplicação apresenta séries por dispositivo e sensor, com período de análise selecionável.',
       ['Consultar dispositivos e leituras históricas com paginação e filtros de origem.',
        'Relacionar sensores com equipamento, unidade e timestamps.',
        'Apresentar ausência de dados, receções repetidas e estado offline de forma explícita.'],
       ['GET /api/v1/iot/devices', 'GET /api/v1/iot/devices/{id}/readings',
        'GET /api/v1/iot/devices/{id}/latest', 'GET /api/v1/iot/devices/{id}/status', 'GET /api/v1/sensor-types'],
       ['A vista distingue tipos de sensores e unidades sem misturar grandezas.',
        'O período selecionado determina as leituras consultadas e a paginação é respeitada.',
        'A origem e a receção são distinguíveis e as amostras usadas na análise são identificadas.',
        'Um dispositivo offline e uma série vazia não produzem valores inventados.',
        'A aplicação usa JWT para consultar; as chaves dos dispositivos ficam na infraestrutura.'],
       'Demonstração de temperatura e outra grandeza, incluindo sensor indisponível do cenário 11.',
       depends=['MAN-01'])

ticket('MAN-03', 'G5', 'Calcular médias, tendências e indicadores de anomalia',
       'O técnico precisa de distinguir variação normal, pico isolado e evolução progressiva.',
       'A aplicação calcula indicadores e explica as amostras e parâmetros usados.',
       ['Desenvolver médias móveis e análise de tendências na aplicação.',
        'Definir janela, limites educativos, tratamento de duplicados e mínimo de dados.',
        'Manter o histórico bruto disponível e identificar resultados insuficientes ou incertos.'],
       ['GET /api/v1/iot/devices/{id}/readings', 'GET /api/v1/iot/events', 'GET /api/v1/sensor-types'],
       ['Uma série fictícia pequena tem resultados de média esperados e calculados registados.',
        'Pico isolado e aumento progressivo produzem indicadores explicáveis e distintos.',
        'A janela e os limites aparecem com o resultado e podem ser configurados.',
        'Poucas amostras, lacunas e duplicados têm tratamento documentado.',
        'A interface indica que os limites são apenas de simulação educativa.'],
       'Testes do algoritmo e demonstração dos cenários 12 e 13.',
       depends=['MAN-02'], kind='algorithm', priority='high')

ticket('MAN-04', 'G5', 'Registar alertas, avarias e decisões de disponibilidade',
       'O responsável precisa de transformar uma análise numa ocorrência operacional confirmada quando decide intervir.',
       'A aplicação permite registar alertas e avarias e gerir a disponibilidade conforme as regras.',
       ['Apresentar a análise como proposta e pedir decisão do operador para escritas operacionais.',
        'Registar severidade educativa, mensagem e equipamento associado.',
        'Respeitar versões e as condições exigidas para voltar a disponibilizar uma aeronave.'],
       ['POST /api/v1/iot/alerts', 'PUT /api/v1/iot/alerts/{id}', 'POST /api/v1/aircraft-faults',
        'PUT /api/v1/aircraft-faults/{id}', 'PUT /api/v1/aircraft/{id}/availability?available=...&version=...'],
       ['Um alerta confirmado pode ser consultado e apresenta a sua justificação.',
        'Uma avaria criada torna visível a indisponibilidade confirmada pela API.',
        'A aplicação não afirma que pode repor disponibilidade enquanto existem impedimentos do servidor.',
        'Uma observação de sensor não altera silenciosamente o estado da aeronave.',
        'Uma conta de manutenção não atribui portas ou aeronaves a voos.'],
       'Demonstração de alerta, avaria e coordenação com operações no cenário 4.',
       depends=['MAN-03'], priority='high')

ticket('MAN-05', 'G5', 'Planear intervenções e apresentar prioridades justificadas',
       'O responsável precisa de organizar o trabalho técnico e justificar a ordem de intervenção.',
       'A aplicação apresenta prioridades calculadas e regista intervenções e tarefas decididas pelo operador.',
       ['Definir um critério educativo de prioridade com informação disponível e desempate documentado.',
        'Associar tarefas e plano à aeronave e acompanhar a conclusão.',
        'Respeitar conflitos com voos atribuídos e recuperar dados depois de falhas.'],
       ['GET/POST /api/v1/maintenance-records', 'PUT /api/v1/maintenance-records/{id}',
        'GET/POST /api/v1/maintenance-tasks', 'PUT /api/v1/maintenance-tasks/{id}', 'GET /api/v1/flights'],
       ['A prioridade é acompanhada dos fatores e limites usados no cálculo.',
        'Uma intervenção com tarefas fica confirmada e consultável.',
        'Planeamento incompatível com voos atribuídos é tratado como rejeição e exige coordenação.',
        'A conclusão e as condições de disponibilidade são apresentadas separadamente.',
        'A entrega inclui testes, README e demonstração com operações.'],
       'Casos de prioridade e participação na perturbação de INT-02.',
       depends=['MAN-04'], stage=3, kind='integration')

ticket('EMB-01', 'G6', 'Consultar reservas e preparar a lista de um voo',
       'O operador precisa de localizar reservas confirmadas e preparar o atendimento dos passageiros.',
       'A aplicação apresenta os passageiros e segmentos do voo, com dados necessários ao check-in.',
       ['Consumir a API pelo exemplo comum de autenticação e respeitar paginação.',
        'Relacionar reserva, segmento, passageiro e voo sem usar UUIDs fixos.',
        'Distinguir confirmação da reserva do estado de check-in e embarque.'],
       ['GET /api/v1/bookings', 'GET /api/v1/bookings/{id}/details',
        'GET /api/v1/boarding/flights/{id}/manifest', 'GET /api/v1/flights'],
       ['O operador seleciona um voo e localiza uma reserva ou passageiro.',
        'São apresentados os identificadores e estados necessários à operação seguinte.',
        'Reserva cancelada, lista vazia e falha de rede são distinguíveis.',
        'A aplicação utiliza a informação confirmada da API, sem criar um segundo cadastro central.'],
       'Consulta de voo, reserva confirmada e reserva indisponível para operação.',
       depends=['BASE-01'], stage=1, priority='high')

ticket('EMB-02', 'G6', 'Efetuar check-in e apresentar cartões com QR Code',
       'O operador precisa de validar a reserva e emitir um cartão que possa ser lido no embarque.',
       'A aplicação confirma check-in e gera a representação QR do identificador devolvido pela API.',
       ['Definir e justificar a organização dos grupos de prioridade.',
        'Usar Idempotency-Key por operação e respeitar estado do voo e reserva.',
        'Codificar no QR o identificador do cartão, sem passwords ou tokens.'],
       ['POST /api/v1/boarding/check-in', 'GET /api/v1/boarding-passes',
        'GET /api/v1/check-ins', 'GET /api/v1/boarding/validate/{identifier}'],
       ['Reserva confirmada num voo CheckIn permite uma operação válida.',
        'O cartão usa o identificador devolvido pelo servidor e o QR permite recuperá-lo.',
        'A prioridade apresentada corresponde ao critério da equipa e ao valor enviado.',
        'Repetir a mesma operação após timeout com a mesma chave não cria outro check-in.',
        'Check-in já existente, reserva inválida ou estado incompatível produzem indicação clara.'],
       'Check-in, leitura do QR e teste de repetição idempotente.',
       depends=['EMB-01'], priority='high')

ticket('EMB-03', 'G6', 'Ler cartões e confirmar embarques sem reutilização',
       'O agente precisa de confirmar que o cartão pertence ao voo e ainda pode ser utilizado.',
       'A aplicação interpreta o QR e regista um único embarque confirmado por cartão.',
       ['Separar leitura do identificador, consulta de validação e confirmação de embarque.',
        'Confirmar apenas em voo Boarding e tratar a decisão final do servidor.',
        'Permitir introdução manual do identificador como alternativa de teste ao leitor.'],
       ['GET /api/v1/boarding/validate/{identifier}', 'POST /api/v1/boarding/board'],
       ['Um cartão do voo correto é confirmado e aparece como utilizado.',
        'Um cartão de outro voo, desconhecido ou já utilizado é identificado.',
        'Uma nova tentativa com chave distinta para cartão já usado recebe tratamento de conflito.',
        'A interface distingue leitura efetuada de embarque efetivamente confirmado.',
        'A ordem de atendimento respeita os grupos de prioridade e o desempate definidos pela equipa.'],
       'Casos de cartão válido, errado e duplicado; cenário 17 do docente.',
       depends=['EMB-02'], priority='high')

ticket('EMB-04', 'G6', 'Comparar listas e identificar ausentes com bagagem carregada',
       'O supervisor precisa de conhecer os passageiros em falta e as consequências para a operação das bagagens.',
       'A aplicação apresenta listas e contadores coerentes, com ocorrências fundamentadas.',
       ['Comparar passageiros esperados e embarques confirmados por identificadores.',
        'Relacionar bagagens com reserva e passageiro e distinguir estado Loaded.',
        'Registar ocorrências do embarque e coordenar ações de bagagem com a equipa responsável.'],
       ['GET /api/v1/boarding/flights/{id}/manifest', 'GET /api/v1/baggage',
        'GET /api/v1/bookings/{id}/details', 'POST /api/v1/incidents'],
       ['As listas de esperados, embarcados e ausentes permitem explicar os contadores apresentados.',
        'Um embarque novo reduz a lista de ausentes após consulta.',
        'O aviso identifica a bagagem carregada de um passageiro ausente e o respetivo voo.',
        'A aplicação de embarque não tenta executar uma descarga com permissões de outro departamento.',
        'Os testes incluem nenhum embarcado, todos embarcados e passageiro ausente com bagagem.'],
       'Testes de comparação e demonstração conjunta com bagagens no cenário 15.',
       depends=['EMB-03'], kind='algorithm')

ticket('EMB-05', 'G6', 'Recuperar operações após falhas temporárias de comunicação',
       'O operador precisa de retomar trabalho sem duplicar check-ins ou embarques quando desconhece o resultado de um pedido.',
       'A aplicação distingue operações pendentes e confirmadas e reconcilia o estado com a API.',
       ['Conservar dados da operação lógica e a mesma Idempotency-Key para repetição.',
        'Consultar o estado do servidor e tratar 401, 409, 429 e 503 com mensagens e tentativas limitadas.',
        'Se persistir pendências localmente, excluir credenciais e tokens desses ficheiros.'],
       ['POST /api/v1/boarding/check-in', 'POST /api/v1/boarding/board',
        'GET /api/v1/boarding/validate/{identifier}', 'GET /api/v1/boarding/flights/{id}/manifest'],
       ['Uma operação sem resposta é apresentada como pendente, não como embarque confirmado.',
        'Uma repetição conserva a chave e o corpo da operação original.',
        'A reconciliação após recuperação não cria dois embarques.',
        'A aplicação evita ciclos de tentativas sem limite e recupera a sessão quando necessário.',
        'README, roteiro de falhas e revisão do colega acompanham a entrega.'],
       'Cenários 18 e 19 configurados pelo docente, incluindo perda de resposta após confirmação.',
       depends=['EMB-04'], stage=3, kind='integration')

ticket('INT-01', 'Integração', 'Demonstrar o percurso da reserva ao embarque',
       'A direção precisa de confirmar que as aplicações cooperam com os mesmos dados.',
       'Uma demonstração conjunta acompanha um passageiro fictício e a sua bagagem numa viagem.',
       ['Coordenação da equipa G3; participação de G1, G2, G4 e G6.',
        'O docente prepara voo futuro, aeronave, porta e estados adequados.',
        'Cada equipa executa apenas as operações do seu departamento.'],
       ['Contratos de reservas, passageiros, operações, bagagens e embarque já usados nos tickets relacionados.'],
       ['A reserva confirmada é consultável pela aplicação do embarque.',
        'A bagagem associada à reserva aparece na aplicação responsável.',
        'Operações coloca o voo nos estados necessários e as aplicações atualizam a consulta.',
        'Check-in e embarque referem o mesmo passageiro, segmento e voo.',
        'A turma apresenta evidências relacionadas por identificadores e regista problemas como tickets.'],
       'Roteiro conjunto, identificadores fictícios da execução e ligações às entregas de cada equipa.',
       depends=['OPS-04', 'PAX-02', 'RES-05', 'BAG-04', 'EMB-04'], stage=3, kind='integration', priority='high')

ticket('INT-02', 'Integração', 'Responder a uma perturbação operacional e recuperar o serviço',
       'A direção precisa de avaliar o comportamento das aplicações quando a operação e a comunicação mudam.',
       'Uma demonstração coordenada mostra o impacto de uma avaria ou atraso e a recuperação de uma falha.',
       ['Coordenação de G1 com participação dos seis grupos.',
        'O docente ativa cenários e comunica os dados de teste acordados.',
        'Usar apenas as operações permitidas e manter propostas distintas de decisões confirmadas.'],
       ['Consultas REST dos módulos e eventos SignalR opcionais.',
        'Ativação de cenários no painel do docente, sem conceder administração aos alunos.'],
       ['Manutenção identifica e regista uma situação que interessa às operações.',
        'Operações apresenta o impacto e submete uma decisão compatível.',
        'Passageiros e reservas consultam o estado atualizado e explicam consequências nas viagens.',
        'Embarque e bagagens mantêm listas e estados coerentes.',
        'Uma falha temporária não produz confirmação falsa nem duplicação de operação.',
        'A revisão conjunta regista o que funcionou, o que falhou e as próximas ações concretas.'],
       'Roteiro com resultados esperados/obtidos e issues de correção ligadas à demonstração.',
       depends=['OPS-05', 'PAX-05', 'RES-05', 'BAG-05', 'MAN-05', 'EMB-05', 'INT-01'],
       stage=3, kind='integration', priority='high')

STAGES = {
    1: 'M1 Consulta e compreensão dos dados',
    2: 'M2 Decisão e operação',
    3: 'M3 Integração e entrega',
}
TEAM_LABELS = {'Coordenação': 'team:coordination', 'Integração': 'team:integration',
               **{f'G{i}': f'team:g{i}' for i in range(1, 7)}}


def render(t):
    def bullets(items, check=False):
        return '\n'.join(('- [ ] ' if check else '- ') + item for item in items)
    dependencies = ', '.join(f'`{key}`' for key in t['depends']) or 'Sem dependências de implementação.'
    return f'''# [{t['key']}] {t['title']}

**Equipa:** {t['team']}  
**Etapa:** {STAGES[t['stage']]}  
**Prioridade:** {'Alta' if t['priority'] == 'high' else 'Normal'}  
**Responsável e revisor:** atribuir na reunião de trabalho.

## Necessidade do utilizador

{t['need']}

## Resultado esperado

{t['outcome']}

## Âmbito do trabalho

{bullets(t['scope'])}

## Contratos e dados disponíveis

{bullets(t['api'])}

Consultar o Swagger, `docs/API_REFERENCE.md` e `docs/BUSINESS_RULES.md` para
campos, paginação, estados e permissões. Os endereços acima são caminhos de API;
o docente fornece a base da instalação e as contas em privado.

## Critérios de aceitação

{bullets(t['acceptance'], check=True)}

## Dependências

{dependencies}

Os identificadores do backlog não são números de issues. Depois da publicação,
relacionar as issues reais e as entregas dos repositórios envolvidos.

## Evidências para revisão

{t['evidence']}

Relacionar o pull request ou a entrega, indicar como executar a aplicação e
apresentar os resultados esperados e obtidos. O colega revê antes da demonstração.

## Limites da tarefa

O resultado pertence à aplicação cliente ou à coordenação descrita neste ticket.
A API, a base central, as contas e o simulador são fornecidos pela infraestrutura.
As escolhas de implementação e os algoritmos pertencem à equipa. Usar dados
fictícios e preservar credenciais, tokens e configurações internas fora do Git.
'''


def generate():
    keys = [t['key'] for t in TICKETS]
    assert len(keys) == len(set(keys))
    for t in TICKETS:
        assert all(dep in keys for dep in t['depends']), t['key']
    folder = DEST / 'tickets'
    folder.mkdir(parents=True, exist_ok=True)
    publication_file = DEST / 'github-publication.json'
    publication = json.loads(publication_file.read_text(encoding='utf-8')) if publication_file.exists() else {}
    published_issues = publication.get('issues', {})
    published = publication.get('publication_status') == 'published' and all(key in published_issues for key in keys)
    manifest = []
    for t in TICKETS:
        file = f'tickets/{t["key"]}.md'
        (DEST / file).write_text(render(t), encoding='utf-8')
        entry = dict(key=t['key'], title=f'[{t["key"]}] {t["title"]}',
                             file=file, team=t['team'],
                             labels=[TEAM_LABELS[t['team']], 'type:' + t['kind'], 'priority:' + t['priority']],
                             milestone=STAGES[t['stage']], depends_on=t['depends'])
        if t['key'] in published_issues:
            issue = published_issues[t['key']]
            entry['github_issue'] = {'number': issue['number'], 'url': issue['html_url']}
        manifest.append(entry)
    (DEST / 'tickets.json').write_text(json.dumps({
        'schema_version': 1,
        'repository': 'https://github.com/EPT-Daniel/Airpor-EPT',
        'publication_status': 'published' if published else 'prepared',
        'tickets': manifest,
    }, ensure_ascii=False, indent=2) + '\n', encoding='utf-8')
    rows = '\n'.join(f'| [{t["key"]}](tickets/{t["key"]}.md) | {t["team"]} | {t["title"]} | M{t["stage"]} | {", ".join(t["depends"]) or "—"} |' for t in TICKETS)
    if published:
        board = publication['project']['board_url']
        publication_note = f'As {len(TICKETS)} issues estão publicadas. O [quadro Kanban]({board}) organiza as mesmas issues por estado.\n\n'
        publication_note += '\n'.join(f'- [{ticket["key"]} — issue #{published_issues[ticket["key"]]["number"]}]({published_issues[ticket["key"]]["html_url"]})' for ticket in TICKETS)
    else:
        publication_note = 'Os ficheiros locais e `tickets.json` estão preparados para publicação; a\nexistência destes ficheiros não significa que as issues já foram criadas.\nOs números e URLs reais devem ser registados depois da criação confirmada.'
    (DEST / 'BACKLOG.md').write_text(f'''# Backlog de implementação das aplicações dos alunos

O backlog contém {len(TICKETS)} tickets: uma tarefa de coordenação, cinco por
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
{rows}

## Publicação no GitHub

O destino indicado é [EPT-Daniel/Airpor-EPT](https://github.com/EPT-Daniel/Airpor-EPT).
{publication_note}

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
''', encoding='utf-8')
    print(f'Generated {len(TICKETS)} tickets, manifest and backlog index.')


if __name__ == '__main__':
    generate()
