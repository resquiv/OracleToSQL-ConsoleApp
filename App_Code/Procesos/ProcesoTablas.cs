
using CsvHelper;
using CsvHelper.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Formats.Asn1;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using static ConsoleTraeDatos.Program;

namespace ConsoleTraeDatos.App_Code.Procesos
{
    public class ProcesoTablas
    {
        #region ==== Singleton =======
        private static readonly object _mutex = new object();
        private static ProcesoTablas _instancia;

        /// <summary>
        /// Constructor del Singleton
        /// </summary>
        private ProcesoTablas()
        {
        }

        /// <summary>
        /// Obtiene la instancia de la clase ProcesoTablas
        /// </summary>
        /// <returns>Regresa el objeto ProcesoTablas</returns>
        public static ProcesoTablas Instance
        {
            get
            {
                lock (_mutex)
                {
                    if (_instancia == null)
                    {
                        _instancia = new ProcesoTablas();
                    }
                }
                return _instancia;
            }
        }

        #endregion

        public static class Configuracion
        {
            public const string Tabla = "[dbo].[Origen]";
            public const string Url = "http://localhost:7110/api/BulkCreate_Destino";
        }

       
        public async Task ProcesoEjemploSQL()
        {                      

            List<DataTable> bloques = new List<DataTable>();            
            DataTable dtSQL_Server = new DataTable();

            dtSQL_Server = ConsultasSQL_DAO.Instance.ConsultaQuery($"SELECT * FROM {Configuracion.Tabla}");

            bloques = clsMetodos.Instance.DividirEnBloques(dtSQL_Server, 10000);
            var tareas = bloques.Select(bloque => clsMetodos.Instance.ProcesarBloque(bloque, Configuracion.Url));



            // Limita la concurrencia a un máximo de 20 tareas
            using (SemaphoreSlim semaphore = new SemaphoreSlim(30))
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

       



    }
}
