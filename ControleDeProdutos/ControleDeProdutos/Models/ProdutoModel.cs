using System.ComponentModel.DataAnnotations.Schema;

namespace ControleDeProdutos.Models
{
    [Table("Produto")]
    public class ProdutoModel
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public string Descrição { get; set; }
        public double PrecoUnitario { get; set; }
        public int QuantidadeEmEstoque { get; set; }
    }
}
