# 🧼 Clean Architecture – .NET Solution

This repository follows **Clean Architecture** principles as described by **Robert C. Martin (Uncle Bob)**.  
The goal is to build a **maintainable, testable, and framework-independent** system by enforcing clear boundaries between layers.

---

## 📐 Architecture Principle

> **Source code dependencies must always point inward.**

High-level business rules must **not depend on low-level details** such as databases, frameworks, or UI technologies.

---

## 🧱 Architecture Layers

```
┌───────────────────────────────┐
│ Frameworks & Drivers          │  ← ASP.NET, EF Core, Messaging
│ (API, Infrastructure)         │
├───────────────────────────────┤
│ Interface Adapters            │  ← Controllers, Repositories
├───────────────────────────────┤
│ Use Cases (Application Layer) │  ← Business workflows
├───────────────────────────────┤
│ Entities (Domain Layer)       │  ← Core business rules
└───────────────────────────────┘
```

---

## 📁 Project Structure

```
src
│
├── CleanArch.Domain
│   ├── Entities
│   ├── ValueObjects
│   ├── DomainServices
│   └── Interfaces
│
├── CleanArch.Application
│   ├── UseCases
│   ├── DTOs
│   ├── Interfaces
│   └── Validators
│
├── CleanArch.Infrastructure
│   ├── Persistence
│   ├── ExternalServices
│   └── Messaging
│
└── CleanArch.Api
    ├── Controllers
    ├── Filters
    └── DependencyInjection
```

---

## 🟡 Domain Layer (`CleanArch.Domain`)

**Responsibilities**
- Core business logic
- Entities and Value Objects
- Domain Services
- Repository interfaces

**Rules**
- No dependency on:
  - ASP.NET Core
  - EF Core
  - Logging frameworks
  - External services

> This is the **heart of the system**

---

## 🔵 Application Layer (`CleanArch.Application`)

**Responsibilities**
- Implements **use cases**
- Orchestrates domain logic
- Defines application-level contracts

**Depends on**
- Domain layer only

---

## 🟠 Infrastructure Layer (`CleanArch.Infrastructure`)

**Responsibilities**
- Implements interfaces defined in Domain/Application
- Database access (EF Core)
- External services
- Messaging systems

**Rules**
- No business logic
- Acts as a technical detail

---

## 🔴 API Layer (`CleanArch.Api`)

**Responsibilities**
- Application entry point
- HTTP request handling
- Authentication & authorization
- Input validation

**Rules**
- No business logic
- Delegates work to Application layer

---

## 🔁 Dependency Rule

```
API → Application → Domain
Infrastructure → Application / Domain
```

---

## 🧪 Testing Strategy

- **Domain** → Unit tests
- **Application** → Unit & integration tests
- **Infrastructure** → Integration tests
- **API** → End-to-end tests

---

## 📚 References

- Clean Architecture – Robert C. Martin
- Domain-Driven Design – Eric Evans
- Microsoft Clean Architecture Guidance


---

# 🧅 Onion Architecture

Onion Architecture focuses on **domain-centric design** and enforces that all dependencies point **toward the core domain**.

## Core Principle

> The **Domain** is at the center, and all other layers depend on it.

## Layers

```
[ Presentation / API ]
          ↓
[ Application Services ]
          ↓
[ Domain Model ]
          ↑
[ Infrastructure ]
```

## Typical Structure

```
src
│
├── OnionArch.Domain
│   ├── Entities
│   ├── ValueObjects
│   └── Interfaces
│
├── OnionArch.Application
│   ├── Services
│   └── DTOs
│
├── OnionArch.Infrastructure
│   ├── Persistence
│   └── Integrations
│
└── OnionArch.Api
```

## When to Use Onion Architecture

- Domain-Driven Design (DDD)
- Modular Monoliths
- Business rules are complex and long-lived
- Framework independence is required

---

# 🧱 Classic 3-Layer Architecture

The **3-Layer Architecture** is a traditional and widely used approach, especially in CRUD-based applications.

## Layers

```
[ Presentation Layer ]
          ↓
[ Business Layer ]
          ↓
[ Data Access Layer ]
```

## Typical Structure

```
src
│
├── ThreeLayerArch.Presentation
│   └── Controllers / UI
│
├── ThreeLayerArch.Business
│   ├── Services
│   └── Models
│
└── ThreeLayerArch.Data
    ├── Repositories
    └── DbContext
```

## Characteristics

- Simple and easy to understand
- Business layer depends on data layer
- Strong coupling to frameworks and databases
- Harder to test compared to Clean/Onion

## When to Use 3-Layer Architecture

- Small applications
- Simple CRUD systems
- Teams with junior developers
- Low complexity domains

---

# 🔍 Architecture Comparison

| Aspect | Clean | Onion | 3-Layer |
|------|-------|-------|---------|
| Dependency Direction | Inward | Inward | Top-down |
| Domain-Centric | Medium | High | Low |
| Testability | High | High | Medium |
| Framework Independence | High | High | Low |
| Best For | Complex systems | DDD systems | Simple apps |

---

## 🏁 Final Recommendation

- **Clean Architecture** → Large systems with complex workflows
- **Onion Architecture** → Domain-centric, DDD-based systems
- **3-Layer Architecture** → Simple, CRUD-focused applications
