# Instalação e atualização em Ubuntu Server

1. Instalar Docker Engine e Compose v2 pelos pacotes oficiais, Python 3 e
   OpenSSL; dar ao administrador acesso ao Docker. Garantir espaço local para
   SQLite, backups e imagens. Não usar partilha de rede para o volume de dados.
2. Obter o repositório real, checkout `develop`; não publicar diretamente em main.
3. Na raiz executar `bash scripts/install.sh`. Gera `.env` privado e segredos,
   prepara `backups/` para o utilizador não root da imagem e executa:

```bash
docker compose up -d --build
docker compose logs --tail=100 api
curl --fail http://localhost:8080/health
```

4. Abrir `/admin` e `/swagger` no endereço da VM. Usar ADMIN_USERNAME e
   ADMIN_PASSWORD locais. Distribuir contas individuais e alterar passwords
   antes da utilização pelos alunos.
5. Definir CORS_ORIGIN com a origem do cliente browser, caso exista; clientes
   desktop HttpClient não são limitados pelo CORS. Mudar HTTP_PORT/HTTPS_PORT no
   `.env`, sem expor porta da API nem SQLite diretamente.
6. Provisionar os dispositivos e configurar SIMULATOR_DEVICES; iniciar
   `docker compose --profile simulator up -d --build` se necessário.

## HTTPS com certificados fornecidos

Copiar o certificado público/cadeia para `certs/fullchain.pem` e chave privada
para `certs/privkey.pem`, apenas na VM. Diretório ignorado pelo Git. Nginx deve
conseguir ler os ficheiros, sem os tornar públicos. Configurar DNS e CORS_ORIGIN
com `https://<nome>:<porta>` e executar:

```bash
docker compose -f docker-compose.yml -f docker-compose.https.yml up -d --build
```

Default HTTPS 8443, HTTP 8080. Se usar portas não convencionais, aceda diretamente
à URL HTTPS: o redirecionamento HTTP usa a porta HTTPS convencional 443. Para
redirecionamento automático sem configuração adicional, use HTTP_PORT=80 e
HTTPS_PORT=443. Certificados devem ser válidos para o nome DNS escolhido.

Apenas o proxy 172.29.70.10 é considerado de confiança para ForwardedHeaders.
É uma rede Docker fictícia de exemplo, não endereço da infraestrutura escolar.
Se a subnet colidir com a rede local, altere subnet, endereço de Nginx e
Proxy__Address em conjunto. Não exponha a API fora dessa rede Docker.

API e simulador executam como `app`, Nginx faz TLS e encaminha WebSockets.
Os logs de cada serviço são limitados a três ficheiros de 10 MB. Leituras brutas
ocupam o volume SQLite; acompanhar espaço livre e configurar frequência e
retenção de acordo com os recursos da VM e a política de dados aprovada.
Data Protection do painel persiste num volume separado. Bootstrap é obrigatório
no primeiro arranque; alterações posteriores no `.env` não substituem passwords
guardadas. JWT_KEY deve ter pelo menos 32 bytes aleatórios e ser conservada ou
rodada deliberadamente (invalida JWT existentes).

## Persistência e atualização

Migrations EF são aplicadas automaticamente no arranque antes de servir pedidos.
Uma instância da API; não usar `--scale api`. Dados em `airport-data`, chaves de
sessão em `airport-keys`. Reinícios/rebuilds não removem volumes. Nunca usar
`down -v` para atualizar.

```bash
bash scripts/update.sh
# com HTTPS, manter os dois -f também na chamada compose de atualização
```

O script faz backup antes do rebuild/restart. Rever migrations antes de atualizar;
restauro de backup requer a versão de aplicação compatível com o schema.
O CI compila/testa em Linux e constrói imagens; a execução efetiva na VM deve ser
verificada pelo administrador. Não há instalação automática do Docker pelo
script, alteração de firewall ou instalação de certificados privados.
