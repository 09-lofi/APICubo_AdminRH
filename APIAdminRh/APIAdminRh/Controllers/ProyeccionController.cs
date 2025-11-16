using APIAdminRh.Models;
using APIAdminRh.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;

namespace APIAdminRh.Controllers
{
    public class ProyeccionController : ApiController
    {
        private readonly ProyeccionService _proyeccionService;

        public ProyeccionController()
        {
            string conexion = System.Configuration.ConfigurationManager.AppSettings["ConexionBD"];
            _proyeccionService = new ProyeccionService(conexion);
        }

        [HttpGet]
        [Route("api/apicubo/proyeccion")]
        public IHttpActionResult GetProyeccionSalarioBruto()
        {
            var resultado = _proyeccionService.ObtenerProyeccionPorMesActual();
            return Ok(resultado);
        }
    }

}