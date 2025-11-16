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
    public class NominaController : ApiController
    {
        private readonly NominaService _nominaMensualService;

        public NominaController()
        {
            string conexion = System.Configuration.ConfigurationManager.AppSettings["ConexionBD"];
            _nominaMensualService = new NominaService(conexion);
        }

        [HttpGet]
        [Route("api/apicubo/nomina-mensual")]
        public IHttpActionResult GetCostoNominaMensual()
        {
            var resultado = _nominaMensualService.ObtenerCostoNominaMensual();
            return Ok(resultado);
        }
    }
}