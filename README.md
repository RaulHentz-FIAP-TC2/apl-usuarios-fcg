# apl-usuarios-fcg (UsersAPI)

Microsserviço responsável pelo cadastro, atualização, consulta e remoção de
usuários da plataforma FIAP Cloud Games (FCG), além da autenticação via
token JWT.

## Stack

- .NET 10 / ASP.NET Core Web API
- MongoDB (MongoDB.Driver) — collection `usuarios`, banco `fcg-usuarios-db`
- Redis (StackExchange.Redis) — cache do token JWT emitido no login
- RabbitMQ via MassTransit — publicação de eventos de integração
- JWT Bearer Authentication
- BCrypt.Net-Next — hash de senha
- xUnit + Moq + FluentAssertions — testes unitários

## Arquitetura

Clean Architecture / DDD, dividida em 4 projetos:

```text
Apps/
├── FcgUsuarios.sln
├── src/
│   ├── FcgUsuarios.Api/             # Controllers, middleware, DI, Program.cs
│   ├── FcgUsuarios.Application/     # Casos de uso, DTOs, interfaces
│   ├── FcgUsuarios.Domain/          # Entidades, value objects, eventos, regras de negócio
│   └── FcgUsuarios.Infrastructure/  # MongoDB, Redis, RabbitMQ/MassTransit, JWT, BCrypt
└── tests/
    └── FcgUsuarios.UnitTests/       # Testes unitários de Domain e Application
```

## Regras de negócio

- Dois tipos de usuário: `Administrador` (acesso total) e `Comum` (apenas cadastro).
- Campos do usuário: Nome, Email, Senha.
- Email deve ter formato válido.
- Senha deve ter no mínimo 8 caracteres, 1 letra maiúscula, 1 minúscula e 1 caractere especial.
- Ao final de cada operação de CRUD, um evento `UsuarioCriadoEvento` é publicado no RabbitMQ para consumo pelo `apl-notificacoes-fcg`.
- O login gera um token JWT e o armazena no Redis sob a chave `jwt:{email}`.

## Endpoints

| Método | Rota                     | Autenticação                  |
|--------|---------------------------|--------------------------------|
| POST   | /api/usuarios             | Pública                        |
| PUT    | /api/usuarios/{id}        | JWT obrigatório                |
| GET    | /api/usuarios             | JWT obrigatório                |
| GET    | /api/usuarios/{id}        | JWT obrigatório                |
| DELETE | /api/usuarios/{id}        | JWT + role Administrador       |
| POST   | /api/autenticacao/login   | Pública                        |

Health checks: `/health/live` (liveness simples) e `/health/ready` (verifica MongoDB e Redis).

## Executando localmente

```bash
cd Apps
dotnet restore
dotnet build
dotnet test
dotnet run --project src/FcgUsuarios.Api
```

A API depende de MongoDB, Redis e RabbitMQ em execução (ver `appsettings.Development.json`
para os endereços padrão de desenvolvimento).

## Docker

```bash
docker build -t apl-usuarios-fcg:latest .
docker run -p 8080:8080 apl-usuarios-fcg:latest
```

## Kubernetes

Manifestos em `k8s/`: `deployment.yml`, `service.yml`, `configmap.yml`, `secret.yml`.
Dados sensíveis (connection strings, credenciais, chave JWT) ficam no Secret;
parâmetros não sensíveis (host/porta do RabbitMQ, nome do banco, ambiente) ficam no ConfigMap.
