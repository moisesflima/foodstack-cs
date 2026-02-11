# Guia Rápido - FoodStack Produtos API

## 🚀 Início Rápido

### Opção 1: Executar com Docker (Recomendado)

```powershell
# 1. Iniciar todos os serviços
docker-compose up -d

# 2. Aguardar serviços ficarem prontos (aproximadamente 30 segundos)
docker-compose logs -f produtos-api

# 3. Acessar a API
# API: http://localhost:8080
# Swagger: http://localhost:8080/swagger
```

### Opção 2: Executar Localmente

**Pré-requisitos:**
- SQL Server rodando na porta 1433
- Redis rodando na porta 6379

```powershell
# 1. Navegar até o projeto
cd src/FoodStack.Produtos.Api

# 2. Restaurar dependências
dotnet restore

# 3. Executar a aplicação
dotnet run
```

## 🔑 Testar a API

### 1. Fazer Login

```powershell
$login = @{
    username = "admin"
    password = "admin"
} | ConvertTo-Json

$response = Invoke-RestMethod -Uri "http://localhost:8080/api/auth/login" `
    -Method Post `
    -ContentType "application/json" `
    -Body $login

$token = $response.token
Write-Host "Token obtido: $token"
```

### 2. Listar Produtos

```powershell
$headers = @{
    "Authorization" = "Bearer $token"
}

Invoke-RestMethod -Uri "http://localhost:8080/api/produtos" `
    -Method Get `
    -Headers $headers | ConvertTo-Json -Depth 10
```

### 3. Criar um Produto

```powershell
$novoProduto = @{
    nome = "Açaí Bowl 500ml"
    descricao = "Açaí natural com banana, granola e mel"
    preco = 22.50
    categoria = "SOBREMESA"
    restauranteId = 1
    imagemUrl = "https://example.com/acai.jpg"
    disponivel = $true
    tempoPreparoMinutos = 10
} | ConvertTo-Json

Invoke-RestMethod -Uri "http://localhost:8080/api/produtos" `
    -Method Post `
    -Headers $headers `
    -ContentType "application/json" `
    -Body $novoProduto | ConvertTo-Json -Depth 10
```

## 📊 Dados de Seed

O banco de dados é inicializado automaticamente com:

### Usuário Padrão
- **Username**: admin
- **Password**: admin
- **Role**: ADMIN

### Produtos de Exemplo
1. Hambúrguer Clássico (LANCHES) - R$ 25,90
2. Pizza Margherita (PIZZAS) - R$ 45,00
3. Coca-Cola 350ml (BEBIDA) - R$ 5,00

## 🛠️ Comandos Úteis

### Build e Testes

```powershell
# Compilar a solution
dotnet build FoodStack.Produtos.sln

# Executar testes
dotnet test FoodStack.Produtos.sln

# Executar testes com cobertura
dotnet test FoodStack.Produtos.sln --collect:"XPlat Code Coverage"
```

### Docker

```powershell
# Iniciar serviços
docker-compose up -d

# Ver logs
docker-compose logs -f

# Apenas logs da API
docker-compose logs -f produtos-api

# Parar serviços
docker-compose down

# Parar e remover volumes (limpar dados)
docker-compose down -v

# Reconstruir imagens
docker-compose build --no-cache
docker-compose up -d
```

### Banco de Dados

```powershell
# Conectar ao SQL Server
docker exec -it foodstack-sqlserver /opt/mssql-tools18/bin/sqlcmd `
    -S localhost -U sa -P YourPassword123! -C

# Verificar produtos no banco
SELECT * FROM Produtos;
GO

# Verificar usuários
SELECT * FROM Users;
GO
```

### Redis

```powershell
# Conectar ao Redis
docker exec -it foodstack-redis redis-cli

# Listar todas as chaves
KEYS *

# Ver conteúdo de um produto em cache
GET "FoodStack:produto:id:1"

# Limpar cache
FLUSHALL
```

## 📝 Estrutura do Projeto

```
FoodStack.Produtos/
├── src/
│   └── FoodStack.Produtos.Api/          # Projeto principal da API
│       ├── Controllers/                  # Endpoints HTTP
│       ├── Services/                     # Lógica de negócio
│       ├── Repository/                   # Acesso a dados
│       ├── Models/                       # Entidades do domínio
│       ├── DTOs/                         # Objetos de transferência
│       ├── Data/                         # Contexto EF Core
│       ├── Middleware/                   # Tratamento global
│       └── Security/                     # JWT e autenticação
├── tests/
│   └── FoodStack.Produtos.Tests/        # Testes unitários
├── Dockerfile                            # Build da imagem Docker
├── docker-compose.yml                    # Orquestração de containers
└── README.md                             # Documentação principal
```

## 🔍 Verificar Saúde dos Serviços

```powershell
# Status dos containers
docker-compose ps

# Verificar se SQL Server está pronto
docker exec foodstack-sqlserver /opt/mssql-tools18/bin/sqlcmd `
    -S localhost -U sa -P YourPassword123! -Q "SELECT 1" -C

# Verificar se Redis está pronto
docker exec foodstack-redis redis-cli ping
```

## 🐛 Troubleshooting

### Problema: API não inicia

**Solução 1:** Verificar se SQL Server e Redis estão rodando
```powershell
docker-compose ps
```

**Solução 2:** Ver logs de erro
```powershell
docker-compose logs produtos-api
```

### Problema: Erro de conexão com banco de dados

**Solução:** Aguardar o SQL Server inicializar completamente (pode levar até 1 minuto)
```powershell
docker-compose logs -f sql-server
```

### Problema: Porta 8080 já está em uso

**Solução:** Alterar a porta no docker-compose.yml
```yaml
produtos-api:
  ports:
    - "8081:8080"  # Alterar para 8081
```

## 📚 Recursos Adicionais

- **Swagger UI**: http://localhost:8080/swagger - Documentação interativa da API
- **README.md**: Documentação completa do projeto
- **API_USAGE.md**: Exemplos detalhados de uso da API

## 🎯 Próximos Passos

1. ✅ Explorar API via Swagger UI
2. ✅ Testar autenticação JWT
3. ✅ Criar, atualizar e deletar produtos
4. ✅ Verificar cache no Redis
5. ✅ Consultar dados no SQL Server
6. ✅ Executar testes unitários

---

**Dúvidas?** Consulte a documentação completa no README.md ou abra uma issue no repositório.
