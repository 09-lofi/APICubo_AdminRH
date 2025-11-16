using APIAdminRh.Models;
using APIAdminRh.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;

namespace APIAdminRh.Controllers
{
    public class DeduccionController : ApiController
    {
        private readonly DeduccionService _deduccionService;

        public DeduccionController()
        {
            string conexion = System.Configuration.ConfigurationManager.AppSettings["ConexionBD"];
            _deduccionService = new DeduccionService(conexion);
        }

        [HttpGet]
        [Route("api/apicubo/total-deduccion")]
        public IHttpActionResult GetTotalDeduccion()
        {
            var resultado = _deduccionService.ObtenerTotalDeduccionesPorMesActual();
            return Ok(resultado);
        }
    }

}