# 🚀 FluxoStockAPI

API REST desenvolvida em **C# com .NET 8**, responsável por gerenciar produtos em estoque com operações completas de CRUD, utilizando **MySQL** como banco de dados e arquitetura em camadas para organização e manutenção do código.

---

## 📌 Sobre o projeto

A **FluxoStockAPI** é uma API backend que permite:

* Cadastrar produtos
* Listar produtos
* Buscar por ID
* Atualizar dados
* Remover produtos

O projeto foi desenvolvido com foco em boas práticas de backend, separação de responsabilidades e construção de um portfólio profissional.

---

## 🧱 Arquitetura

O projeto foi estruturado em camadas:

* **Domain** → Entidades principais
* **Application** → Regras de negócio (Services)
* **Infrastructure** → Acesso a dados (DbContext / MySQL)
* **Controllers** → Endpoints da API

---

## ⚙️ Tecnologias utilizadas

* C#
* .NET 8
* ASP.NET Core Web API
* Entity Framework Core
* MySQL
* Scalar (documentação da API)
* Swagger / OpenAPI

---

## 🔥 Funcionalidades

✔ CRUD completo de produtos
✔ Integração com banco MySQL
✔ Migrations automáticas com EF Core
✔ Arquitetura em camadas
✔ Documentação interativa com Scalar

---

## ▶️ Como executar o projeto

### 1. Clonar o repositório

```bash
git clone https://github.com/KauaDaudt/fluxostock-api.git
cd fluxostock-api
```

---

### 2. Configurar o banco de dados

Crie um arquivo:

```txt
appsettings.Development.json
```

Adicione:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "server=localhost;database=fluxo_stock_db;user=root;password=SUA_SENHA;"
  }
}
```

---

### 3. Rodar as migrations

```bash
dotnet ef database update
```

---

### 4. Executar a aplicação

```bash
dotnet run
```

---

### 5. Acessar a API

```
http://localhost:5212/scalar/v1
```

---

## 📡 Endpoints principais

| Método | Endpoint           | Descrição         |
| ------ | ------------------ | ----------------- |
| GET    | /api/products      | Listar todos      |
| GET    | /api/products/{id} | Buscar por ID     |
| POST   | /api/products      | Criar produto     |
| PUT    | /api/products/{id} | Atualizar produto |
| DELETE | /api/products/{id} | Remover produto   |

---

## 📸 Exemplo de requisição

```json
{
  "name": "Mouse Gamer",
  "description": "RGB",
  "price": 150,
  "quantity": 10
}
```

---

## 👨‍💻 Autor

Desenvolvido por **Kauã Daudt Gomes**

🔗 LinkedIn:
https://www.linkedin.com/in/kau%C3%A3-daudt-848548345/

---

## 💡 Observações

* O banco de dados é criado automaticamente via migrations do Entity Framework Core
* Certifique-se de que o MySQL esteja rodando
* Utilize o Scalar para testar os endpoints
* Não exponha sua senha do banco em repositórios públicos

---

## 🎯 Objetivo

Este projeto foi desenvolvido com foco em aprendizado prático de backend e construção de portfólio para oportunidades de estágio ou vaga junior como desenvolvedor.

---
