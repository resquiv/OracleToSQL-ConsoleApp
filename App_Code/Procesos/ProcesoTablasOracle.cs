using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using static System.Net.WebRequestMethods;

namespace ConsoleTraeDatos.App_Code.Procesos
{
    public class ProcesoTablasOracle
    {
        #region ==== Singleton =======
        private static readonly object _mutex = new object();
        private static ProcesoTablasOracle _instancia;

        /// <summary>
        /// Constructor del Singleton
        /// </summary>
        private ProcesoTablasOracle()
        {
        }

        /// <summary>
        /// Obtiene la instancia de la clase ProcesoTablasOracle
        /// </summary>
        /// <returns>Regresa el objeto ProcesoTablasOracle</returns>
        public static ProcesoTablasOracle Instance
        {
            get
            {
                lock (_mutex)
                {
                    if (_instancia == null)
                    {
                        _instancia = new ProcesoTablasOracle();
                    }
                }
                return _instancia;
            }
        }

        #endregion

        string cadenaConexion_SQLMI = ConfigurationManager.ConnectionStrings["cs_SQL_SERVER_MI"].ConnectionString;

        public static class Configuracion
        {
            //public const string Tabla = "";
            //public const string Url = "";

            //public const string Tabla = "ventasymermaporestructura";
            //public const string Url = "https://femcobdidev.azurewebsites.net/api/BulkCreate_VENTASYMERMAPORESTRUCTURA?code=jqldI53-y7pMLWyyldWLZqeY7ot43Sl_01IW2z6JyPMXAzFumigulw%3D%3D";

            //public const string Tabla = "ATRIBUTOSCENTROTRABAJO";
            //public const string Url = "https://femcobdidev.azurewebsites.net/api/BulkCreate_ATRIBUTOSCENTROTRABAJO?code=hiWZrUB5FhH-v446FKscCMN6_mUsa0I0nl7A2shRUBXJAzFuLYMiOg%3D%3D";



            //public const string Tabla = "ATRIBUTOSEMPLEADO";
            //public const string Url = "https://femcobdidev.azurewebsites.net/api/BulkCreate_ATRIBUTOSEMPLEADO?code=3uVHEL0WyF76RmKl8Ka2u81a5EZbJgkj5tJwpPyIf2dwAzFuA_Nh6A%3D%3D";
            //public const string Url = "http://localhost:7232/api/BulkCreate_ATRIBUTOSEMPLEADO";


            //public const string Tabla = "ATRIBUTOSPORASIGNACION";
            //public const string Url = "https://femcobdidev.azurewebsites.net/api/BulkCreate_ATRIBUTOSPORASIGNACION?code=EEJekFpW_4N8Ugnq3x1eD6FENMuMbAQBG8fIjiH_cUrPAzFuiYgC-Q%3D%3D";
            //public const string Url = "http://localhost:7232/api/BulkCreate_ATRIBUTOSPORASIGNACION";

            //public const string Tabla = "CATALOGOS";
            //public const string Url = "https://femcobdidev.azurewebsites.net/api/BulkCreate_CATALOGOS?code=p0_tKJlAEtD3_lkLUF6ydHqN2wMRW-s8OIReuI8rIp4kAzFukiY3Cg%3D%3D";
            //public const string Url = "http://localhost:7232/api/BulkCreate_CATALOGOS";

            public const string Tabla = "COBROPORSERVICIO";
            public const string Url = "http://localhost:7232/api/BulkCreate_COBROPORSERVICIO";

            //public const string Url = "https://femcobdidev.azurewebsites.net/api/BulkCreate_COBROPORSERVICIO?code=L7fuiyH7ue04vXUgd9wWawQUvkBP5KVTjQrOLkjRsOFAAzFudnJfUQ==";
            //public const string Url = "http://localhost:7232/api/BulkCreate_COBROPORSERVICIO";


            //public const string Tabla = "DOCUMENTOS";
            //public const string Url = "https://femcobdidev.azurewebsites.net/api/BulkCreate_DOCUMENTOS?code=xuG_K-ZrfOvr-OBmm-DvpC64n8HWes4Uio02s1y78iqOAzFumylZTA%3D%3D";
            //public const string Url = "http://localhost:7232/api/BulkCreate_DOCUMENTOS";

            //public const string Tabla = "EGRESOSCOMISIONISTA";
            //public const string Url = "https://femcobdidev.azurewebsites.net/api/BulkCreate_EGRESOSCOMISIONISTA?code=rdQq9sLq7P039mW57HtWxrt6gHtxIRIPON3MB42ARqZ7AzFu51oM5Q%3D%3D";
            //public const string Url = "http://localhost:7232/api/BulkCreate_EGRESOSCOMISIONISTA";


            //public const string Tabla = "EVALUACIONTIENDA";
            //public const string Url = "https://femcobdidev.azurewebsites.net/api/BulkCreate_EVALUACIONTIENDA?code=tuO5Y3UE3EKLjtbAv1y2cupjSjDYiH8U53yd75xmqWxuAzFuKtGRkA%3D%3D";
            //public const string Url = "http://localhost:7232/api/BulkCreate_EVALUACIONTIENDA";

            //Registro
            //public const string Tabla = "JERARQUIAOXXO";
            //public const string Url = "https://femcobdidev.azurewebsites.net/api/BulkCreate_JERARQUIAOXXO?code=Z9i_fC_Y1RVJMQeyhXyviNYP6IGCvDl4tSlC-8lo7G-HAzFuqqHc5g%3D%3D";
            //public const string Url = "http://localhost:7232/api/BulkCreate_JERARQUIAOXXO";

            //public const string Tabla = "TBL_OUT";
            //public const string Url = "https://femcobdidev.azurewebsites.net/api/BulkCreate_TBL_OUT?code=L08937l3Mq5aUod-oe1JqKDk9poQVg9w_UZbWuFl8VK8AzFuwfKMsw%3D%3D";

            //Registro
            //public const string Tabla = "VENTASYMERMASDIARIAS";
            //public const string Url = "https://femcobdidev.azurewebsites.net/api/BulkCreate_VENTASYMERMASDIARIAS?code=TcR94FNIZISvtb-937sOu6uj8IefZg6tVpeiAReFldiAAzFu1fXL9Q%3D%3D";

            //public const string Tabla = "VENTASYMERMAPORESTRUCTURA";
            //public const string Url = "https://femcobdidev.azurewebsites.net/api/BulkCreate_VENTASYMERMAPORESTRUCTURA?code=jqldI53-y7pMLWyyldWLZqeY7ot43Sl_01IW2z6JyPMXAzFumigulw==";
            ////public const string Url = "http://localhost:7232/api/BulkCreate_VENTASYMERMAPORESTRUCTURA";


            //public const string Tabla = "xxicm_comisiones";
            //public const string Url = "https://femcobdidev-pruebadev.azurewebsites.net/api/BulkCreate_XXICM_COMISIONES?code=uSD5h9VjuAIukK2TneQ9gytLWabjcfTBYFrpBJFjiK-aAzFuM3XCDQ==";

            //public const string Tabla = "xxicm_saldos";
            //public const string Url = "https://femcobdidev-pruebadev.azurewebsites.net/api/BulkCreate_XXICM_SALDOS?code=Z__vMZ6xdX2vJCINDwPr_qb2TCBZhXofIwXD2fT0BDZEAzFuaXVtSg==";

            //public const string Tabla = "xxicm_consolidado_comisiones";
            //public const string Url = "https://femcobdidev-pruebadev.azurewebsites.net/api/BulkCreate_XXICM_CONSOLIDADO_COMISIONES?code=dVlf-NTVzQ1_oUp0MQYIZuCAZVUO2orablVJ04BSGAdtAzFuRLtwmg==";
        }

        public async Task ProcesoEjemploOracle()
        {

            List<DataTable> bloques = new List<DataTable>();
            DataTable dtSQL_Server = new DataTable();

            dtSQL_Server = ConsultasOracle_DAO.Instance.ConsultaComoDataQuery($"SELECT * FROM {Configuracion.Tabla}", true);

            bloques = clsMetodos.Instance.DividirEnBloques(dtSQL_Server, 1000);
            var tareas = bloques.Select(bloque => clsMetodos.Instance.ProcesarBloque(bloque, Configuracion.Url));



            // Limita la concurrencia a un máximo de 20 tareas
            using (SemaphoreSlim semaphore = new SemaphoreSlim(20))
            {
                var tareas1 = bloques.Select(async bloque =>
                {
                    //int threadIdInicio = Thread.CurrentThread.ManagedThreadId; // Hilo al inicio
                    //Console.WriteLine($"Inicio del procesamiento en el hilo {threadIdInicio}.");

                    await semaphore.WaitAsync(); // Espera a que haya un lugar disponible
                    try
                    {
                        await Task.Run(async () =>
                        {
                            //int threadIdInicio = Thread.CurrentThread.ManagedThreadId;
                            //Console.WriteLine($"Inicio del procesamiento en el hilo {threadIdInicio}.");



                            //ThreadPool.GetAvailableThreads(out int workerThreads, out _);
                            //int maxThreads;
                            //ThreadPool.GetMaxThreads(out maxThreads, out _);
                            //Console.WriteLine($"Hilos activos en el pool (antes del procesamiento): {maxThreads - workerThreads}");

                            await clsMetodos.Instance.ProcesarBloque(bloque, Configuracion.Url);

                            //int threadIdFin = Thread.CurrentThread.ManagedThreadId;
                            //Console.WriteLine($"Procesamiento completado en el hilo {threadIdFin}.");

                            // Suspensión de 20 segundos para evitar saturación de memoria
                            await Task.Delay(10000);

                        });



                        //await clsMetodos.Instance.ProcesarBloque(bloque);
                        //int threadIdFin = Thread.CurrentThread.ManagedThreadId; // Hilo al finalizar
                        //Console.WriteLine($"Procesamiento completado en el hilo {threadIdFin}.");
                    }
                    finally
                    {
                        semaphore.Release(); // Libera el lugar ocupado por el hilo
                    }
                });

                try
                {
                    await Task.WhenAll(tareas1);
                    Console.WriteLine("Procesamiento completado.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error durante el procesamiento: {ex.Message}");
                }
            }

        }



        public async Task ProcesoEjemploOracle_Bulk_SQLSERVER(string _Tabla)
        {

            List<DataTable> bloques = new List<DataTable>();
            DataTable dtSQL_Server = new DataTable();

            dtSQL_Server = ConsultasOracle_DAO.Instance.ConsultaComoDataQuery($"SELECT * FROM {_Tabla}", false);

            bloques = clsMetodos.Instance.DividirEnBloques(dtSQL_Server, 10000);
            var tareas = bloques.Select(bloque => clsMetodos.Instance.ProcesarBloque(bloque, Configuracion.Url));


            DateTime start_time = DateTime.Now;
            Console.WriteLine($"Empieza {start_time.ToString("dd MM yyyy HH:mm:ss")}");



            // Limita la concurrencia a un máximo de 20 tareas
            using (SemaphoreSlim semaphore = new SemaphoreSlim(20))
            {
                var tareas1 = bloques.Select(async bloque =>
                {
                    //int threadIdInicio = Thread.CurrentThread.ManagedThreadId; // Hilo al inicio
                    //Console.WriteLine($"Inicio del procesamiento en el hilo {threadIdInicio}.");

                    await semaphore.WaitAsync(); // Espera a que haya un lugar disponible
                    try
                    {
                        await Task.Run(async () =>
                        {
                            //int threadIdInicio = Thread.CurrentThread.ManagedThreadId;
                            //Console.WriteLine($"Inicio del procesamiento en el hilo {threadIdInicio}.");


                            await bulkInsert(bloque, _Tabla + "_TEST");


                            //int threadIdFin = Thread.CurrentThread.ManagedThreadId;
                            //Console.WriteLine($"Procesamiento completado en el hilo {threadIdFin}.");

                            // Suspensión de 20 segundos para evitar saturación de memoria
                            await Task.Delay(10000);

                        });



                        //await clsMetodos.Instance.ProcesarBloque(bloque);
                        //int threadIdFin = Thread.CurrentThread.ManagedThreadId; // Hilo al finalizar
                        //Console.WriteLine($"Procesamiento completado en el hilo {threadIdFin}.");
                    }
                    finally
                    {
                        semaphore.Release(); // Libera el lugar ocupado por el hilo
                    }
                });

                try
                {
                    await Task.WhenAll(tareas1);
                    Console.WriteLine("Procesamiento completado.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error durante el procesamiento: {ex.Message}");
                }
            }

            DateTime end_time = DateTime.Now;
            var difference = end_time - start_time;

            Console.WriteLine($"Termina {DateTime.Now.ToString("dd MM yyyy HH:mm:ss")}");
            Console.WriteLine($"Tiempo total {difference.TotalHours}:{difference.TotalMinutes}:{difference.Seconds}");

        }


        public async Task<string> bulkInsert(DataTable dataTable, string nombreTabla)

        {

            try

            {
                if (dataTable.Rows.Count == 0)

                {

                    return "Sin datos por insertar";

                }

                else
                {

                    using (SqlConnection conn = new SqlConnection(cadenaConexion_SQLMI))

                    {

                        await conn.OpenAsync();

                        using (SqlBulkCopy bulkCopy = new SqlBulkCopy(conn))

                        {

                            bulkCopy.DestinationTableName = nombreTabla;

                            await bulkCopy.WriteToServerAsync(dataTable);

                        }

                    }

                    return "Inserción completada correctamente";

                }

            }

            catch (Exception ex)

            {

                throw new InvalidOperationException($"Error al insertar los datos: {ex.Message}", ex);

            }

        }


        public async Task CopyFromOracleToSQL(string sql_table, string oracle_table, string columns, string order_by, string condition = "",
            string column_month_filter = "", int day = 0, int month = 0, int year = 0)
        {
            string oracle_query = BuildOracleQuery(oracle_table, columns, condition, column_month_filter, day, month, year, order_by);

            List<DataTable> bloques = new List<DataTable>();

            // Cadena de conexión
            string connectionString = ConfigurationManager.ConnectionStrings["cs_ORACLE_QA"].ConnectionString;

            // Configuración de paginación
            int batchSize = 50000; // Tamaño del lote
                                   //int offset = 0;          // Offset inicial
            int offset = 0;          // Offset inicial
            int maxIterations = 1000; // Límite máximo de iteraciones
            int iterationCount = 0;  // Contador de iteraciones

            using (OracleConnection connection = new OracleConnection(connectionString))
            {
                connection.Open();
                Console.WriteLine("Conexión exitosa.");

                bool hasMoreRecords = true;

                while (hasMoreRecords && iterationCount < maxIterations)
                {
                    Console.WriteLine("Comienza Ciclo");

                    DataTable batchData = GetBatchDataQuery(connection, offset, batchSize, oracle_query);

                    if (batchData.Rows.Count == 0)
                    {
                        Console.WriteLine("No hay más registros. Proceso completado.");
                        hasMoreRecords = false;
                        break;
                    }

                    Console.WriteLine($"Procesando lote desde el offset {offset} con {batchData.Rows.Count} registros.");

                    //// Procesar los datos del DataTable (ejemplo: mostrar los primeros registros)
                    //foreach (DataRow row in batchData.Rows)
                    //{
                    //    Console.WriteLine($"TiendaID: {row["TIENDAID"]}, Monto: {row["MONTO"]}");
                    //}


                    bloques = clsMetodos.Instance.DividirEnBloques(batchData, 5000);
                    //var tareas = bloques.Select(bloque => clsMetodos.Instance.ProcesarBloque(bloque, Configuracion.Url));



                    // Limita la concurrencia a un máximo de 20 tareas
                    using (SemaphoreSlim semaphore = new SemaphoreSlim(10))
                    {
                        var tareas1 = bloques.Select(async bloque =>
                        {
                            //int threadIdInicio = Thread.CurrentThread.ManagedThreadId; // Hilo al inicio
                            //Console.WriteLine($"Inicio del procesamiento en el hilo {threadIdInicio}.");

                            await semaphore.WaitAsync(); // Espera a que haya un lugar disponible
                            try
                            {
                                await Task.Run(async () =>
                                {

                                    //API
                                    //await clsMetodos.Instance.ProcesarBloque(bloque, Configuracion.Url);

                                    //SQL
                                    await bulkInsert(bloque, sql_table);


                                    // Suspensión de 20 segundos para evitar saturación de memoria
                                    await Task.Delay(20000);


                                    //int threadIdFin = Thread.CurrentThread.ManagedThreadId;
                                    //Console.WriteLine($"Procesamiento completado en el hilo {threadIdFin}.");
                                });



                                //await clsMetodos.Instance.ProcesarBloque(bloque);
                                //int threadIdFin = Thread.CurrentThread.ManagedThreadId; // Hilo al finalizar
                                //Console.WriteLine($"Procesamiento completado en el hilo {threadIdFin}.");
                            }
                            finally
                            {
                                semaphore.Release(); // Libera el lugar ocupado por el hilo
                            }
                        });

                        try
                        {
                            await Task.WhenAll(tareas1);
                            Console.WriteLine("Procesamiento completado.");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Error durante el procesamiento: {ex.Message}");
                        }
                    }





                    // Incrementar el offset para el siguiente lote
                    offset += batchSize;
                    iterationCount++;

                    Console.WriteLine("Termina Ciclo");
                }

                if (iterationCount >= maxIterations)
                {
                    Console.WriteLine("El proceso alcanzó el límite máximo de iteraciones. Revisa la lógica.");
                }

            }

        }


        //public async Task ProcesoEjemploOraclebatchSize()
        //{

        //    List<DataTable> bloques = new List<DataTable>();


        //    // Cadena de conexión
        //    string connectionString = ConfigurationManager.ConnectionStrings["cs_ORACLE_QA"].ConnectionString;

        //    // Configuración de paginación
        //    int batchSize = 1000000; // Tamaño del lote
        //                             //int offset = 0;          // Offset inicial
        //    int offset = 0;          // Offset inicial
        //    int maxIterations = 21; // Límite máximo de iteraciones
        //    int iterationCount = 0;  // Contador de iteraciones

        //    using (OracleConnection connection = new OracleConnection(connectionString))
        //    {
        //        connection.Open();
        //        Console.WriteLine("Conexión exitosa.");

        //        bool hasMoreRecords = true;

        //        while (hasMoreRecords && iterationCount < maxIterations)
        //        {
        //            Console.WriteLine("Comienza Ciclo");

        //            DataTable batchData = GetBatchData(connection, offset, batchSize);

        //            if (batchData.Rows.Count == 0)
        //            {
        //                Console.WriteLine("No hay más registros. Proceso completado.");
        //                hasMoreRecords = false;
        //                break;
        //            }

        //            Console.WriteLine($"Procesando lote desde el offset {offset} con {batchData.Rows.Count} registros.");

        //            //// Procesar los datos del DataTable (ejemplo: mostrar los primeros registros)
        //            //foreach (DataRow row in batchData.Rows)
        //            //{
        //            //    Console.WriteLine($"TiendaID: {row["TIENDAID"]}, Monto: {row["MONTO"]}");
        //            //}


        //            bloques = clsMetodos.Instance.DividirEnBloques(batchData, 5000);
        //            var tareas = bloques.Select(bloque => clsMetodos.Instance.ProcesarBloque(bloque, Configuracion.Url));



        //            // Limita la concurrencia a un máximo de 20 tareas
        //            using (SemaphoreSlim semaphore = new SemaphoreSlim(5))
        //            {
        //                var tareas1 = bloques.Select(async bloque =>
        //                {
        //                    //int threadIdInicio = Thread.CurrentThread.ManagedThreadId; // Hilo al inicio
        //                    //Console.WriteLine($"Inicio del procesamiento en el hilo {threadIdInicio}.");

        //                    await semaphore.WaitAsync(); // Espera a que haya un lugar disponible
        //                    try
        //                    {
        //                        await Task.Run(async () =>
        //                        {

        //                            //API
        //                            await clsMetodos.Instance.ProcesarBloque(bloque, Configuracion.Url);


        //                            // Suspensión de 20 segundos para evitar saturación de memoria
        //                            await Task.Delay(20000);


        //                            //int threadIdFin = Thread.CurrentThread.ManagedThreadId;
        //                            //Console.WriteLine($"Procesamiento completado en el hilo {threadIdFin}.");
        //                        });



        //                        //await clsMetodos.Instance.ProcesarBloque(bloque);
        //                        //int threadIdFin = Thread.CurrentThread.ManagedThreadId; // Hilo al finalizar
        //                        //Console.WriteLine($"Procesamiento completado en el hilo {threadIdFin}.");
        //                    }
        //                    finally
        //                    {
        //                        semaphore.Release(); // Libera el lugar ocupado por el hilo
        //                    }
        //                });

        //                try
        //                {
        //                    await Task.WhenAll(tareas1);
        //                    Console.WriteLine("Procesamiento completado.");
        //                }
        //                catch (Exception ex)
        //                {
        //                    Console.WriteLine($"Error durante el procesamiento: {ex.Message}");
        //                }
        //            }





        //            // Incrementar el offset para el siguiente lote
        //            offset += batchSize;
        //            iterationCount++;

        //            Console.WriteLine("Termina Ciclo");
        //        }

        //        if (iterationCount >= maxIterations)
        //        {
        //            Console.WriteLine("El proceso alcanzó el límite máximo de iteraciones. Revisa la lógica.");
        //        }

        //    }           

        //}

        /// <summary>
        /// Obtiene un lote de datos desde la base de datos.
        /// </summary>
        /// <param name="connection">Conexión abierta a la base de datos Oracle.</param>
        /// <param name="offset">Inicio del lote.</param>
        /// <param name="batchSize">Tamaño del lote.</param>
        /// <returns>Un DataTable con los datos del lote.</returns>
        static DataTable GetBatchData(OracleConnection connection, int offset, int batchSize)
        {

            //string baseQuery = @"
            //                    SELECT  tiendaid,empleadoid,fecha,servicioid,monto,cantidad,registro  
            //                    FROM COBROPORSERVICIO
            //                    ORDER BY FECHA, REGISTRO"; // Garantiza un orden consistente


            string baseQuery = @"SELECT  ID_COMISION,
            RFC,
            CR_PLAZA,
            CR_TIENDA,
            CR_DISTRITO,
            PERIODO,
            CONCEPTO_ID,
            IMPORTE,
            FECHA_ULTIMO_CALCULO,
            DOC_GENERADO,
            TIENE_REVERSA,
            CREATED_BY,
            CREATION_DATE,
            LAST_UPDATE_DATE,
            LAST_UPDATE_BY,
            LAST_UPDATE_LOGIN
            FROM XXICM_COMISIONES
            where CREATION_DATE = TO_TIMESTAMP('2025-06-02 22:16:52', 'YYYY-MM-DD HH24:MI:SS')
            ORDER BY ID_COMISION,
            RFC,
            CR_PLAZA,
            CR_TIENDA,
            CR_DISTRITO,
            PERIODO,
            CREATION_DATE"; // Garantiza un orden consistente

            //string baseQuery = @"
            //                    SELECT TIENDAID, EMPLEADOID, FECHA, SUPERGRUPOID, CATEGORIAID,
            //                           SUBCATEGORIAID, SEGMENTOID, SUBSEGMENTOID, MONTO, CANTIDAD, REGISTRO
            //                    FROM VENTASYMERMAPORESTRUCTURA
            //                    ORDER BY FECHA, REGISTRO"; // Garantiza un orden consistente

            //string baseQuery = @"                                  
            //                SELECT TIENDAID,EMPLEADOID,FECHA,TIPOTRANSACCION,SUBTIPOTRANSACCION,MONTO,REGISTRO 
            //                FROM VENTASYMERMASDIARIAS
            //                ORDER BY FECHA, REGISTRO"; // Garantiza un orden consistente

            string query = $@"
                            SELECT *
                            FROM (
                                SELECT a.*, ROWNUM AS rnum
                                FROM (
                                    {baseQuery}
                                ) a
                                WHERE ROWNUM <= :offset + :batchSize
                            )
                            WHERE rnum > :offset";

            //string query = @"
            //SELECT *
            //FROM (
            //    SELECT a.*, ROWNUM AS rnum
            //    FROM (
            //        SELECT TIENDAID, EMPLEADOID, FECHA, SUPERGRUPOID, CATEGORIAID,
            //               SUBCATEGORIAID, SEGMENTOID, SUBSEGMENTOID, MONTO, CANTIDAD, REGISTRO
            //        FROM VENTASYMERMAPORESTRUCTURA
            //        ORDER BY FECHA, REGISTRO -- Garantiza un orden consistente
            //    ) a
            //    WHERE ROWNUM <= :offset + :batchSize
            //)
            //WHERE rnum > :offset";

            using (OracleCommand command = new OracleCommand(query, connection))
            {
                // Asignar parámetros
                command.Parameters.Add(":offset", OracleDbType.Int32).Value = offset;
                command.Parameters.Add(":batchSize", OracleDbType.Int32).Value = batchSize;

                using (OracleDataAdapter adapter = new OracleDataAdapter(command))
                {
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable); // Llenar el DataTable con los datos

                    // Eliminar la columna 'rnum' si existe
                    if (dataTable.Columns.Contains("rnum"))
                    {
                        dataTable.Columns.Remove("rnum");
                    }

                    return dataTable;
                }
            }
        }

        public string BuildOracleQuery(string table, string columns, string condition, string column_month_filter, int day, int month, int year, string order_by)
        {
            if (!string.IsNullOrEmpty(column_month_filter))
            {
                if (string.IsNullOrEmpty(condition))
                {
                    condition = " WHERE " + column_month_filter + "='" + day + "/" + month + "/" + year + "'";
                }
                else
                {
                    condition += " AND " + column_month_filter + "='" + day + "/" + month + "/" + year + "'";
                }
            }

            string query = @"SELECT " +
                            columns +
                            " FROM " + table +
                            condition + " " +
                            order_by;

            return query;
        }

        static DataTable GetBatchDataQuery(OracleConnection connection, int offset, int batchSize, string base_query)
        {
            string query = $@"
                            SELECT *
                            FROM (
                                SELECT a.*, ROWNUM AS rnum
                                FROM (
                                    {base_query}
                                ) a
                                WHERE ROWNUM <= :offset + :batchSize
                            )
                            WHERE rnum > :offset";

            using (OracleCommand command = new OracleCommand(query, connection))
            {
                // Asignar parámetros
                command.Parameters.Add(":offset", OracleDbType.Int32).Value = offset;
                command.Parameters.Add(":batchSize", OracleDbType.Int32).Value = batchSize;

                using (OracleDataAdapter adapter = new OracleDataAdapter(command))
                {
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable); // Llenar el DataTable con los datos

                    // Eliminar la columna 'rnum' si existe
                    if (dataTable.Columns.Contains("rnum"))
                    {
                        dataTable.Columns.Remove("rnum");
                    }

                    return dataTable;
                }
            }
        }

    }
}
