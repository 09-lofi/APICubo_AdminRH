using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AnalysisServices.AdomdClient;
using System.Web.Configuration;
using APIAdminRh.Models;


namespace APIAdminRh.Service
{
    public class DeduccionService
    {
        private readonly string _connectionString;

        public DeduccionService(string connectionString)
        {
            _connectionString = connectionString ?? throw new ArgumentNullException(nameof(connectionString));
        }

        public List<DatosDeduccion> ObtenerTotalDeduccionesPorMesActual()
        {
            var resultados = new List<DatosDeduccion>();

            string consultaMdx = @"
                SELECT 
                   {[Measures].[Total Deducciones]} ON COLUMNS
                FROM [ADMINISTRACIONRH DBM]
                WHERE (
                    StrToMember('[Dim Tiempo2].[Anio].&[' + CSTR(YEAR(NOW())) + ']'),
                    StrToMember('[Dim Tiempo2].[Mes].&[' + CSTR(MONTH(NOW())) + ']')
                )
            ";

            try
            {
                using (var conn = new AdomdConnection(_connectionString))
                {
                    conn.Open();

                    using (var command = new AdomdCommand(consultaMdx, conn))
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader == null || reader.FieldCount == 0)
                        {
                            Console.WriteLine(" No se devolvieron resultados de la consulta MDX (Deducciones).");
                            return resultados;
                        }

                        while (reader.Read())
                        {
                            resultados.Add(new DatosDeduccion
                            {
                                TotalDeduccion = reader.IsDBNull(0) ? 0m : Convert.ToDecimal(reader.GetValue(0))
                            });
                        }
                    }
                }
            }
            catch (AdomdConnectionException ex)
            {
                throw new Exception(" Error de conexión a SSAS en DeduccionService: " + ex.Message, ex);
            }
            catch (AdomdErrorResponseException ex)
            {
                throw new Exception(" Error en consulta MDX de DeduccionService: " + ex.Message, ex);
            }
            catch (Exception ex)
            {
                throw new Exception(" Error general en DeduccionService: " + ex.Message, ex);
            }

            return resultados;
        }
    }
}
