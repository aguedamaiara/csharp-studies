using System.ComponentModel.DataAnnotations;

namespace GerenciadorDeProjetos.DTOs
{
    // DTO para receber os dados de criação de um novo produto.
    // DTO para EXIBIR os dados de um produto.
    // Note que ele não tem a propriedade "Categoria", apenas propriedades simples.
    public class ProdutoDTO
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public decimal Preco { get; set; }
    }

}
