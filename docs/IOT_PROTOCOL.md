# Protocolo IoT

ESP32 e simulador usam exatamente o mesmo JSON via HTTP/HTTPS. Ingestão aceita
`X-API-Key` individual, não JWT. Consultas usam JWT. O identificador e a chave
do dispositivo são fornecidos pelo administrador; a chave é privada e nunca
é devolvida pelas consultas.

| Método | Endpoint /api/iot |
|---|---|
| POST | /telemetry, /heartbeat, /events |
| GET | /devices, /devices/{id}, /devices/{id}/latest |
| GET | /devices/{id}/readings, /devices/{id}/status |
| GET | /events, /alerts |
| POST/PUT | /alerts, /alerts/{id} (Maintenance) |

Exemplo POST telemetry (202):
```json
{
  "deviceId":"11111111-1111-4111-8111-111111111111",
  "eventId":"22222222-2222-4222-8222-222222222222",
  "sequence":12,
  "sourceTimestamp":"2026-11-30T10:15:00Z",
  "metrics":[
    {"sensorType":"temperature","value":22.4,"unit":"C"},
    {"sensorType":"humidity","value":48.0,"unit":"%"}
  ]
}
```

Usar a data UTC real no envio. Origem aceita atraso até um ano e avanço máximo
de cinco minutos. Até 32 métricas e 64 KiB/pedido. UUID não vazio, sequência
inteira não negativa, valores finitos, tipo habilitado, unidade exata e limites
físicos configurados. Validação da mensagem é atómica. O equipamento
ou localização da leitura é copiado da associação do dispositivo autenticado.

Heartbeat tem o mesmo envelope, sem metrics. Eventos acrescentam kind e payload:
```json
{"deviceId":"UUID","eventId":"UUID","sequence":13,"sourceTimestamp":"UTC","kind":"RFID","payload":{"rfidTag":"EPT-RFID-000001","locationId":"UUID"}}
```

UUIDs e UTC acima são marcadores a substituir. Payload é preservado mesmo se o
tag RFID for desconhecido/incorreto. Se tag/localização existirem, é acrescentado
um BaggageTrackingEvent; nenhuma leitura muda automaticamente o estado da bagagem.

ReceiptId é a PK da receção, EventId é o ID externo fornecido pelo dispositivo.
Repetições mantêm EventId, sequence e origem: nova receção com Duplicate=true,
novas leituras brutas. Nenhuma leitura é descartada por estar fora de ordem.
`CreatedAt` é receção UTC, `SourceTimestamp` é origem UTC. Leituras históricas
aceitam paginação e from/to sobre origem. Latest usa o maior timestamp de origem,
não a última mensagem a chegar. Preservação permite aos alunos deduplicar/analisar.

Estado online: enabled e heartbeat/leitura nos últimos max(30,3×interval) segundos.
SensorOffline é notificado pelo worker. O intervalo de envio é definido na configuração do dispositivo.

Tipos iniciais: temperature/C, humidity/%, wind-speed/m/s, wind-direction/deg,
visibility/m, pressure/hPa, vibration/mm/s, fuel/%, weight/kg, rfid/count,
people/count, gate-occupancy/bool, belt-state/bool, equipment-state/bool.
`sensor-types` contém os limites e o estado de cada tipo. Métricas de tipos
desativados são rejeitadas.

