using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace APIAdminRh.Models
{
    public class DatosSalarioBase
    {
        public string Cargo { get; set; }
        public decimal SexoF { get; set; }  // Salario base para Femenino
        public decimal SexoM { get; set; }  // Salario base para Masculino
    }
}