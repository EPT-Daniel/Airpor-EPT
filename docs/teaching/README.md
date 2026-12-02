# Projeto de trabalho Airport EPT

Este material organiza uma aula de arranque de 50 minutos e o trabalho posterior
das seis equipas de desenvolvimento. O docente representa o responsável pelo
produto; cada par de alunos representa uma equipa contratada para entregar uma
aplicação C# que utiliza a API central do aeroporto.

| Material | Destinatário e utilização |
|---|---|
| [Briefing da empresa](BRIEFING_EMPRESA.md) | Entregar aos alunos como resultado da reunião de arranque. Define o problema, as missões e os resultados esperados. |
| [Briefing em HTML para o Canvas LMS](BRIEFING_CANVAS.html) | Copiar o conteúdo do ficheiro para o editor HTML de uma página do curso. |
| [Guião da aula de 50 minutos](AULA_50_MINUTOS.md) | Preparação e condução da reunião pelo docente, incluindo demonstração, atividade e verificação de compreensão. |
| [Trabalho com tickets e revisão](TRABALHO_NO_GITHUB.md) | Regras de utilização das issues, branches, pull requests e demonstrações. |
| [Backlog de implementação](BACKLOG.md) | Índice dos tickets, prioridades, dependências e etapas de entrega. |
| [Tickets individuais](tickets/) | Texto completo pronto a utilizar como corpo de issues no GitHub. |
| [Manifesto do backlog](tickets.json) | Relação estruturada entre ficheiros, títulos, etiquetas e dependências. |

O briefing apresenta o pedido da empresa em linguagem funcional. Os tickets
descrevem unidades concretas de trabalho e critérios para aceitar cada entrega.
Os contratos técnicos encontram-se no [guia de consumo](../STUDENT_GUIDE.md), na
[referência da API](../API_REFERENCE.md) e no Swagger da instalação indicada pelo
docente. Nenhum destes materiais fornece a implementação dos algoritmos dos
alunos.

## Colocar o briefing no Canvas LMS

Criar ou editar uma página do curso e abrir o editor HTML do Rich Content
Editor. Abrir `BRIEFING_CANVAS.html` como texto, copiar todo o conteúdo e colar
nesse editor. Guardar a página e verificar o resultado antes de publicar.

O ficheiro contém um fragmento de conteúdo, com títulos, parágrafos e estilos
inline. Dispensa `html`, `head`, `body`, JavaScript e ficheiros de estilo
externos. O tema do curso pode ajustar a apresentação. Não foi feita publicação
nem validação dentro da instância Canvas do docente.

O conteúdo deriva do briefing Markdown e pode ser atualizado com
`python scripts/generate-canvas-briefing.py`.

Referências: [editor HTML do Canvas](https://community.instructure.com/en/instructure/kb/articles/662912-how-do-i-use-the-html-view-in-the-rich-content-editor)
e [elementos permitidos](https://community.instructure.com/en/instructure/kb/articles/387066-canvas-html-editor-allowlist).

## Organização proposta no GitHub

Repositório indicado pelo docente:
[EPT-Daniel/Airpor-EPT](https://github.com/EPT-Daniel/Airpor-EPT).
O backlog utiliza identificadores como `OPS-02` para relacionar tarefas. Os
números e ligações reais das issues publicadas encontram-se em `BACKLOG.md` e
`github-publication.json`; os identificadores deste material mantêm-se estáveis.

O docente define onde fica o código de cada aplicação: repositórios por equipa
ou pastas separadas num repositório de aplicações. A API central mantém a sua
responsabilidade de infraestrutura. A equipa implementa a sua aplicação cliente
no destino indicado, preservando as proteções e as regras existentes.

Datas de entrega, nomes dos alunos e atribuições individuais são definidos na
reunião. As etapas do backlog indicam uma sequência de desenvolvimento, não um
calendário já acordado.
