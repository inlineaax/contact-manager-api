# Contact Manager API

API REST para criação, edição, consulta, listagem, ativação, desativação e exclusão de contatos.

## Tecnologias

- .NET 8 e ASP.NET Core Web API
- Entity Framework Core 8
- SQL Server 2022
- xUnit, Moq e FluentAssertions
- Swagger/OpenAPI
- Docker Compose

## Arquitetura

A solução utiliza uma separação pragmática baseada em DDD e Clean Architecture:

- `Domain`: entidade, regras de negócio e contratos de persistência.
- `Application`: casos de uso e DTOs, sem dependência de infraestrutura.
- `Infrastructure`: Entity Framework Core, SQL Server e repositórios.
- `Api`: endpoints REST, configuração e tratamento global de erros.
- `Tests`: testes unitários do domínio e da aplicação.

As dependências apontam para o domínio. A API não acessa o banco diretamente e as regras de negócio não ficam nos controllers.

## Regras implementadas

- A idade é calculada em tempo de execução e não é armazenada.
- O contato deve ter no mínimo 18 anos.
- A data de nascimento não pode ser futura.
- Nome é obrigatório e possui no máximo 150 caracteres.
- Contatos são criados ativos.
- Listagem, visualização e edição consideram apenas contatos ativos.
- Desativação é lógica e exclusão é física.

## Executando no Visual Studio

### Pré-requisitos

- Visual Studio 2022 com a carga de trabalho `ASP.NET e desenvolvimento Web`.
- .NET 8 SDK.
- Docker Desktop ou uma instância local do SQL Server.

### 1. Iniciar o SQL Server com Docker

Na pasta raiz da solução, execute:

```bash
docker compose up -d
```

O container disponibilizará o SQL Server em `localhost:1433`.

### 2. Executar a API

1. Abra `ContactManager.sln` no Visual Studio.
2. Defina `ContactManager.Api` como projeto de inicialização.
3. Selecione o perfil `https`.
4. Pressione `F5`.

No ambiente de desenvolvimento, a aplicação executa a migration automaticamente e abre o Swagger em:

```text
https://localhost:7065/swagger
```

Caso utilize outro SQL Server, altere `DefaultConnection` em `src/ContactManager.Api/appsettings.json` ou configure-a por variável de ambiente:

```text
ConnectionStrings__DefaultConnection
```

## Testes

Pelo Visual Studio, abra o `Gerenciador de Testes` e execute todos os testes. Pela linha de comando:

```bash
dotnet test
```

Para gerar cobertura:

```bash
dotnet test --collect:"XPlat Code Coverage"
```

## Endpoints

| Método | Endpoint | Descrição |
|---|---|---|
| POST | `/api/contacts` | Cria um contato |
| GET | `/api/contacts` | Lista contatos ativos |
| GET | `/api/contacts/{id}` | Consulta um contato ativo |
| PUT | `/api/contacts/{id}` | Edita um contato ativo |
| PATCH | `/api/contacts/{id}/activate` | Ativa um contato |
| PATCH | `/api/contacts/{id}/deactivate` | Desativa um contato |
| DELETE | `/api/contacts/{id}` | Exclui um contato |

### Exemplo de criação

```json
{
  "name": "Maria da Silva",
  "birthDate": "1990-05-15",
  "gender": "Female"
}
```

Valores aceitos para `gender`: `Male`, `Female`, `Other` e `NotInformed`.

O arquivo `ContactManager.http` contém exemplos para todos os endpoints.

## Banco de dados

A migration inicial cria a tabela `Contacts` e o índice utilizado na listagem de contatos ativos. O arquivo `scripts/create-database.sql` é uma alternativa para criação manual do banco.

As credenciais presentes no Docker Compose são exclusivamente locais e demonstrativas. Não devem ser utilizadas em produção.
