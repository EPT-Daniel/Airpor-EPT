# Airport-EPT

Sistema integrado de gestão aeroportuária. O produto é uma única aplicação web .NET 10,
com interface comum e seis módulos. Cada equipa de dois programadores desenvolve
um módulo dentro da mesma aplicação e do mesmo repositório.

## Aplicação e interface comuns

- Um projeto de arranque, uma página principal e uma entrega web comum.
- Autenticação funcional (login e logout) e sessão comuns, usando a API existente.
- Navegação comum para Operações, Passageiros, Reservas, Bagagens, Manutenção e Embarque. Na base entregue, os seis acessos estão visíveis e abrem páginas vazias, sem filtragem por perfil.
- Tabler gratuito como base visual: as mesmas cores, fontes, espaçamentos e componentes de botões, tabelas, formulários e mensagens em todos os módulos.
- Cada módulo funciona na área de conteúdo da aplicação e reutiliza a base comum.
- Cada entrega inclui compilação conjunta e demonstração do módulo através da navegação comum.

A [BASE-01](https://github.com/EPT-Daniel/Airpor-EPT/issues/1) define a criação
da base comum e está atribuída a **EPT-Daniel**, que entrega o layout Tabler,
a navegação, a autenticação e páginas vazias para os seis módulos. É um arranque
mínimo: a configuração HTTP fornecida serve a autenticação; os grupos desenvolvem
as chamadas de dados e os serviços necessários aos seus módulos.
Cada par desenvolve os ecrãs operacionais, as consultas, as escritas e os
algoritmos do seu departamento. O README de arranque contém apenas requisitos,
comando para executar e estrutura do projeto. Os tickets descrevem necessidades,
resultados, dependências e critérios de aceitação. As branches partem
de `develop` e os pull requests regressam a `develop`.

As **permissões da interface são implementadas pelas equipas**: cada par aplica
as regras de consulta e escrita do seu módulo aos menus, ecrãs, botões e ações,
contribuindo para uma política comum de navegação. O login, a sessão e o perfil
recebido da API são fornecidos pela base. A API mantém a autorização por
departamento e continua a rejeitar pedidos sem permissão; a base visual não
desativa essas regras.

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
