using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Sql;
using System.Configuration;


namespace ConsoleTraeDatos
{
    class BaseDatosSQLSERVER
    {


        string NombreModulo = "BaseDatos";
        private string mConnectionString;
        private SqlConnection mSqlCnn;
        private SqlTransaction mSqlTran;

        public enum TipoEjecucion
        {
            Scalar,
            NonQuery
        }


        /// <summary>
        /// Crea el objeto de FEMSA Data Access Layer - BaseDatos.
        /// </summary>
        /// <param name="ConnectionString">String de conexion a la base de datos.</param>
        /// <remarks></remarks>
        public void New(string ConnectionString)
        {
            mConnectionString = ConnectionString;
            try
            {
                mSqlCnn = new SqlConnection(mConnectionString);
            }
            catch (Exception ex)
            {
                throw new Exception(NombreModulo + ".New " + ex.Source + ex.Message, ex);
            }
        }

        /// <summary>
        /// Obtiene o establece el string de conexión a la base de datos.
        /// </summary>
        /// <returns></returns>
        /// <remarks></remarks>
        public string ConnectionString
        {
            get { return mConnectionString; }
            set { mConnectionString = value; }
        }

        /// <summary>
        /// Obtiene la conexión actual a la base de datos.
        /// </summary>
        /// <returns></returns>
        /// <remarks></remarks>
        public SqlConnection Conexion
        {
            get { return mSqlCnn; }
        }

        /// <summary>
        /// Crea una transacción sobre la conexión activa.
        /// </summary>
        /// <remarks></remarks>
        public void CrearTransaccion()
        {
            try
            {
                if ((mSqlCnn != null))
                {
                    mSqlCnn.Open();
                    mSqlTran = mSqlCnn.BeginTransaction();
                }
            }
            catch (Exception ex)
            {
                throw new Exception(NombreModulo + ".CrarTransaccion " + ex.Source + ex.Message, ex);
            }
        }

        /// <summary>
        /// Cancela la transacción previamente creada, utilizando RollBack
        /// </summary>
        /// <remarks></remarks>
        public void DeshacerTransaccion()
        {
            try
            {
                if ((mSqlTran != null))
                {
                    mSqlTran.Rollback();
                }
            }
            catch (Exception ex)
            {
                throw new Exception(NombreModulo + ".DeshacerTransaccion " + ex.Source + ex.Message, ex);
            }
        }

        /// <summary>
        /// Finaliza la transacción previamente creada, utiliza Commit y destruye el objeto.
        /// </summary>
        /// <remarks></remarks>
        public void FinalizarTransaccion()
        {
            try
            {
                if ((mSqlTran != null))
                {
                    mSqlTran.Commit();
                    mSqlTran.Dispose();
                    mSqlTran = null;
                }
            }
            catch (Exception ex)
            {
                throw new Exception(NombreModulo + ".FinalizarTransaccion " + ex.Source + ex.Message, ex);
            }
        }

        /// <summary>
        /// Cierra la conexión activa y su posible objeto de transacción destruyendo todos los objetos.
        /// </summary>
        /// <remarks></remarks>
        public void Finalizar()
        {
            try
            {
                if ((mSqlCnn != null))
                {
                    if (mSqlCnn.State == ConnectionState.Open)
                    {
                        mSqlCnn.Close();
                    }
                    if ((mSqlTran != null))
                    {
                        mSqlTran.Dispose();
                    }
                    mSqlCnn.Dispose();
                }
            }
            catch (Exception ex)
            {
                throw new Exception(NombreModulo + ".Finalizar " + ex.Source + ex.Message, ex);

            }
            finally
            {
            }

        }


        public DataTable ObtenerDatosComoDataTable(string NombreProcedimientoAlmacenado, int TimeOut, params SqlParameter[] Parametros)
        {
            SqlCommand sqlCmd = default(SqlCommand);
            SqlDataAdapter sqlAdp = default(SqlDataAdapter);
            DataTable sqlTbl = default(DataTable);

            sqlCmd = new SqlCommand();
            sqlAdp = new SqlDataAdapter(sqlCmd);


            try
            {
                if ((mSqlCnn != null) && mSqlCnn.State != ConnectionState.Open)
                {
                    mSqlCnn.Open();
                }

                sqlCmd.CommandText = NombreProcedimientoAlmacenado;
                sqlCmd.Connection = mSqlCnn;
                sqlCmd.CommandTimeout = TimeOut;
                sqlCmd.CommandType = CommandType.StoredProcedure;

                sqlCmd.Parameters.AddRange(Parametros);

                sqlTbl = new DataTable();
                sqlAdp.Fill(sqlTbl);

                return sqlTbl;

            }
            catch (Exception ex)
            {
                throw new Exception(NombreModulo + ".ObtenerDatosComoDataTable " + ex.Source + ex.Message, ex);
            }
            finally
            {
                if ((mSqlCnn != null) & mSqlCnn.State == ConnectionState.Open)
                {
                    mSqlCnn.Close();
                }
                if ((sqlCmd != null))
                {
                    sqlCmd.Dispose();
                }
                if ((sqlAdp != null))
                {
                    sqlAdp.Dispose();
                }
            }

        }
        public DataTable ObtenerDatosComoDataTable(string NombreProcedimientoAlmacenado, params SqlParameter[] Parametros)
        {
            SqlCommand sqlCmd = default(SqlCommand);
            SqlDataAdapter sqlAdp = default(SqlDataAdapter);
            DataTable sqlTbl = default(DataTable);

            sqlCmd = new SqlCommand();
            sqlAdp = new SqlDataAdapter(sqlCmd);


            try
            {
                if ((mSqlCnn != null) && mSqlCnn.State != ConnectionState.Open)
                {
                    mSqlCnn.Open();
                }

                sqlCmd.CommandText = NombreProcedimientoAlmacenado;
                sqlCmd.Connection = mSqlCnn;
                sqlCmd.CommandType = CommandType.StoredProcedure;

                sqlCmd.Parameters.AddRange(Parametros);

                sqlTbl = new DataTable();
                sqlAdp.Fill(sqlTbl);

                return sqlTbl;

            }
            catch (Exception ex)
            {
                throw new Exception(NombreModulo + ".ObtenerDatosComoDataTable " + ex.Source + ex.Message, ex);
            }
            finally
            {
                if ((mSqlCnn != null) & mSqlCnn.State == ConnectionState.Open)
                {
                    mSqlCnn.Close();
                }
                if ((sqlCmd != null))
                {
                    sqlCmd.Dispose();
                }
                if ((sqlAdp != null))
                {
                    sqlAdp.Dispose();
                }
            }

        }
        public DataTable ObtenerDatosComoDataTableQuery(string Query)
        {
            SqlCommand sqlCmd = default(SqlCommand);
            SqlDataAdapter sqlAdp = default(SqlDataAdapter);
            DataTable sqlTbl = default(DataTable);

            sqlCmd = new SqlCommand();
            sqlAdp = new SqlDataAdapter(sqlCmd);


            try
            {
                if ((mSqlCnn != null) && mSqlCnn.State != ConnectionState.Open)
                {
                    mSqlCnn.Open();
                }

                sqlCmd.CommandText = Query;
                sqlCmd.Connection = mSqlCnn;
                sqlCmd.CommandType = CommandType.Text;

                sqlTbl = new DataTable();
                sqlAdp.Fill(sqlTbl);

                return sqlTbl;

            }
            catch (Exception ex)
            {
                throw new Exception(NombreModulo + ".ObtenerDatosComoDataTable " + ex.Source + ex.Message, ex);
            }
            finally
            {
                if ((mSqlCnn != null) & mSqlCnn.State == ConnectionState.Open)
                {
                    mSqlCnn.Close();
                }
                if ((sqlCmd != null))
                {
                    sqlCmd.Dispose();
                }
                if ((sqlAdp != null))
                {
                    sqlAdp.Dispose();
                }
            }

        }


        public DataTable ObtenerDatosComoDataTable(string NombreProcedimientoAlmacenado)
        {
            SqlCommand sqlCmd = default(SqlCommand);
            SqlDataAdapter sqlAdp = default(SqlDataAdapter);
            DataTable sqlTbl = default(DataTable);

            sqlCmd = new SqlCommand();
            sqlAdp = new SqlDataAdapter(sqlCmd);


            try
            {
                if ((mSqlCnn != null) && mSqlCnn.State != ConnectionState.Open)
                {
                    mSqlCnn.Open();
                }

                sqlCmd.CommandText = NombreProcedimientoAlmacenado;
                sqlCmd.Connection = mSqlCnn;
                sqlCmd.CommandType = CommandType.StoredProcedure;

                sqlTbl = new DataTable();
                sqlAdp.Fill(sqlTbl);

                return sqlTbl;

            }
            catch (Exception ex)
            {
                throw new Exception(NombreModulo + ".ObtenerDatosComoDataTable " + ex.Source + ex.Message, ex);
            }
            finally
            {
                if ((mSqlCnn != null) & mSqlCnn.State == ConnectionState.Open)
                {
                    mSqlCnn.Close();
                }
                if ((sqlCmd != null))
                {
                    sqlCmd.Dispose();
                }
                if ((sqlAdp != null))
                {
                    sqlAdp.Dispose();
                }
            }

        }

        public DataSet ExecuteQueryDataSet(string NombreProcedimientoAlmacenado, int TimeOut, params SqlParameter[] Parametros)
        {

            DataSet sqlTbl = new DataSet();

            SqlCommand sqlCmd = default(SqlCommand);
            SqlDataAdapter sqlAdp = default(SqlDataAdapter);


            sqlCmd = new SqlCommand();
            sqlAdp = new SqlDataAdapter(sqlCmd);


            try
            {

                if ((mSqlCnn != null) && mSqlCnn.State != ConnectionState.Open)
                {
                    mSqlCnn.Open();
                }

                sqlCmd.CommandText = NombreProcedimientoAlmacenado;
                sqlCmd.Connection = mSqlCnn;
                sqlCmd.CommandTimeout = TimeOut;
                sqlCmd.CommandType = CommandType.StoredProcedure;

                sqlCmd.Parameters.AddRange(Parametros);

                sqlTbl = new DataSet();
                sqlAdp.Fill(sqlTbl);

                return sqlTbl;

            }
            catch (Exception ex)
            {
                throw new Exception(NombreModulo + ".ObtenerDatosComoDataSet " + ex.Source + ex.Message, ex);
            }
            finally
            {
                if ((sqlAdp != null))
                {
                    sqlAdp.Dispose();
                    sqlCmd.Dispose();
                }
                if ((sqlAdp != null))
                {
                    sqlAdp.Dispose();
                }
                if ((mSqlCnn != null))
                {
                    mSqlCnn.Close();
                    mSqlCnn.Dispose();
                }
            }

        }
        public DataSet ExecuteQueryDataSet(string NombreProcedimientoAlmacenado, params SqlParameter[] Parametros)
        {

            DataSet sqlTbl = new DataSet();

            SqlCommand sqlCmd = default(SqlCommand);
            SqlDataAdapter sqlAdp = default(SqlDataAdapter);


            sqlCmd = new SqlCommand();
            sqlAdp = new SqlDataAdapter(sqlCmd);


            try
            {

                if ((mSqlCnn != null) && mSqlCnn.State != ConnectionState.Open)
                {
                    mSqlCnn.Open();
                }

                sqlCmd.CommandText = NombreProcedimientoAlmacenado;
                sqlCmd.Connection = mSqlCnn;
                sqlCmd.CommandType = CommandType.StoredProcedure;

                sqlCmd.Parameters.AddRange(Parametros);

                sqlTbl = new DataSet();
                sqlAdp.Fill(sqlTbl);

                return sqlTbl;

            }
            catch (Exception ex)
            {
                throw new Exception(NombreModulo + ".ObtenerDatosComoDataSet " + ex.Source + ex.Message, ex);
            }
            finally
            {
                if ((sqlAdp != null))
                {
                    sqlAdp.Dispose();
                    sqlCmd.Dispose();
                }
                if ((sqlAdp != null))
                {
                    sqlAdp.Dispose();
                }
                if ((mSqlCnn != null))
                {
                    mSqlCnn.Close();
                    mSqlCnn.Dispose();
                }
            }

        }
        public DataSet ExecuteQueryDataSet(string NombreProcedimientoAlmacenado)
        {

            DataSet sqlTbl = new DataSet();

            SqlCommand sqlCmd = default(SqlCommand);
            SqlDataAdapter sqlAdp = default(SqlDataAdapter);


            sqlCmd = new SqlCommand();
            sqlAdp = new SqlDataAdapter(sqlCmd);


            try
            {

                if ((mSqlCnn != null) && mSqlCnn.State != ConnectionState.Open)
                {
                    mSqlCnn.Open();
                }

                sqlCmd.CommandText = NombreProcedimientoAlmacenado;
                sqlCmd.Connection = mSqlCnn;
                sqlCmd.CommandType = CommandType.StoredProcedure;


                sqlTbl = new DataSet();
                sqlAdp.Fill(sqlTbl);

                return sqlTbl;

            }
            catch (Exception ex)
            {
                throw new Exception(NombreModulo + ".ObtenerDatosComoDataSet " + ex.Source + ex.Message, ex);
            }
            finally
            {
                if ((sqlAdp != null))
                {
                    sqlAdp.Dispose();
                    sqlCmd.Dispose();
                }
                if ((sqlAdp != null))
                {
                    sqlAdp.Dispose();
                }
                if ((mSqlCnn != null))
                {
                    mSqlCnn.Close();
                    mSqlCnn.Dispose();
                }
            }

        }

        public SqlDataReader ObtenerDatosComoDataReader(string NombreProcedimientoAlmacenado, int TimeOut, params SqlParameter[] Parametros)
        {
            SqlCommand sqlCmd = default(SqlCommand);
            SqlDataReader sqlRdr = default(SqlDataReader);

            sqlCmd = new SqlCommand();

            try
            {
                if ((mSqlCnn != null))
                {
                    mSqlCnn.Open();
                }

                sqlCmd.CommandText = NombreProcedimientoAlmacenado;
                sqlCmd.Connection = mSqlCnn;
                sqlCmd.CommandTimeout = TimeOut;
                sqlCmd.CommandType = CommandType.StoredProcedure;

                sqlCmd.Parameters.AddRange(Parametros);

                sqlRdr = sqlCmd.ExecuteReader(CommandBehavior.SingleResult);

                return sqlRdr;

            }
            catch (Exception ex)
            {
                throw new Exception(NombreModulo + ".ObtenerDatosComoDataReader " + ex.Source + ex.Message, ex);
            }
            finally
            {
                //If Not mSqlCnn Is Nothing And mSqlCnn.State = ConnectionState.Open Then
                //    mSqlCnn.Close()
                //End If
                //If Not sqlCmd Is Nothing Then
                //    sqlCmd.Dispose()
                //End If
            }

        }
        public SqlDataReader ObtenerDatosComoDataReader(string NombreProcedimientoAlmacenado, params SqlParameter[] Parametros)
        {
            SqlCommand sqlCmd = default(SqlCommand);
            SqlDataReader sqlRdr = default(SqlDataReader);

            sqlCmd = new SqlCommand();

            try
            {
                if ((mSqlCnn != null))
                {
                    mSqlCnn.Open();
                }

                sqlCmd.CommandText = NombreProcedimientoAlmacenado;
                sqlCmd.Connection = mSqlCnn;
                sqlCmd.CommandType = CommandType.StoredProcedure;
                sqlCmd.Parameters.AddRange(Parametros);

                sqlRdr = sqlCmd.ExecuteReader(CommandBehavior.SingleResult);

                return sqlRdr;

            }
            catch (Exception ex)
            {
                throw new Exception(NombreModulo + ".ObtenerDatosComoDataReader " + ex.Source + ex.Message, ex);
            }
            finally
            {
                //If Not mSqlCnn Is Nothing And mSqlCnn.State = ConnectionState.Open Then
                //    mSqlCnn.Close()
                //End If
                //If Not sqlCmd Is Nothing Then
                //    sqlCmd.Dispose()
                //End If
            }

        }
        public SqlDataReader ObtenerDatosComoDataReader(string NombreProcedimientoAlmacenado)
        {
            SqlCommand sqlCmd = default(SqlCommand);
            SqlDataReader sqlRdr = default(SqlDataReader);

            sqlCmd = new SqlCommand();

            try
            {
                if ((mSqlCnn != null))
                {
                    mSqlCnn.Open();
                }

                sqlCmd.CommandText = NombreProcedimientoAlmacenado;
                sqlCmd.Connection = mSqlCnn;
                sqlCmd.CommandType = CommandType.StoredProcedure;

                sqlRdr = sqlCmd.ExecuteReader(CommandBehavior.SingleResult);

                return sqlRdr;

            }
            catch (Exception ex)
            {
                throw new Exception(NombreModulo + ".ObtenerDatosComoDataReader " + ex.Source + ex.Message, ex);
            }
            finally
            {
                //If Not mSqlCnn Is Nothing And mSqlCnn.State = ConnectionState.Open Then
                //    mSqlCnn.Close()
                //End If
                //If Not sqlCmd Is Nothing Then
                //    sqlCmd.Dispose()
                //End If
            }

        }

    }
}
