using Microsoft.EntityFrameworkCore;
using MiniCatalago.Core.Interfaces;
using MiniCatalago.Infraestruture.Data;
using MiniCatalago.Infraestruture.Services;
using System.Collections.Generic;
using System.Xml.Linq;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// Configuração do Entity Framework Core para usar um banco de dados em memória
builder.Services.AddDbContext<ProductDbContext>(options =>
    options.UseInMemoryDatabase("ProductDB"));



// Configuração do CORS para permitir requisições de qualquer origem
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


// Injeção de dependências para o repositório e serviço de produtos
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IProductService, ProductService>();


// Configuração do Swagger para documentação da API
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

// 3. Criação de um endpoint para obter todos os produtos, de forma Monolítica
app.MapPost("/products", async (CreateProductRequest string Name,  decimal Price,  string Type) =>
{
    if (string.IsNullOrEmpty(product.Name) || product.Price <= 0)
    {
        return Results.BadRequest("Product name and price must be valid.");
    }

    // Validação do tipo de produto
    decimal finalPrice = product.Price;
    if (product.Type == "Eletrônico")
    {
        finalPrice *= 0.9m; // Aplicando 10% de desconto
    }
    else if (product.Type == "Vestuário")
    {
        finalPrice *= 0.8m; // Aplicando 20% de desconto
    }

    // Criação do produto final com o preço ajustado
    var finalProduct = new Product
    {
        Name = product.Name,
        Price = finalPrice,
        Type = product.Type
    };

    // Adiciona o produto ao contexto do banco de dados
    dbContext.Products.Add(finalProduct);
    // Salva as alterações no banco de dados
    await dbContext.SaveChangesAsync();
    // Retorna o produto criado com status 201 Created
    return Results.Created($"/products/{finalProduct.Id}", finalProduct);

});


app.Run();

public record CreateProductRequest(
    string Name,
    decimal Price,
    string Type
);


//Definições de Entidade e Context

public class Product
{
    public int Id { get; set; } // Adicionando Id como propriedade de chave primária
    public required string Name { get; set; } // Adicionando nome como required
    public decimal Price { get; set; } // Adicionando preço como decimal
    public string Type { get; set; } // Adicionando descrição como required

}
// Definição do DbContext para a entidade Product
public class ProductDbContext : DbContext
{
    public ProductDbContext(DbContextOptions<ProductDbContext> options) : base(options) { } // Construtor que recebe as opções de configuração do DbContext
    public DbSet<Product> Products { get; set; } // DbSet para a entidade Product, que representa a tabela de produtos no banco de dados
}