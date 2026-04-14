using System;
using System.Data ;
using System.Collections.Generic;
using System.Text;
using DBClass;
using System.Configuration;
using System.Security.Cryptography;
using System.IO;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
namespace MSMGMTSYSTEM
{
    public class MainClass
    {
       //static byte[] bytes = ASCIIEncoding.ASCII.GetBytes("KKPATEL9");
       //public static string Decrypt(string cryptedString)
       //{
       //    if (String.IsNullOrEmpty(cryptedString))
       //    {
       //        throw new ArgumentNullException("The string which needs to be decrypted can not be null.");
       //    }
       //    DESCryptoServiceProvider cryptoProvider = new DESCryptoServiceProvider();
       //    MemoryStream memoryStream = new MemoryStream(Convert.FromBase64String(cryptedString));
       //    CryptoStream cryptoStream = new CryptoStream(memoryStream, cryptoProvider.CreateDecryptor(bytes, bytes), CryptoStreamMode.Read);
       //    StreamReader reader = new StreamReader(cryptoStream);
       //    return reader.ReadToEnd();
       //}
       //public static string Encrypt(string originalString)
       //{
       //    if (String.IsNullOrEmpty(originalString))
       //    {
       //        throw new ArgumentNullException("The string which needs to be encrypted can not be null.");
       //    }

       //    DESCryptoServiceProvider cryptoProvider = new DESCryptoServiceProvider();
       //    MemoryStream memoryStream = new MemoryStream();
       //    CryptoStream cryptoStream = new CryptoStream(memoryStream, cryptoProvider.CreateEncryptor(bytes, bytes), CryptoStreamMode.Write);

       //    StreamWriter writer = new StreamWriter(cryptoStream);
       //    writer.Write(originalString);
       //    writer.Flush();
       //    cryptoStream.FlushFinalBlock();
       //    writer.Flush();

       //    return Convert.ToBase64String(memoryStream.GetBuffer(), 0, (int)memoryStream.Length);
       //}


      public static DataTable FINDITEM(DataSet liveds,String Column,string value)
       {
          Manager.DbType = "mssql";
          Database objdb = Manager.CreateDatabase(ConfigurationManager.ConnectionStrings["BPCS"].ConnectionString);
          if (liveds != null)
          {
              DataView dv = new DataView(liveds.Tables[0]);
              dv.RowFilter = Column + " LIKE '" + value + "%'";
              return dv.ToTable();
          }
          else
          {
              return new DataTable(); 
          }
        }
        public void  Fill_Seach_DetailOrderBy(string tableName, DataGrid GridName, string columnName, string searchValue, string orderValue)
        {
            Manager.DbType = "mssql";
            Database objdb = Manager.CreateDatabase(ConfigurationManager.ConnectionStrings["BPCS"].ConnectionString);
            DataSet dsSearchDetail;

            try
            {
                dsSearchDetail = objdb.ByCursor("Fill_GridNew1",tableName+"|"+columnName+"|"+searchValue+"|"+orderValue);                
                DataView oView = new DataView(dsSearchDetail.Tables[0]);

                if (orderValue != null || orderValue != "")
                {
                    oView.Sort = orderValue.ToString().Trim();
                }

                GridName.DataSource =oView;

                //GridName.DataSource = dsSearchDetail;
                GridName.DataBind();
                //objUserValue.UserId = objUser.UserId;

              

            }
              catch (Exception ex)
            {
                
            }
        }
        public void Fill_Seach_DetailOrderBy(string tableName, DataGrid GridName, string columnName1, String CloumnName2, String SearchValue1, string searchValue2, string orderValue)
        {
            Manager.DbType = "mssql";
            Database objdb = Manager.CreateDatabase(ConfigurationManager.ConnectionStrings["BPCS"].ConnectionString);
            DataSet dsSearchDetail;

            try
            {
                dsSearchDetail = objdb.ByCursor("Fill_GridNew2", tableName + "|" + columnName1 + "|" + CloumnName2 + "|" + SearchValue1 + "|" + searchValue2 + "|" + orderValue);
                DataView oView = new DataView(dsSearchDetail.Tables[0]);

                if (orderValue != null || orderValue != "")
                {
                    oView.Sort = orderValue.ToString().Trim();
                }

                GridName.DataSource = oView;

                //GridName.DataSource = dsSearchDetail;
                GridName.DataBind();
                //objUserValue.UserId = objUser.UserId;



            }
            catch (Exception ex)
            {

            }
        }

        //public void Fill_Seach_ListValues(string tableName, DropDownList DrpDwn, string fieldValues, string condiColumnName1, String condiColumnName2, string condiColumnValue1, String condiColumnValue2, string orderColumnName, string defaultMessage)
        //{

        //    Manager.DbType = "mssql";
        //    Database objdb = Manager.CreateDatabase(ConfigurationManager.ConnectionStrings["BPCS"].ConnectionString);
        //    DataSet dsSearchDetail;

        //    //LoginParams objUser = new LoginParams();

        //    DataSet dsSearchList;

        //    try
        //    {

        //        dsSearchList = objdb.ByCursor("GmFillCommonList_TwoParameter", tableName + "|" + fieldValues + "|" + condiColumnName1 + "|" + condiColumnValue1 + "|" + condiColumnName2 + "|" + condiColumnValue2 + "|" + orderColumnName);

        //        DrpDwn.Items.Clear();

        //        if (defaultMessage != "")
        //        {
        //            ListItem li = new ListItem(Convert.ToString(defaultMessage), Convert.ToString(""));
        //            DrpDwn.Items.Add(li);
        //        }

        //        for (int i = 0; i <= dsSearchList.Tables[0].Rows.Count - 1; i++)
        //        {
        //            ListItem li = new ListItem(Convert.ToString(dsSearchList.Tables[0].Rows[i].ItemArray[1]), Convert.ToString(dsSearchList.Tables[0].Rows[i].ItemArray[0]));
        //            DrpDwn.Items.Add(li);
        //        }


        //    }
        //    catch (Exception ex)
        //    {

        //    }
        //}

        public void Fill_Seach_ListValues(string tableName, DropDownList DrpDwn, string fieldValues, string condiColumnName, string condiColumnValue, string orderColumnName, string defaultMessage)
        {

            Manager.DbType = "mssql";
            Database objdb = Manager.CreateDatabase(ConfigurationManager.ConnectionStrings["BPCS"].ConnectionString);
            DataSet dsSearchDetail;

            //LoginParams objUser = new LoginParams();

            DataSet dsSearchList;

            try
            {

                dsSearchList = objdb.ByCursor("GmFillCommonList", tableName + "|" + fieldValues + "|" + condiColumnName + "|" + condiColumnValue + "|" + orderColumnName);

                DrpDwn.Items.Clear();

                if (defaultMessage != "")
                {
                    ListItem li = new ListItem(Convert.ToString(defaultMessage), Convert.ToString(""));
                    DrpDwn.Items.Add(li);
                }

                for (int i = 0; i <= dsSearchList.Tables[0].Rows.Count - 1; i++)
                {
                    ListItem li = new ListItem(Convert.ToString(dsSearchList.Tables[0].Rows[i].ItemArray[1]), Convert.ToString(dsSearchList.Tables[0].Rows[i].ItemArray[0]));
                    DrpDwn.Items.Add(li);
                }


            }
            catch (Exception ex)
            {

            }
        }

        public void Fill_Seach_ListValues(string tableName, DropDownList DrpDwn, string fieldValues, string condiColumnName1, String condiColumnName2, string condiColumnValue1, String condiColumnValue2, string orderColumnName, string defaultMessage)
        {

            Manager.DbType = "mssql";
            Database objdb = Manager.CreateDatabase(ConfigurationManager.ConnectionStrings["BPCS"].ConnectionString);
            DataSet dsSearchDetail;

            //LoginParams objUser = new LoginParams();

            DataSet dsSearchList;

            try
            {

                dsSearchList = objdb.ByCursor("GmFillCommonList_TwoParameter", tableName + "|" + fieldValues + "|" + condiColumnName1 + "|" + condiColumnValue1 + "|" + condiColumnName2 + "|" + condiColumnValue2 + "|" + orderColumnName);

                DrpDwn.Items.Clear();

                if (defaultMessage != "")
                {
                    ListItem li = new ListItem(Convert.ToString(defaultMessage), Convert.ToString(""));
                    DrpDwn.Items.Add(li);
                }

                for (int i = 0; i <= dsSearchList.Tables[0].Rows.Count - 1; i++)
                {
                    ListItem li = new ListItem(Convert.ToString(dsSearchList.Tables[0].Rows[i].ItemArray[1]), Convert.ToString(dsSearchList.Tables[0].Rows[i].ItemArray[0]));
                    DrpDwn.Items.Add(li);
                }


            }
            catch (Exception ex)
            {

            }
        }

        public void Fill_Seach_ListValuesTwoParam(string tableName, DropDownList DrpDwn, string fieldValues, string condiColumnName1, String condiColumnName2, string condiColumnValue1, String condiColumnValue2, string orderColumnName, string defaultMessage)
        {

            Manager.DbType = "mssql";
            Database objdb = Manager.CreateDatabase(ConfigurationManager.ConnectionStrings["BPCS"].ConnectionString);
            DataSet dsSearchDetail;

            //LoginParams objUser = new LoginParams();

            DataSet dsSearchList;

            try
            {

                dsSearchList = objdb.ByCursor("Fill_GridNew2", tableName + "|" + condiColumnName1 + "|" + condiColumnName2 + "|" + condiColumnValue1 + "|" + condiColumnValue2 + "|" + orderColumnName);

                DrpDwn.Items.Clear();

                if (defaultMessage != "")
                {
                    ListItem li = new ListItem(Convert.ToString(defaultMessage), Convert.ToString(""));
                    DrpDwn.Items.Add(li);
                }

                for (int i = 0; i <= dsSearchList.Tables[0].Rows.Count - 1; i++)
                {
                    ListItem li = new ListItem(Convert.ToString(dsSearchList.Tables[0].Rows[i].ItemArray[1]), Convert.ToString(dsSearchList.Tables[0].Rows[i].ItemArray[0]));
                    DrpDwn.Items.Add(li);
                }


            }
            catch (Exception ex)
            {

            }
        }

        public void Fill_Count_of_Grid(DataGrid DataGridName, DropDownList DrpDwnName)
        {
            DrpDwnName.Items.Clear();
            for (int intcount = 0; intcount < DataGridName.PageCount; intcount++)
            {
                ListItem LI = new ListItem();
                LI.Value = Convert.ToString(intcount);
                LI.Text = Convert.ToString(intcount + 1) + "  of  " + DataGridName.PageCount.ToString();
                DrpDwnName.Items.Add(LI);
            }
        }
       
    
    
    }
    public class GridUtils
    {
        public static string OnGridSort(DataGrid oGrid)
        {
            // Get Order by clause
            string sOrderBy = "";
            foreach (DataGridColumn oCol in oGrid.Columns)
            {
                if (oCol.SortExpression.IndexOf(" ASC") > 1 || oCol.SortExpression.IndexOf(" DESC") > 1)
                {
                    if (sOrderBy.Length > 0)
                        sOrderBy += ", ";
                    sOrderBy += oCol.SortExpression;
                }
            }

            return sOrderBy;
        }


        public static string OnColSortSelection(DataGrid oGrid, DataGridSortCommandEventArgs e)
        {

            foreach (DataGridColumn oCol in oGrid.Columns)
            {
                // Find the right column
                if (e.SortExpression.ToLower().CompareTo(oCol.SortExpression.ToLower()) == 0)
                {
                    oCol.HeaderText = oCol.HeaderText.Replace(" (ASC)", "").Replace(" (DESC)", "");
                    if (e.SortExpression.IndexOf(" ASC") > 1)
                    {
                        oCol.SortExpression = e.SortExpression.Replace(" ASC", " DESC");
                        oCol.HeaderText = oCol.HeaderText + " (DESC)";
                        return oCol.SortExpression;
                    }
                    else if (e.SortExpression.IndexOf(" DESC") > 1)
                    {
                        oCol.SortExpression = e.SortExpression.Replace(" DESC", "");
                        return e.SortExpression;
                    }
                    else
                    {
                        oCol.SortExpression = e.SortExpression + " ASC";
                        oCol.HeaderText = oCol.HeaderText + " (ASC)";
                        return oCol.SortExpression;
                    }
                }
            }

            return "";
        }

        public static void ResetColumnHeadersSort(DataGrid oGrid, int opt)
        {
            foreach (DataGridColumn oCol in oGrid.Columns)
            {
                oCol.HeaderText = oCol.HeaderText.Replace(" (ASC)", "").Replace(" (DESC)", "");
                if (opt == 0)
                {
                    oCol.SortExpression = oCol.SortExpression.Replace(" ASC", "").Replace(" DESC", "");
                }
            }
        }
    }

}
