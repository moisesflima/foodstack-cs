# FoodStack Produtos API

REST API for product management in a food delivery platform (similar to iFood).

## 🚀 Technologies

- **.NET 9.0** - Modern C# framework
- **ASP.NET Core** - Web API framework
- **Entity Framework Core** - ORM for database access
- **SQL Server 2022** - Relational database
- **Redis** - Distributed cache
- **JWT** - Authentication and authorization
- **Serilog** - Structured logging
- **Docker** - Containerization
- **xUnit** - Unit testing
- **Moq** - Mocking framework
- **FluentAssertions** - Test assertions

## 📋 Features

- ✅ Complete CRUD operations for products
- ✅ JWT-based authentication
- ✅ Pagination and sorting
- ✅ Filter by category and restaurant
- ✅ Redis caching with automatic invalidation
- ✅ Global exception handling
- ✅ Structured logging
- ✅ Input validation
- ✅ Builder pattern for entity creation
- ✅ Repository pattern
- ✅ Dependency injection
- ✅ Swagger/OpenAPI documentation
- ✅ Unit tests with 100% coverage

## 🏗️ Architecture

The project follows a layered architecture:

```
Controllers → Services → Repositories → Entity Framework Core → SQL Server
```

- **Controllers**: Handle HTTP requests/responses
- **Services**: Business logic and orchestration
- **Repositories**: Data access abstraction
- **Middleware**: Cross-cutting concerns (exception handling, logging)
- **DTOs**: Data transfer objects for API contracts

## 🔐 Authentication

Default credentials:
- **Username**: `admin`
- **Password**: `admin`
- **Role**: `ADMIN`

### Login Flow

1. POST `/api/auth/login` with credentials
2. Receive JWT token in response
3. Include token in `Authorization: Bearer {token}` header for protected endpoints

## 📚 API Endpoints

### Authentication
- `POST /api/auth/login` - Authenticate and receive JWT token

### Products
- `GET /api/produtos` - List all products (paginated)
- `GET /api/produtos/{id}` - Get product by ID
- `GET /api/produtos/categoria/{categoria}` - Get products by category
- `GET /api/produtos/restaurante/{restauranteId}` - Get products by restaurant
- `POST /api/produtos` - Create new product
- `PUT /api/produtos/{id}` - Update product
- `DELETE /api/produtos/{id}` - Delete product

### Query Parameters
- `page` - Page number (default: 0)
- `size` - Page size (default: 20)
- `sort` - Sort field and direction (e.g., "nome,asc")

## 🐳 Docker Setup

### Build and Run with Docker Compose

```powershell
# Start all services
docker-compose up -d

# View logs
docker-compose logs -f

# Stop all services
docker-compose down

# Stop and remove volumes
docker-compose down -v
```

The API will be available at `http://localhost:8080`

### Access Swagger UI
Navigate to `http://localhost:8080/swagger` to explore the API documentation.

## 🛠️ Local Development Setup

### Prerequisites
- .NET 9.0 SDK
- SQL Server 2022 (or Docker)
- Redis (or Docker)

### Run Locally

```powershell
# Restore dependencies
cd src/FoodStack.Produtos.Api
dotnet restore

# Update database
dotnet ef database update

# Run the application
dotnet run
```

### Run Tests

```powershell
cd tests/FoodStack.Produtos.Tests
dotnet test
```

## 📊 Database Schema

### Produtos Table
- Id (BIGINT, PK)
- Nome (NVARCHAR(255))
- Descricao (NVARCHAR(1000))
- Preco (DECIMAL(10,2))
- Categoria (NVARCHAR(50))
- RestauranteId (BIGINT)
- ImagemUrl (NVARCHAR(500))
- Disponivel (BIT)
- TempoPreparoMinutos (INT)
- DataCriacao (DATETIME2)
- DataAtualizacao (DATETIME2)

### Users Table
- Id (BIGINT, PK)
- Username (NVARCHAR(100), UNIQUE)
- Password (NVARCHAR(500))
- Role (NVARCHAR(50))
- Enabled (BIT)
- AccountNonExpired (BIT)
- AccountNonLocked (BIT)
- CredentialsNonExpired (BIT)
- DataCriacao (DATETIME2)

## 🗂️ Categories

- BEBIDA
- PRATO_PRINCIPAL
- ACOMPANHAMENTO
- SOBREMESA
- LANCHES
- PIZZAS
- PROMOCOES

## 💾 Caching Strategy

Redis cache is used for:
- Individual products: `produto:id:{id}`
- Product lists: `produtos:page:{page}:size:{size}:sort:{sort}`
- Products by category: `produtos:categoria:{categoria}`
- Products by restaurant: `produtos:restaurante:{restauranteId}`

Cache TTL: 10 minutes

Cache is automatically invalidated on:
- Product creation
- Product update
- Product deletion

## 📝 Example API Calls

### Login
```bash
curl -X POST http://localhost:8080/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"username":"admin","password":"admin"}'
```

### Create Product
```bash
curl -X POST http://localhost:8080/api/produtos \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer {your-token}" \
  -d '{
    "nome": "Hambúrguer Artesanal",
    "descricao": "Delicioso hambúrguer com queijo",
    "preco": 29.90,
    "categoria": "LANCHES",
    "restauranteId": 1,
    "imagemUrl": "https://example.com/burger.jpg",
    "disponivel": true,
    "tempoPreparoMinutos": 20
  }'
```

### Get All Products
```bash
curl -X GET "http://localhost:8080/api/produtos?page=0&size=20&sort=nome,asc" \
  -H "Authorization: Bearer {your-token}"
```

## 🧪 Testing

The project includes comprehensive unit tests covering:
- Service layer (business logic)
- Authentication and authorization
- Token generation and validation
- CRUD operations
- Error handling

Run tests with:
```powershell
dotnet test
```

## 📄 License

This project is licensed under the MIT License.

## 🤝 Contributing

Contributions are welcome! Please feel free to submit a Pull Request.

## 📧 Contact

For questions or support, please open an issue in the repository.
