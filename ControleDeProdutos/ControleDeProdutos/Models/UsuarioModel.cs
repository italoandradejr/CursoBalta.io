using System.ComponentModel.DataAnnotations.Schema;

namespace ControleDeProdutos.Models
{
    [Table("Usuario")]
    public class UsuarioModel
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Email { get; set; }
        public string Senha { get; set; }
    }
}
