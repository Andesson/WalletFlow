# WalletFlow

API para **controle financeiro pessoal**, desenvolvida com **.NET 10**, seguindo princípios de **DDD** e **Clean Architecture**.

O objetivo do projeto é permitir que usuários gerenciem suas contas, categorias e transações financeiras de forma segura e organizada.

## 🛠️ Tecnologias

* .NET 10
* ASP.NET Core Web API
* Entity Framework Core
* SQL Server
* MediatR
* FluentValidation
* JWT Authentication
* Swagger / OpenAPI

## 🏗️ Arquitetura

O projeto está organizado em camadas:

```text
WalletFlow
├── WalletFlow.API
├── WalletFlow.Application
├── WalletFlow.Domain
└── WalletFlow.Infrastructure
```

### Principais conceitos

* DDD
* Clean Architecture
* SOLID
* CQRS
* Repository Pattern
* Unit of Work
* Mediator
* Dependency Injection
* Middleware
* Value Objects
* Domain Events

### Organização da camada Application

Os casos de uso e seus contratos ficam agrupados por funcionalidade:

```text
WalletFlow.Application
├── Features
│   ├── Accounts
│   ├── Auth
│   ├── Categories
│   ├── Common
│   ├── Financial
│   ├── Transactions
│   ├── TransactionGroups
│   └── Users
├── Interfaces
└── DependencyInjection.cs
```

Cada feature contém seus handlers e contratos; `Accounts/Legacy` mantém
o fluxo antigo de criação de conta separado do caso de uso atual.

## 🔐 Autenticação

A API utiliza **JWT (JSON Web Token)** para autenticação.

Endpoints protegidos utilizam:

```csharp
[Authorize]
```

O token é gerado durante o login e posteriormente validado pelo middleware de autenticação do ASP.NET Core.

A chave de assinatura não deve ser versionada. Para executar localmente, configure-a no User Secrets do projeto da API (mínimo de 32 caracteres):

```powershell
dotnet user-secrets set "Jwt:Key" "<uma-chave-aleatoria-com-pelo-menos-32-caracteres>" --project .\WalletFlow.API
```

Issuer e Audience já têm valores de desenvolvimento em `appsettings.Development.json`. Em outros ambientes, configure a chave via `Jwt__Key` ou por um cofre de segredos; não use uma chave de desenvolvimento em produção.

## 📌 Principais recursos

* Cadastro de usuários
* Autenticação
* Gerenciamento de contas financeiras
* Gerenciamento de categorias
* Gerenciamento de transações
* Consulta de saldo
* Resumo financeiro

## 🚀 Objetivo

O WalletFlow também serve como projeto de estudo e aplicação prática de conceitos de **arquitetura de software, DDD, .NET e desenvolvimento de APIs escaláveis**.

## 📄 Status

🚧 Em desenvolvimento.
