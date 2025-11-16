using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AnalysisServices.AdomdClient;
using System.Web.Configuration;
using APIAdminRh.Models;

namespace APIAdminRh.Service
{
    public class NominaService
    {
        private readonly string _connectionString;

        public NominaService(string connectionString)
        {
            _connectionString = connectionString ?? throw new ArgumentNullException(nameof(connectionString));
        }

        public List<DatosNomina> ObtenerCostoNominaMensual()
        {
            var resultados = new List<DatosNomina>();

            string consultaMdx = @"
                SELECT
                  {[Measures].[Salario Bruto]} ON COLUMNS,
                  ORDER(
                    NONEMPTY(
                      CROSSJOIN(
                        [Dim Tiempo2].[Anio].Children,
                        [Dim Tiempo2].[Mes].Children
                      ),
                      [Measures].[Salario Bruto]
                    ),
                    ([Dim Tiempo2].[Anio].CurrentMember.MemberValue * 100) + [Dim Tiempo2].[Mes].CurrentMember.MemberValue,
                    ASC
                  ) ON ROWS
                FROM [ADMINISTRACIONRH DBM]
            ";

            try
            {
                using (var conn = new AdomdConnection(_connectionString))
                {
                    conn.Open();

                    using (var command = new AdomdCommand(consultaMdx, conn))
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string anio = reader.IsDBNull(0) ? "" : reader.GetString(0);
                            string mes = reader.IsDBNull(1) ? "" : reader.GetString(1);
                            decimal salarioBruto = reader.IsDBNull(2) ? 0m : Convert.ToDecimal(reader.GetValue(2));

                            resultados.Add(new DatosNomina
                            {
                                Anio = anio,
                                Mes = mes,
                                SalarioBruto = salarioBruto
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
                throw new Exception("Error general en NominaService: " + ex.Message, ex);
            }

            return resultados;
        }
    }
}