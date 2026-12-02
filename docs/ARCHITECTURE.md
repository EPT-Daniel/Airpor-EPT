# Arquitetura

Monólito modular .NET 10. API e painel partilham o processo, os serviços e a base
de dados. Admin é uma Razor Class Library; não possui servidor nem base de dados
independentes. O simulador depende apenas dos DTOs da biblioteca Application e
envia HTTP como qualquer ESP32. Não contém algoritmos das aplicações dos alunos.

```mermaid
flowchart LR
  Alunos[Aplicações C# dos alunos] -->|JWT REST / SignalR| Nginx
  ESP32 -->|X-API-Key HTTP JSON| Nginx
  Simulador -->|mesmo contrato HTTP| API
  Docente -->|cookie e antiforgery| Nginx
  Nginx --> API[Airport.Api + Airport.Admin]
  API --> Serviços[Airport.Infrastructure]
  Serviços --> Contratos[Airport.Application]
  Serviços --> SQLite[(SQLite WAL persistente)]
  Contratos --> Domínio[Airport.Domain]
```

Controllers tratam HTTP, DTOs validam contratos, serviços aplicam autorização e
regras. Catálogo de recursos é uma whitelist: não expõe tipos arbitrários nem
permite editar hashes, estados críticos, timestamps, IDs ou reservas diretamente.
`GET /api/v1/resources` descreve os campos editáveis e o departamento de cada
recurso. Operações críticas têm Controllers e DTOs específicos.

Uma `WriteCoordinator` singleton serializa secções de escrita nesta instância;
transações SQLite e índices únicos garantem integridade final. O gate inclui
reset, expiração e manutenção periódica. O token `Version` é concorrência
otimista gerida pela aplicação, incrementado a cada alteração. Não escalar a API
horizontalmente com este desenho. Leituras permanecem concorrentes com WAL.

JWT para clientes, PBKDF2 do PasswordHasher para passwords, SHA-256 de chaves
aleatórias de 256 bits para dispositivos. Login falhado bloqueia conta
temporariamente. Alterações à conta invalidam tokens/sessões. O painel recebe
cookie HttpOnly/SameSite Strict e exige antiforgery nas escritas. JWT não é
armazenado no browser do painel. CORS só aceita origens configuradas.

SignalR distribui por grupos determinados pelo servidor a partir do perfil;
clientes não têm método para escolher outro departamento. Eventos de UI não
substituem o registo persistente; REST permite recuperar após desconexão.

O worker periódico expira holds, assinala sensores offline e aplica retenção.
Cenários de avarias da API são limitados temporalmente, por grupo, e excluem o
docente. As alterações operacionais do cenário persistem até correção/reset;
o fim do cenário remove a injeção, não desfaz operações já confirmadas.

Referências técnicas: [EF Core migrations](https://learn.microsoft.com/ef/core/managing-schemas/migrations/),
[limites SQLite](https://learn.microsoft.com/ef/core/providers/sqlite/limitations)
e [Controllers ASP.NET Core 10](https://learn.microsoft.com/aspnet/core/tutorials/first-web-api?view=aspnetcore-10.0).
