# 📦 Order Management API with Background Email Service

## 🚀 Overview
- A **.NET 8 Web API** for managing customer orders.  
- Uses **Entity Framework Core (SQL Server)** for data persistence.  
- Implements an **Email Queue + Background Service** to send order confirmation emails asynchronously.  
- Emails are sent via **SMTP**, configurable through `appsettings.json`.  

---

## 🏗️ Project Architecture

### Controllers
- **OrdersController**
  - `POST /api/orders` → Places a new order, saves order + items in DB, and enqueues an email.  
  - `GET /api/orders/{id}` → Fetches order details including items.  

### DbContext (AppDbContext)
- Manages `Orders`, `OrderItems`, and `EmailQueue` tables.  
- Configures relationships and constraints using Fluent API.  

### Background Service (EmailBackgroundService)
- Runs every 20s (configurable).  
- Fetches unsent emails (`IsSent = false, Attempts < 5`).  
- Sends them via SMTP, updates status (`IsSent`, `SentAt`, `Attempts`, `LastError`).  

### Email Sender (SmtpEmailSender)
- Sends emails using `SmtpClient`.  
- Credentials and settings injected via `IOptions<SmtpSettings>`.  


## 📂 Database Schema

- **Orders**  
  - `Id` (PK), `CustomerEmail`, `TotalAmount`, `CreatedAt`

- **OrderItems**  
  - `Id` (PK), `OrderId` (FK), `ProductName`, `Quantity`, `UnitPrice`

- **EmailQueue**  
  - `Id` (PK), `ToEmail`, `Subject`, `Body`, `IsSent`, `SentAt`, `Attempts`, `LastError`, `CreatedAt`
 
## ⚙️ Configuration

### 🔑 Connection String (`appsettings.json`)
```json
"ConnectionStrings": {
  "SqlServer": "Server=localhost\\SQLEXPRESS;Database=PracticeDB;Trusted_Connection=True;TrustServerCertificate=True"
}
```

### 🔑 SMTP Settings (`appsettings.json`)
```json
"SmtpSettings": {
  "Server": "smtp.gmail.com",
  "Port": 587,
  "FromEmail": "your-email@gmail.com",
  "AppPassword": "your-app-password"
}
```

⚠️ For Gmail, enable App Passwords (requires 2FA enabled).

### ▶️ How It Works

- Place Order API Call
- Request JSON with CustomerEmail and Items.
- Saves order + items in DB.
- Enqueues a confirmation email in EmailQueue.
- Background Email Worker
- Every 20s, fetches pending emails.
- Sends via SMTP.
- Updates DB with sent status or error info.

 ### ✅ Features

 - Place order with multiple items.
 - Auto-calculates total amount.
 - Transactional save (rolls back on failure).
 - Email queueing system for reliability.
 - Background worker retries failed emails (max 5 attempts).
 - Configurable via appsettings.json.

### 🛠️ Tech Stack

- .NET 8 Web API
- Entity Framework Core 8 (SQL Server)
- BackgroundService (Worker)
- SMTP (System.Net.Mail)
- Swagger/OpenAPI
