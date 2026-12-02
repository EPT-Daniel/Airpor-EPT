# Guia de integração da aplicação única

O servidor disponibiliza dados e regras comuns. Todos os pares desenvolvem uma
única aplicação web .NET 10 com Tabler, uma interface comum e um módulo por departamento.
O login, o logout, a sessão e o layout Tabler são fornecidos como arranque mínimo;
cada par desenvolve as chamadas à API, os serviços e os ecrãs do seu módulo.
A BASE-01 está atribuída
a EPT-Daniel, que disponibiliza a base e páginas vazias para os módulos. Cada par
desenvolve as funcionalidades e os algoritmos do seu departamento. Cada entrega compila e
é demonstrada dentro da aplicação comum. Não estão incluídos mapas interativos, pesquisa de itinerários,
otimização de portas, priorização de filas, estatística, QR Codes ou algoritmos
dos trabalhos. O administrador fornece o endereço do servidor e as contas do departamento.

## Permissões da interface — trabalho das equipas

A base fornece o login, o logout, a sessão, o perfil e o apoio HTTP mínimo à autenticação,
mas mostra os seis acessos a páginas vazias sem filtragem por perfil. Cabe aos
alunos implementar as permissões dos menus, ecrãs, botões e ações de cada módulo,
com uma política de navegação comum acordada entre os seis pares.

As regras devem refletir os contratos do servidor: ter permissão de consulta
não implica ter permissão de escrita. Cada par demonstra uma operação permitida
e uma ação indisponível para um perfil sem autorização, incluindo acesso direto
ao ecrã. Tratar 401 como sessão inválida/expirada e 403 como permissão insuficiente.
As verificações da API permanecem ativas; esconder um botão é apenas parte da
interface e não substitui a autorização no servidor.

## REST com HttpClient e JSON

Trechos de utilização, não uma aplicação completa:

```csharp
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

using var http = new HttpClient { BaseAddress = new Uri(apiUrl) };
// username/password recebidos do utilizador; nunca colocar segredos no código.
var login = await http.PostAsJsonAsync("api/v1/auth/login", new { username, password });
login.EnsureSuccessStatusCode();
var token = await login.Content.ReadFromJsonAsync<JsonElement>();
http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
    "Bearer", token.GetProperty("accessToken").GetString());
var page = await http.GetFromJsonAsync<JsonElement>(
    "api/v1/flights?page=1&pageSize=50&sort=departureUtc");
foreach (var flight in page.GetProperty("items").EnumerateArray())
    Console.WriteLine(flight.GetProperty("number").GetString());
```

Percorra páginas até atingir total; não assumir que a primeira contém todos os
dados. DTOs tipados podem substituir JsonElement. Datas UTC devem ser convertidas
para hora local apenas na apresentação; enviar UTC com Z. Preços são cêntimos.
Os UUIDs vêm dos endpoints/seed e mudam quando o ambiente de dados é reposto.

## Escritas, concorrência e recuperação

Consulte `GET api/v1/resources` e Swagger. Escritas fora do seu departamento
devolvem 403. PUT inclui a version lida; se receber 409, volte a consultar e
reavalie a proposta. A API valida lugares, preço e compatibilidade; os alunos
calculam as propostas. Não tente escrever diretamente nas tabelas operacionais.

```csharp
using var request = new HttpRequestMessage(HttpMethod.Post, "api/v1/bookings");
var operationId = Guid.NewGuid().ToString(); // conservar para repetir esta operação
request.Headers.Add("Idempotency-Key", operationId);
request.Content = JsonContent.Create(new {
    passengerId, segments = new[] { new { flightId, seatId } },
    expectedTotalCents, hold = true, services = Array.Empty<Guid>()
});
using var result = await http.SendAsync(request);
if (!result.IsSuccessStatusCode) {
    var problem = await result.Content.ReadFromJsonAsync<JsonElement>();
    Console.WriteLine(problem.GetProperty("title").GetString());
}
```

Após timeout, repetir o mesmo corpo e Idempotency-Key com um novo objeto
HttpRequestMessage. Nova operação usa nova chave. A mesma chave com corpo
diferente dá 409. Reservas temporárias expiram; consulte estado. Após 401,
autentique novamente. Para 429, reduza ritmo; 503 pode ser temporário/cenário.

## SignalR opcional

Adicionar pacote Microsoft.AspNetCore.SignalR.Client compatível com .NET 10 à
aplicação comum, uma única vez. Os módulos usam a mesma ligação e sessão.
Exemplo de subscrição sem algoritmos do trabalho:

```csharp
using Microsoft.AspNetCore.SignalR.Client;
var connection = new HubConnectionBuilder()
    .WithUrl(new Uri(new Uri(apiUrl), "hubs/airport"), options => {
        options.AccessTokenProvider = () => Task.FromResult<string?>(accessToken);
    }).WithAutomaticReconnect().Build();
connection.On<JsonElement>("FlightUpdated", update => {
    Console.WriteLine(update.ToString());
});
await connection.StartAsync();
```

Atualize accessToken quando renovar autenticação. Perfil determina os eventos;
não é possível subscrever arbitrariamente outro departamento. Após reconexão,
consulte REST para sincronizar. Também pode usar apenas REST com polling paginado
em intervalos razoáveis. Eventos RFID incluem duplicados/atrasos intencionais;
os alunos interpretam esses dados nos seus módulos.

Consulte [API_REFERENCE](API_REFERENCE.md), [BUSINESS_RULES](BUSINESS_RULES.md) e
[IOT_PROTOCOL](IOT_PROTOCOL.md). Use [os exemplos HTTP](../requests/airport.http) como roteiro de testes,
sem guardar tokens ou passwords reais no repositório.
