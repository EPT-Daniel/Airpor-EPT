# Base de dados e diagrama entidade-relacionamento

SQLite em ficheiro local; EF Core migrations versionadas em
`src/Airport.Infrastructure/Migrations`. `Id` UUID, `Version` é token de
concorrência e `CreatedAt` data UTC de receção/criação em todas as entidades.
Datas materializadas do SQLite são marcadas UTC; relações usam ON DELETE RESTRICT.
As tabelas seguem os nomes definidos pelo modelo/DbSet: Users, Roles, Flights,
Bookings, SeatReservations, IoTEvents, Airports, IoTDevices, SensorReadings;
as restantes usam o nome da entidade.
Não existe herança mapeada entre entidades: Entity só fornece campos comuns.

Unicidade: usernames, roles, códigos de aeroportos/companhias/portas,
matrículas, documento fictício do passageiro, modelo/número de lugar,
voo/número/data de partida, reserva/posição e reserva/voo, bilhete/segmento,
cartão/bilhete/identificador, check-in/segmento/cartão, embarque/cartão,
RFID de bagagem, código de sensor, tarifa/voo/cabina, lista de espera/voo/passageiro,
serviço/reserva e chave de idempotência/âmbito.

O índice parcial único de SeatReservation(FlightId,AircraftSeatId) WHERE Active=1
impede reservas duplicadas mesmo em concorrência. IoTEvent(DeviceId,EventId) é
indexado mas deliberadamente não único: conserva múltiplas receções. Índices em
timestamps, dispositivos, atribuições de voo, expiração e filas apoiam consultas.
CHECKs protegem rota, ordem de horários, preço não negativo, peso e limites dos
sensores; serviços validam as transições e as restrições entre várias tabelas.

Ligação: Foreign Keys=True; Default Timeout=15; WAL ativado no arranque. Migrações
e seed terminam antes de aceitar tráfego. Escritas são serializadas na instância,
com transações curtas, conflitos 409 e ocupação SQLite 503. Retenção de IoT é
configurável; backup usa a SQLite Backup API, não cópia de ficheiro em utilização.

```bash
dotnet tool restore
dotnet ef migrations list --project src/Airport.Infrastructure
dotnet ef migrations has-pending-model-changes --project src/Airport.Infrastructure
# Para evoluir o modelo, criar uma nova migration e rever o SQL antes de aplicar:
dotnet ef migrations add NomeDaAlteracao --project src/Airport.Infrastructure
```

O diagrama inclui todas as entidades e FKs declaradas. Gerar novamente com
`python3 scripts/generate-database-doc.py` após alterações ao modelo.

```mermaid
erDiagram
  Role {
    Guid Id PK
    int Version
    DateTime CreatedAt
    string Name
  }
  User {
    Guid Id PK
    int Version
    DateTime CreatedAt
    string Username
    string PasswordHash
    Guid RoleId FK
    bool Enabled
    int FailedAttempts
    DateTime LockedUntil
  }
  Airline {
    Guid Id PK
    int Version
    DateTime CreatedAt
    string Name
    string Code
  }
  AirportInfo {
    Guid Id PK
    int Version
    DateTime CreatedAt
    string Code
    string Name
    string City
  }
  Terminal {
    Guid Id PK
    int Version
    DateTime CreatedAt
    string Name
    Guid AirportId FK
    int Capacity
  }
  Gate {
    Guid Id PK
    int Version
    DateTime CreatedAt
    string Code
    Guid TerminalId FK
    int MaxCapacity
    bool Enabled
  }
  AircraftModel {
    Guid Id PK
    int Version
    DateTime CreatedAt
    string Name
    int Capacity
  }
  Aircraft {
    Guid Id PK
    int Version
    DateTime CreatedAt
    string Registration
    Guid ModelId FK
    Guid AirlineId FK
    bool Available
  }
  AircraftSeat {
    Guid Id PK
    int Version
    DateTime CreatedAt
    Guid AircraftModelId FK
    string Number
    string Cabin
    long SurchargeCents
  }
  Flight {
    Guid Id PK
    int Version
    DateTime CreatedAt
    string Number
    Guid AirlineId FK
    Guid OriginId FK
    Guid DestinationId FK
    Guid AircraftId FK
    Guid GateId FK
    DateTime DepartureUtc
    DateTime ArrivalUtc
    FlightState Status
    int DelayMinutes
    long BaseFareCents
  }
  FlightStatusHistory {
    Guid Id PK
    int Version
    DateTime CreatedAt
    Guid FlightId FK
    FlightState Status
    string Reason
  }
  Passenger {
    Guid Id PK
    int Version
    DateTime CreatedAt
    string Name
    string DocumentNumber
    string Email
    int Priority
  }
  PassengerAssistanceRequest {
    Guid Id PK
    int Version
    DateTime CreatedAt
    Guid PassengerId FK
    Guid FlightId FK
    string Description
    bool Completed
  }
  ServiceCounter {
    Guid Id PK
    int Version
    DateTime CreatedAt
    Guid TerminalId FK
    string Name
    bool Open
  }
  QueueEntry {
    Guid Id PK
    int Version
    DateTime CreatedAt
    Guid PassengerId FK
    Guid ServiceCounterId FK
    int Priority
    DateTime ServedAt
  }
  Booking {
    Guid Id PK
    int Version
    DateTime CreatedAt
    Guid PassengerId FK
    BookingState Status
    DateTime ExpiresAt
    long TotalCents
  }
  BookingSegment {
    Guid Id PK
    int Version
    DateTime CreatedAt
    Guid BookingId FK
    Guid FlightId FK
    int Position
    long FareCents
  }
  SeatReservation {
    Guid Id PK
    int Version
    DateTime CreatedAt
    Guid BookingSegmentId FK
    Guid FlightId FK
    Guid AircraftSeatId FK
    bool Active
  }
  Ticket {
    Guid Id PK
    int Version
    DateTime CreatedAt
    Guid BookingSegmentId FK
    string Number
  }
  BoardingPass {
    Guid Id PK
    int Version
    DateTime CreatedAt
    Guid TicketId FK
    string Identifier
    DateTime UsedAt
  }
  CheckIn {
    Guid Id PK
    int Version
    DateTime CreatedAt
    Guid BookingSegmentId FK
    Guid BoardingPassId FK
    int PriorityGroup
  }
  BoardingEvent {
    Guid Id PK
    int Version
    DateTime CreatedAt
    Guid BoardingPassId FK
    Guid FlightId FK
    Guid PassengerId FK
  }
  Baggage {
    Guid Id PK
    int Version
    DateTime CreatedAt
    Guid BookingId FK
    string RfidTag
    int WeightGrams
    BaggageState Status
    Guid LoadedFlightId FK
  }
  BaggageLocation {
    Guid Id PK
    int Version
    DateTime CreatedAt
    string Name
    Guid TerminalId FK
  }
  BaggageTrackingEvent {
    Guid Id PK
    int Version
    DateTime CreatedAt
    Guid BaggageId FK
    Guid LocationId FK
    Guid IoTEventId FK
    DateTime SourceTimestamp
    string Kind
  }
  BaggageBelt {
    Guid Id PK
    int Version
    DateTime CreatedAt
    Guid TerminalId FK
    string Name
    bool Running
  }
  MaintenanceRecord {
    Guid Id PK
    int Version
    DateTime CreatedAt
    Guid AircraftId FK
    DateTime PlannedAt
    DateTime CompletedAt
    string Description
  }
  MaintenanceTask {
    Guid Id PK
    int Version
    DateTime CreatedAt
    Guid MaintenanceRecordId FK
    string Description
    bool Completed
  }
  AircraftFault {
    Guid Id PK
    int Version
    DateTime CreatedAt
    Guid AircraftId FK
    string Description
    bool Resolved
  }
  IoTDevice {
    Guid Id PK
    int Version
    DateTime CreatedAt
    string Name
    string ApiKeyHash
    Guid AircraftId FK
    Guid LocationId FK
    bool Enabled
    DateTime LastSeenAt
    bool OfflineNotified
    int IntervalSeconds
  }
  SensorType {
    Guid Id PK
    int Version
    DateTime CreatedAt
    string Code
    string Unit
    double Minimum
    double Maximum
    bool Enabled
  }
  SensorReading {
    Guid Id PK
    int Version
    DateTime CreatedAt
    Guid DeviceId FK
    Guid IoTEventId FK
    Guid SensorTypeId FK
    long Sequence
    DateTime SourceTimestamp
    double Value
    string Unit
    Guid AircraftId FK
    Guid LocationId FK
  }
  IoTEvent {
    Guid Id PK
    int Version
    DateTime CreatedAt
    Guid DeviceId FK
    Guid EventId
    long Sequence
    DateTime SourceTimestamp
    string Kind
    string PayloadJson
    bool Duplicate
  }
  Alert {
    Guid Id PK
    int Version
    DateTime CreatedAt
    Guid DeviceId FK
    Guid AircraftId FK
    string Message
    int Severity
    bool Resolved
  }
  Incident {
    Guid Id PK
    int Version
    DateTime CreatedAt
    Guid PassengerId FK
    Guid FlightId FK
    Guid BaggageId FK
    string Description
    bool Resolved
    string Department
  }
  Notification {
    Guid Id PK
    int Version
    DateTime CreatedAt
    Guid UserId FK
    string Message
    bool Read
  }
  SimulationScenario {
    Guid Id PK
    int Version
    DateTime CreatedAt
    int Code
    string Name
    bool Active
    DateTime EndsAt
    string TargetRole
    string ParametersJson
    int Seed
  }
  SimulationControl {
    Guid Id PK
    int Version
    DateTime CreatedAt
    bool Paused
    int Seed
  }
  AuditLog {
    Guid Id PK
    int Version
    DateTime CreatedAt
    Guid UserId FK
    string Action
    string Resource
    string Detail
  }
  Fare {
    Guid Id PK
    int Version
    DateTime CreatedAt
    Guid FlightId FK
    string Cabin
    long PriceCents
  }
  AncillaryService {
    Guid Id PK
    int Version
    DateTime CreatedAt
    string Name
    long PriceCents
  }
  BookingAncillary {
    Guid Id PK
    int Version
    DateTime CreatedAt
    Guid BookingId FK
    Guid AncillaryServiceId FK
    long PriceCents
  }
  WaitlistEntry {
    Guid Id PK
    int Version
    DateTime CreatedAt
    Guid PassengerId FK
    Guid FlightId FK
    int Priority
  }
  IdempotencyRecord {
    Guid Id PK
    int Version
    DateTime CreatedAt
    string Scope
    string Key
    string RequestHash
    string ResponseJson
  }
  Role ||--o{ User : "RoleId"
  AirportInfo ||--o{ Terminal : "AirportId"
  Terminal ||--o{ Gate : "TerminalId"
  AircraftModel ||--o{ Aircraft : "ModelId"
  Airline ||--o{ Aircraft : "AirlineId"
  AircraftModel ||--o{ AircraftSeat : "AircraftModelId"
  Airline ||--o{ Flight : "AirlineId"
  AirportInfo ||--o{ Flight : "OriginId"
  AirportInfo ||--o{ Flight : "DestinationId"
  Aircraft o|--o{ Flight : "AircraftId"
  Gate o|--o{ Flight : "GateId"
  Flight ||--o{ FlightStatusHistory : "FlightId"
  Passenger ||--o{ PassengerAssistanceRequest : "PassengerId"
  Flight ||--o{ PassengerAssistanceRequest : "FlightId"
  Terminal ||--o{ ServiceCounter : "TerminalId"
  Passenger ||--o{ QueueEntry : "PassengerId"
  ServiceCounter ||--o{ QueueEntry : "ServiceCounterId"
  Passenger ||--o{ Booking : "PassengerId"
  Booking ||--o{ BookingSegment : "BookingId"
  Flight ||--o{ BookingSegment : "FlightId"
  BookingSegment ||--o{ SeatReservation : "BookingSegmentId"
  Flight ||--o{ SeatReservation : "FlightId"
  AircraftSeat ||--o{ SeatReservation : "AircraftSeatId"
  BookingSegment ||--o{ Ticket : "BookingSegmentId"
  Ticket ||--o{ BoardingPass : "TicketId"
  BookingSegment ||--o{ CheckIn : "BookingSegmentId"
  BoardingPass ||--o{ CheckIn : "BoardingPassId"
  BoardingPass ||--o{ BoardingEvent : "BoardingPassId"
  Flight ||--o{ BoardingEvent : "FlightId"
  Passenger ||--o{ BoardingEvent : "PassengerId"
  Booking ||--o{ Baggage : "BookingId"
  Flight o|--o{ Baggage : "LoadedFlightId"
  Terminal ||--o{ BaggageLocation : "TerminalId"
  Baggage ||--o{ BaggageTrackingEvent : "BaggageId"
  BaggageLocation ||--o{ BaggageTrackingEvent : "LocationId"
  IoTEvent o|--o{ BaggageTrackingEvent : "IoTEventId"
  Terminal ||--o{ BaggageBelt : "TerminalId"
  Aircraft ||--o{ MaintenanceRecord : "AircraftId"
  MaintenanceRecord ||--o{ MaintenanceTask : "MaintenanceRecordId"
  Aircraft ||--o{ AircraftFault : "AircraftId"
  Aircraft o|--o{ IoTDevice : "AircraftId"
  BaggageLocation o|--o{ IoTDevice : "LocationId"
  IoTDevice ||--o{ IoTEvent : "DeviceId"
  IoTDevice ||--o{ SensorReading : "DeviceId"
  IoTEvent ||--o{ SensorReading : "IoTEventId"
  SensorType ||--o{ SensorReading : "SensorTypeId"
  Aircraft o|--o{ SensorReading : "AircraftId"
  BaggageLocation o|--o{ SensorReading : "LocationId"
  IoTDevice o|--o{ Alert : "DeviceId"
  Aircraft o|--o{ Alert : "AircraftId"
  Passenger o|--o{ Incident : "PassengerId"
  Flight o|--o{ Incident : "FlightId"
  Baggage o|--o{ Incident : "BaggageId"
  User ||--o{ Notification : "UserId"
  User o|--o{ AuditLog : "UserId"
  Flight ||--o{ Fare : "FlightId"
  Booking ||--o{ BookingAncillary : "BookingId"
  AncillaryService ||--o{ BookingAncillary : "AncillaryServiceId"
  Passenger ||--o{ WaitlistEntry : "PassengerId"
  Flight ||--o{ WaitlistEntry : "FlightId"
```
