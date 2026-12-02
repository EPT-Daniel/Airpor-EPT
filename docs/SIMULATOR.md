# Simulador HTTP de ESP32

Não acede ao SQLite. Cada dispositivo possui UUID/chave próprios, provisionados
no painel. Os cerca de 60 dispositivos do seed têm hashes de chaves aleatórias
irrecuperáveis; rode as chaves dos dispositivos a usar ou crie novos dispositivos.
Isso evita credenciais predefinidas no repositório.

Defina localmente `SIMULATOR_DEVICES` no `.env` com JSON
`[{"id":"UUID_PROVISIONADO","key":"CHAVE_DEVOLVIDA_UMA_VEZ"}]`.
Mantenha o ficheiro privado; nunca publique o seu conteúdo.

```bash
docker compose --profile simulator up -d --build
docker compose logs -f simulator
```

Execução local: `dotnet run --project src/Airport.IoT.Simulator`; configurar
SIMULATOR_API (default http://localhost:8080), SIMULATOR_DEVICES e SIMULATOR_SEED.
Um loop independente por dispositivo consulta `/devices/{id}/simulation`, envia
telemetry/heartbeat/events e respeita intervalo/pausa. Erros de transporte são
registados sem segredos; o loop continua após o intervalo.

Valores: temperatura, humidade, vibração, pressão, combustível, pessoas e peso.
Os outros tipos também podem ser enviados por ESP32 ou clientes HTTP conforme
o protocolo. Seed por dispositivo controla valores pseudoaleatórios. Reiniciar
com a mesma seed/configuração reproduz valores; UUIDs e relógio mudam.

Cenários 9–13 e parâmetros JSON:

| Parâmetro | Efeito |
|---|---|
| minimum, maximum | Faixa inicial da temperatura |
| trendPerReading | Incremento por sequência; cenário 12 usa 0.2 |
| spike | Pico a cada 12 sequências; cenário 13 usa 70 |
| communicationFailureRate | Probabilidade 0–1 de omitir transmissão |
| duplicateRate | Probabilidade de reenviar a mesma leitura; cenário 9 usa 1 |
| transmissionDelayMs | Atraso antes do envio, até 10 s |
| rfidTag, locationId | Identificação para eventos RFID 7–10 |

Exemplo: cenário 10 com tag e localização existentes envia eventos de origem
atrasada e sequências não monotónicas na chegada; cenário 9 reenvia o mesmo evento.
Cenário 11 omite leituras/heartbeat, permitindo observar SensorOffline. Cenário 5
aumenta contadores de pessoas; cenário 7 inclui indicação de rota incorreta.
Cenário 8 produz a ocorrência de investigação no servidor; o aluno interpreta o
histórico e as lacunas. Parâmetros físicos são educativos, sem algoritmos de
classificação estatística no servidor.

O docente pode pausar/retomar e alterar seed no dashboard. Retomar/reiniciar
incrementa a versão de controlo e reinicia os geradores mesmo com a mesma seed;
ativar um cenário 9–13 aplica a seed desse cenário. Dispositivos reais
continuam independentes da pausa do simulador.
