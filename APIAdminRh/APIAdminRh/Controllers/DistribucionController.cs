using APIAdminRh.Models;
using APIAdminRh.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;

namespace APIAdminRh.Controllers
{
    public class DistribucionController : ApiController
    {
        private readonly DistribucionService _distribucionService;

        public DistribucionController()
        {
            string conexion = System.Configuration.ConfigurationManager.AppSettings["ConexionBD"];
            _distribucionService = new DistribucionService(conexion);
        }

        [HttpGet]
        [Route("api/apicubo/distribucion-departamental")]
        public IHttpActionResult GetDistribucionDepartamental()
        {
            var datos = _distribucionService.ObtenerDistribucionDepartamental();
            return Ok(datos);
        }
    }
}