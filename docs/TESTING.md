# Testes e validação

Testes xUnit usam WebApplicationFactory, servidor ASP.NET Core real no pipeline
de testes e **SQLite temporário em ficheiro**, com migrations, FKs e índices
reais. Cada teste repõe dados operacionais; o ficheiro é removido no fim do
fixture. Não é utilizado EF InMemory nem SQLite :memory:.

```bash
dotnet restore Airport.slnx
dotnet build Airport.slnx -c Release --no-restore
dotnet test Airport.slnx -c Release --no-build --logger "trx;LogFileName=airport.trx"
dotnet tool restore
dotnet ef migrations has-pending-model-changes --project src/Airport.Infrastructure
```

Cobertura: autenticação e ProblemDetails; os seis perfis sem escrita noutro
departamento; duas reservas simultâneas do mesmo lugar; idempotência e preço;
hold expirado; conflitos de aeronave/porta; versões e transições inválidas;
check-in/embarque e cartão duplicado; autenticação e não exposição de chaves
IoT; duplicados/fora de ordem; atomicidade de mensagem inválida; paginação,
filtros e integridade FK; persistência por nova ligação; reset com contas
preservadas; ativação dos 19 cenários; falhas por grupo com administrador
isento; antiforgery e sessão do painel; OpenAPI, assets e UTC; backup independente;
RFID sem mudança de estado; SignalR com isolamento de departamentos; rate limit.

O login rate limit do fixture é ampliado para isolar testes de autenticação. Um
teste separado configura limite baixo e verifica 429 real. A concorrência de
reservas envia dois pedidos HTTP em paralelo com chaves distintas e verifica
201/409, além da unicidade persistida.

## Validação observada em 2026-11-30

- SDK .NET 10.0.404 em Windows; projetos target net10.0 sem dependências Windows.
- Compilação Debug e Release: 0 avisos, 0 erros.
- xUnit Release: **27 aprovados, 0 falhas, 0 ignorados** (cerca de 20 segundos).
- Migration InitialAirport gerada pela ferramenta EF; sem alterações pendentes
  do modelo após introdução de UTC na materialização.
- `node --check` aprovou o JavaScript do painel.
- Auditoria NuGet com dependências transitivas: nenhum pacote com vulnerabilidade
  conhecida nas fontes consultadas na data da execução.

O ambiente local não tem Git nem Docker disponíveis no PATH; a pasta inicial
não era um repositório. Não foi possível criar branch derivada de develop.
Não houve push/merge nem modificação de proteções/CODEOWNERS. O workflow GitHub
Actions está preparado para o repositório real; a execução do workflow ainda
não ocorreu.

Foi posteriormente realizada instalação numa VM Ubuntu 24.04 LTS, com Docker
29.10.1 e Compose 5.8.1. Imagens compiladas na VM e **27 testes aprovados em
Linux, sem falhas** (57 segundos). API, Nginx e simulador com 60 dispositivos
ativos; health, painel, OpenAPI e CSS responderam HTTP 200 através da rede.
O login real do painel com cookie foi validado. O script de backup produziu uma
base com integrity_check=ok e sem violações de FKs. Reiniciar e recriar o
contentor da API conservou os dados. O .env remoto ficou com permissões 600;
chaves de dispositivo e credenciais não foram copiadas para o repositório.

Os logs Docker têm rotação (10 MB por ficheiro, três ficheiros por serviço).
A retenção IoT mantém o valor original de 30 dias. A proposta de reduzir esse
prazo foi rejeitada pela revisão automática de autorização e não foi aplicada.
Na VM com disco pequeno, acompanhar espaço ocupado pelo simulador e definir
uma política de retenção explicitamente aprovada pelo responsável.
Recuperação destrutiva de backup não foi executada sobre a instalação ativa.

Não foi executada inspeção visual do painel num browser, nem compilação/upload
Arduino/ESP32 (sem toolchain/hardware). O pipeline HTTP do painel, a sessão,
antiforgery e os assets são verificados pelos testes automatizados. Antes da
aula, verificar HTTPS com certificados reais e os limites de frequência/volume
adequados à VM. O cenário 16 executa a corrida nos serviços reais; o cenário 17
prepara um cartão usado. Os alunos podem repetir os testes nas suas aplicações,
que não estão incluídas no servidor.

## Smoke test de processos publicados

```bash
dotnet publish src/Airport.Api -c Release -o .runtime/publish-api
dotnet publish src/Airport.IoT.Simulator -c Release -o .runtime/publish-simulator
python3 scripts/smoke-test.py .runtime/publish-api .runtime/publish-simulator
```

Usa segredos efémeros em memória, seed completo de 5000 passageiros, dois
dispositivos provisionados, HTTP real em loopback, assets publicados, reinício
de processo e PRAGMA integrity_check/foreign_key_check. Artefactos e logs ficam
em `.runtime` ignorado pelo Git; o script termina os processos que criou.

Resultado executado: API publicada e assets do painel OK; seed completo com
50 voos, 5000 passageiros e 60 dispositivos; dois dispositivos adicionais
simulados enviaram 14 leituras cada; reinício real do processo conservou essas
leituras; integrity_check=ok e foreign_key_check sem resultados.
