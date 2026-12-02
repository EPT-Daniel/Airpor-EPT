# Guia do docente

Entre em `/admin` com a conta Administrator. A primeira password vem da variável
ADMIN_PASSWORD local; não existe credencial fixa no repositório. O cookie de
sessão expira em 30 minutos e as operações exigem antiforgery.

O dashboard mostra voos, passageiros, dispositivos, leituras e cenários. Pausar
afeta o simulador por polling; não impede dispositivos físicos de enviar dados.
Retomar com outra seed reinicia os geradores pseudoaleatórios. Exportar devolve
JSON sem passwords ou hashes de chaves; backup cria ficheiro consistente no
diretório de backups. A reposição exige escrever REPOR e conserva utilizadores,
permissões e auditoria.

Os módulos laterais consultam/pesquisam registos paginados. Selecione uma linha
para carregar ID e campos editáveis no editor. O resultado da escrita inclui a
nova version; consulte novamente após conflitos. Recursos adicionais, incluindo
sensor-types, tarifas, balcões e manutenção, estão no seletor «Outro recurso».
Transições de voo, atribuições e operações de embarque têm contratos específicos
no Swagger, evitando contornar regras pelo editor.

Utilizadores: criar com username, password, role; atualizar com role, enabled,
version e password opcional. Existem duas contas distintas por departamento.
As passwords iniciais podem partilhar a configuração de bootstrap; atribua
passwords individuais antes da aula. O painel não revela hashes e não permite
que o docente remova o seu próprio acesso administrativo.

Dispositivos: criar ou selecionar existente; configurar enabled e intervalSeconds
(1–3600) com version. «Rodar chave» devolve uma nova chave uma única vez. Guarde-a
localmente no firmware/configuração do simulador e limpe o resultado no painel.
Ativar/desativar um tipo em sensor-types altera os sensores aceites.

## Cenários

Defina duração (1–3600 segundos), grupo alvo opcional, seed e parâmetros JSON.
O grupo alvo restringe as falhas HTTP 18/19. Os dados operacionais e sensores
continuam partilhados entre departamentos, como na operação normal.
As ativações e os registos produzidos são auditados. A expiração desativa a
injeção; não apaga bagagens, filas ou estados já confirmados. Use reset para
regressar ao aeroporto inicial.

| Código | Efeito e uso pedagógico |
|---|---|
| 1 | Atrasa vários voos, preservando compatibilidade das atribuições |
| 2 | Cancela um voo e regista histórico |
| 3 | Cria dois voos sem atribuição, com o mesmo horário e porta proposta nos parâmetros; atribuições incompatíveis continuam rejeitadas |
| 4 | Cria avaria e indisponibiliza aeronave |
| 5 | Aumenta filas de um terminal e contadores do simulador |
| 6 | Acrescenta entradas de atendimento com prioridades |
| 7 | Regista rota incorreta de bagagem; simulador aceita tag/localização |
| 8 | Cria ocorrência de possível extravio para análise do histórico |
| 9 | Simulador reenvia o mesmo envelope; rfidTag/locationId ativam RFID |
| 10 | Simulador envia timestamps antigos e chegada fora de ordem |
| 11 | Simulador omite leituras/heartbeat até expiração |
| 12 | Temperatura aumenta progressivamente |
| 13 | Picos isolados periódicos de temperatura |
| 14 | Sinaliza reserva com ligação para avaliação de risco |
| 15 | Prepara passageiro ausente e bagagem carregada |
| 16 | Executa duas reservas temporárias concorrentes do mesmo lugar pelos serviços reais, com contextos/chaves distintos; auditoria ReservationRace contém 201/409 |
| 17 | Prepara cartão já utilizado para testar 409 com nova chave |
| 18 | Latência até 5 s, com falha 503 opcional: latencyMs/unavailable |
| 19 | Resposta controlada: status 400/401/403/409/429/503 |

Exemplo 18: `{"latencyMs":1500,"unavailable":false}`. Exemplo 19:
`{"status":429}`. Falhas 18/19 só afetam pedidos REST autenticados de alunos;
login, painel, Administrator, ingestão IoT e health continuam acessíveis.
Para 9–13, ver parâmetros em [SIMULATOR](SIMULATOR.md). Dispositivos físicos
não passam a simular falhas só porque o cenário foi ativado.

O painel usa polling a cada 15 segundos no dashboard. Estado detalhado dos
dispositivos em `/api/iot/devices/{id}/status`; `/health` mede acesso SQLite,
`docker compose ps` e logs verificam os restantes processos. Nenhum algoritmo de
otimização ou análise estatística dos alunos é executado pelo painel.
