using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;

namespace ConsoleTraeDatos
{
    class ConsultasSQL_DAO
    {
        #region ==== Singleton =======
        private static readonly object _mutex = new object();
        private static ConsultasSQL_DAO _instancia;

        /// <summary>
        /// Constructor del Singleton
        /// </summary>
        private ConsultasSQL_DAO()
        {
        }

        /// <summary>
        /// Obtiene la instancia de la clase ConsultasSQL_DAO
        /// </summary>
        /// <returns>Regresa el objeto ConsultasSQL_DAO</returns>
        public static ConsultasSQL_DAO Instance
        {
            get
            {
                lock (_mutex)
                {
                    if (_instancia == null)
                    {
                        _instancia = new ConsultasSQL_DAO();
                    }
                }
                return _instancia;
            }
        }

        #endregion



        public DataTable ConsultaTest(string mCAMPO1)
        {
            DataTable dt = new DataTable();
            BaseDatosSQLSERVER db = new BaseDatosSQLSERVER();

            try
            {
                db.New(ConfigurationManager.ConnectionStrings["cs_SQL_SERVER"].ConnectionString);


                SqlParameter sqlPrm1 = new SqlParameter("@CAMPO1", mCAMPO1);               
                dt = db.ObtenerDatosComoDataTable("SP_CONSULTA", sqlPrm1);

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

        public DataTable ConsultaQuery(string _Query)
        {
            DataTable dt = new DataTable();
            BaseDatosSQLSERVER db = new BaseDatosSQLSERVER();

            try
            {
                db.New(ConfigurationManager.ConnectionStrings["cs_SQL_SERVER"].ConnectionString);
                
                dt = db.ObtenerDatosComoDataTableQuery(_Query);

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


    }
}
