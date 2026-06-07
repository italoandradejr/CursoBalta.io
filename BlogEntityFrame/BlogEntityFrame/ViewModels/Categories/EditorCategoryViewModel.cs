using System.ComponentModel.DataAnnotations;

namespace BlogEntityFrame.ViewModels.Categories
{
    public class EditorCategoryViewModel
    {
        [Required(ErrorMessage ="O nome é Obrigatório")]
        [StringLength(40, MinimumLength =3, ErrorMessage = "minino de 3 e maximo de 40 caracteres")]
        public string Name { get; set; }
        
        [Required(ErrorMessage = "O slug é Obrigatório")]
        public string Slug { get; set; }
    }
}
