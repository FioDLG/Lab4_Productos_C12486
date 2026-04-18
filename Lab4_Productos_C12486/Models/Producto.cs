using System.ComponentModel.DataAnnotations;

namespace Lab4_Productos_C12486.Models
{
    public class Producto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio.")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "La categoría es obligatoria.")]
        public string Categoria { get; set; }

        [Range(0.01, 999999, ErrorMessage = "El precio debe estar entre 0.01 y 999999.")]
        public decimal Precio { get; set; }
    }
}
