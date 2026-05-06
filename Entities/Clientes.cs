using System;
using System.Collections.Generic;
using System.Text;

namespace IntroduccionAEFCore.Entities
{
    public class Clientes
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();

        public string Nombre { get; set; } = default!;

        public string Genero { get; set; } = "N/A";

    }
}
