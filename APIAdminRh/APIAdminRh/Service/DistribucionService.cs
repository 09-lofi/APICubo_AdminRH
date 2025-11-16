using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AnalysisServices.AdomdClient;
using System.Web.Configuration;
using APIAdminRh.Models;

namespace APIAdminRh.Service
{
    public class DistribucionService
    {
        private readonly string _connectionString;

        public DistribucionService(string connectionString)
        {
            _connectionString = connectionString ?? throw new ArgumentNullException(nameof(connectionString));
        }

        public List<DatosDistribucion> ObtenerDistribucionDepartamental()
        {
            var resultados = new List<DatosDistribucion>();

            string consultaMdx = @"
                WITH  
                  MEMBER [Measures].[Distribución %] AS  
                    ([Measures].[Salario Neto]) /  
                    (SUM(
                      FILTER(
                        [Dim Contrato].[Nombre Departamento].[Nombre Departamento].MEMBERS,
                        ([Measures].[Salario Neto]) <> 0
                      ),
                      [Measures].[Salario Neto]
                    )),
                    FORMAT_STRING = '0.000%'  

                SELECT  
                  {[Measures].[Salario Neto], [Measures].[Distribución %]} ON COLUMNS,  
                  NONEMPTY(
                    [Dim Contrato].[Nombre Departamento].[Nombre Departamento].MEMBERS,
                    [Measures].[Salario Neto]
                  ) ON ROWS  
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
                        bool tieneFilas = reader != null && reader.FieldCount > 0;

                        if (!tieneFilas)
                        {
                            Console.WriteLine("No se devolvieron resultados para la consulta MDX.");
                            return resultados;
                        }

                        while (reader.Read())
                        {

                            string departamento = reader.IsDBNull(0) ? "" : reader.GetString(0);
                            decimal salarioNeto = reader.IsDBNull(1) ? 0m : Convert.ToDecimal(reader.GetValue(1));
                            decimal distribucion = reader.IsDBNull(2) ? 0m : Convert.ToDecimal(reader.GetValue(2));

                            decimal distribucionPorcentual = Math.Round(distribucion * 100m, 3);

                            resultados.Add(new DatosDistribucion
                            {
                                Departamento = departamento,
                                SalarioNeto = salarioNeto,
                                DistribucionPorcentual = distribucionPorcentual
                            });
                        }
                    }
                }
            }
            catch (AdomdConnectionException ex)
            {
                throw new Exception("Error de conexión a SSAS: " + ex.Message, ex);
            }
            catch (AdomdErrorResponseException ex)
            {
                throw new Exception("Error en consulta MDX: " + ex.Message, ex);
            }
            catch (Exception ex)
            {
                throw new Exception("Error general en DistribucionService: " + ex.Message, ex);
            }

            return resultados;
        }
    }
}