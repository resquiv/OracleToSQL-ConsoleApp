using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
//using static ConsoleTraeDatos.ProcesoTablasOracle;


namespace ConsoleTraeDatos
{
    public class clsMetodos
    {
        #region ==== Singleton =======
        private static readonly object _mutex = new object();
        private static clsMetodos _instancia;

        /// <summary>
        /// Constructor del Singleton
        /// </summary>
        private clsMetodos()
        {
        }

        /// <summary>
        /// Obtiene la instancia de la clase clsMetodos
        /// </summary>
        /// <returns>Regresa el objeto clsMetodos</returns>
        public static clsMetodos Instance
        {
            get
            {
                lock (_mutex)
                {
                    if (_instancia == null)
                    {
                        _instancia = new clsMetodos();
                    }
                }
                return _instancia;
            }
        }

        #endregion

        /// <summary>
        /// Divide un DataTable en bloques de tamaño especificado.
        /// </summary>
        public List<DataTable> DividirEnBloques(DataTable dataTable, int tamañoBloque)
        {
            var bloques = new List<DataTable>();
            int totalFilas = dataTable.Rows.Count;

            for (int i = 0; i < totalFilas; i += tamañoBloque)
            {
                var bloque = dataTable.Clone(); // Clona la estructura de la tabla
                foreach (DataRow fila in dataTable.AsEnumerable().Skip(i).Take(tamañoBloque))
                {
                    bloque.ImportRow(fila);
                }
                bloques.Add(bloque);
            }

            return bloques;
        }

        /// <summary>
        /// Procesa un bloque de datos y los envía a una Azure Function.
        /// </summary>
        public async Task ProcesarBloque(DataTable bloque, string _Url)
        {            
            var httpClient = new HttpClient();

            // Serializar bloque a JSON
            var json = JsonConvert.SerializeObject(bloque);

            var contenido = new StringContent(json, Encoding.UTF8, "application/json");
            //var url = "https://<tu-funcion>.azurewebsites.net/api/MiFuncionHttp?code=<tu-codigo>";           
            //var url = Configuracion.Url;
            var url = _Url;

            try
            {
                var respuesta = await httpClient.PostAsync(url, contenido);
                if (respuesta.IsSuccessStatusCode)
                {
                    Console.WriteLine("Bloque procesado correctamente.");
                }
                else
                {
                    Console.WriteLine($"Error procesando bloque: {respuesta.StatusCode}" );
                }
            }
            catch (HttpRequestException httpEx)
            {
                Console.WriteLine($"Error de solicitud HTTP: {httpEx.Message}");
                if (httpEx.InnerException != null)
                {
                    Console.WriteLine($"Detalles internos: {httpEx.InnerException.Message}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Excepción general: {ex.Message}");
            }
        }


    }
}
