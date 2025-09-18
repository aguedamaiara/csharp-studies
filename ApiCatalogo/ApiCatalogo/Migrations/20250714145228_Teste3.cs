using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ApiCatalogo.Migrations
{
    /// <inheritdoc />
    public partial class Teste3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Produtos",
                keyColumn: "ProdutoId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Produtos",
                keyColumn: "ProdutoId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Categorias",
                keyColumn: "CategoriaId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Categorias",
                keyColumn: "CategoriaId",
                keyValue: 2);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Categorias",
                columns: new[] { "CategoriaId", "ImagemUrl", "Nome" },
                values: new object[,]
                {
                    { 1, "bebidas.jpg", "Bebidas" },
                    { 2, "lanches.jpg", "Lanches" }
                });

            migrationBuilder.InsertData(
                table: "Produtos",
                columns: new[] { "ProdutoId", "CategoriaId", "DataCadastro", "Descricao", "Estoque", "ImagemUrl", "Nome", "Preco" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2025, 7, 14, 11, 49, 48, 643, DateTimeKind.Local).AddTicks(7241), "Refrigerante", 100f, "coca.jpg", "Coca-Cola", 5.00m },
                    { 2, 2, new DateTime(2025, 7, 14, 11, 49, 48, 643, DateTimeKind.Local).AddTicks(7248), "Lanche", 50f, "burger.jpg", "Hambúrguer", 15.00m }
                });
        }
    }
}
