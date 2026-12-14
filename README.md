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
├── WalletFlow.Infrastructure
└── WalletFlow.CrossCutting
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

## 🔐 Autenticação

A API utiliza **JWT (JSON Web Token)** para autenticação.

Endpoints protegidos utilizam:

```csharp
[Authorize]
```

O token é gerado durante o login e posteriormente validado pelo middleware de autenticação do ASP.NET Core.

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
