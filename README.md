# 🛒 ECommerce Web API

A full-featured RESTful E-Commerce API built with **ASP.NET Core 10** and **Entity Framework Core**, featuring JWT authentication, role-based authorization, email verification, and a complete shopping workflow.

---

## ✨ Features

- **User Management** — Registration, login, email verification, role-based access (Admin / User)
- **Authentication** — JWT Bearer tokens with configurable expiration
- **Password Security** — BCrypt hashing
- **Product Catalog** — CRUD operations with categories
- **Shopping Cart** — Add/remove items, quantity management, stock validation
- **Order Processing** — Cart-to-order checkout with price snapshots and stock deduction
- **Payments** — Payment processing with status tracking (Pending, Completed, Failed, Cancelled)
- **Email Verification** — Token-based email verification via SMTP (MailKit)
- **Seed Data** — Pre-populated database with sample categories, products, users, orders, and payments

---

## 🛠️ Tech Stack

| Layer | Technology |
|---|---|
| **Framework** | ASP.NET Core 10 |
| **ORM** | Entity Framework Core 10 (Code-First) |
| **Database** | SQL Server (LocalDB) |
| **Auth** | JWT Bearer Authentication |
| **Hashing** | BCrypt.Net |
| **Email** | MailKit / System.Net.Mail |
| **API Docs** | OpenAPI (Swagger) |

---

## 📁 Project Structure

```
ECommerce/
├── Controllers/
│   ├── UsersController.cs
│   ├── ProductsController.cs
│   ├── CategoriesController.cs
│   ├── CartsController.cs
│   ├── OrdersController.cs
│   └── PaymentsController.cs
├── Models/
│   ├── Users.cs
│   ├── Products.cs
│   ├── Categories.cs
│   ├── Carts.cs
│   ├── CartItems.cs
│   ├── Orders.cs
│   ├── OrderItems.cs
│   ├── Payments.cs
│   └── ECommerceContext.cs
├── Services/
│   ├── UsersService.cs
│   ├── CartsService.cs
│   ├── OrdersService.cs
│   └── PaymentsService.cs
├── DTOs/
│   ├── UserLoginRequestDTO.cs
│   └── UserRegisterRequestDTO.cs
├── Migrations/
├── Program.cs
└── appsettings.json
```

---

## 🚀 Getting Started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [SQL Server](https://www.microsoft.com/en-us/sql-server) (LocalDB or full instance)

### Setup

1. **Clone the repository**
   ```bash
   git clone https://github.com/YOUR_USERNAME/ECommerce.git
   cd ECommerce/ECommerce
   ```

2. **Update the connection string** in `appsettings.json` if needed:
   ```json
   "ConnectionStrings": {
     "ECommerceDB": "Data Source=.;Initial Catalog=ECommerceDB;Integrated Security=True;Encrypt=False"
   }
   ```

3. **Apply database migrations**
   ```bash
   dotnet ef database update
   ```

4. **Run the application**
   ```bash
   dotnet run
   ```

5. **Access the API** at `https://localhost:7000` or `http://localhost:5262`

---

## 🔐 API Endpoints

### Users
| Method | Endpoint | Description |
|---|---|---|
| POST | `/api/user/register` | Register a new user |
| POST | `/api/user/login` | Login and receive JWT token |
| GET | `/api/user/verify?token=...` | Verify email address |
| GET | `/api/users` | Get all users |
| GET | `/api/users/{id}` | Get user by ID |

### Products
| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/products` | Get all products |
| GET | `/api/products/{id}` | Get product by ID |
| POST | `/api/products` | Create a product |
| PUT | `/api/products` | Update a product |
| DELETE | `/api/products/{id}` | Delete a product |

### Categories
| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/categories` | Get all categories |
| POST | `/api/categories` | Create a category |
| DELETE | `/api/categories/{id}` | Delete a category |

### Carts
| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/carts` | Get all carts |
| POST | `/api/carts/add` | Add item to cart |
| DELETE | `/api/carts/remove/{id}` | Remove item from cart |
| GET | `/api/carts/details/{id}` | Get cart with product details |

### Orders
| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/orders` | Get all orders |
| GET | `/api/orders/{id}` | Get order by ID |
| POST | `/api/orders` | Create an order |

### Payments
| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/payments` | Get all payments |
| GET | `/api/payments/{id}` | Get payment by ID 🔒 |
| POST | `/api/payments` | Create a payment |

> 🔒 = Requires Admin role

---

## 📊 Database Schema

```
Users ──── 1:1 ──── Carts
  │                   │
  │ 1:N               │ 1:N
  ▼                   ▼
Orders              CartItems ──── N:1 ──── Products
  │                                           │
  │ 1:N                                       │ N:1
  ▼                                           ▼
OrderItems ──── N:1 ──── Products          Categories
  │
Orders ──── 1:1 ──── Payments
```

---

## ⚙️ Configuration

JWT and SMTP settings are in `appsettings.json`:

```json
{
  "jwt": {
    "Key": "YourSecretKeyHere",
    "Issuer": "https://localhost:7000",
    "Audience": "https://localhost:7000",
    "AccessTokenExpirationMinutes": 55
  },
  "Smtp": {
    "Server": "your-smtp-server",
    "Port": 2525,
    "Username": "your-username",
    "Password": "your-password"
  }
}
```

---

## 📝 License

This project is for educational purposes.

---

<sub><sup>🔄 In progress</sup></sub>
