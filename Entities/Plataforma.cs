namespace IntroduccionAEFCore.Entities
{
    public class Plataforma
    {
        public Guid Id { get; set; }

        public string? Nombre { get; set; } = null;

        public int NumClientes { get; set; }
    }
}
