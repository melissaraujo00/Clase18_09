using System.Globalization;

namespace Clase18_09.Models
{
    public class LogCorreo
    {
        public int Id { get; set; }
        public int cliente_id { get; set; }
        public string correo_anterior { get; set; }
        public string correo_nuevo { get; set; }
        public string fecha { get; set; }

    }
}
