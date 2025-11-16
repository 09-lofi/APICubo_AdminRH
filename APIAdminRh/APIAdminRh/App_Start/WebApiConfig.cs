using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Web.Http;
using System.Web.Http.Cors;


namespace APIAdminRh
{
    public static class WebApiConfig
    {
        public static void Register(HttpConfiguration config)
        {

            // Habilitar CORS globalmente
            var cors = new EnableCorsAttribute("*", "*", "*");
            config.EnableCors(cors);

            // Forzar JSON como formato de salida
            config.Formatters.Remove(config.Formatters.XmlFormatter);
            config.Formatters.JsonFormatter.SupportedMediaTypes
                .Add(new MediaTypeHeaderValue("text/html"));

            //  Rutas por atributo
            config.MapHttpAttributeRoutes();

            // Ruta por convención
            config.Routes.MapHttpRoute(
                name: "DefaultApi",
                routeTemplate: "api/{controller}/{id}",
                defaults: new { id = RouteParameter.Optional }
            );
        }
    }
}
