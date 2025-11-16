using APIAdminRh.Models;
using APIAdminRh.Service;
using Microsoft.Ajax.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
using System.Web.Configuration;


namespace APIAdminRh.Controllers
{
    public class SalarioBaseController : ApiController
    {
        private readonly SalarioBaseService _salarioBaseService;

        public SalarioBaseController()
        {
            string conexion = System.Configuration.ConfigurationManager.AppSettings["ConexionBD"];
            _salarioBaseService = new SalarioBaseService(conexion);
        }

        [HttpGet]
        [Route("api/apicubo/salario-base")]
        public IHttpActionResult GetSalariosPorSexoYCargo()
        {
            var resultado = _salarioBaseService.ObtenerSalariosPorSexoYCargo();
            return Ok(resultado);
        }
    }

}
