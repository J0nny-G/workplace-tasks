# Workplace Tasks

Aplicação full-stack para gestão de tarefas em contexto de equipa, com autenticação, autorização por roles e arquitetura separada entre backend e frontend.


## Arquitetura Geral

O sistema é composto por dois componentes principais:

- **Backend** – API REST desenvolvida em **ASP.NET Core (.NET 8)**
- **Frontend** – Aplicação web(SPA)
- **Gestão dos Serviços** – Execução da aplicação através de Docker Compose


## Autenticação e Autorização

### Autenticação (JWT)
A autenticação é feita através de **JSON Web Tokens (JWT)**, conforme recomendado no enunciado do desafio.  
Após login, é gerado um token que deve ser incluído em todas as requests protegidas.

### Autorização (RBAC)
O controlo de acessos é implementado através de **RBAC (Role-Based Access Control)**, permitindo restringir funcionalidades de acordo com o perfil do utilizador.

Roles implementadas:
- `admin`
- `manager`
- `member`

Os endpoints utilizam:
- `[Authorize]`
- `[Authorize(Roles = "...")]`


## 🧩 Funcionalidades

- Registo e autenticação de utilizadores
- Gestão de tarefas
- Controlo de acessos baseado em roles
- API estruturada por camadas

## 🛠️ Tecnologias Utilizadas

### Backend
- ASP.NET Core (.NET 8)
- Entity Framework Core
- JWT Authentication
- Dependency Injection

### Frontend
- JavaScript
- SPA (Single Page Application)

### Infraestrutura
- Docker
- Docker Compose


## ▶️ Como Executar

### Pré-requisitos
- Docker
- Docker Compose

---
### Executar com Docker Compose
- docker-compose up --build

### Aceder aos serviços

- Backend API: http://localhost:5210/swagger

- Frontend: http://localhost:4200/login

## Logins para Teste
### Admin
- **Email:** admin@example.com  
- **Password:** Password123!

### Manager
- **Email:** manager@example.com  
- **Password:** Password123!

### Member
- **Email:** member@example.com  
- **Password:** Password123!

## Decisões Técnicas

- JWT foi utilizado por recomendação do enunciado, sendo uma solução stateless e adequada a APIs REST

- RBAC permite um controlo claro e escalável de permissões

- Docker garante consistência de ambiente e facilita a execução

- Separação backend/frontend melhora manutenção e escalabilidade