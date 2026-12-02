# Airport-EPT

Sistema integrado de gestão aeroportuária. O produto é uma única aplicação web .NET 10,
com interface comum e seis módulos. Cada equipa de dois programadores desenvolve
um módulo dentro da mesma aplicação e do mesmo repositório.

## Aplicação e interface comuns

- Um projeto de arranque, uma página principal e uma entrega web comum.
- Um login, uma sessão e um cliente HTTP partilhados para consumir a API existente.
- Navegação comum para Operações, Passageiros, Reservas, Bagagens, Manutenção e Embarque, respeitando as permissões da conta.
- Tabler gratuito como base visual: as mesmas cores, fontes, espaçamentos e componentes de botões, tabelas, formulários e mensagens em todos os módulos.
- Cada módulo funciona na área de conteúdo da aplicação e reutiliza a base comum.
- Cada entrega inclui compilação conjunta e demonstração do módulo através da navegação comum.

A [BASE-01](https://github.com/EPT-Daniel/Airpor-EPT/issues/1) define a criação
da base comum e está atribuída a **EPT-Daniel**, que entrega o layout Tabler,
a navegação, o login, a sessão, o cliente HTTP e páginas vazias para os seis módulos.
Cada par desenvolve os ecrãs operacionais, as consultas, as escritas e os
algoritmos do seu departamento. As branches partem
de `develop` e os pull requests regressam a `develop`.

## Componentes

- ASP.NET Core REST API
- SQLite
- Swagger / OpenAPI
- Autenticação JWT
- Dados de sensores IoT

## Trabalho das equipas

- [Issues e critérios de aceitação](https://github.com/EPT-Daniel/Airpor-EPT/issues)
- [Quadro Kanban](https://github.com/users/EPT-Daniel/projects/2/views/1)

## Documentação de integração

- [Guia de integração da aplicação](docs/STUDENT_GUIDE.md)
- [Referência da API](docs/API_REFERENCE.md)
- [Regras de negócio](docs/BUSINESS_RULES.md)
- [Modelo de dados](docs/DATABASE.md)
- [Protocolo IoT](docs/IOT_PROTOCOL.md)
- [Exemplos de pedidos HTTP](requests/airport.http)
