using System.ComponentModel.DataAnnotations;

namespace BlogEntityFrame.ViewModels.Accounts
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage ="O nome é obrigatório")]
        public string Name { get; set; }


        [Required(ErrorMessage ="O Email é Obrigatório")]
        [EmailAddress(ErrorMessage ="Email invalido")]
        public string Email { get; set; }


    }
}
