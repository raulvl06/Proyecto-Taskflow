
using System.Collections.Generic;

namespace Componentes.Tareas
{
    public class ColumnaDatos
    {
        public string Id { get; set; } = "";

        public string Nombre { get; set; } = "";

        public string Color { get; set; } = "#E2E8F0";

        public List<TareaDatos> Tareas { get; set; } =
            new List<TareaDatos>();
    }
}

