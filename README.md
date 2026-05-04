# Payments API

A RESTful API for managing payment transactions built with ASP.NET Core and .NET 10.

## 🚀 Features

- Create new payments
- Retrieve payment details by ID
- List all payments
- In-memory data storage for development
- RESTful API design
- Automatic data seeding for testing

## 🛠️ Tech Stack

- **.NET 10** - Latest .NET framework
- **ASP.NET Core** - Web API framework
- **C#** - Programming language
- **Minimal API** - Lightweight API approach

## 📋 Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [Visual Studio 2026](https://visualstudio.microsoft.com/) or [VS Code](https://code.visualstudio.com/)
- [Postman](https://www.postman.com/) (optional, for API testing)

## 🔧 Installation

1. **Clone the repository**
   ```bash
   git clone https://github.com/YOUR_USERNAME/payments-api.git
   cd payments-api
   ```

2. **Restore dependencies**
   ```bash
   dotnet restore
   ```

3. **Build the project**
   ```bash
   dotnet build
   ```

4. **Run the application**
   ```bash
   dotnet run
   ```

The API will be available at:
- HTTPS: `https://localhost:7081`
- HTTP: `http://localhost:5239`

## 📚 API Endpoints

### Get All Payments
```http
GET /api/payments
```

**Response:** `200 OK`
```json
[
  {
    "id": 1,
    "customerId": 101,
    "amount": 250.00,
    "currency": "SEK",
    "orderId": "ORD-001",
    "status": 0,
    "createdAt": "2026-05-04T03:30:00"
  }
]
```

### Get Payment by ID
```http
GET /api/payments/{id}
```

**Response:** `200 OK` or `404 Not Found`
```json
{
  "id": 1,
  "customerId": 101,
  "amount": 250.00,
  "currency": "SEK",
  "orderId": "ORD-001",
  "status": 0,
  "createdAt": "2026-05-04T03:30:00"
}
```

### Create Payment
```http
POST /api/payments
Content-Type: application/json
```

**Request Body:**
```json
{
  "customerId": 104,
  "amount": 299.99,
  "currency": "SEK",
  "orderId": "ORD-004"
}
```

**Response:** `201 Created`
```json
{
  "id": 4,
  "customerId": 104,
  "amount": 299.99,
  "currency": "SEK",
  "orderId": "ORD-004",
  "status": 0,
  "createdAt": "2026-05-04T03:35:00"
}
```

## 📊 Payment Status Enum

| Value | Status      |
|-------|-------------|
| 0     | Pending     |
| 1     | Authorized  |
| 2     | Paid        |
| 3     | Failed      |
| 4     | Refunded    |
| 5     | Cancelled   |

## 🗂️ Project Structure

```
payments/
├── Controllers/
│   └── PaymentsController.cs    # API endpoints
├── Models/
│   ├── Payment.cs                # Payment entity
│   ├── PaymentResponse.cs        # Response DTO
│   ├── CreatePaymentRequest.cs   # Request DTO
│   └── PaymentStatus.cs          # Status enum
├── Services/
│   ├── IPaymentService.cs        # Service interface
│   └── PaymentService.cs         # Service implementation
├── Data/
│   └── DataSeeder.cs             # Seed data
├── Program.cs                     # Application entry point
└── payments.csproj               # Project file
```

## 🧪 Testing with Postman

1. Import the collection (or create requests manually)
2. Set base URL: `https://localhost:7081`
3. Disable SSL verification in Postman settings if needed
4. Use the endpoints listed above

## 🔒 Security Notes

⚠️ **This is a development version with in-memory storage:**
- Data is lost when the application stops
- No authentication/authorization implemented
- SSL certificate is self-signed (development)

**For production:**
- Add database (Entity Framework Core with SQL Server/PostgreSQL)
- Implement authentication (JWT, OAuth 2.0)
- Add input validation and error handling
- Use HTTPS with valid certificates
- Add logging and monitoring

## 🛣️ Roadmap

- [ ] Add Entity Framework Core with SQL Server
- [ ] Implement PUT/PATCH for updating payments
- [ ] Implement DELETE for removing payments
- [ ] Add authentication and authorization
- [ ] Add comprehensive error handling
- [ ] Add input validation with Data Annotations
- [ ] Add unit and integration tests
- [ ] Add Swagger/OpenAPI documentation
- [ ] Add logging with Serilog
- [ ] Add Docker support

## 📝 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## 👤 Author

**Your Name**
- GitHub: [@YOUR_USERNAME](https://github.com/YOUR_USERNAME)

## 🤝 Contributing

Contributions, issues, and feature requests are welcome!

1. Fork the project
2. Create your feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit your changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to the branch (`git push origin feature/AmazingFeature`)
5. Open a Pull Request

## ⭐ Show your support

Give a ⭐️ if this project helped you!
