using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.Common;
using System.Data;
using System.Data.SqlClient;
using System.Web.Configuration;


public class DAConexion : IDisposable
{
    private string cadconexion;
    SqlConnection sqlConexion;

    public SqlConnection Connection
    {
        get { return sqlConexion; }
    }

    SqlTransaction sqlTransaction;
    SqlCommand sqlCommand;
    private bool disposed = false;

    public DAConexion()
    {
        cadconexion = WebConfigurationManager.ConnectionStrings["Local"].ToString();

        CrearDbConnection();
    }

    public DAConexion(string connectionString)
    {
        cadconexion = connectionString;

        CrearDbConnection();
    }

    public bool BeginTransaction()
    {
        if (sqlTransaction == null)
        {
            sqlTransaction = sqlConexion.BeginTransaction();
            sqlCommand.Transaction = sqlTransaction;

            return true;
        }
        else
        {
            return false;
        }
    }

    public void CommitTransaction()
    {
        // No se pregunta si es null porque la idea es que ocurra un error si se utiliza mal
        sqlTransaction.Commit();
        sqlTransaction.Dispose();
        sqlTransaction = null;

        sqlCommand.Transaction = null;
    }

    public void RollbackTransaction()
    {
        // No se pregnta si es null porque la idea es que ocurra un error si se utiliza mal
        if (sqlTransaction != null)
        {
            sqlTransaction.Rollback();

            sqlTransaction.Dispose();
            sqlTransaction = null;

            sqlCommand.Transaction = null;
        }
    }

    public string ExecuteScalar(string cmdSql)
    {
        return ExecuteQuery(cmdSql).Rows[0][0].ToString();
    }

    public DataTable ExecuteQuery(string cmdSql)
    {
        DbDataAdapter dbDataAdapter;
        DataTable dtTable = new DataTable();

        dtTable.Clear();

        sqlCommand.CommandText = cmdSql;
        dbDataAdapter = new SqlDataAdapter();
        dbDataAdapter.SelectCommand = sqlCommand;

        try
        {
            dbDataAdapter.Fill(dtTable);
        }
        catch (Exception ex)
        {
            //throw new Exception(ex.Message + Environment.NewLine + cmdSql);
            throw new Exception(ex.Message + Environment.NewLine);
        }

        return dtTable;
    }

    private void CrearDbConnection()
    {
        sqlConexion = new SqlConnection();
        sqlConexion.ConnectionString = cadconexion;

        try
        {
            sqlConexion.Open();
            sqlCommand = (SqlCommand)CrearDbCommand(0);
        }
        catch (Exception ex)
        {
            if (sqlCommand != null)
            {
                sqlCommand.Dispose();
            }

            if (sqlConexion != null)
            {
                sqlConexion.Dispose();
            }

            throw new Exception(ex.Message);
        }
    }

    private DbCommand CrearDbCommand(int timeOut)
    {
        DbCommand dbCommand;
        string commandTimeout = timeOut.ToString();

        if ((timeOut <= 0))
        {
            commandTimeout = "50";
        }

        dbCommand = sqlConexion.CreateCommand();
        dbCommand.CommandTimeout = int.Parse(commandTimeout);
        dbCommand.Transaction = sqlTransaction;

        return dbCommand;
    }

    public int ExecuteNonQuery(string cmdSql)
    {
        sqlCommand.CommandText = cmdSql;

        try
        {
            return sqlCommand.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            //throw new Exception(ex.Message + Environment.NewLine + cmdSql);
            throw new Exception(ex.Message + Environment.NewLine);
        }
    }

    public bool ExisteRegistro(string tabla, string campo, string condiciones)
    {
        var cmdSql = " Select " + campo +
                     " From " + tabla;

        if (!string.IsNullOrEmpty(condiciones))
        {
            cmdSql += " Where " + condiciones;
        }

        var dtTable = ExecuteQuery(cmdSql);

        return dtTable.Rows.Count > 0 ? true : false;
    }

    #region Metodos Estaticos

    public static string CadenaParaSQL(string cadena)
    {
        if ((cadena == null))
        {
            return " null ";
        }
        else
        {
            return "'" + cadena.Replace("'", "''") + "'";
        }
    }

    public static string CadenaParaSQL(string cadena, int longitudMaxima)
    {
        int longMax;

        longMax = longitudMaxima;

        if (longitudMaxima > cadena.Length)
        {
            longMax = cadena.Length;
        }

        return CadenaParaSQL(cadena.Substring(0, longMax));
    }

    public static string CadenaParaSQLNullToBlank(string cadena)
    {
        if (cadena == null)
        {
            return "' '";
        }
        else
        {
            return "'" + cadena.Replace("'", "''") + "'";
        }
    }

    public static string FechaHoraParaSQL(DateTime fecha)
    {
        return "'" + fecha.ToString("yyyyMMdd HH:mm:ss.fff") + "'";
    }

    public static string FechaParaSQL(DateTime fecha)
    {
        return "'" + fecha.ToString("yyyyMMdd") + "'";
    }

    public static string HoraParaSQL(DateTime fecha)
    {
        return "'19000101 " + fecha.ToString("HH:mm:ss.fff") + "'";
    }

    public static string NumeroParaSQL(string numero)
    {
        return numero.Replace(",", "").Replace("$", "");
    }

    public static string ByteArrayToString(byte[] byteArray)
    {
        if (byteArray == null)
        {
            return " null ";
        }

        return "0x" + BitConverter.ToString(byteArray).Replace("-", string.Empty);
    }

    #endregion

    #region IDisposable Members

    ~DAConexion()
    {
        Dispose(false);
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    [Obsolete("El metodo sera sustituido por ExecuteQuery", true)]
    public DataTable Consulta(string query)
    {
        return ExecuteQuery(query);
    }

    [Obsolete("El metodo sera sustituido por ExecuteNonQuery", true)]
    public void Comando(string query)
    {
        ExecuteNonQuery(query);
    }

    private void Dispose(bool disposing)
    {
        if (!this.disposed)
        {
            if (disposing)
            {
                if (sqlTransaction != null)
                {
                    sqlTransaction.Dispose();
                }

                if (sqlCommand != null)
                {
                    sqlCommand.Dispose();
                }

                if (sqlConexion != null)
                {
                    sqlConexion.Dispose();
                }
            }
        }

        disposed = true;
    }

    #endregion
}


