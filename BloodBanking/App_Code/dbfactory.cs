using System;
using System.Data;
using System.Data.SqlClient;
using System.Data.OracleClient;
using System.Configuration;
namespace DBClass
{
	/// <summary>
	/// Summary description for DBFactory.
	/// </summary>
	internal class DBFactory
	{
	    static string sDb;
		static DBFactory()      // instance constructor
		{
			sDb=DBClass.Manager.DbType; //add by amit on 19-jan-2006 for for finding database type
			
		}
	 internal static IDbConnection GetConnection() {
            if (sDb == "oracle" ) {
		        return new OracleConnection();
		    }
		    else if(sDb == "mssql") {
		        return new SqlConnection();
		    }		    
		    return null;
		}
	internal static IDbCommand GetCommand() {
            if (sDb == "oracle" ) {
                return new OracleCommand();
            }
            else if(sDb == "mssql") {
                return new SqlCommand();
            }		    
            return null;
        }
	internal static IDbDataAdapter GetAdapter() {
            if (sDb == "oracle" ) {
                return new OracleDataAdapter();
            }
            else if(sDb == "mssql") {
                return new SqlDataAdapter();
            }		    
            return null;            
		}
	}
}
