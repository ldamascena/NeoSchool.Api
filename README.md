# Minimal API com .NET 9

Projeto exemplo completo de Minimal API utilizando .NET 9 com as seguintes funcionalidades:

## 🚀 Funcionalidades

- ✅ **.NET 9 Minimal API** - API moderna e performática
- ✅ **MongoDB + EF Core** - Banco de dados NoSQL com Entity Framework
- ✅ **Autenticação JWT** - Sistema completo de autenticação com tokens
- ✅ **Autorização** - Controle de acesso baseado em roles
- ✅ **OpenTelemetry** - Observabilidade e tracing distribuído
- ✅ **Swagger/OpenAPI** - Documentação interativa da API
- ✅ **Vertical Slices** - Organização por features/funcionalidades
- ✅ **Clean Architecture** - Separação de responsabilidades
- ✅ **Docker** - Containerização completa
- ✅ **FluentValidation** - Validação de dados
- ✅ **BCrypt** - Hash seguro de senhas

```

## 🏗️ Arquitetura

O projeto segue o padrão **Vertical Slices** combinado com **Clean Architecture**:

- **Features**: Cada funcionalidade é auto-contida com seus endpoints, models e lógica
- **Infrastructure**: Camada de infraestrutura com acesso a dados
- **Separation of Concerns**: Clara separação entre camadas e responsabilidades

## 🛠️ Tecnologias

- **Runtime**: .NET 9
- **Banco de Dados**: MongoDB 7.0
- **ORM**: Entity Framework Core com MongoDB Provider
- **Autenticação**: JWT Bearer
- **Validação**: FluentValidation
- **Observabilidade**: OpenTelemetry + Jaeger
- **Documentação**: Swagger/OpenAPI
- **Containerização**: Docker + Docker Compose

## 🚦 Como Executar

### Pré-requisitos

- .NET 9 SDK
- Docker e Docker Compose

### Executar com Docker Compose

```bash
# Subir todos os serviços (API + MongoDB + Jaeger)
docker-compose up -d

# Acessar a API
# API: http://localhost:8080
# Swagger: http://localhost:8080/swagger
# Jaeger UI: http://localhost:16686
```

### Executar Localmente

```bash
# Restaurar dependências
dotnet restore

# Executar o projeto
cd src/NeoSchool.Api
dotnet run

# Ou usar watch para desenvolvimento
dotnet watch run
```

## 📚 Endpoints da API

### Autenticação

- **POST** `/api/auth/register` - Registrar novo usuário
- **POST** `/api/auth/login` - Login e obter token JWT

### Usuários (Autenticado)

- **GET** `/api/users` - Listar todos os usuários
- **GET** `/api/users/{id}` - Obter usuário por ID
- **GET** `/api/users/me` - Obter usuário atual

## 🔐 Autenticação

### Registrar Usuário

```bash
curl -X POST http://localhost:8080/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{
    "email": "usuario@example.com",
    "password": "senha123",
    "name": "Nome do Usuário"
  }'
```

### Login

```bash
curl -X POST http://localhost:8080/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{
    "email": "usuario@example.com",
    "password": "senha123"
  }'
```

### Usar Token

```bash
curl -X GET http://localhost:8080/api/users/me \
  -H "Authorization: Bearer SEU_TOKEN_JWT"
```

## 📊 OpenTelemetry & Jaeger

O projeto está configurado com OpenTelemetry para observabilidade completa:

- **Console Exporter**: Logs no console durante desenvolvimento
- **OTLP Exporter**: Envio de traces para Jaeger
- **Jaeger UI**: http://localhost:16686

### Instrumentação Incluída

- ASP.NET Core (requests HTTP)
- HTTP Client (chamadas externas)
- Traces personalizados

## 🐳 Docker

### Serviços do Docker Compose

1. **mongodb** - Banco de dados MongoDB
   - Porta: 27017
   - Usuário: admin
   - Senha: admin123

2. **api** - Aplicação .NET
   - Porta: 8080

3. **jaeger** - Plataforma de tracing
   - UI: 16686
   - OTLP: 4317

### Comandos Úteis

```bash
# Ver logs da API
docker-compose logs -f api

# Parar todos os serviços
docker-compose down

# Parar e remover volumes (dados do MongoDB)
docker-compose down -v

# Rebuild da API
docker-compose up -d --build api
```

## 🔧 Configuração

### appsettings.json

```json
{
  "ConnectionStrings": {
    "MongoDB": "mongodb://localhost:27017/minimalapi"
  },
  "Jwt": {
    "Key": "your-super-secret-key-min-32-chars-long",
    "Issuer": "NeoSchool.ApiIssuer",
    "Audience": "NeoSchool.ApiAudience"
  },
  "OpenTelemetry": {
    "Endpoint": "http://localhost:4317"
  }
}
```

## 🧪 Testando a API

### Via Swagger

1. Acesse http://localhost:8080/swagger
2. Registre um usuário em `/api/auth/register`
3. Faça login em `/api/auth/login` para obter o token
4. Clique em "Authorize" e cole o token: `Bearer SEU_TOKEN`
5. Teste os endpoints protegidos

### Via cURL

Veja os exemplos na seção de Autenticação acima.

## 📝 Principais Conceitos

### Vertical Slices

Cada feature (Auth, Products, Users) é organizada verticalmente com:
- Endpoints
- Models
- Validators
- Lógica de negócio

### Clean Architecture

- **Features**: Casos de uso e regras de negócio
- **Infrastructure**: Implementações concretas (DB, JWT)
- **Program.cs**: Composição e configuração

### Segurança

- Senhas hasheadas com BCrypt
- Tokens JWT com expiração
- Autorização baseada em roles
- Validação de entrada com FluentValidation

## 🚀 Próximos Passos

- Adicionar testes unitários e de integração
- Implementar rate limiting
- Adicionar cache com Redis
- Implementar soft delete em todas as entidades
- Adicionar health checks
- Implementar CORS configurável
- Adicionar mais roles e permissões

## 📄 Licença

Este é um projeto de exemplo para fins educacionais.
