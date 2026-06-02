# 🚀 API de Controle de Estoque — ASP.NET Core

Projeto desenvolvido em **ASP.NET Core Web API** para controle simples de estoque, permitindo cadastrar produtos, consultar produtos, atualizar informações, remover produtos e registrar movimentações de entrada de estoque.

A API utiliza:

* .NET 10
* ASP.NET Core Web API
* Entity Framework Core
* MySQL
* Pomelo EntityFrameworkCore MySQL
* Swagger/OpenAPI

---

# 📋 Objetivo do Projeto

Este projeto tem como objetivo demonstrar a construção de uma API REST utilizando ASP.NET Core para gerenciamento de estoque.

Funcionalidades implementadas:

* Cadastro de produtos
* Listagem de produtos
* Busca de produto por ID
* Atualização de produto
* Exclusão de produto
* Registro de entrada de estoque
* Histórico de movimentações
* Consulta de movimentações por produto
* Tratamento global de exceções
* Integração com banco de dados MySQL

---

# 🛠️ Tecnologias Utilizadas

| Tecnologia                       | Descrição                               |
| -------------------------------- | --------------------------------------- |
| .NET 10                          | Plataforma principal da aplicação       |
| ASP.NET Core Web API             | Framework para construção da API        |
| Entity Framework Core            | ORM para comunicação com banco de dados |
| MySQL                            | Banco de dados relacional               |
| Pomelo EntityFrameworkCore MySQL | Provider do EF Core para MySQL          |
| Swagger                          | Documentação automática da API          |
| Visual Studio 2022               | IDE utilizada no desenvolvimento        |
| Postman                          | Testes dos endpoints                    |

---

# 📂 Estrutura do Projeto

```txt
EstoqueAPIAspNetCoreSAP
│
├── Program.cs
├── AppDbContext.cs
├── appsettings.json
│
├── Produto.cs
├── ProdutoDTO.cs
├── ProdutoRepository.cs
├── ProdutoService.cs
├── ProdutoController.cs
│
├── Movimentacao.cs
├── MovimentacaoDTO.cs
├── MovimentacaoRepository.cs
├── MovimentacaoService.cs
├── MovimentacaoController.cs
│
└── GlobalExceptionMiddleware.cs
```

---

# 🗄️ Banco de Dados

## Connection String

Arquivo:

```txt
appsettings.json
```

Exemplo:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "server=localhost;database=estoque;user=root;password=123456"
  }
}
```

---

## Criar Banco

```sql
CREATE DATABASE estoque;
```

---

# 📊 Tabelas do Sistema

## Produto

| Campo             | Tipo    |
| ----------------- | ------- |
| Id                | BIGINT  |
| Nome              | VARCHAR |
| Descricao         | VARCHAR |
| Preco             | DECIMAL |
| QuantidadeEstoque | INT     |

---

## Movimentacao

| Campo      | Tipo    |
| ---------- | ------- |
| Id         | BIGINT  |
| Tipo       | VARCHAR |
| Quantidade | INT     |
| ProdutoId  | BIGINT  |

---

# ⚙️ Como Executar o Projeto

## Restaurar Dependências

```bash
dotnet restore
```

## Criar Migration

```bash
dotnet ef migrations add InitialCreate
```

## Atualizar Banco

```bash
dotnet ef database update
```

## Executar Projeto

```bash
dotnet run
```

---

# 🌐 Swagger

Após iniciar a aplicação:

```txt
https://localhost:xxxx/swagger
```

A documentação interativa da API será exibida automaticamente.

---

# 📦 Endpoints

## Produtos

### Cadastrar Produto

```http
POST /produtos
```

Body:

```json
{
  "nome": "Notebook Dell",
  "descricao": "Notebook para desenvolvimento",
  "preco": 3500.00,
  "quantidadeEstoque": 10
}
```

---

### Listar Produtos

```http
GET /produtos
```

---

### Buscar Produto por ID

```http
GET /produtos/{id}
```

---

### Atualizar Produto

```http
PUT /produtos/{id}
```

Body:

```json
{
  "nome": "Notebook Dell G15",
  "preco": 4200
}
```

---

### Excluir Produto

```http
DELETE /produtos/{id}
```

Resposta:

```txt
Produto deletado com sucesso
```

---

# 📦 Movimentações

### Registrar Entrada

```http
POST /movimentacoes
```

Body:

```json
{
  "produtoId": 1,
  "tipo": "ENTRADA",
  "quantidade": 5
}
```

---

### Listar Movimentações

```http
GET /movimentacoes
```

---

### Listar Movimentações por Produto

```http
GET /movimentacoes/produto/{produtoId}
```

---

# ❌ Tratamento de Erros

## Produto Não Encontrado

```json
{
  "timestamp": "2026-06-02T20:00:00",
  "status": 400,
  "erro": "Produto não encontrado"
}
```

---

## Tipo de Movimentação Inválido

```json
{
  "timestamp": "2026-06-02T20:00:00",
  "status": 400,
  "erro": "Tipo de movimentação inválido. Use ENTRADA ou SAIDA"
}
```

---

# 📚 Conceitos Aplicados

* API REST
* ASP.NET Core
* Entity Framework Core
* Injeção de Dependência (Dependency Injection)
* Repository Pattern
* DTO Pattern
* Middleware Global para Tratamento de Exceções
* Migrations
* Integração com MySQL
