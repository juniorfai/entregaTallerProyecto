using System.ComponentModel.DataAnnotations;

namespace PlataformaRecetas.Models 
{
    public class CategoriaReceta
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Nombre de Categoría")]
        public string Nombre { get; set; }
    }
}
