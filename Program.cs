using ConsoleTraeDatos.App_Code.Procesos;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Newtonsoft.Json;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace ConsoleTraeDatos
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            #region Copiar datos de Oracle a SQL

            var host = Host.CreateDefaultBuilder(args)
                           .ConfigureAppConfiguration((context, config) =>
                           {
                               config.AddJsonFile("appsettings.json");
                           })
                           .Build();

            var configuration = host.Services.GetRequiredService<IConfiguration>();



            //Obligatorio. Nombre de tabla en SQL a la que se le hara el BulkInsert
            //            string sql_table = "JERARQUIAOXXO";
            string sql_table = configuration["TablasConfig:SqlTable"];

            //Obligatorio. Nombre de tabla en Oracle de la cual se lee la informacion
            // string oracle_table = "jerarquiaoxxo";
            string oracle_table = configuration["TablasConfig:OracleTable"];

            //Obligatorio. Nombres de las columnas de la tabla de Oracle
            /*            string columns = @"tiendaid,
                                        zonaid,
                                        plazaid,
                                        megaplazaid,
                                        distritoid,
                                        TO_CHAR(fechainicio,'YYYY-MM-DD')  AS fechainicio,
                                        TO_CHAR(fechafin,'YYYY-MM-DD')  AS fechafin,
                                        TO_CHAR(REGISTRO,'YYYY-MM-DD HH24:MI:SS')  AS registro,
                                        zfproc,
                                        zstat,
                                        z_utime";*/
            string columns = configuration["TablasConfig:Columns"];

            //Obligatorio. Garantiza un orden consistente al leer la info por batches en Oracle
            /* string order_by = @"ORDER BY tiendaid,
                                 zonaid,
                                 plazaid,
                                 megaplazaid,
                                 distritoid,
                                 fechainicio,
                                 fechafin,
                                 REGISTRO";
            */
            string order_by = configuration["TablasConfig:OrderBy"];

            //Opcional. Condicion WHERE
            //  string condition = "";
            string condition = configuration["TablasConfig:Condition"];
            //Campos obligatorios solo para filtrar por mes
            //string column_month_filter = ""; //Nombre de la columna con la que se filtra por fecha
            string column_month_filter = configuration["TablasConfig:ColumnMonthFilter"];
            /*
            int month = 0; //Mes a procesar 
            int last_day_of_month = 0; //Ultimo dia del mes a procesar
            int year = 0; //Año a procesar (2 digitos)
            */

            int month = int.Parse(configuration["TablasConfig:Month"]); //Mes a procesar 
            int last_day_of_month = int.Parse(configuration["TablasConfig:LastDayOfMonth"]);//Ultimo dia del mes a procesar
            int year = int.Parse(configuration["TablasConfig:Year"]); //Año a procesar (2 digitos)

            if (string.IsNullOrEmpty(column_month_filter))
            {
                //Si no se tiene una columna de fecha para filtrar por mes, se ejecuta solo una consulta-bulkinsert
                Console.WriteLine("CopyFromOracleToSQL sin filtro por mes");

                await ProcesoTablasOracle.Instance.CopyFromOracleToSQL(sql_table, oracle_table, columns, order_by, condition, "", 0, 0, 0);
            }
            else
            {
                //Si se tiene una columna de fecha para filtrar por mes, se ejecuta una consulta-bulkinsert por cada dia del mes
                Console.WriteLine("CopyFromOracleToSQL con filtro por mes");

                for (int day = 1; day <= last_day_of_month; day++)
                {
                    Console.WriteLine($"Filtrando {day}/{month}/{year}");

                    await ProcesoTablasOracle.Instance.CopyFromOracleToSQL(sql_table, oracle_table, columns, order_by, condition,
                        column_month_filter, day, month, year);
                }
            }

            Console.WriteLine("Finalizado");
            Console.ReadKey();

            #endregion

        }
        public class AreaNomina
        {
            public string ABKRS { get; set; }

            public string ATEXT { get; set; }

            public string ZAEDTM { get; set; }

            public string ZUZEIT { get; set; }

            public string AEDTM2 { get; set; }

        }





    }
}