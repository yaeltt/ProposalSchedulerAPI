using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Data.Common;
using System.Reflection;

public class BaseDataBaseManager
{
    private string _connectionString;

    public BaseDataBaseManager(string connectionString)
    {
        _connectionString = connectionString;
    }

    public DataTable GetDataTable(string procName, CommandType commandType, params DbParameter[] param)

    {

        SqlConnection sqlConnection = new SqlConnection(_connectionString);

        SqlCommand sqlCommand = new SqlCommand(procName, sqlConnection);

        sqlConnection.Open();

        sqlCommand.CommandType = commandType;

        sqlCommand.CommandText = procName;

        sqlCommand.Parameters.AddRange(param);

        SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand);

        DataTable dataTable = new DataTable();

        sqlDataAdapter.Fill(dataTable);

        sqlConnection.Close();

        return dataTable;

    }

    public List<T> GetListFromSQL<T>(string procName, CommandType commandType, params DbParameter[] param)
    {
        List<T> list = new List<T>();
        DataTable dataTable = GetDataTable(procName, commandType, param);
        return ConvertDataTableToGenericList<T>(dataTable);
    }
    public static DbParameter CreateParameter(string name, object value)

    {

        object value2 = ((value != null) ? value : DBNull.Value);

        return new SqlParameter(name, value2);

    }


    public List<T> GetListFromSQL<T>(string procName, CommandType commandType)
    {
        List<T> list = new List<T>();
        DataTable dataTable = GetDataTable(procName, commandType);
        return ConvertDataTableToGenericList<T>(dataTable);
    }
    public int UpdateAndInsertToTable(string procName, CommandType commandType, params DbParameter[] param)

    {
        SqlConnection sqlConnection = new SqlConnection(_connectionString);

        SqlCommand sqlCommand = new SqlCommand(procName, sqlConnection);

        sqlConnection.Open();

        sqlCommand.CommandType = commandType;

        sqlCommand.CommandText = procName;

        sqlCommand.Parameters.AddRange(param);

        object result = sqlCommand.ExecuteScalar();

        sqlConnection.Close();

        return Convert.ToInt32(result);

    }


    public static List<T> ConvertDataTableToGenericList<T>(DataTable dt)

    {

        var columnNames = (from DataColumn c in dt.Columns

                           select new

                           {

                               nameFormTable = c.ColumnName,

                               nameWithOutUnderScore = RemoveUnderScores(c.ColumnName.ToLower())

                           }).ToList();

        List<string> propertiesNames = (from p in typeof(T).GetProperties()

                                        select p.Name.ToLower()).ToList();

        PropertyInfo[] properties = typeof(T).GetProperties();

        DataRow[] source = dt.Select();

        return source.Select(delegate (DataRow row)

        {

            T val = Activator.CreateInstance<T>();

            foreach (var col in columnNames)

            {

                if ((propertiesNames.Contains(col.nameFormTable) || propertiesNames.Contains(col.nameWithOutUnderScore)) && row[col.nameFormTable] != DBNull.Value)

                {

                    PropertyInfo propertyInfo = properties.FirstOrDefault((PropertyInfo p) => p.Name.ToLower() == col.nameWithOutUnderScore);

                    if (propertyInfo != null)

                    {

                        propertyInfo.SetValue(val, row[col.nameFormTable]);

                    }

                }

            }

            return val;

        }).ToList();

    }
    private static string RemoveUnderScores(string str)
    {
        return str.Replace("_", "");
    }

}
