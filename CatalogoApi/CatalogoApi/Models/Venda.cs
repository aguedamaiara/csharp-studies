
namespace CatalogoApi.Models
{
        public class Venda
        {
            public int VendaId { get; set; }
            public int ProdutoId { get; set; }
            public int CategoriaId { get; set; }
            public int Quantidade { get; set; }
            public DateTime DataVenda { get; set; }
        
            public Produto? Produto { get; set; }
            public Categoria? Categoria { get; set; }
        }
    }
