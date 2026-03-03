using System;
using System.Data;
using Oracle.ManagedDataAccess.Client;

namespace ConsoleTraeDatos
{
    class BaseDatosOracle
    {
        string NombreModulo = "BaseDatos";
        private string mConnectionString;
        private OracleConnection mOracleCnn;
        private OracleTransaction mOracleTran;

        public enum TipoEjecucion
        {
            Scalar,
            NonQuery
        }

        public void New(string ConnectionString)
        {
            mConnectionString = ConnectionString;
            try
            {
                mOracleCnn = new OracleConnection(mConnectionString);
            }
            catch (Exception ex)
            {
                throw new Exception(NombreModulo + ".New " + ex.Source + ex.Message, ex);
            }
        }

        public string ConnectionString
        {
            get { return mConnectionString; }
            set { mConnectionString = value; }
        }

        public OracleConnection Conexion
        {
            get { return mOracleCnn; }
        }

        public void CrearTransaccion()
        {
            try
            {
                if (mOracleCnn != null)
                {
                    mOracleCnn.Open();
                    mOracleTran = mOracleCnn.BeginTransaction();
                }
            }
            catch (Exception ex)
            {
                throw new Exception(NombreModulo + ".CrearTransaccion " + ex.Source + ex.Message, ex);
            }
        }

        public void DeshacerTransaccion()
        {
            try
            {
                if (mOracleTran != null)
                {
                    mOracleTran.Rollback();
                }
            }
            catch (Exception ex)
            {
                throw new Exception(NombreModulo + ".DeshacerTransaccion " + ex.Source + ex.Message, ex);
            }
        }

        public void FinalizarTransaccion()
        {
            try
            {
                if (mOracleTran != null)
                {
                    mOracleTran.Commit();
                    mOracleTran.Dispose();
                    mOracleTran = null;
                }
            }
            catch (Exception ex)
            {
                throw new Exception(NombreModulo + ".FinalizarTransaccion " + ex.Source + ex.Message, ex);
            }
        }

        public void Finalizar()
        {
            try
            {
                if (mOracleCnn != null)
                {
                    if (mOracleCnn.State == ConnectionState.Open)
                    {
                        mOracleCnn.Close();
                    }
                    if (mOracleTran != null)
                    {
                        mOracleTran.Dispose();
                    }
                    mOracleCnn.Dispose();
                }
            }
            catch (Exception ex)
            {
                throw new Exception(NombreModulo + ".Finalizar " + ex.Source + ex.Message, ex);
            }
        }

        public DataTable ObtenerDatosComoDataTable(string NombreProcedimientoAlmacenado, int TimeOut, params OracleParameter[] Parametros)
        {
            OracleCommand oracleCmd = new OracleCommand();
            OracleDataAdapter oracleAdp = new OracleDataAdapter(oracleCmd);
            DataTable oracleTbl = new DataTable();

            try
            {
                if (mOracleCnn != null && mOracleCnn.State != ConnectionState.Open)
                {
                    mOracleCnn.Open();
                }

                oracleCmd.CommandText = NombreProcedimientoAlmacenado;
                oracleCmd.Connection = mOracleCnn;
                oracleCmd.CommandTimeout = TimeOut;
                oracleCmd.CommandType = CommandType.StoredProcedure;
                oracleCmd.Parameters.AddRange(Parametros);

                oracleAdp.Fill(oracleTbl);
                return oracleTbl;
            }
            catch (Exception ex)
            {
                throw new Exception(NombreModulo + ".ObtenerDatosComoDataTable " + ex.Source + ex.Message, ex);
            }
            finally
            {
                if (mOracleCnn != null && mOracleCnn.State == ConnectionState.Open)
                {
                    mOracleCnn.Close();
                }
                oracleCmd.Dispose();
                oracleAdp.Dispose();
            }
        }

        public DataTable ObtenerDatosComoDataTable(string NombreProcedimientoAlmacenado, params OracleParameter[] Parametros)
        {
            OracleCommand oracleCmd = new OracleCommand();
            OracleDataAdapter oracleAdp = new OracleDataAdapter(oracleCmd);
            DataTable oracleTbl = new DataTable();

            try
            {
                if (mOracleCnn != null && mOracleCnn.State != ConnectionState.Open)
                {
                    mOracleCnn.Open();
                }

                oracleCmd.CommandText = NombreProcedimientoAlmacenado;
                oracleCmd.Connection = mOracleCnn;              
                oracleCmd.CommandType = CommandType.StoredProcedure;
                oracleCmd.Parameters.AddRange(Parametros);

                oracleAdp.Fill(oracleTbl);
                return oracleTbl;
            }
            catch (Exception ex)
            {
                throw new Exception(NombreModulo + ".ObtenerDatosComoDataTable " + ex.Source + ex.Message, ex);
            }
            finally
            {
                if (mOracleCnn != null && mOracleCnn.State == ConnectionState.Open)
                {
                    mOracleCnn.Close();
                }
                oracleCmd.Dispose();
                oracleAdp.Dispose();
            }
        }

        public DataSet ExecuteQueryDataSet(string NombreProcedimientoAlmacenado, int TimeOut, params OracleParameter[] Parametros)
        {
            DataSet oracleDs = new DataSet();
            OracleCommand oracleCmd = new OracleCommand();
            OracleDataAdapter oracleAdp = new OracleDataAdapter(oracleCmd);

            try
            {
                if (mOracleCnn != null && mOracleCnn.State != ConnectionState.Open)
                {
                    mOracleCnn.Open();
                }

                oracleCmd.CommandText = NombreProcedimientoAlmacenado;
                oracleCmd.Connection = mOracleCnn;
                oracleCmd.CommandTimeout = TimeOut;
                oracleCmd.CommandType = CommandType.StoredProcedure;
                oracleCmd.Parameters.AddRange(Parametros);

                oracleAdp.Fill(oracleDs);
                return oracleDs;
            }
            catch (Exception ex)
            {
                throw new Exception(NombreModulo + ".ExecuteQueryDataSet " + ex.Source + ex.Message, ex);
            }
            finally
            {
                oracleCmd.Dispose();
                oracleAdp.Dispose();
                if (mOracleCnn != null && mOracleCnn.State == ConnectionState.Open)
                {
                    mOracleCnn.Close();
                }
            }
        }

        public OracleDataReader ObtenerDatosComoDataReader(string NombreProcedimientoAlmacenado, int TimeOut, params OracleParameter[] Parametros)
        {
            OracleCommand oracleCmd = new OracleCommand();

            try
            {
                if (mOracleCnn != null && mOracleCnn.State != ConnectionState.Open)
                {
                    mOracleCnn.Open();
                }

                oracleCmd.CommandText = NombreProcedimientoAlmacenado;
                oracleCmd.Connection = mOracleCnn;
                oracleCmd.CommandTimeout = TimeOut;
                oracleCmd.CommandType = CommandType.StoredProcedure;
                oracleCmd.Parameters.AddRange(Parametros);

                return oracleCmd.ExecuteReader(CommandBehavior.CloseConnection);
            }
            catch (Exception ex)
            {
                throw new Exception(NombreModulo + ".ObtenerDatosComoDataReader " + ex.Source + ex.Message, ex);
            }
        }
    }
}
