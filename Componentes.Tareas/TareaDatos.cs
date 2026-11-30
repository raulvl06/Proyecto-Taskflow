using System;

namespace Componentes.Tareas
{
    public class TareaDatos
    {
        public string Id { get; set; } = "";

        public string Titulo { get; set; } = "";

        public string Descripcion { get; set; } = "";

        public string ColumnaId { get; set; } = "";

        // Fecha opcional de vencimiento
        public DateTime? FechaVencimiento { get; set; }
    }
}