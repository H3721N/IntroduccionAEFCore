using System.ComponentModel.DataAnnotations;

namespace IntroduccionAEFCore.Controllers.DTOs
{
    public class SeriesDTO
    {
        [Required]
        public string Nombre { get; set; } = null!;
    }
}
