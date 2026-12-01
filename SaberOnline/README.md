# SaberOnline

O SaberOnline é um sistema web para uma plataforma de cursos online. Ele organiza alunos, cursos e matrículas e também cuida do pagamento, da lista de espera para cursos lotados, da emissão de certificado de conclusão, da avaliação do curso pelo aluno, das notificações enviadas ao aluno e de um relatório para o gestor.

## Tecnologias

- C#
- .NET 10
- ASP.NET Core Razor Pages
- Entity Framework Core
- SQLite
- xUnit

## Como rodar

Entre na pasta do projeto web e execute:

```
cd SaberOnline
dotnet run
```

O banco `saberonline.db` é criado sozinho na primeira execução, já com os dados iniciais.

## Como rodar os testes

Na pasta da solução, execute:

```
dotnet test
```

## Funcionalidades

| Funcionalidade | Caso de uso | Onde fica |
|---|---|---|
| Cadastro de cursos e alunos | Cadastro | Cursos e Alunos |
| Consultar cursos, com preço, vagas e nota média | UC04 Consultar cursos | Cursos |
| Matricular aluno em um curso com vaga | UC05 Matricular | Matriculas > Nova matricula |
| Cancelar matrícula e devolver a vaga | UC08 Cancelar matrícula | Matriculas > Detalhes |
| Confirmar o pagamento da matrícula | Pagamento | Matriculas > Detalhes |
| Entrar na fila quando o curso está lotado e ser matriculado quando abrir vaga | UC16 Lista de espera | Lista de espera |
| Emitir certificado para curso concluído e pago | UC17 Emitir certificado | Matriculas > Detalhes |
| Avaliar o curso concluído com nota de 1 a 5 | UC18 Avaliar curso | Matriculas > Detalhes |
| Ver as mensagens enviadas ao aluno | Notificações | Alunos > Notificacoes |
| Ver matrículas por situação, fila, valor recebido e nota média | Relatório do gestor | Relatorio |

## Estrutura de pastas

```
SaberOnline/
  Models/      classes do domínio e suas regras simples
  Data/        SaberOnlineContext e dados iniciais
  Services/    MatriculaService com as regras de negócio
  Pages/       telas em Razor Pages
SaberOnline.Tests/
			   testes automatizados com xUnit
```

## Dados iniciais

- 3 cursos: Java Back-End, Banco de Dados e Gestao de Projetos. O curso Gestao de Projetos começa lotado.
- 4 alunos: Ana Souza, Bruno Lima, Carla Mendes e Diego Rocha.
- 1 matrícula: Ana Souza em Gestao de Projetos.
