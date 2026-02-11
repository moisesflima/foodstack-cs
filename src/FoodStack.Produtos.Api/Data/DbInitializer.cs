using FoodStack.Produtos.Api.Models.Entities;

namespace FoodStack.Produtos.Api.Data;

public static class DbInitializer
{
    public static void Initialize(AppDbContext context)
    {
        context.Database.EnsureCreated();

        // Check if users already exist
        if (context.Users.Any())
        {
            return; // Database has been seeded
        }

        // Create admin user with hashed password
        var adminUser = new User
        {
            Username = "admin",
            Password = BCrypt.Net.BCrypt.HashPassword("admin"),
            Role = "ADMIN",
            Enabled = true,
            AccountNonExpired = true,
            AccountNonLocked = true,
            CredentialsNonExpired = true
        };

        context.Users.Add(adminUser);
        context.SaveChanges();

        // Add sample products if needed
        if (!context.Produtos.Any())
        {
            var produtos = new[]
            {
                Produto.Builder()
                    .WithNome("Hambúrguer Clássico")
                    .WithDescricao("Hambúrguer artesanal com queijo, alface e tomate")
                    .WithPreco(25.90m)
                    .WithCategoria(Enums.Categoria.LANCHES)
                    .WithRestauranteId(1)
                    .WithImagemUrl("https://example.com/images/hamburger.jpg")
                    .WithDisponivel(true)
                    .WithTempoPreparoMinutos(20)
                    .Build(),

                Produto.Builder()
                    .WithNome("Pizza Margherita")
                    .WithDescricao("Pizza tradicional com molho de tomate, mussarela e manjericão")
                    .WithPreco(45.00m)
                    .WithCategoria(Enums.Categoria.PIZZAS)
                    .WithRestauranteId(1)
                    .WithImagemUrl("https://example.com/images/pizza.jpg")
                    .WithDisponivel(true)
                    .WithTempoPreparoMinutos(30)
                    .Build(),

                Produto.Builder()
                    .WithNome("Coca-Cola 350ml")
                    .WithDescricao("Refrigerante gelado")
                    .WithPreco(5.00m)
                    .WithCategoria(Enums.Categoria.BEBIDA)
                    .WithRestauranteId(1)
                    .WithImagemUrl("https://example.com/images/coca.jpg")
                    .WithDisponivel(true)
                    .WithTempoPreparoMinutos(2)
                    .Build()
            };

            context.Produtos.AddRange(produtos);
            context.SaveChanges();
        }
    }
}
