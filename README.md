# Airport EPT

Aplicação web única em .NET 10 e Razor Pages, com autenticação na API existente,
layout Tabler e seis módulos por implementar. A BASE-01 fornece apenas o arranque.

## Requisitos

- SDK .NET 10.
- Acesso à API e uma conta fornecida em privado.

## Executar

```bash
dotnet run --project src/Airport.Web
```

Abrir http://localhost:5180. A API está configurada em
`src/Airport.Web/appsettings.json`; a opção `AirportApi:BaseUrl` também pode ser
substituída pela variável de ambiente `AirportApi__BaseUrl`.
As credenciais são introduzidas no login e ficam fora do código e do Git.

## Estrutura

```text
src/Airport.Web/
  Authentication/     Login na API existente
  Navigation/         Entradas do menu comum
  Pages/Account/      Login e logout
  Pages/Shared/       Layout e elementos comuns
  Pages/Modules/      Operations, Passengers, Bookings, Baggage, Maintenance, Boarding
  wwwroot/            Tabler 1.8.0 e estilos
tests/Airport.Web.Tests/  Testes do arranque e da autenticação
```

Todos os perfis autenticados veem as seis páginas vazias. Cada par desenvolve as
chamadas de dados, os serviços, os ecrãs, as permissões da interface, as validações
e os algoritmos do seu módulo. A autorização da API permanece ativa.
Branches por ticket a partir de `develop`; pull requests para `develop`.

[Issues](https://github.com/EPT-Daniel/Airpor-EPT/issues) ·
[Kanban](https://github.com/users/EPT-Daniel/projects/2/views/1) ·
[Contratos da API](docs/API_REFERENCE.md) ·
[Regras de negócio](docs/BUSINESS_RULES.md)

Tabler é distribuído sob licença MIT; a licença está em
`src/Airport.Web/wwwroot/lib/tabler/LICENSE`.