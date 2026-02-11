# API Usage Examples

## Prerequisites
- Start the services using Docker Compose: `docker-compose up -d`
- API will be available at `http://localhost:8080`
- Swagger UI: `http://localhost:8080/swagger`

## Authentication

### Login
```bash
POST http://localhost:8080/api/auth/login
Content-Type: application/json

{
  "username": "admin",
  "password": "admin"
}
```

**Response:**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
}
```

**Note:** Copy the token and use it in the `Authorization` header for all subsequent requests.

---

## Product Management

### 1. List All Products (with pagination)

```bash
GET http://localhost:8080/api/produtos?page=0&size=20&sort=nome,asc
Authorization: Bearer {your-token}
```

**Query Parameters:**
- `page` (optional, default: 0) - Page number
- `size` (optional, default: 20) - Number of items per page
- `sort` (optional, default: "id,asc") - Sort field and direction

**Response:**
```json
{
  "content": [
    {
      "id": 1,
      "nome": "Hambúrguer Clássico",
      "descricao": "Hambúrguer artesanal com queijo, alface e tomate",
      "preco": 25.90,
      "categoria": "LANCHES",
      "restauranteId": 1,
      "imagemUrl": "https://example.com/images/hamburger.jpg",
      "disponivel": true,
      "tempoPreparoMinutos": 20,
      "dataCriacao": "2024-01-15T10:30:00Z",
      "dataAtualizacao": "2024-01-15T10:30:00Z"
    }
  ],
  "totalElements": 3,
  "totalPages": 1,
  "currentPage": 0,
  "pageSize": 20,
  "hasNext": false,
  "hasPrevious": false
}
```

---

### 2. Get Product by ID

```bash
GET http://localhost:8080/api/produtos/1
Authorization: Bearer {your-token}
```

**Response:**
```json
{
  "id": 1,
  "nome": "Hambúrguer Clássico",
  "descricao": "Hambúrguer artesanal com queijo, alface e tomate",
  "preco": 25.90,
  "categoria": "LANCHES",
  "restauranteId": 1,
  "imagemUrl": "https://example.com/images/hamburger.jpg",
  "disponivel": true,
  "tempoPreparoMinutos": 20,
  "dataCriacao": "2024-01-15T10:30:00Z",
  "dataAtualizacao": "2024-01-15T10:30:00Z"
}
```

---

### 3. Get Products by Category

```bash
GET http://localhost:8080/api/produtos/categoria/LANCHES
Authorization: Bearer {your-token}
```

**Available Categories:**
- BEBIDA
- PRATO_PRINCIPAL
- ACOMPANHAMENTO
- SOBREMESA
- LANCHES
- PIZZAS
- PROMOCOES

---

### 4. Get Products by Restaurant

```bash
GET http://localhost:8080/api/produtos/restaurante/1
Authorization: Bearer {your-token}
```

---

### 5. Create New Product

```bash
POST http://localhost:8080/api/produtos
Authorization: Bearer {your-token}
Content-Type: application/json

{
  "nome": "Pizza Margherita Grande",
  "descricao": "Pizza de mussarela com tomate e manjericão fresco",
  "preco": 49.90,
  "categoria": "PIZZAS",
  "restauranteId": 1,
  "imagemUrl": "https://example.com/images/pizza-margherita.jpg",
  "disponivel": true,
  "tempoPreparoMinutos": 30
}
```

**Response:** `201 Created`
```json
{
  "id": 4,
  "nome": "Pizza Margherita Grande",
  "descricao": "Pizza de mussarela com tomate e manjericão fresco",
  "preco": 49.90,
  "categoria": "PIZZAS",
  "restauranteId": 1,
  "imagemUrl": "https://example.com/images/pizza-margherita.jpg",
  "disponivel": true,
  "tempoPreparoMinutos": 30,
  "dataCriacao": "2024-01-15T12:00:00Z",
  "dataAtualizacao": "2024-01-15T12:00:00Z"
}
```

---

### 6. Update Product

```bash
PUT http://localhost:8080/api/produtos/4
Authorization: Bearer {your-token}
Content-Type: application/json

{
  "nome": "Pizza Margherita Família",
  "descricao": "Pizza de mussarela com tomate e manjericão fresco - Tamanho Família",
  "preco": 69.90,
  "categoria": "PIZZAS",
  "restauranteId": 1,
  "imagemUrl": "https://example.com/images/pizza-margherita.jpg",
  "disponivel": true,
  "tempoPreparoMinutos": 35
}
```

**Response:** `200 OK`
```json
{
  "id": 4,
  "nome": "Pizza Margherita Família",
  "descricao": "Pizza de mussarela com tomate e manjericão fresco - Tamanho Família",
  "preco": 69.90,
  "categoria": "PIZZAS",
  "restauranteId": 1,
  "imagemUrl": "https://example.com/images/pizza-margherita.jpg",
  "disponivel": true,
  "tempoPreparoMinutos": 35,
  "dataCriacao": "2024-01-15T12:00:00Z",
  "dataAtualizacao": "2024-01-15T12:15:00Z"
}
```

---

### 7. Delete Product

```bash
DELETE http://localhost:8080/api/produtos/4
Authorization: Bearer {your-token}
```

**Response:** `204 No Content`

---

## Error Responses

### 400 Bad Request - Validation Error
```json
{
  "statusCode": 400,
  "message": "Validation failed",
  "errors": [
    "Nome is required",
    "Preco must be greater than 0"
  ],
  "timestamp": "2024-01-15T12:30:00Z"
}
```

### 401 Unauthorized
```json
{
  "statusCode": 401,
  "message": "Invalid credentials",
  "errors": [],
  "timestamp": "2024-01-15T12:30:00Z"
}
```

### 404 Not Found
```json
{
  "statusCode": 404,
  "message": "Produto with ID 999 not found",
  "errors": [],
  "timestamp": "2024-01-15T12:30:00Z"
}
```

### 500 Internal Server Error
```json
{
  "statusCode": 500,
  "message": "An internal server error occurred",
  "errors": [
    "Detailed error message"
  ],
  "timestamp": "2024-01-15T12:30:00Z"
}
```

---

## Testing with cURL

### Login
```bash
curl -X POST http://localhost:8080/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"username":"admin","password":"admin"}'
```

### Get All Products
```bash
curl -X GET "http://localhost:8080/api/produtos?page=0&size=20" \
  -H "Authorization: Bearer YOUR_TOKEN_HERE"
```

### Create Product
```bash
curl -X POST http://localhost:8080/api/produtos \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer YOUR_TOKEN_HERE" \
  -d '{
    "nome": "Açaí 500ml",
    "descricao": "Açaí natural com banana e granola",
    "preco": 18.50,
    "categoria": "SOBREMESA",
    "restauranteId": 1,
    "imagemUrl": "https://example.com/images/acai.jpg",
    "disponivel": true,
    "tempoPreparoMinutos": 10
  }'
```

---

## Testing with PowerShell

### Login
```powershell
$response = Invoke-RestMethod -Uri "http://localhost:8080/api/auth/login" `
  -Method Post `
  -Headers @{"Content-Type"="application/json"} `
  -Body '{"username":"admin","password":"admin"}'

$token = $response.token
Write-Host "Token: $token"
```

### Get All Products
```powershell
$headers = @{
  "Authorization" = "Bearer $token"
}

Invoke-RestMethod -Uri "http://localhost:8080/api/produtos?page=0&size=20" `
  -Method Get `
  -Headers $headers
```

### Create Product
```powershell
$body = @{
  nome = "Suco Natural de Laranja"
  descricao = "Suco de laranja natural - 300ml"
  preco = 8.50
  categoria = "BEBIDA"
  restauranteId = 1
  imagemUrl = "https://example.com/images/orange-juice.jpg"
  disponivel = $true
  tempoPreparoMinutos = 5
} | ConvertTo-Json

$headers = @{
  "Authorization" = "Bearer $token"
  "Content-Type" = "application/json"
}

Invoke-RestMethod -Uri "http://localhost:8080/api/produtos" `
  -Method Post `
  -Headers $headers `
  -Body $body
```

---

## Redis Cache

The API uses Redis for caching to improve performance. Cached data includes:

1. **Individual Products**: Cached when retrieved by ID
2. **Product Lists**: Paginated lists are cached
3. **Category Filters**: Products by category are cached
4. **Restaurant Filters**: Products by restaurant are cached

**Cache TTL**: 10 minutes

**Cache Invalidation**: Automatic on create, update, or delete operations

To view Redis cache keys:
```bash
docker exec -it foodstack-redis redis-cli
KEYS *
GET "FoodStack:produto:id:1"
```
