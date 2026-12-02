# Regras de negócio

- Todas as datas dos pedidos operacionais devem usar UTC (`Z`). Dinheiro é
  inteiro em cêntimos, peso operacional em gramas. Limites de sensores são
  educativos, não certificação de equipamento aeronáutico.
- Escritas pertencem ao departamento dono; Administrator pode operar todos.
  Consultas operacionais são partilhadas; utilizadores, auditoria e cenários são
  exclusivos do administrador. Notificações pessoais filtram pelo utilizador.
- PUT exige `version` atual; conflito devolve 409. PK/FK, unicidade e relações
  são verificadas pelo SQLite. Registos operacionais preservam histórico.
- Voos: Scheduled → Delayed/CheckIn/Cancelled; Delayed → Delayed/CheckIn/Cancelled;
  CheckIn → Boarding/Delayed/Cancelled; Boarding → Departed/Delayed/Cancelled;
  Departed → Arrived. Cancelled/Arrived são finais. Boarding e Departed exigem
  aeronave disponível e porta. As atribuições finais não são otimizadas pelo servidor.
- Porta ocupa [partida−45 min, partida+15 min); portas no aeroporto de origem,
  ativas e com capacidade adequada. Intervalos tangentes são permitidos.
  Aeronave deve pertencer à companhia e estar disponível, sem avaria ou
  manutenção pendente; não pode ter intervalos de voo sobrepostos.
- Atrasar desloca partida/chegada e valida conflitos; se necessário, o aluno
  liberta/reorganiza atribuições. Os cenários também validam compatibilidade
  antes de deslocar horários; os alunos propõem as reorganizações necessárias.
- Reservas de 1–8 segmentos, sem voo repetido; ligação exige mesmo aeroporto e
  pelo menos 30 minutos. Sem pesquisa automática de itinerários. Passageiro não
  pode reservar duas vezes o mesmo voo. Lugar deve existir no modelo atribuído.
- Preço validado no servidor: tarifa do voo/cabina (ou BaseFareCents) + suplemento
  do lugar + serviços adicionais. `expectedTotalCents` divergente resulta em 409.
- Índice único parcial impede dois lugares ativos para mesmo voo/lugar. Hold
  expira por configuração; limpeza periódica e antes de novas reservas liberta
  lugares. Confirmação emite bilhetes; cancelamento não é permitido após check-in.
- `Idempotency-Key` obrigatório em reserva/check-in/embarque (1–100 caracteres).
  Mesma chave, utilizador e corpo devolvem o resultado persistido; corpo diferente
  resulta em 409. Repetir após timeout com a mesma chave.
- Check-in exige reserva confirmada e voo CheckIn; gera cartão identificável.
  Embarque exige voo Boarding e cartão desse voo; `UsedAt` e índice único de
  BoardingEvent impedem reutilização. Repetição idempotente não embarca novamente.
- Bagagem: Registered → Accepted/Lost; Accepted → Loaded/Lost; Loaded →
  Unloaded/Lost; Unloaded → Loaded/Delivered/Lost; Lost → Accepted.
  Carregamento exige segmento da reserva e voo CheckIn/Boarding. Descarga exige
  o voo atualmente carregado. RFID bruto nunca confirma carregamento/descarga.
- Leituras duplicadas e fora de ordem são recebidas e preservadas em receções
  distintas com o mesmo EventId externo e indicador Duplicate. Timestamp de
  receção é CreatedAt; origem é SourceTimestamp. Latest ordena pela origem.
- Uma chave de dispositivo só autentica esse dispositivo. Chaves guardadas em
  hash; criação/rotação devolvem o segredo uma única vez. Desativação impede envio.
- Reset é transacional e conserva utilizadores e auditoria. Seed é idempotente,
  configurável e relativo à data UTC atual (voos do dia seguinte). A repetição
  dos valores pseudoaleatórios usa seed; UUIDs e relógio não são determinísticos.
