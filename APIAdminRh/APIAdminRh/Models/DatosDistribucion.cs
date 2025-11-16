using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace APIAdminRh.Models
{
    public class DatosDistribucion
    {
        public string Departamento { get; set; }
        public decimal SalarioNeto { get; set; }
        public decimal DistribucionPorcentual { get; set; }

        // Valor formateado como texto (ej. "10.157%")
        public string DistribucionPorcentualTexto => DistribucionPorcentual.ToString("0.000") + "%";

    }
}