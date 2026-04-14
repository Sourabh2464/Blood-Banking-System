
using System;
using System.Data;
using System.Configuration;
using System.Data.OracleClient;
using System.Data.SqlClient;
using System.Diagnostics;
using MSMGMTSYSTEM;

namespace DBClass
{
    /// <summary>
    /// <para>Manager Class is used to create the appropriate database object.</para>
    /// </summary>
     
	public class Manager {
	    private Manager() {
	    
	    }
		private static string sDb;
		public static Database CreateDatabase(string sConnectionString) {
	          if (sDb.ToLower() == "oracle" )
			   {
					//return  OracleDatabase.getInstance(sConnectionString); //add by amit on 19-jan-2006
				  return new OracleDatabase(sConnectionString);
				}
		        else if(sDb.ToLower() == "mssql") {
				  //return new OracleDatabase(sConnectionString);
				   //	return  SqlDatabase.getInstance(MainClass.Decrypt(sConnectionString)); //add by amit on 19-jan-2006
                   return SqlDatabase.getInstance(sConnectionString);
                 }            
            return null;
	    }//CreateDatabase(string sConnectionString)
		
			public static string DbType //add by amit on 19-jan-2006 for define database type
			{
			get 
				{
					return sDb; 
				}
			set 
				{
					sDb = value; 
				}
			}

	}//class Manager
	
	public delegate void _LogError(string sError);
	
	public abstract class Database: IDisposable
	{
        protected internal IDbDataAdapter da;
        private IDbCommand cmd;
        private IDbConnection cn;
        private IDbTransaction tx;
        private const string _RESTAUTS = "ERROR";
        private const string _RSSTATUS = "SUCCESS";        
	    private bool IsExplicit=false;	    	    
	    
	    public event _LogError LogError;
	    
		public Database(string sConnectionString)
		{
		    cn = DBFactory.GetConnection();		    
		    cn.ConnectionString = sConnectionString;
		}//Database()
        
    //[Conditional("DEBUG")]        
		public void OpenConnection() {            
            cn.Open();
            tx = cn.BeginTransaction();
            IsExplicit = true;            
        }//OpenConnection()

	//[Conditional("DEBUG")] 
        protected internal void _OpenConnection() {
            if (! IsExplicit) {
				if (cn.State == ConnectionState.Open)
					EndTranscation("SUCCESS");
                cn.Open();
                tx = cn.BeginTransaction();
                IsExplicit = false;
            }
        }//_OpenConnection()
        
        
		protected internal void SetCommand(IDbCommand objCmd, String Query) {
            objCmd.Connection = cn;
            objCmd.CommandText = Query;
            objCmd.Transaction = tx;
        }//SetCommand(IDbCommand objCmd, String Query)
        
        
		protected internal void Raise_LogError(Exception ex) {
		    /*
            if (LogError != null) {
                LogError(ex.Source + "|" + ex.Message + "|" + ex.StackTrace + "|" + ex.ToString());
            }
            */
            
            throw (ex);
        }//Raise_LogError(Exception ex) 

        protected internal void Raise_LogError(Exception ex, string sMsg) {
            //if (LogError != null) {
                throw new Exception(ex.Message + Environment.NewLine + sMsg);
            //}
        }//Raise_LogError(Exception ex, string sMsg)

        
		public void CloseConnection(string sType) {
            try {
                if (cn.State == ConnectionState.Open) {
                    switch(sType) {
                    case _RESTAUTS:
                        tx.Rollback();
                        cn.Close();
                        break;
                    case _RSSTATUS:
                        tx.Commit();
                        cn.Close();
                        break;
                    }                
                }
                IsExplicit = false;
            }
            catch(Exception ex) {
                Raise_LogError(ex);
            }
        }//CloseConnection(string sType)
        
        
		protected internal void EndTranscation(string sType) {
            try {
                if (!IsExplicit) {      // process only if the connection was opened implicitly
                    if (cn.State == ConnectionState.Open) {
                        switch (sType) {
                        case _RESTAUTS:
                            tx.Rollback();
                            cn.Close();
                            break;
                        case _RSSTATUS:
                            tx.Commit();
                            cn.Close();
                            break;
                        }
                    }
                }
            }
            catch(Exception ex) {
                Raise_LogError(ex);
            }
        }//EndTranscation(string sType)

		
		public IDbConnection GetConnection() {
			return cn;
		}
         

        public DataSet ByText(string Query) {            
            DataSet ds = new DataSet();
            try {
                _OpenConnection();
                cmd = DBFactory.GetCommand();
                SetCommand(cmd, Query);
                cmd.CommandType = CommandType.Text;
                da = DBFactory.GetAdapter();
                da.SelectCommand = cmd;                
                da.Fill(ds);                
                EndTranscation("SUCCESS");
            }
            catch (Exception ex) {
                EndTranscation("ERROR");
                Raise_LogError(ex);
            }
            return ds;
        }// ByText(ByVal Query As String) As DataSet
        
        public string BySingleValue(string Query) {
            string sRetVal = "";
            try {
                _OpenConnection();
                cmd = DBFactory.GetCommand();
                SetCommand(cmd, Query);
                cmd.CommandType = CommandType.Text;
                sRetVal = (string)cmd.ExecuteScalar();
                EndTranscation("SUCCESS");
            }
            catch(Exception ex) {
                EndTranscation("ERROR");
                Raise_LogError(ex);
            }
            return sRetVal + "";
        }//BySingleValue(string Query)
        
        public void ByNotReturnValue(string Query) {            
            try {
                _OpenConnection();
                cmd = DBFactory.GetCommand();
                SetCommand(cmd, Query);
                cmd.CommandType = CommandType.Text;
                cmd.ExecuteNonQuery();
                EndTranscation("SUCCESS");
            }
            catch(Exception ex) {
                EndTranscation("ERROR");
                Raise_LogError(ex);

            }
        }//ByNotReturnValue(string Query)
        
        public abstract string ByProcedure(string Query, String ParameterValue);
        public abstract DataSet ByCursor(string Query, string ParameterValue);
        protected abstract void BuildCommand();
    
       #region IDisposable Members

        public void Dispose() {
            // TODO:  Add Database.Dispose implementation
            EndTranscation("ERROR");
        }

        #endregion

        public void ByText()
        {
            throw new Exception("The method or operation is not implemented.");
        }

        public string BySingleValue()
        {
            throw new Exception("The method or operation is not implemented.");
        }
    }//abstract class Database
	

	public class SqlDatabase: Database{
	    private SqlCommand cmd;
        static SqlDatabase objSqlDatabase; 
        private SqlDatabase(string sConnectionString) : base(sConnectionString) {
	        	    
        }//update by amit on 19-jan-2006 for providing singleton pattern

		//add by amit on 19-jan-2006 for providing singleton pattern
		public static SqlDatabase getInstance(string sConnectionString)
		{
			if (objSqlDatabase==null)
			{objSqlDatabase=new SqlDatabase(sConnectionString);}
			return objSqlDatabase;
		}

        public override string ByProcedure(string Query, String ParameterValue)
        {
            string sRetVal = "";
            try {
                _OpenConnection();
                cmd = new SqlCommand();
                SetCommand(cmd, Query);                
                string[] ParaMeter, OutParaMeter;                
                string OutparameterName = "";                
				cmd.CommandType = CommandType.StoredProcedure;
				BuildCommand();
				
				ParameterValue = "|" + ParameterValue;        //sqlserver has first parameter for Stored proc @RETURN_VALUE==>ReturnValue                
				ParaMeter = ParameterValue.Split("|".ToCharArray());

                int i=0, nCount;
                nCount =  cmd.Parameters.Count;
                while(i < nCount) {
                    if (cmd.Parameters[i].Direction == ParameterDirection.Input) {
                        cmd.Parameters[i].Value = ParaMeter[i];
                    }
                    else if (cmd.Parameters[i].Direction == ParameterDirection.Output || cmd.Parameters[i].Direction == ParameterDirection.InputOutput) {
                        if (OutparameterName != "") OutparameterName += "|";
                        OutparameterName += cmd.Parameters[i].ParameterName.ToString();
						cmd.Parameters[i].Value = "";		//passing empty string; else it gives an error
                    }
                    i++;
                }
                cmd.ExecuteNonQuery();
                if (OutparameterName != "") {
                    OutParaMeter = OutparameterName.Split("|".ToCharArray());                    
                    foreach(string s in OutParaMeter) {
                        if (sRetVal != "") sRetVal += "|";
                        sRetVal += cmd.Parameters[s].Value.ToString();
                    }
                }
                EndTranscation("SUCCESS");
            }
            catch(Exception ex) {
                EndTranscation("ERROR");
                string s = DumpCommandState(cmd);
                Raise_LogError(ex, s);
				
            }
            return sRetVal;
        }//ByProcedure(string Query, String ParameterValue)
        
        public override DataSet ByCursor(string Query, string ParameterValue) {
            DataSet ds = new DataSet();
            try {
                _OpenConnection();
				cmd = new SqlCommand();
                SetCommand(cmd, Query);
                string[] ParaMeter;
                string OutparameterName = "";                
				cmd.CommandType = CommandType.StoredProcedure;                
				BuildCommand();
                ParameterValue = "|" + ParameterValue;        //sqlserver has first parameter for Stored proc @RETURN_VALUE==>ReturnValue                
				ParaMeter = ParameterValue.Split("|".ToCharArray());

                int i = 0, nCount;
                nCount = cmd.Parameters.Count;
                while(i < nCount) {
                    if (cmd.Parameters[i].Direction == ParameterDirection.Input) {
                        cmd.Parameters[i].Value = ParaMeter[i];
                    }
                    else if(cmd.Parameters[i].Direction == ParameterDirection.InputOutput || cmd.Parameters[i].Direction == ParameterDirection.Output) {
                        if (OutparameterName != "") OutparameterName += "|";
                        OutparameterName += cmd.Parameters[i].ParameterName.ToString();
						cmd.Parameters[i].Value = "";		//passing empty string; else it gives an error
                    }
                    i++;
                }
                da = DBFactory.GetAdapter();
                da.SelectCommand = cmd;
                da.Fill(ds);
                EndTranscation("SUCCESS");
            }
            catch(Exception ex)
            {            
                EndTranscation("ERROR");
                string s = DumpCommandState(cmd);
                Raise_LogError(ex, s);
                throw (ex);
				
            }
            return ds;
        }//ByCursor(string Query, string ParameterValue)

		
		protected override void BuildCommand()
		{
            //using (SqlConnection _newcn = (SqlConnection)((ICloneable) cmd.Connection).Clone()) {
            //    _newcn.Open();
            //    cmd.Connection = _newcn;
				SqlCommandBuilder.DeriveParameters(cmd);
                //cmd.Connection = (SqlConnection) this.GetConnection();
                //_newcn.Close();
			//}
		}//BuildCommand()
		
        private string DumpCommandState(SqlCommand _cmd) {
            string sRetVal="";
            if (_cmd != null) {
                sRetVal += string.Format("{0}{1}", _cmd.CommandText, Environment.NewLine);
                int nCount = _cmd.Parameters.Count;
                for(int i=0; i< nCount; i++) {
                    try {
                        sRetVal += string.Format("{0}({1})==>{2}{3}", _cmd.Parameters[i].ParameterName, _cmd.Parameters[i].Direction.ToString() , _cmd.Parameters[i].Value.ToString(), Environment.NewLine);
                    }
                    catch {
                        sRetVal += string.Format("{0}({1})==>{2}{3}", _cmd.Parameters[i].ParameterName, _cmd.Parameters[i].Direction.ToString(), "Error retrieving value", Environment.NewLine);
                    }
                }
            }        
            return sRetVal;
        }//DumpCommandState(SqlCommand _cmd)
	}//class SqlDatabase: Database
	 
		public class OracleDatabase : Database {
	    private OracleCommand cmd;
		static OracleDatabase objOracleDatabase;
	    
	    public OracleDatabase(string sConnectionString) : base(sConnectionString) 
		{
	     //  objOracleDatabase=new OracleDatabase(sConnectionString); 	    
	    }//update by amit on 19-jan-2006 for providing singleton pattern

			//add by amit on 19-jan-2006 for providing singleton pattern
		/*public static OracleDatabase getInstance(string sConnectionString)
		{
			if (objOracleDatabase==null)
				{objOracleDatabase=new OracleDatabase(sConnectionString);}
			return objOracleDatabase;
		}*/
            
        public override string ByProcedure(string Query, String ParameterValue) {
            string sRetVal = "";
            try {
                _OpenConnection();
                cmd = new OracleCommand();
                SetCommand(cmd, Query);
                string[] ParaMeter, OutParaMeter;                
                string OutparameterName = "";                
                ParaMeter = ParameterValue.Split("|".ToCharArray());
                cmd.CommandType = CommandType.StoredProcedure;                
				BuildCommand();

                int i = 0, nCount;
                nCount = cmd.Parameters.Count;
                while(i < nCount) {
                    if (cmd.Parameters[i].Direction == ParameterDirection.Input) {
                        cmd.Parameters[i].Value = ParaMeter[i];
                    }
                    else {
                        if (OutparameterName != "") OutparameterName += "|";
                        OutparameterName += cmd.Parameters[i].ParameterName.ToString();
                    }
                    i++;
                }                
                cmd.ExecuteNonQuery();
                if (OutparameterName != "") {
                    OutParaMeter = OutparameterName.Split("|".ToCharArray());                    
                    foreach(string s in OutParaMeter) {
                        if (sRetVal != "") sRetVal += "|";
                        sRetVal += cmd.Parameters[s].Value.ToString();                        
                    }
                }
                EndTranscation("SUCCESS");
            }
            catch(Exception ex) {
                EndTranscation("ERROR");                
                string s = DumpCommandState(cmd);
                Raise_LogError(ex, s);                
				
            }
            return sRetVal;
        }//ByProcedure(string Query, String ParameterValue)
        
        public override DataSet ByCursor(string Query, string ParameterValue) {
            DataSet ds = new DataSet();
            try {
                _OpenConnection();
				cmd = new OracleCommand();
                SetCommand(cmd, Query);
                string[] ParaMeter;
                string OutparameterName = "";                

                ParaMeter = ParameterValue.Split("|".ToCharArray());
                cmd.CommandType = CommandType.StoredProcedure;                
				BuildCommand();

                int i = 0, nCount;
                nCount = cmd.Parameters.Count;                
                while(i < nCount) {
                    if (cmd.Parameters[i].Direction == ParameterDirection.Input) {
                        cmd.Parameters[i].Value = ParaMeter[i];
                    }
                    else {
                        if(OutparameterName != "") OutparameterName += "|"; 
                        OutparameterName += cmd.Parameters[i].ParameterName.ToString();                        
                    }
                    i++;
                }
                da = DBFactory.GetAdapter();
                da.SelectCommand = cmd;
                da.Fill(ds);
                EndTranscation("SUCCESS");
            }
            catch(Exception ex) {
                EndTranscation("ERROR");
                string s = DumpCommandState(cmd);
                Raise_LogError(ex, s);
				
            }
            return ds;
        }//ByCursor(string Query, string ParameterValue)

		
		protected override void BuildCommand()
		{
			OracleCommandBuilder.DeriveParameters(cmd);
		}//BuildCommand()

        private string DumpCommandState(OracleCommand _cmd) {
            string sRetVal="";
            if (_cmd != null) {
                sRetVal += string.Format("{0}{1}", _cmd.CommandText, Environment.NewLine);
                int nCount = _cmd.Parameters.Count;
                for(int i=0; i< nCount; i++) {
                    try {
                        sRetVal += string.Format("{0}({1})==>{2}{3}", _cmd.Parameters[i].ParameterName, _cmd.Parameters[i].Direction.ToString() , _cmd.Parameters[i].Value.ToString(), Environment.NewLine);
                    }
                    catch {
                        sRetVal += string.Format("{0}({1})==>{2}{3}", _cmd.Parameters[i].ParameterName, _cmd.Parameters[i].Direction.ToString(), "Error retrieving value", Environment.NewLine);
                    }
                }
            }        
            return sRetVal;
        }//DumpCommandState(OracleCommand _cmd)
	}//class OracleDatabase : Database
}
