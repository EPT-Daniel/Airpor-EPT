# Referência da API v1

Base canónica `/api/v1`; `/api` é alias estável da v1 para o protocolo ESP32.
JSON camelCase, enums como strings, datas UTC ISO-8601, UUIDs, cêntimos inteiros.
Swagger `/swagger` e OpenAPI `/swagger/v1/swagger.json` enumeram as operações,
schemas, parâmetros, autenticação e erros. `/health` é público.

Autenticar: `POST /api/v1/auth/login` com `{ "username":"...", "password":"..." }`.
Resposta: accessToken, expiresAt, role, username. Enviar
`Authorization: Bearer <accessToken>`. Nova autenticação após expiração; sem
refresh token persistente. Credenciais alteradas invalidam acesso anterior.
Login limitado a 10/min/IP; operações REST a 300/min/utilizador; ingestão IoT a
120/min/chave/IP. A conta bloqueia 5 minutos após cinco tentativas falhadas.

## Catálogo

`GET /resources` descreve recursos, campos editáveis, schemas e departamento.
Para cada recurso da tabela: GET `/{resource}`, GET `/{resource}/{id}`.
Os recursos mutáveis aceitam POST `/{resource}`, PUT `/{resource}/{id}` e DELETE
`/{resource}/{id}?version=N` quando as relações e preservação histórica o permitem.
POST devolve 201, PUT 200, DELETE 204. PUT é atualização parcial por campos
permitidos, com `version` obrigatório. Campos desconhecidos são rejeitados (400).

| Departamento | Recursos |
|---|---|
| Operations | airlines, airports, terminals, gates, flights |
| PassengerManagement | passengers, assistance-requests, service-counters, queue-entries |
| BookingManagement | fares, ancillary-services, waitlist, aircraft-seats |
| BaggageManagement | baggage, baggage-locations, baggage-tracking, baggage-belts |
| Maintenance | aircraft, aircraft-models, maintenance-records, maintenance-tasks, aircraft-faults |
| Todos (escrita só no próprio departamento) | incidents |
| Administrator | sensor-types, notifications |

Consulta apenas / escrita por operação específica: flight-status-history,
bookings, booking-segments, seat-reservations, tickets, booking-services,
boarding-passes, check-ins, boarding-events, sensor-readings, scenarios,
audit-logs, iot/devices, iot/events. Alertas em `/iot/alerts` (GET/POST/PUT).
Scenarios e audit-logs exigem Administrator; notifications só devolve as do
utilizador, exceto Administrator.

Paginação: `?page=1&pageSize=50` (1–200); resultado
`{items,total,pageNumber,pageSize}`. Pesquisa textual `search`, ordenação por
campo `sort` e `desc=true`, igualdade `filter=campo&value=valor`, receção entre
`from` e `to`. Todos os filtros são sobre campos válidos do schema, nunca SQL
recebido. Para voos, `filter=status&value=Scheduled`, `sort=departureUtc`.
Para origem/destino pode filtrar uma coluna e completar a seleção no cliente.

Exemplo de criação de passageiro:
```json
{"name":"Passageiro Fictício","documentNumber":"SIM-EXEMPLO","email":"exemplo@example.invalid","priority":0}
```

## Operações específicas

| Método e caminho (depois de /api/v1) | Corpo ou parâmetros |
|---|---|
| GET /auth/roles | Perfis disponíveis |
| GET/POST /auth/users | Administrator; criação username/password/role |
| PUT /auth/users/{id} | role, enabled, version, password opcional |
| PUT /flights/{id}/assignment | aircraftId, gateId (ambos anuláveis), version |
| POST /flights/{id}/transition | status, reason, delayMinutes, version |
| GET /flights/{id}/details | Voo, histórico e tarifas |
| GET /flights/{id}/seats | Lugares do modelo e disponibilidade |
| GET /gate-occupancy | from/to UTC, intervalos de utilização |
| GET /weather | Leituras meteorológicas brutas simuladas |
| GET /terminal-occupancy | Filas e leituras de pessoas brutas |
| GET /passengers/{id}/trips | Reservas, segmentos e voos |
| GET /passengers/transit | Segmentos de reservas com escalas |
| PUT /aircraft/{id}/availability | query: available, version |
| POST /bookings | passengerId, segments, expectedTotalCents, hold, services |
| GET /bookings/{id}/details | Reserva, segmentos, bilhetes, lugares e bagagens |
| POST /bookings/{id}/confirm | version |
| POST /bookings/{id}/cancel | version |
| POST /boarding/check-in | segmentId, priorityGroup |
| GET /boarding/validate/{identifier} | Cartão, segmento, reserva e validade |
| POST /boarding/board | identifier, flightId |
| GET /boarding/flights/{id}/manifest | Esperados, embarcados, em falta, bagagens e contadores |
| POST /baggage/{id}/transition | status, flightId, version |

Reserva, check-in e embarque exigem header `Idempotency-Key`. Exemplo de reserva:
```json
{"passengerId":"UUID","segments":[{"flightId":"UUID","seatId":"UUID"}],"expectedTotalCents":6500,"hold":true,"services":[]}
```

## IoT e administração

Os dez endpoints mínimos e os adicionais de provisionamento estão descritos em
[IOT_PROTOCOL](IOT_PROTOCOL.md). Administração JWT em `/admin/dashboard`,
`POST /admin/scenarios/{id}/activate`, `POST /admin/simulation/control?paused=true&seed=42`,
`POST /admin/reset`, `GET /admin/export`, `POST /admin/backup`.
Painel do browser é `/admin`, com cookie separado e antiforgery.

## Erros

Erros usam `application/problem+json`, com status/title e traceId quando capturados.
400 DTO/campo inválido; 401 autenticação; 403 departamento; 404 recurso;
405 escrita por endpoint errado; 409 unicidade, versão ou regra operacional;
413 mensagem maior que 64 KiB; 429 limite de pedidos; 503 escrita SQLite ocupada
ou falha temporária controlada. Os erros internos não revelam detalhes da base.
Uma constraint relacional inválida é 409. Repetir operação crítica após erro de
comunicação com a mesma chave de idempotência; consultar estado por REST.

## SignalR

Hub `/hubs/airport`, JWT obtido no login. Negociação HTTP usa Bearer; transportes
browser que exigem query enviam access_token apenas nesse caminho. Não registar
URLs com tokens nos sistemas de observabilidade. Canais são atribuídos pelo
servidor ao perfil; Administrator recebe todos.

| Eventos | Departamentos destinatários (além de Administrator) |
|---|---|
| FlightUpdated, FlightDelayed, FlightCancelled, GateChanged | Todos |
| AircraftUnavailable | Operations, Maintenance |
| BookingCreated, BookingCancelled | BookingManagement, Boarding |
| SeatAvailabilityChanged | BookingManagement (Boarding na criação) |
| BaggageTrackingUpdated | BaggageManagement, Boarding |
| SensorReadingReceived | Maintenance, Operations, BaggageManagement, PassengerManagement |
| SensorOffline | Maintenance, Operations |
| AlertCreated | Maintenance |
| PassengerCheckedIn | Boarding, PassengerManagement |
| PassengerBoarded | Boarding, BaggageManagement, PassengerManagement |
| IncidentCreated | Todos (cenários e criação de ocorrências) |

Eventos não têm garantia de entrega: reconsultar REST após reconexão. Todas as
operações podem funcionar apenas com polling REST; SignalR é opcional.
