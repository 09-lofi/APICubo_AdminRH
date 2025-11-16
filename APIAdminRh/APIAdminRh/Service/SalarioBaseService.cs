using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AnalysisServices.AdomdClient;
using System.Web.Configuration;
using APIAdminRh.Models;


namespace APIAdminRh.Service
{
    public class SalarioBaseService
    {
        private readonly string _connectionString;

        public SalarioBaseService(string connectionString)
        {
            _connectionString = connectionString ?? throw new ArgumentNullException(nameof(connectionString));
        }

        public List<DatosSalarioBase> ObtenerSalariosPorSexoYCargo()
        {
            var resultados = new List<DatosSalarioBase>();

            string consultaMdx = @"
                SELECT
                  NONEMPTY(
                    [Dim Contrato].[Nombre Cargo].[Nombre Cargo].MEMBERS,
                    [Measures].[Salario Base]
                  ) ON ROWS,
                  {
                    ([Dim Empleado2].[Sexo].&[F], [Measures].[Salario Base]),
                    ([Dim Empleado2].[Sexo].&[M], [Measures].[Salario Base])
                  } ON COLUMNS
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
                        bool tieneFilas = reader != null && reader.FieldCount > 0;

                        if (!tieneFilas)
                        {
                            Console.WriteLine("No se devolvieron resultados para la consulta MDX.");
                            return resultados;
                        }

                        while (reader.Read())
                        {
                            string cargo = reader.IsDBNull(0) ? "" : reader.GetString(0);
                            decimal salarioF = reader.IsDBNull(1) ? 0m : Convert.ToDecimal(reader.GetValue(1));
                            decimal salarioM = reader.IsDBNull(2) ? 0m : Convert.ToDecimal(reader.GetValue(2));

                            resultados.Add(new DatosSalarioBase
                            {
                                Cargo = cargo,
                                SexoF = salarioF,
                                SexoM = salarioM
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
                throw new Exception("Error general en SalarioBaseService: " + ex.Message, ex);
            }

            return resultados;
        }
    }
}
