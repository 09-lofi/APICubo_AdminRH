using APIAdminRh.Models;
using APIAdminRh.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;

namespace APIAdminRh.Controllers
{

    public class BeneficioController : ApiController
    {
        private readonly BeneficioService _beneficioService;

        public BeneficioController()
        {
            string conexion = System.Configuration.ConfigurationManager.AppSettings["ConexionBD"];
            _beneficioService = new BeneficioService(conexion);
        }

        [HttpGet]
        [Route("api/apicubo/beneficio-total")]
        public IHttpActionResult GetBeneficioTotal()
        {
            var resultado = _beneficioService.ObtenerTotalBeneficioPorMesActual();
            return Ok(resultado);
        }
    }
}