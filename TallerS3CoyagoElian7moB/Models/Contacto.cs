using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TallerS3CoyagoElian7moB.Models
{
    public class Contacto
    {
        public string TipoIdentificacion { get; set; }
        public string Identificacion { get; set; }
        public string Nombres { get; set; }
        public string Apellidos { get; set; }
        public DateTime Fecha { get; set; }
        public string Correo { get; set; }
        public decimal Salario { get; set; }

        public decimal CalcularAporteIESS()
        {
            // Aporte del empleado al IESS es 9.45% del salario
            return Salario * 0.0945m;
        }
    }
}
