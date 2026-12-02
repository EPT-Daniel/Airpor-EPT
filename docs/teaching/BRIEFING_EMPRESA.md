# Briefing de desenvolvimento Airport EPT

## Pedido da direção do aeroporto

A direção pretende disponibilizar seis aplicações para apoiar os departamentos
do aeroporto. Atualmente, a informação necessária encontra-se numa plataforma
central: voos, passageiros, reservas, bagagens, aeronaves e leituras dos
equipamentos. Cada departamento precisa de uma aplicação adaptada às suas
decisões e às suas operações diárias.

As vossas equipas foram selecionadas para desenvolver essas aplicações em C#.
Cada equipa é responsável por perceber as necessidades dos seus utilizadores,
conceber a interface, desenvolver a lógica de decisão e demonstrar que as suas
operações funcionam com os restantes departamentos.

O projeto é uma simulação educativa. Os passageiros e os dados operacionais são
fictícios; limites e indicadores não representam procedimentos certificados de
aviação.

## Plataforma disponibilizada pela empresa

A empresa disponibiliza uma API central, uma base de dados comum, controlo de
acesso, um simulador de equipamentos e um painel de supervisão. As aplicações
trocam informação com a plataforma através da API.

A plataforma guarda os dados e verifica as regras de integridade: um lugar não
pode ter duas reservas ativas, uma porta não pode receber atribuições
incompatíveis e um cartão de embarque não pode ser utilizado duas vezes.

As aplicações das equipas devem ajudar as pessoas a decidir o que fazer. Por
exemplo, a plataforma pode rejeitar uma atribuição de porta incompatível; cabe à
aplicação das operações identificar o conflito e apresentar uma proposta de
reorganização ao operador.

## Equipas e resultados esperados

### Equipa 1 Operações aeroportuárias

O responsável pelas operações precisa de acompanhar os voos, as portas e a
disponibilidade das aeronaves. Quando ocorre um atraso ou uma avaria, deve
conseguir perceber quais as atribuições afetadas e decidir como reorganizar a
operação.

A aplicação deve permitir consultar a situação dos voos, identificar conflitos
temporais, apresentar propostas de atribuição e registar as decisões do
operador. As propostas devem explicar o critério usado e respeitar a informação
disponível sobre horários, localização, capacidade e disponibilidade.

Uma entrega útil permitirá demonstrar um atraso, perceber o seu impacto e
submeter uma alternativa compatível, mantendo o histórico das operações.

### Equipa 2 Gestão de passageiros

O responsável pelo atendimento precisa de saber quem está à espera, quais os
pedidos de assistência e onde existe maior pressão sobre os balcões. Também
precisa de identificar passageiros com ligações que merecem atenção.

A aplicação deve permitir gerir passageiros e assistência, acompanhar filas,
aplicar prioridades justificadas, estimar tempos de espera e propor uma
distribuição pelos balcões disponíveis. Deve apresentar os dados que sustentam
as estimativas e distinguir informação confirmada de valores calculados.

Uma entrega útil permitirá demonstrar um aumento das filas e explicar como a
equipa propõe organizar o atendimento.

### Equipa 3 Reservas e bilhética

O agente de reservas precisa de encontrar opções de viagem, comparar
alternativas e reservar os lugares escolhidos pelo passageiro. Uma viagem pode
ter vários voos e o passageiro pode valorizar preço, duração ou número de
escalas.

A aplicação deve permitir pesquisar voos, construir opções com ligações,
comparar preços e durações, visualizar os lugares e gerir reservas. Deve
apresentar o preço calculado antes da confirmação e explicar os serviços
incluídos.

Uma entrega útil permitirá escolher uma viagem e um lugar, criar uma reserva
temporária, confirmar a compra e reagir quando outro operador ocupa entretanto
o mesmo lugar.

### Equipa 4 Gestão de bagagens

O responsável pelas bagagens precisa de acompanhar cada bagagem desde o registo
até à entrega. Os leitores RFID podem enviar leituras repetidas, atrasadas ou
fora de ordem. Uma leitura isolada pode não representar a posição atual da
bagagem.

A aplicação deve permitir registar bagagens, consultar os eventos originais,
reconstruir percursos e identificar situações que exigem investigação. Deve
explicar as inconsistências encontradas e distinguir uma suspeita calculada de
um estado operacional confirmado.

Uma entrega útil permitirá analisar um percurso com leituras inconsistentes,
sinalizar um possível encaminhamento incorreto e registar a confirmação de
carregamento ou descarregamento pelo operador autorizado.

### Equipa 5 Frota e manutenção

O responsável pela manutenção precisa de acompanhar a disponibilidade das
aeronaves e o comportamento dos equipamentos. As leituras incluem temperatura,
vibração, pressão e combustível, com qualidade e intervalos de receção variáveis.

A aplicação deve permitir consultar a frota e as intervenções, analisar séries
de leituras, calcular indicadores e identificar situações que merecem atenção.
Os critérios devem ser configuráveis e as conclusões devem indicar os dados
usados, a janela temporal e as limitações da análise.

Uma entrega útil permitirá distinguir um pico isolado de uma tendência,
apresentar uma proposta de intervenção e registar a decisão do responsável.

### Equipa 6 Check-in e embarque

O responsável pelo embarque precisa de validar reservas, organizar o atendimento
e acompanhar quem já embarcou e quem está em falta. A operação deve conseguir
recuperar de falhas de comunicação sem registar o mesmo embarque duas vezes.

A aplicação deve permitir efetuar check-in, apresentar cartões com QR Code,
interpretar os identificadores lidos e confirmar embarques. Deve organizar os
passageiros segundo prioridades justificadas e relacionar passageiros em falta
com as respetivas bagagens.

Uma entrega útil permitirá acompanhar um voo desde o check-in até à lista final
de passageiros e recuperar de uma falha temporária sem duplicar operações.

## Responsabilidades comuns

Cada equipa entrega uma aplicação independente em C#. A interface deve permitir
ao utilizador perceber o estado atual, as ações disponíveis, os resultados das
operações e os problemas que exigem intervenção.

A autenticação de utilizadores já existe na plataforma. A aplicação utiliza o
login existente e o token de acesso recebido, seguindo o exemplo comum do guia
técnico. Não existe uma sétima equipa responsável por construir autenticação.
As contas são fornecidas em privado pela supervisão; a criação de contas e a
gestão de permissões pertencem ao painel do docente.

As equipas consultam os dados necessários à integração e submetem alterações
no âmbito do seu departamento. As ligações à base de dados, a administração da
VM e o envio de telemetria pelo simulador pertencem à infraestrutura central.

As aplicações devem lidar com dados incompletos, respostas de erro, alterações
feitas por outros operadores e falhas temporárias. As decisões devem usar dados
identificados e atualizados; os resultados calculados devem ser apresentados
como propostas ou indicadores quando ainda não foram confirmados.

## Colaboração entre departamentos

Todos trabalham sobre o mesmo aeroporto. Uma alteração de porta efetuada pelas
operações interessa ao embarque. Uma reserva interessa ao check-in. Uma bagagem
carregada interessa ao embarque quando o passageiro está em falta. Uma aeronave
indisponível interessa às operações.

A troca de informação faz-se através dos dados da plataforma. Uma equipa não
deve depender de outra aplicação estar aberta para conseguir consultar a
informação já confirmada na API.

Quando uma equipa necessita de uma operação de outro departamento, deve
identificar a dependência e coordenar a demonstração com a equipa responsável.
A aplicação deve manter clara a diferença entre consultar informação de outro
departamento e ter autorização para a alterar.

## Primeira entrega acordada na reunião

Cada equipa deve sair da reunião com uma descrição do seu utilizador principal,
do problema que vai resolver e de uma primeira funcionalidade demonstrável.
Deve identificar os dados de que precisa e pelo menos uma dependência de outro
departamento.

O trabalho será distribuído em tickets no GitHub. Cada ticket descreve um
resultado concreto e as condições em que será aceite. A equipa escolhe a
implementação e explica as suas decisões na revisão.

O calendário, os responsáveis por cada tarefa e a data da primeira demonstração
serão registados pela supervisão após a discussão com as equipas.
