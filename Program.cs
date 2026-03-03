using ConsoleTraeDatos.App_Code.Procesos;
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

            //Obligatorio. Nombre de tabla en SQL a la que se le hara el BulkInsert
            string sql_table = "JERARQUIAOXXO";

            //Obligatorio. Nombre de tabla en Oracle de la cual se lee la informacion
            string oracle_table = "jerarquiaoxxo";

            //Obligatorio. Nombres de las columnas de la tabla de Oracle
            string columns = @"tiendaid,
                            zonaid,
                            plazaid,
                            megaplazaid,
                            distritoid,
                            TO_CHAR(fechainicio,'YYYY-MM-DD')  AS fechainicio,
                            TO_CHAR(fechafin,'YYYY-MM-DD')  AS fechafin,
                            TO_CHAR(REGISTRO,'YYYY-MM-DD HH24:MI:SS')  AS registro,
                            zfproc,
                            zstat,
                            z_utime";

            //Obligatorio. Garantiza un orden consistente al leer la info por batches en Oracle
            string order_by = @"ORDER BY tiendaid,
                                zonaid,
                                plazaid,
                                megaplazaid,
                                distritoid,
                                fechainicio,
                                fechafin,
                                REGISTRO";

            //Opcional. Condicion WHERE
            string condition = "";

            //Campos obligatorios solo para filtrar por mes
            string column_month_filter = ""; //Nombre de la columna con la que se filtra por fecha
            int month = 0; //Mes a procesar 
            int last_day_of_month = 0; //Ultimo dia del mes a procesar
            int year = 0; //Año a procesar (2 digitos)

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






            #region   ExportaCSV


            //// Crear un DataTable de ejemplo
            ////DataTable dt = new DataTable();
            ////dt.Columns.Add("ID");
            ////dt.Columns.Add("Nombre");
            ////dt.Columns.Add("Edad");

            ////dt.Rows.Add("1", "Juan", "25");
            ////dt.Rows.Add("2", "Ana", "30");
            ////dt.Rows.Add("3", "Carlos", "28");

            //DataTable dt = new DataTable();
            //dt = ConsultasSQL_DAO.Instance.ConsultaQuery("select *  from [Heineken].[SalarioNomina] ");


            //// Ruta donde se guardará el archivo CSV
            //string rutaArchivo = "C:\\Capacitacion\\archivo.csv";

            //// Llamar a la función para exportar
            //ExportarDataTableACSV(dt, rutaArchivo);
            //Console.WriteLine("Exportación completada.");

            #endregion




            //List<DataTable> bloques = new List<DataTable>();

            //DataTable dtSQL_Server = new DataTable();
            ////dtSQL_Server = ConsultasSQL_DAO.Instance.ConsultaTest("valor");
            ////dtSQL_Server = ConsultasSQL_DAO.Instance.ConsultaQuery("select *  from [dbo].[Origen]");
            //dtSQL_Server = ConsultasSQL_DAO.Instance.ConsultaQuery($"SELECT * FROM {Configuracion.Tabla}");


            //#region "-- Consulta ORACLE --"
            ////DataTable dtSQL_Oracle = new DataTable();
            ////dtSQL_Oracle = ConsultasOracle_DAO.Instance.ConsultaComoDataTable("valor");
            //#endregion



            ////List<AreaNomina> listaAreasNomina = new List<AreaNomina>();
            ////listaAreasNomina = ConsultasOracle_DAO.Instance.MetodoConsultaLista_Oracle("algo");


            //#region "==Proceso en Bloques=="

            //// Divide la tabla en bloques de 5000 registros
            //bloques = DividirEnBloques(dtSQL_Server, 5000);


            //// Procesa los bloques en paralelo usando tareas asíncronas
            //var tareas = bloques.Select(bloque => ProcesarBloque(bloque));

            //try
            //{
            //    await Task.WhenAll(tareas);
            //    Console.WriteLine("Procesamiento completado.");
            //}
            //catch (Exception ex)
            //{
            //    Console.WriteLine($"Error durante el procesamiento: {ex.Message}");
            //}



            ////Console.WriteLine("Procesamiento completado.");
            //#endregion

        }


        ///// <summary>
        ///// Divide un DataTable en bloques de tamaño especificado.
        ///// </summary>
        //static List<DataTable> DividirEnBloques(DataTable dataTable, int tamañoBloque)
        //{
        //    var bloques = new List<DataTable>();
        //    int totalFilas = dataTable.Rows.Count;

        //    for (int i = 0; i < totalFilas; i += tamañoBloque)
        //    {
        //        var bloque = dataTable.Clone(); // Clona la estructura de la tabla
        //        foreach (DataRow fila in dataTable.AsEnumerable().Skip(i).Take(tamañoBloque))
        //        {
        //            bloque.ImportRow(fila);
        //        }
        //        bloques.Add(bloque);
        //    }

        //    return bloques;
        //}


        ///// <summary>
        ///// Procesa un bloque de datos y los envía a una Azure Function.
        ///// </summary>
        //static async Task ProcesarBloque(DataTable bloque)
        //{
        //    var httpClient = new HttpClient();

        //    // Serializar bloque a JSON
        //    var json = JsonConvert.SerializeObject(bloque);

        //    var contenido = new StringContent(json, Encoding.UTF8, "application/json");
        //    //var url = "https://<tu-funcion>.azurewebsites.net/api/MiFuncionHttp?code=<tu-codigo>";
        //    //var url = "http://localhost:7110/api/BulkCreate_Destino";
        //    var url = Configuracion.Url;

        //    try
        //    {
        //        var respuesta = await httpClient.PostAsync(url, contenido);
        //        if (respuesta.IsSuccessStatusCode)
        //        {
        //            Console.WriteLine("Bloque procesado correctamente.");
        //        }
        //        else
        //        {
        //            Console.WriteLine($"Error procesando bloque: {respuesta.StatusCode}");
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine($"Excepción: {ex.Message}");
        //    }
        //}



        static void ExportarDataTableACSV(DataTable dt, string rutaArchivo)
        {
            StringBuilder sb = new StringBuilder();

            // Escribir encabezados
            string[] nombresColumnas = new string[dt.Columns.Count];
            for (int i = 0; i < dt.Columns.Count; i++)
            {
                nombresColumnas[i] = dt.Columns[i].ColumnName;
            }
            sb.AppendLine(string.Join(";", nombresColumnas)); // Separador ";"

            // Escribir filas
            foreach (DataRow row in dt.Rows)
            {
                string[] valoresFila = new string[dt.Columns.Count];
                for (int i = 0; i < dt.Columns.Count; i++)
                {
                    valoresFila[i] = row[i].ToString();
                }
                sb.AppendLine(string.Join(";", valoresFila)); // Separador ";"
            }

            // Guardar el archivo
            File.WriteAllText(rutaArchivo, sb.ToString(), Encoding.UTF8);
        }


        public class AreaNomina
        {
            public string ABKRS { get; set; }

            public string ATEXT { get; set; }

            public string ZAEDTM { get; set; }

            public string ZUZEIT { get; set; }

            public string AEDTM2 { get; set; }

        }

        public void MetodoConsulta_Oracle()
        {
            // Cadena de conexión para Oracle            
            string connectionString = "User Id=CONVARUSR;Password=ICM#9002IT;Data Source=(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)(HOST=CSCMICMD2.CSC.FMX)(PORT=1521))(CONNECT_DATA=(SID=COMICMORCQA)))";

            // Crear el DataTable para almacenar los datos
            DataTable dataTable = new DataTable();

            // Crear la conexión
            using (OracleConnection conn = new OracleConnection(connectionString))
            {
                try
                {
                    // Abrir la conexión
                    conn.Open();
                    Console.WriteLine("Conexión exitosa a Oracle");

                    // Consulta SQL
                    string query = "SELECT * FROM AREASNOMINA";
                    List<AreaNomina> listaAreasNomina = new List<AreaNomina>();

                    // Usar OracleDataAdapter para llenar el DataTable
                    using (OracleDataAdapter adapter = new OracleDataAdapter(query, conn))
                    {
                        adapter.Fill(dataTable);
                    }

                    //// Imprimir los datos del DataTable (opcional)
                    //Console.WriteLine("Datos obtenidos:");
                    //foreach (DataRow row in dataTable.Rows)
                    //{
                    //    Console.WriteLine(string.Join(", ", row.ItemArray));
                    //}

                    //string alfo = "";


                    // Crear el comando
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        // Ejecutar la consulta
                        using (OracleDataReader reader = cmd.ExecuteReader())
                        {
                            // Procesar los resultados
                            while (reader.Read())
                            {
                                // Ejemplo: imprime el valor de la primera columna
                                Console.WriteLine(reader[0].ToString());

                                //// Crear una instancia de la clase y llenarla con los datos
                                //AreaNomina area = new AreaNomina
                                //{
                                //    ID = reader.GetInt32(0), // Índice 0 para la columna ID
                                //    //Nombre = reader.GetString(1), // Índice 1 para la columna Nombre
                                //    Nombre = reader["Nombre"].ToString(),
                                //    Descripcion = reader.GetString(2) // Índice 2 para la columna Descripcion
                                //};

                                // Agregar el objeto a la lista
                                //listaAreasNomina.Add(area);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Manejar errores
                    Console.WriteLine("Ocurrió un error: " + ex.Message);
                }
                finally
                {
                    // Cerrar la conexión (opcional ya que `using` lo hace)
                    if (conn.State == System.Data.ConnectionState.Open)
                    {
                        conn.Close();
                        Console.WriteLine("Conexión cerrada");
                    }
                }
            }

            Console.ReadKey();

        }

        public static async void ejecutar()
        {
            var url = "https://<tu-funcion>.azurewebsites.net/api/MiFuncionHttp?code=<tu-codigo>"; // URL de tu Azure Function
            var cliente = new HttpClient();

            // Crear el objeto que deseas enviar
            var objeto = new
            {
                Nombre = "Juan",
                Edad = 30
            };

            // Serializar el objeto a JSON
            var json = JsonConvert.SerializeObject(objeto);

            // Crear el contenido de la solicitud con el JSON
            var contenido = new StringContent(json, Encoding.UTF8, "application/json");

            try
            {
                // Enviar la solicitud POST
                var respuesta = await cliente.PostAsync(url, contenido);

                // Validar el resultado
                if (respuesta.IsSuccessStatusCode)
                {
                    var respuestaContenido = await respuesta.Content.ReadAsStringAsync();
                    Console.WriteLine($"Respuesta: {respuestaContenido}");
                }
                else
                {
                    Console.WriteLine($"Error: {respuesta.StatusCode}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Excepción: {ex.Message}");
            }
        }


    }
}
