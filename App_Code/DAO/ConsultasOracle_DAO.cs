using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Oracle.ManagedDataAccess.Client;
using static ConsoleTraeDatos.Program;
using System.ComponentModel;

namespace ConsoleTraeDatos
{
    class ConsultasOracle_DAO
    {
        #region ==== Singleton =======
        private static readonly object _mutex = new object();
        private static ConsultasOracle_DAO _instancia;

        /// <summary>
        /// Constructor del Singleton
        /// </summary>
        private ConsultasOracle_DAO()
        {
        }

        /// <summary>
        /// Obtiene la instancia de la clase ConsultasOracle_DAO
        /// </summary>
        /// <returns>Regresa el objeto ConsultasOracle_DAO</returns>
        public static ConsultasOracle_DAO Instance
        {
            get
            {
                lock (_mutex)
                {
                    if (_instancia == null)
                    {
                        _instancia = new ConsultasOracle_DAO();
                    }
                }
                return _instancia;
            }
        }

        #endregion


        public DataTable ConsultaTestOracle(string mCAMPO1)
        {
            DataTable dt = new DataTable();
            BaseDatosOracle db = new BaseDatosOracle();

            try
            {
                db.New(ConfigurationManager.ConnectionStrings["cs_ORACLE"].ConnectionString);


                OracleParameter oraclePrm1 = new OracleParameter("CAMPO1", OracleDbType.Varchar2, mCAMPO1, ParameterDirection.Input);

                dt = db.ObtenerDatosComoDataTable("SP_CONSULTA", oraclePrm1);

              


            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                db.Finalizar();
            }

            return dt;
        }

        public DataTable ConsultaComoDataTable(string mCAMPO1)
        {
            // Consulta SQL
            string query = "SELECT * FROM AREASNOMINA";

            // Cadena de conexión para Oracle            
            //string connectionString = "User Id=CONVARUSR;Password=ICM#9002IT;Data Source=(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)(HOST=CSCMICMD2.CSC.FMX)(PORT=1521))(CONNECT_DATA=(SID=COMICMORCQA)))";
            string connectionString =  ConfigurationManager.ConnectionStrings["cs_ORACLE"].ConnectionString;



            // Crear el DataTable para almacenar los datos
            DataTable dataTable = new DataTable();

            // Crear la conexión
            //using (OracleConnection conn = new OracleConnection(ConfigurationManager.ConnectionStrings["cs_ORACLE"].ConnectionString))
            using (OracleConnection conn = new OracleConnection(connectionString))
            {
                try
                {
                    // Abrir la conexión
                    conn.Open();
                    Console.WriteLine("Conexión exitosa a Oracle");


                    // Usar OracleDataAdapter para llenar el DataTable
                    using (OracleDataAdapter adapter = new OracleDataAdapter(query, conn))
                    {
                        adapter.Fill(dataTable);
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

            return dataTable;

        }

        public DataTable ConsultaComoDataQuery(string query, bool Limite)
        {
            // Verificar si se debe aplicar el límite
            if (Limite)
            {
                //query += " WHERE ROWNUM <= 1000000";
                query += " WHERE ROWNUM <= 100";
                //query += " WHERE ROWNUM <= 2000";
                //query += " WHERE ROWNUM <= 10000";
                //query += " WHERE ROWNUM <= 500000";
            }

            // Cadena de conexión para Oracle            
            //string connectionString = "User Id=CONVARUSR;Password=ICM#9002IT;Data Source=(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)(HOST=CSCMICMD2.CSC.FMX)(PORT=1521))(CONNECT_DATA=(SID=COMICMORCQA)))";
            string connectionString = ConfigurationManager.ConnectionStrings["cs_ORACLE_QA"].ConnectionString;



            // Crear el DataTable para almacenar los datos
            DataTable dataTable = new DataTable();

            // Crear la conexión
            //using (OracleConnection conn = new OracleConnection(ConfigurationManager.ConnectionStrings["cs_ORACLE"].ConnectionString))
            using (OracleConnection conn = new OracleConnection(connectionString))
            {
                try
                {
                    // Abrir la conexión
                    conn.Open();
                    Console.WriteLine("Conexión exitosa a Oracle");


                    // Usar OracleDataAdapter para llenar el DataTable
                    using (OracleDataAdapter adapter = new OracleDataAdapter(query, conn))
                    {
                        adapter.Fill(dataTable);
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

            return dataTable;

        }


        public List<AreaNomina> MetodoConsultaLista_Oracle(string mConsulta)
        {
            List<AreaNomina> listaAreasNomina = new List<AreaNomina>();

            // Cadena de conexión para Oracle            
            string connectionString = ConfigurationManager.ConnectionStrings["cs_ORACLE"].ConnectionString;

            // Consulta SQL
            string query = "SELECT * FROM AREASNOMINA";

            // Crear la conexión
            using (OracleConnection conn = new OracleConnection(connectionString))
            {
                try
                {
                    // Abrir la conexión
                    conn.Open();
                    Console.WriteLine("Conexión exitosa a Oracle");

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
                                //Console.WriteLine(reader[0].ToString());

                                // Crear una instancia de la clase y llenarla con los datos
                                AreaNomina area = new AreaNomina
                                {                                    
                                    ABKRS = reader["ABKRS"].ToString(), 
                                    ATEXT = reader["ATEXT"].ToString(), 
                                    ZAEDTM = reader["ZAEDTM"].ToString() ,
                                    ZUZEIT = reader["ZUZEIT"].ToString(),
                                    AEDTM2 = reader["AEDTM2"].ToString()
                                };

                                // Agregar el objeto a la lista
                                listaAreasNomina.Add(area);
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

            return listaAreasNomina;
        }
    }



}
