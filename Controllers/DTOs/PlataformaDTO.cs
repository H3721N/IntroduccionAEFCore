using System.ComponentModel.DataAnnotations;

namespace IntroduccionAEFCore.Controllers.DTOs
{
    public class PlataformaDTO
    {
        [Required]
        public string Nombre { get; set; } = null!;

        [MaxLength(150)]
        public int NumClientes { get; set; }
    }
}
