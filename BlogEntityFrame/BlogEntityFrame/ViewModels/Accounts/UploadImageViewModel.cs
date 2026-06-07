using System.ComponentModel.DataAnnotations;

namespace BlogEntityFrame.ViewModels.Accounts
{
    public class UploadImageViewModel
    {
        [Required(ErrorMessage ="Imagem inválida")]
        public string Base64Image { get; set; }
    }
}
