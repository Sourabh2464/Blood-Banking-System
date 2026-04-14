using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using MSMGMTSYSTEM;
using DBClass;
using System.Data.OracleClient;
using System.Data.SqlClient;
using System.Data.SqlClient ;

public partial class frmSales : System.Web.UI.Page
{
    

    ImageButton imgbuttonEdit = new ImageButton();
    ImageButton imgbuttonDelete = new ImageButton();
     public static int itemCounter;
    Boolean itemFound;
    Database objdb;
    MainClass objBl = new MainClass();
    public static int ModeType;
    String[] BatchID = new String[100];
    String HospitalID ;
    String Hospital_Name ;
    String LoginUserName ;
    String PatientID ;

    protected void Page_Load(object sender, EventArgs e)
    {
        HospitalID = "10";
        Hospital_Name = "Surya Hospital";
        LoginUserName = "Chetan";
        Manager.DbType = "mssql";
      
        objdb = Manager.CreateDatabase(ConfigurationManager.ConnectionStrings["BPCS"].ToString());
        if (!IsPostBack)
        {
            itemCounter = 0;
            Session["SalesDetailsMode"] = "Save";
            Session["MasterMode"]= "Save";
            Session["SalesTotal"] = "0";
            String SalesTotal = Session["SalesTotal"].ToString();
            Session["SrNo"] = "0";
            ModeType = 0;
            Enable_disable_View(ModeType);
            BindBloodGroup();
            BindCustomers();
            objBl.Fill_Seach_DetailOrderBy("View_SalesInvoiceMaster", dtgSalesMaster, "", "", "Sales_ID asc");
            OkButton.Attributes["OnClick"] = "JavaScript:return SalesValidationOnOk()";
            btnsave.Attributes["OnClick"] = "JavaScript:return SalesValidationOnSave()";
        }

    }

    public void BindCustomers()
    {
        //objBl.Fill_Seach_ListValues("drpfill_Customer", drp_CustomerName, "Customer_ID,Customer_Name", "Hospital_ID", HospitalID, "Customer_ID desc", "-Select-");
        try
        {
            SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["BPCS"].ToString());
            String cmdCustomerFill = "SELECT   Customer_ID, Customer_Name  FROM  Customer_Master where  Hospital_ID='" + HospitalID + "' and Customer_Type='Customer' order by Customer_ID desc ";
            DataSet ds = new DataSet();
            SqlDataAdapter da = new SqlDataAdapter(cmdCustomerFill, con);
            da.Fill(ds, "Customer_Master");
            drp_CustomerName.DataSource = ds.Tables["Customer_Master"];
            
            drp_CustomerName.DataValueField = "Customer_ID";
            drp_CustomerName.DataTextField = "Customer_Name";
            drp_CustomerName.DataBind();
            drp_CustomerName.Items.Insert(0, new ListItem("-Select-", ""));
       
        }
        catch
        { }
        
    }

    public void BindPatinet()
    {
        try
        {
            SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["BPCS"].ToString());
            String cmdCustomerFill = "SELECT   Customer_ID, Customer_Name  FROM  Customer_Master where  Hospital_ID='" + HospitalID + "' and Customer_Type='Patient' order by Customer_ID desc ";
            DataSet ds = new DataSet();
            SqlDataAdapter da = new SqlDataAdapter(cmdCustomerFill, con);
            da.Fill(ds, "Customer_Master");
            drp_CustomerName.DataSource = ds.Tables["Customer_Master"];

            drp_CustomerName.DataValueField = "Customer_ID";
            drp_CustomerName.DataTextField = "Customer_Name";
            drp_CustomerName.DataBind();
            drp_CustomerName.Items.Insert(0, new ListItem("-Select-", ""));

        }
        catch
        { }
    }
    public void BindBloodGroup()
    {

        objBl.Fill_Seach_ListValues("View_BloodGroupMaster", drp_BloodGroup_Name_List, "Blood_ID,Blood_Name", " ", "-", "Blood_Name", "-Select-");

    }
    public void Enable_disable_View(int intMode)
    {
        if (intMode == 0)
        {
            mltView.SetActiveView(vwMaster);

        }
        else if (intMode == 1)
        {
            mltView.SetActiveView(vwDetail);

        }
        else if (ModeType == 2)
        {
            mltView.SetActiveView(vwDetail);

        }
        else if (ModeType == 3)
        {
            //mltView.SetActiveView(VwCashDetails);
        }
        else
        {
            mltView.SetActiveView(vwMaster);
        }
    }
    protected void OkButton_Click(object sender, EventArgs e)
    {
           
           String  SR_NO="0"; 	
		   String  H_Sales_ID ="0";
		   String  C_Cust_ID ="0";
           String C_Batch_ID = drp_Batch_ID.SelectedItem.Text.ToString();
           String CBloodGrouP_Name = drp_BloodGroup_Name_List.SelectedItem.Text.ToString();
           String CBloodGrouP_Qty = txt_BloodGroupQty.Text;
           String CBloodGrouP_Qty_Unit = drp_BloodGroupQTYUnit.SelectedItem.Text.ToString();
           String CBloodGrouP_Packet_Qty = txt_PacketQty.Text.ToString();
           String CBloodGrouP_Packet_Unit = drp_PacketUnit.SelectedItem.Text.ToString();
           String CBloodGrouP_Rate = txt_BloodGroupRate.Text.ToString();
           String C_Packing_Date = txt_BloodPakingDate.Text.ToString();
           String C_Expriy_Date = txt_BloodExpiryDate.Text.ToString();
           String C_Sales_Entry_Date = txt_SalesEntryDate.Text.ToString();
           String  C_Remarks ="";
           String  C_UserID ="";
           String Stock_ID = drp_Batch_ID.SelectedValue.ToString();
           String  Flag ="0";


           try
           {

               if (Session["SalesDetailsMode"].ToString() == "Save")
               {
                   if (Session["SalesDetailsMode"].ToString() == "Edit")
                   {
                       Flag = "1";
                       String ParameterValue = Session["SrNo"].ToString() + "|" + H_Sales_ID + "|" + C_Cust_ID + "|" + C_Batch_ID + "|" + CBloodGrouP_Name + "|" + CBloodGrouP_Qty + "|" + CBloodGrouP_Qty_Unit + "|" + CBloodGrouP_Packet_Qty + "|" + CBloodGrouP_Packet_Unit + "|" + CBloodGrouP_Rate + "|" + C_Packing_Date + "|" + C_Expriy_Date + "|" + C_Sales_Entry_Date + "|" + C_Remarks + "|" + C_UserID + "|" + Stock_ID + "|" + Flag;
                       objdb.ByProcedure("Fill_TempSalesDetails", ParameterValue);
                       objBl.Fill_Seach_DetailOrderBy("View_TempSalesChild", dtgSalesDetails, "", "", "");
                       ModalPopupExtender.Hide();
                       Session["SalesDetailsMode"] = "Save";

                   }
                   else
                   {

                       Session["BatchID" + itemCounter++] = drp_Batch_ID.SelectedItem.Text;
                       // BatchID[itemCounter++] = drp_Batch_ID.SelectedItem.Text;
                       String ParameterValue = Session["SrNo"].ToString() + "|" + H_Sales_ID + "|" + C_Cust_ID + "|" + C_Batch_ID + "|" + CBloodGrouP_Name + "|" + CBloodGrouP_Qty + "|" + CBloodGrouP_Qty_Unit + "|" + CBloodGrouP_Packet_Qty + "|" + CBloodGrouP_Packet_Unit + "|" + CBloodGrouP_Rate + "|" + C_Packing_Date + "|" + C_Expriy_Date + "|" + C_Sales_Entry_Date + "|" + C_Remarks + "|" + C_UserID + "|" + Stock_ID + "|" + Flag;
                       objdb.ByProcedure("Fill_TempSalesDetails", ParameterValue);
                       objBl.Fill_Seach_DetailOrderBy("View_TempSalesChild", dtgSalesDetails, "", "", "");
                       Session["SalesTotal"] = Convert.ToInt16(Session["SalesTotal"].ToString()) + Convert.ToInt16(CBloodGrouP_Rate);
                       String SalesTotal = Session["SalesTotal"].ToString();
                       ModalPopupExtender.Hide();
                   }
               }

               if (Session["MasterMode"].ToString() == "Edit" && Session["SalesDetailsMode"].ToString() == "EditAndAdd")
               {
                   String ParameterValue = SR_NO + "|" + Session["H_Sales_ID"].ToString() + "|" + Session["C_Cust_ID"].ToString() + "|" + C_Batch_ID + "|" + CBloodGrouP_Name + "|" + CBloodGrouP_Qty + "|" + CBloodGrouP_Qty_Unit + "|" + CBloodGrouP_Packet_Qty + "|" + CBloodGrouP_Packet_Unit + "|" + CBloodGrouP_Rate + "|" + C_Packing_Date + "|" + C_Expriy_Date + "|" + C_Sales_Entry_Date + "|" + C_Remarks + "|" + C_UserID + "|" + Stock_ID + "|" + Flag;
                   objdb.ByProcedure("Fill_Sales_Chalid", ParameterValue);
                   objBl.Fill_Seach_DetailOrderBy("View_SalesChalid", dtgSalesDetailsEdit, "", "", "");
                   Session["SalesTotal"] = Convert.ToInt16(Session["SalesTotal"].ToString()) + Convert.ToInt16(CBloodGrouP_Rate);
                   String SalesTotal = Session["SalesTotal"].ToString();
                   Session["SalesDetailsMode"] = "Save";

               }
           }
           catch (Exception Ex)
           {

           }
           ClearPopUp();


    }

    public void ClearPopUp()
    {
        txt_BloodExpiryDate.Text = "";
        txt_BloodPakingDate.Text = "";
        txt_SalesEntryDate.Text = "";
        txt_BloodGroupRate.Text = "";
        txt_BloodGroupQty.Text = "";
        txt_PacketQty.Text = "";

        drp_BloodGroup_Name_List.SelectedIndex = 0;
        drp_Batch_ID.SelectedIndex = 0;

        
    }
    protected void btnsave_Click(object sender, EventArgs e)
    {
        String Sales_ID = "";
        String  H_Sales_ID =txt_SalesInvoiceNo.Text;
        String Customer_ID = drp_CustomerName.SelectedValue.ToString();
        String Customer_Name = drp_CustomerName.SelectedItem.Text.ToString();
        String  C_Hos_Lab_BloodBank_ID ="2";
        String  C_Hos_Lab_BloodBank_Name ="BBName";
        String  Sales_Date ="1/1/2009";
        String  Total_SalesPrice="0.0";
        String  Remarks ="";
        String  Sales_EntryDate="1/1/2009";
        String  Flag ="0";
        String Reason = txt_Reason.Text.ToString();
        String SR_NO = "0";
        String C_Cust_ID = "0";
        String C_Batch_ID = "";
        String CBloodGrouP_Name = "";
        String CBloodGrouP_Qty = "0.0";
        String CBloodGrouP_Qty_Unit = "";
        String CBloodGrouP_Packet_Qty = "0.0";
        String CBloodGrouP_Packet_Unit = "";
        String CBloodGrouP_Rate = "0.0";
        String C_Packing_Date = "1/1/2009";
        String C_Expriy_Date = "1/1/2009";
        String C_Sales_Entry_Date = "1/1/2009";
        String C_Remarks = "";
        String C_UserID = "";
        String Stock_ID = "";


        if (Session["MasterMode"].ToString() == "Edit")
        {
            Flag = "1";

            String ParameterValue = Session["Sales_ID"].ToString() + "|" + H_Sales_ID + "|" + Customer_ID + "|" + Customer_Name + "|" + C_Hos_Lab_BloodBank_ID + "|" + C_Hos_Lab_BloodBank_Name + "|" + Sales_Date + "|" + Session["SalesTotal"].ToString() + "|" + Remarks + "|" + Sales_EntryDate + "|" + Reason +"|"+ Flag;
            objdb.ByProcedure("Fill_SalesInvoice_Master", ParameterValue);
        }
        else
        {
            String ParameterValue = Sales_ID + "|" + H_Sales_ID + "|" + Customer_ID + "|" + Customer_Name + "|" + C_Hos_Lab_BloodBank_ID + "|" + C_Hos_Lab_BloodBank_Name + "|" + Sales_Date + "|" + Session["SalesTotal"].ToString() + "|" + Remarks + "|" + Sales_EntryDate + "|" + Reason +"|" + Flag;
            objdb.ByProcedure("Fill_SalesInvoice_Master", ParameterValue);

            int MaxCount = 0;
            SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["BPCS"].ToString());
            SqlDataAdapter da = new SqlDataAdapter(("select max(Sales_ID) from SalesInvoice_Master"), con);
            DataSet ds = new DataSet();
            da.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                MaxCount = Convert.ToInt16(ds.Tables[0].Rows[0].ItemArray[0].ToString());
            }
            
            SqlDataAdapter da1 = new SqlDataAdapter("select H_Sales_ID,Customer_ID from SalesInvoice_Master where Sales_ID=" + MaxCount, con);
            DataSet ds1 = new DataSet();
            da1.Fill(ds1);
            if (ds1.Tables[0].Rows.Count > 0)
            {
                H_Sales_ID = ds1.Tables[0].Rows[0].ItemArray[0].ToString();
                C_Cust_ID = ds1.Tables[0].Rows[0].ItemArray[1].ToString();
            }


            Flag = "4";

            // SrNo = hdnParameterGroupId.Value.ToString();
            //ParameterValue = Sales_ID + "|" + H_Sales_ID + "|" + Customer_ID + "|" + Customer_Name + "|" + C_Hos_Lab_BloodBank_ID + "|" + C_Hos_Lab_BloodBank_Name + "|" + Sales_Date + "|" + Total_SalesPrice + "|" + Remarks + "|" + Sales_EntryDate + "|" + Flag;
            ParameterValue = SR_NO + "|" + H_Sales_ID + "|" + C_Cust_ID + "|" + C_Batch_ID + "|" + CBloodGrouP_Name + "|" + CBloodGrouP_Qty + "|" + CBloodGrouP_Qty_Unit + "|" + CBloodGrouP_Packet_Qty + "|" + CBloodGrouP_Packet_Unit + "|" + CBloodGrouP_Rate + "|" + C_Packing_Date + "|" + C_Expriy_Date + "|" + C_Sales_Entry_Date + "|" + C_Remarks + "|" + C_UserID + "|" + Stock_ID + "|" + Flag;
            objdb.ByProcedure("Fill_TempSalesDetails", ParameterValue);

            ParameterValue = SR_NO + "|" + H_Sales_ID + "|" + C_Cust_ID + "|" + C_Batch_ID + "|" + CBloodGrouP_Name + "|" + CBloodGrouP_Qty + "|" + CBloodGrouP_Qty_Unit + "|" + CBloodGrouP_Packet_Qty + "|" + CBloodGrouP_Packet_Unit + "|" + CBloodGrouP_Rate+"|" + C_Packing_Date + "|" + C_Expriy_Date + "|" + C_Sales_Entry_Date + "|" + C_Remarks + "|" + C_UserID + "|" + Stock_ID + "|" + Flag;
            objdb.ByProcedure("Fill_Sales_Chalid", ParameterValue);

            UpdateStockMaster();

            Flag = "5";


            ParameterValue = SR_NO + "|" + H_Sales_ID + "|" + C_Cust_ID + "|" + C_Batch_ID + "|" + CBloodGrouP_Name + "|" + CBloodGrouP_Qty + "|" + CBloodGrouP_Qty_Unit + "|" + CBloodGrouP_Packet_Qty + "|" + CBloodGrouP_Packet_Unit + "|" + CBloodGrouP_Rate + "|" + C_Packing_Date + "|" + C_Expriy_Date + "|" + C_Sales_Entry_Date + "|" + C_Remarks + "|" + C_UserID + "|" + Stock_ID + "|" + Flag;
            objdb.ByProcedure("Fill_TempSalesDetails", ParameterValue);
        }
        txt_TotalInvoiceAmount.Text = Session["SalesTotal"].ToString();
        Session["MasterMode"] = "Edit";

    }

    public void UpdateStockMaster()
    {
        int MaxCount = 0;
        SqlConnection con=new SqlConnection(ConfigurationManager.ConnectionStrings["BPCS"].ToString());
        SqlDataAdapter da = new SqlDataAdapter(("select max(Sales_ID) from SalesInvoice_Master"), con);
        DataSet ds = new DataSet();
        da.Fill(ds);
        if (ds.Tables[0].Rows.Count > 0)
        {
            MaxCount=Convert.ToInt16(ds.Tables[0].Rows[0].ItemArray[0].ToString());
        }

        String H_Sales_ID = "";
        String Customer_ID = "";

        SqlDataAdapter da1 = new SqlDataAdapter("select H_Sales_ID,Customer_ID from SalesInvoice_Master where Sales_ID=" + MaxCount, con);
        DataSet ds1 = new DataSet();
        da1.Fill(ds1);
        if (ds1.Tables[0].Rows.Count > 0)
        {
            H_Sales_ID = ds1.Tables[0].Rows[0].ItemArray[0].ToString();
            Customer_ID = ds1.Tables[0].Rows[0].ItemArray[1].ToString();
        }


         SqlCommand cmd = new SqlCommand();
        cmd.Connection = con;
        cmd.CommandText = "select * from Sales_Chalid where H_Sales_ID=@H_Sales_ID and C_Cust_ID=@C_Cust_ID";
        cmd.Parameters.Add("@H_Sales_ID", SqlDbType.NChar);
        cmd.Parameters.Add("@C_Cust_ID", SqlDbType.Int);
        cmd.Parameters["@H_Sales_ID"].Value = H_Sales_ID;
        cmd.Parameters["@C_Cust_ID"].Value=Convert.ToInt16(Customer_ID);

        SqlDataAdapter da2 = new SqlDataAdapter();
        da2.SelectCommand = cmd;
        DataSet ds2 = new DataSet();
        da2.Fill(ds2);


        String SrNo = "";
        String Stock_ID = "0";
        String Batch_ID = "";
        String B_Hos_Lab_BloodBank_ID = "";
        String B_Hos_Lab_BloodBank_Name = "";
        String BloodGroup_Name = "";
        String BloodGroup_Qty = "0.0";
        String BloodGroup_Unit = "";
        String BloodGroup_Packet_Qty = "0.0";
        String BloodGroup_Packet_Unit = "";
        String Packing_Date = "1/1/2009";
        String Expriy_Date = "1/1/2009";
        String Hos_User_ID = "";
        String Stock_Entry_Date = "1/1/2009";
        String Status = "Clear";
        String BloodGroup_Rate = "0.0";
        String @Flag = "4";
        String ParameterValue = "";
      
        
        if (ds2.Tables[0].Rows.Count > 0)
        {
            for (int i = 0; i < ds2.Tables[0].Rows.Count; i++)
            {
                 Stock_ID = ds2.Tables[0].Rows[i].ItemArray[15].ToString();
                 ParameterValue = SrNo + "|" + Stock_ID + "|" + Batch_ID + "|" + B_Hos_Lab_BloodBank_ID + "|" + B_Hos_Lab_BloodBank_Name + "|" + BloodGroup_Name + "|" + BloodGroup_Qty + "|" + BloodGroup_Unit + "|" + BloodGroup_Packet_Qty + "|" + BloodGroup_Packet_Unit + "|" + Packing_Date + "|" + Expriy_Date + "|" + Hos_User_ID + "|" + Stock_Entry_Date + "|" + Status + "|" + BloodGroup_Rate + "|" + Flag;
                 objdb.ByProcedure("Fill_BloodBank_Stock_Master", ParameterValue);
                
            }
        }
    }
    protected void btnback_Click(object sender, EventArgs e)
    {
        Session["MasterMode"] = "Save";
        mltView.SetActiveView(vwMaster);
        objBl.Fill_Seach_DetailOrderBy("View_SalesInvoiceMaster", dtgSalesMaster, "", "", "Sales_ID asc");
         
           String  SR_NO ="0";
		   String  H_Sales_ID= "";
		   String  C_Cust_ID ="";
		   String  C_Batch_ID ="";
           String  CBloodGrouP_Name ="";
           String  CBloodGrouP_Qty ="0.0";
           String  CBloodGrouP_Qty_Unit ="";
           String  CBloodGrouP_Packet_Qty ="0.0";
           String  CBloodGrouP_Packet_Unit ="";
           String  CBloodGrouP_Rate ="0.0";
           String  C_Packing_Date ="1/1/2009";
           String  C_Expriy_Date ="1/1/2009";
			String     C_Sales_Entry_Date ="1/1/2009";
           String  C_Remarks ="";
           String  C_UserID ="";
			String  Stock_ID ="";
           String Flag ="5";

        String ParameterValue=SR_NO+"|"+H_Sales_ID+"|"+C_Cust_ID+"|"+C_Batch_ID+"|"+CBloodGrouP_Name+"|"+CBloodGrouP_Qty+"|"+CBloodGrouP_Qty_Unit+"|"+CBloodGrouP_Packet_Qty+"|"+CBloodGrouP_Packet_Unit+"|"+CBloodGrouP_Rate+"|"+C_Packing_Date+"|"+C_Expriy_Date+"|"+C_Sales_Entry_Date+"|"+C_Remarks+"|"+C_UserID+"|"+Stock_ID+"|"+Flag;
        objdb.ByProcedure("Fill_TempSalesDetails", ParameterValue);
        
    }
    protected void dtgSalesDetails_ItemCommand(object source, DataGridCommandEventArgs e)
    {
        if (e.CommandName == "Select")
        {
            Session["SalesDetailsMode"] = "Edit";
            DisplayDetails(e);
            ModalPopupExtender.Show();
        }
        if (e.CommandName == "Delete")
        {
           
            String SR_NO = e.Item.Cells[2].Text.ToString();
            String H_Sales_ID = "0";
            String C_Cust_ID = "0";
            String C_Batch_ID = "";
            String CBloodGrouP_Name = "";
            String CBloodGrouP_Qty = "0.0";
            String CBloodGrouP_Qty_Unit = "";
            String CBloodGrouP_Packet_Qty = "0.0";
            String CBloodGrouP_Packet_Unit = "";
            String CBloodGrouP_Rate = "0.0";
            String C_Packing_Date = "1/1/2009";
            String C_Expriy_Date = "1/1/2009";
            String C_Sales_Entry_Date = "1/1/2009";
            String C_Remarks = "";
            String C_UserID = "";
            String StockID = "0";
            String Flag = "3";
            String BatchID=e.Item.Cells[3].Text.ToString();
            String ParameterValue = SR_NO + "|" + H_Sales_ID + "|" + C_Cust_ID + "|" + C_Batch_ID + "|" + CBloodGrouP_Name + "|" + CBloodGrouP_Qty + "|" + CBloodGrouP_Qty_Unit + "|" + CBloodGrouP_Packet_Qty + "|" + CBloodGrouP_Packet_Unit + "|" + CBloodGrouP_Rate + "|" + C_Packing_Date + "|" + C_Expriy_Date + "|" + C_Sales_Entry_Date + "|" + C_Remarks + "|" + C_UserID + "|"+ StockID+"|" + Flag;
            objdb.ByProcedure("Fill_TempSalesDetails", ParameterValue);
            objBl.Fill_Seach_DetailOrderBy("View_TempSalesChild", dtgSalesDetails, "", "", "");

            int i = 0;
            while (i < itemCounter)
            {
               // String SessionBatches=Session["BatchID" + itemCounter].ToString()
                if (Session["BatchID" + i].ToString() == BatchID)
                {
                    Session["BatchID" + i] = "";
                }
                i++;
            }
        }
    }

    public void DisplayDetails(DataGridCommandEventArgs e)
    {
        Session["SrNo"] = e.Item.Cells[2].Text.ToString();
        String BatchID= e.Item.Cells[3].Text.ToString();
        String BGName = e.Item.Cells[4].Text.ToString();

        ListItem LI = drp_BloodGroup_Name_List.Items.FindByText(BGName);
        int ItemIndex = 0;
        ItemIndex = drp_BloodGroup_Name_List.Items.IndexOf(LI);
        drp_BloodGroup_Name_List.SelectedIndex = ItemIndex;

        drp_BloodGroup_Name_List_SelectedIndexChanged(this, e);
        
        
        ItemIndex = 0;
        ListItem BLI= drp_Batch_ID.Items.FindByText(BatchID);
        ItemIndex= drp_Batch_ID.Items.IndexOf(BLI);
        drp_Batch_ID.SelectedIndex = ItemIndex;

       
        
        //String CBloodGrouP_Name = drp_BloodGroup_Name_List.SelectedItem.Text.ToString();
         txt_BloodGroupQty.Text=e.Item.Cells[5].Text.ToString();
        //drp_BloodGroupQTYUnit.SelectedItem.Text.ToString();
        txt_PacketQty.Text=e.Item.Cells[7].Text.ToString();
        //String CBloodGrouP_Packet_Unit = drp_PacketUnit.SelectedItem.Text.ToString();
        txt_BloodGroupRate.Text = e.Item.Cells[9].Text.ToString();
        txt_BloodPakingDate.Text = e.Item.Cells[10].Text.ToString().Substring(0, e.Item.Cells[10].Text.ToString().LastIndexOf("/") + 5); ;
        txt_BloodExpiryDate.Text = e.Item.Cells[11].Text.ToString().Substring(0, e.Item.Cells[11].Text.ToString().LastIndexOf("/") + 5); ;
        txt_SalesEntryDate.Text = e.Item.Cells[12].Text.ToString().Substring(0, e.Item.Cells[12].Text.ToString().LastIndexOf("/") + 5); ;
    }
    protected void dtgSalesDetails_PageIndexChanged(object source, DataGridPageChangedEventArgs e)
    {

    }
    protected void OnColSortSelected(object source, DataGridSortCommandEventArgs e)
    {

    }
    protected void dtgSalesDetails_ItemDataBound(object sender, DataGridItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.SelectedItem || e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            imgbuttonEdit = (ImageButton)e.Item.Cells[0].FindControl("imgEditButton");
            imgbuttonDelete = (ImageButton)e.Item.Cells[1].FindControl("imgDeleteButton");
            imgbuttonDelete.Attributes["OnClick"] = "JavaScript:return ConfirmDelete('" + e.Item.Cells[4].Text.Replace("'", "\\'").Trim() + "','Sales Entry')";
            imgbuttonEdit.Attributes["OnClick"] = "JavaScript:return ConfirmEdit('" + e.Item.Cells[4].Text.Replace("'", "\\'").Trim() + "','Sales Entry')";

            if (hdnParameterGroupId.Value.ToString().Trim() != e.Item.Cells[2].Text.Replace("&nbsp;", "").ToString().Trim() && itemFound == false)
            {
                itemCounter += 1;
            }
            else
            {
                itemFound = true;

            }
        }
    }
    protected void dtgSalesDetailsEdit_ItemCommand(object source, DataGridCommandEventArgs e)
    {
        if (e.CommandName == "Select")
        {
        }
        if (e.CommandName == "Delete")
        {
            String SrNo = e.Item.Cells[2].Text.ToString();
            String Stock_ID = "0";
            String Batch_ID = "";
            String B_Hos_Lab_BloodBank_ID = "";
            String B_Hos_Lab_BloodBank_Name = "";
            String BloodGroup_Name = "";
            String BloodGroup_Qty = "0.0";
            String BloodGroup_Unit = "";
            String BloodGroup_Packet_Qty = "0.0";
            String BloodGroup_Packet_Unit = "";
            String Packing_Date = "1/1/2009";
            String Expriy_Date = "1/1/2009";
            String Hos_User_ID = "";
            String Stock_Entry_Date = "1/1/2009";
            String Status = "Pending";
            String BloodGroup_Rate = "0.0";
            String @Flag = "4";
            String ParameterValue = "";
            String Rate = e.Item.Cells[11].Text.ToString();
            SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["BPCS"].ToString());
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "select Stock_ID from Sales_Chalid where SrNo=@SrNo";
            cmd.Parameters.Add("@SrNo", SqlDbType.Int);
            cmd.Parameters["@SrNo"].Value = SrNo;

            SqlDataAdapter da = new SqlDataAdapter();
            da.SelectCommand = cmd;
            DataSet ds = new DataSet();
            da.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                Stock_ID = ds.Tables[0].Rows[0].ItemArray[0].ToString();
            }

            ParameterValue = SrNo + "|" + Stock_ID + "|" + Batch_ID + "|" + B_Hos_Lab_BloodBank_ID + "|" + B_Hos_Lab_BloodBank_Name + "|" + BloodGroup_Name + "|" + BloodGroup_Qty + "|" + BloodGroup_Unit + "|" + BloodGroup_Packet_Qty + "|" + BloodGroup_Packet_Unit + "|" + Packing_Date + "|" + Expriy_Date + "|" + Hos_User_ID + "|" + Stock_Entry_Date + "|" + Status + "|" + BloodGroup_Rate + "|" + Flag;
            objdb.ByProcedure("Fill_BloodBank_Stock_Master", ParameterValue);

            String  H_Sales_ID ="";
            String  C_Cust_ID ="";
            String  C_Batch_ID  ="";
		    String  CBloodGroup_Name =""; 
		    String  CBloodGroup_Qty  ="0.0";
		    String  CBloodGroup_Qty_Unit  =""; 
		    String  CBloodGroup_Packet_Qty  ="0.0";
		    String  CBloodGroup_Packet_Unit  ="";
		    String  C_Packing_Date ="1/1/2009";
		    String  C_Expriy_Date ="1/1/2009";
		    String  C_Sales_Entry_Date="1/1/2009";
		    String  C_Remarks  ="";
		    String  C_UserID  ="";
		    Flag  ="2";

            String SR_NO = e.Item.Cells[2].Text.ToString();
            if (Rate != "&nbsp;" || Rate=="")
            Session["SalesTotal"] = Convert.ToInt16(Session["SalesTotal"].ToString()) - Convert.ToInt16(Rate);
            String SalesTotal = Session["SalesTotal"].ToString();

           String CBloodGroupRate = "0.0";
            ParameterValue=SR_NO+"|"+H_Sales_ID+"|"+C_Cust_ID+"|"+C_Batch_ID+"|"+CBloodGroup_Name+"|"+CBloodGroup_Qty+"|"+CBloodGroup_Qty_Unit+"|"+CBloodGroup_Packet_Qty+"|"+CBloodGroup_Packet_Unit+"|"+CBloodGroupRate+"|"+C_Packing_Date+"|"+C_Expriy_Date+"|"+C_Sales_Entry_Date+"|"+C_Remarks+"|"+C_UserID+"|"+Stock_ID+"|"+Flag;
            objdb.ByProcedure("Fill_Sales_Chalid", ParameterValue);
            objBl.Fill_Seach_DetailOrderBy("View_SalesChalid", dtgSalesDetailsEdit, "", "", "SrNo asc");

         //   if(Rate!="&nbsp;" || Rate!="")
         //   Session["SalesTotal"] = Convert.ToInt16(Session["SalesTotal"].ToString()) - Convert.ToInt16(Rate);
         //SalesTotal = Session["SalesTotal"].ToString();
           txt_TotalInvoiceAmount.Text = Session["SalesTotal"].ToString();

        }
    }
    public void FillPopUp(DataGridCommandEventArgs e)
    {
        Session["SrNo"] = e.Item.Cells[2].Text.ToString();
        String BatchID = e.Item.Cells[5].Text.ToString();
        String BGName = e.Item.Cells[6].Text.ToString();

        ListItem LI = drp_BloodGroup_Name_List.Items.FindByText(BGName);
        int ItemIndex = 0;
        ItemIndex = drp_BloodGroup_Name_List.Items.IndexOf(LI);
        drp_BloodGroup_Name_List.SelectedIndex = ItemIndex;

        drp_BloodGroup_Name_List_SelectedIndexChanged(this, e);


        ItemIndex = 0;
        ListItem BLI = drp_Batch_ID.Items.FindByText(BatchID);
        ItemIndex = drp_Batch_ID.Items.IndexOf(BLI);
        drp_Batch_ID.SelectedIndex = ItemIndex;



        //String CBloodGrouP_Name = drp_BloodGroup_Name_List.SelectedItem.Text.ToString();
        //txt_BloodGroupQty.Text = e.Item.Cells[5].Text.ToString();
        ////drp_BloodGroupQTYUnit.SelectedItem.Text.ToString();
        //txt_PacketQty.Text = e.Item.Cells[7].Text.ToString();
        ////String CBloodGrouP_Packet_Unit = drp_PacketUnit.SelectedItem.Text.ToString();
        //txt_BloodGroupRate.Text = e.Item.Cells[9].Text.ToString();
        //txt_BloodPakingDate.Text = e.Item.Cells[10].Text.ToString().Substring(0, e.Item.Cells[10].Text.ToString().LastIndexOf("/") + 5); ;
        //txt_BloodExpiryDate.Text = e.Item.Cells[11].Text.ToString().Substring(0, e.Item.Cells[11].Text.ToString().LastIndexOf("/") + 5); ;
        //txt_SalesEntryDate.Text = e.Item.Cells[12].Text.ToString().Substring(0, e.Item.Cells[12].Text.ToString().LastIndexOf("/") + 5); ;

    }
    protected void dtgPurchaseDetailsEdit_ItemDataBound(object sender, DataGridItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.SelectedItem || e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            imgbuttonEdit = (ImageButton)e.Item.Cells[0].FindControl("imgEditButton");
            imgbuttonDelete = (ImageButton)e.Item.Cells[1].FindControl("imgDeleteButton");
            imgbuttonDelete.Attributes["OnClick"] = "JavaScript:return ConfirmDelete('" + e.Item.Cells[4].Text.Replace("'", "\\'").Trim() + "','Sales Entry')";
            imgbuttonEdit.Attributes["OnClick"] = "JavaScript:return ConfirmEdit('You cant edit this record','Sales Entry')";

            if (hdnParameterGroupId.Value.ToString().Trim() != e.Item.Cells[2].Text.Replace("&nbsp;", "").ToString().Trim() && itemFound == false)
            {
                itemCounter += 1;
            }
            else
            {
                itemFound = true;

            }
        }
    }
    protected void dtgPurchaseDetailsEdit_PageIndexChanged(object source, DataGridPageChangedEventArgs e)
    {

    }
    protected void LinkButton1_Click(object sender, EventArgs e)
    {
        if (Session["MasterMode"].ToString() == "Edit")
        {
            Session["SalesDetailsMode"] = "EditAndAdd";
        }
        ModalPopupExtender.Show();
    }
    protected void CancelButton_Click(object sender, EventArgs e)
    {
        ClearPopUp();
        ModalPopupExtender.Hide();
    }
    protected void btnaddnew_Click(object sender, EventArgs e)
    {
       
        dtgSalesDetails.Visible =  true;
        dtgSalesDetailsEdit.Visible = false;

        ModeType = 1;
        Enable_disable_View(1);
        txt_TotalInvoiceAmount.Text = "0";
        objBl.Fill_Seach_DetailOrderBy("View_TempSalesChild", dtgSalesDetails, "", "", "SrNo asc");
        
    }
    protected void dtgPurchaseMaster_Init(object sender, EventArgs e)
    {

    }
    protected void dtgPurchaseMaster_ItemCommand(object source, DataGridCommandEventArgs e)
    {

    }
    protected void dtgPurchaseMaster_ItemDataBound(object sender, DataGridItemEventArgs e)
    {

    }
    protected void dtgPurchaseMaster_PageIndexChanged(object source, DataGridPageChangedEventArgs e)
    {

    }
    protected void dtgPurchaseMaster_SelectedIndexChanged(object sender, EventArgs e)
    {

    }
    protected void dtgPurchaseMaster_SortCommand(object source, DataGridSortCommandEventArgs e)
    {

    }
    protected void drp_BloodGroup_Name_List_SelectedIndexChanged(object sender, EventArgs e)
    {
        //objBl.Fill_Seach_ListValues("View_BloodGroupMaster", drp_BloodGroup_Name_List, "Blood_ID,Blood_Name", " ", "-", "Blood_Name", "-Select-");
        //objBl.Fill_Seach_ListValues("View_BloodBankStockMaster", drp_Batch_ID, "Batch_ID,Stock_ID", "BloodGroup_Name", "", "stock_ID asc", "-Select-");
        //drp_Batch_ID.Items.Add(new ListItem("Select", "0"));
        //objBl.Fill_Seach_ListValues("View_BloodBankStockMaster", drp_Batch_ID, "Stock_ID,Batch_ID", "BloodGroup_Name", drp_BloodGroup_Name_List.SelectedItem.Text.ToString(), "Stock_ID ASC", "-Select-");
        objBl.Fill_Seach_ListValues("View_BloodBankStockMaster", drp_Batch_ID, "Stock_ID,Batch_ID", "BloodGroup_Name", "Status",drp_BloodGroup_Name_List.SelectedItem.Text.ToString(), "Pending", "Stock_ID ASC", "-Select-");
        try
        {
            int ItemIndex = 0;
            for (int i = 0; i < itemCounter; i++)
            {
                ListItem LI = drp_Batch_ID.Items.FindByText(Session["BatchID" + i].ToString());
                ItemIndex = drp_Batch_ID.Items.IndexOf(LI);
                if (ItemIndex != -1)
                    drp_Batch_ID.Items.RemoveAt(ItemIndex);
                ItemIndex = 0;
            }
        }
        catch 
        {
        }
        //objBl.Fill_Seach_ListValues("View_BloodBankStockMaster", drp_Batch_ID, "Stock_ID,Batch_ID", "BloodGroup_Name",drp_BloodGroup_Name_List.SelectedItem.Text,"", "Select");
    }
    protected void drp_Batch_ID_SelectedIndexChanged(object sender, EventArgs e)
    {
        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["BPCS"].ToString());
        SqlCommand cmd = new SqlCommand();
        cmd.Parameters.Add("@BatchID", SqlDbType.NChar);
        cmd.Parameters["@BatchID"].Value = drp_Batch_ID.SelectedItem.Text.ToString();
        cmd.Connection = con;
        cmd.CommandText = "select * from BloodBank_Stock_Master where Batch_ID=@BatchID";
        SqlDataAdapter da = new SqlDataAdapter();
        da.SelectCommand = cmd;
        DataSet ds = new DataSet();
        da.Fill(ds);
        if (ds.Tables[0].Rows.Count > 0)
        {
            txt_BloodGroupQty.Text = ds.Tables[0].Rows[0].ItemArray[6].ToString();
            txt_BloodGroupRate.Text = ds.Tables[0].Rows[0].ItemArray[15].ToString();
            txt_PacketQty.Text = ds.Tables[0].Rows[0].ItemArray[8].ToString();
            txt_BloodPakingDate.Text = ds.Tables[0].Rows[0].ItemArray[10].ToString().Substring(0, ds.Tables[0].Rows[0].ItemArray[10].ToString().LastIndexOf("/") + 5); ;
            txt_BloodExpiryDate.Text = ds.Tables[0].Rows[0].ItemArray[11].ToString().Substring(0, ds.Tables[0].Rows[0].ItemArray[11].ToString().LastIndexOf("/") + 5);


        }
    }

    protected void dtgSalesMaster_ItemCommand(object source, DataGridCommandEventArgs e)
    {
        if (e.CommandName == "Select")
        {
            itemCounter = 0;
            dtgSalesDetailsEdit.Visible = true;
            dtgSalesDetails.Visible = false;
            Session["MasterMode"] = "Edit";
            Session["H_Sales_ID"] = e.Item.Cells[3].Text.ToString();
            Session["C_Cust_ID"] = e.Item.Cells[5].Text.ToString();
            Session["Sales_ID"] = e.Item.Cells[2].Text.ToString();
            Session["SalesTotal"] = e.Item.Cells[10].Text.ToString();
            String SalesTotal = Session["SalesTotal"].ToString();
            mltView.SetActiveView(vwDetail);
            FetchChildDetails(e);
            objBl.Fill_Seach_DetailOrderBy("View_SalesChalid", dtgSalesDetailsEdit, "", "", "SrNo asc");
        }

        if (e.CommandName == "Delete")
        {

            String SrNo = e.Item.Cells[2].Text.ToString();
            String Stock_ID = "0";
            String Batch_ID = "";
            String B_Hos_Lab_BloodBank_ID = "";
            String B_Hos_Lab_BloodBank_Name = "";
            String BloodGroup_Name = "";
            String BloodGroup_Qty = "0.0";
            String BloodGroup_Unit = "";
            String BloodGroup_Packet_Qty = "0.0";
            String BloodGroup_Packet_Unit = "";
            String Packing_Date = "1/1/2009";
            String Expriy_Date = "1/1/2009";
            String Hos_User_ID = "";
            String Stock_Entry_Date = "1/1/2009";
            String Status = "Pending";
            String BloodGroup_Rate = "0.0";
            String Flag = "4";
            String ParameterValue = "";
            String Rate = e.Item.Cells[11].Text.ToString();
           
          
            Session["H_Sales_ID"] = e.Item.Cells[3].Text.ToString();
            Session["C_Cust_ID"] = e.Item.Cells[5].Text.ToString();

            SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["BPCS"].ToString());
            SqlCommand cmd = new SqlCommand();
            cmd.Parameters.Add("@H_Sales_ID", SqlDbType.NChar);
            cmd.Parameters["@H_Sales_ID"].Value = Session["H_Sales_ID"].ToString();
            cmd.Parameters.Add("@C_Cust_ID", SqlDbType.NChar);
            cmd.Parameters["@C_Cust_ID"].Value = Session["C_Cust_ID"].ToString();
            cmd.Connection = con;
            cmd.CommandText = "select * from Sales_Chalid where H_Sales_ID=@H_Sales_ID and C_Cust_ID=@C_Cust_ID";
            SqlDataAdapter da = new SqlDataAdapter();
            da.SelectCommand = cmd;
            DataSet ds = new DataSet();
            da.Fill(ds);
            String[] StockIDs = new String[1000];
            int i = 0;
            if (ds.Tables[0].Rows.Count > 0)
            {
                for (i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    StockIDs[i] = ds.Tables[0].Rows[i].ItemArray[15].ToString();
                }
            }

            for (int j = 0; j < i; j++)
            {
                ParameterValue = SrNo + "|" + StockIDs[j].ToString() + "|" + Batch_ID + "|" + B_Hos_Lab_BloodBank_ID + "|" + B_Hos_Lab_BloodBank_Name + "|" + BloodGroup_Name + "|" + BloodGroup_Qty + "|" + BloodGroup_Unit + "|" + BloodGroup_Packet_Qty + "|" + BloodGroup_Packet_Unit + "|" + Packing_Date + "|" + Expriy_Date + "|" + Hos_User_ID + "|" + Stock_Entry_Date + "|" + Status + "|" + BloodGroup_Rate + "|" + Flag;
                objdb.ByProcedure("Fill_BloodBank_Stock_Master", ParameterValue);
            }

            String SalesID = e.Item.Cells[2].Text.ToString();
            String H_Sales_ID = txt_SalesInvoiceNo.Text;
            String Customer_ID = drp_CustomerName.SelectedValue.ToString();
            String Customer_Name = drp_CustomerName.SelectedItem.Text.ToString();
            String C_Hos_Lab_BloodBank_ID = "2";
            String C_Hos_Lab_BloodBank_Name = "BBName";
            String Sales_Date = "1/1/2009";
            String Total_SalesPrice = "0.0";
            String Remarks = "";
            String Sales_EntryDate = "1/1/2009";
             Flag = "2";
            String Reason = txt_Reason.Text.ToString();

             ParameterValue = SalesID.ToString() + "|" + H_Sales_ID + "|" + Customer_ID + "|" + Customer_Name + "|" + C_Hos_Lab_BloodBank_ID + "|" + C_Hos_Lab_BloodBank_Name + "|" + Sales_Date + "|" + Session["SalesTotal"].ToString() + "|" + Remarks + "|" + Sales_EntryDate + "|" + Reason + "|" + Flag;
            objdb.ByProcedure("Fill_SalesInvoice_Master", ParameterValue);
            objBl.Fill_Seach_DetailOrderBy("View_SalesInvoiceMaster", dtgSalesMaster, "", "", "Sales_ID asc");
        }
    }

    public void FetchChildDetails(DataGridCommandEventArgs e)
    {
        Session["SalesTotal"] = e.Item.Cells[10].Text.ToString();
        String SalesTotal = Session["SalesTotal"].ToString();
        txt_TotalInvoiceAmount.Text = e.Item.Cells[10].Text.ToString();
        String H_Sales_ID = e.Item.Cells[3].Text.ToString();
        String C_Cust_ID = e.Item.Cells[5].Text.ToString();
        String CustomerName = e.Item.Cells[6].Text.ToString();
        String SalesDate = e.Item.Cells[9].Text.ToString().Substring(0,e.Item.Cells[9].Text.ToString().LastIndexOf("/")+5);
        txt_SalesInvoiceNo.Text = H_Sales_ID;
        txt_salesInvoiceDate.Text = SalesDate;

        ListItem LI= drp_CustomerName.Items.FindByText(CustomerName);
        int ItemIndex = 0;
        ItemIndex = drp_CustomerName.Items.IndexOf(LI);
        drp_CustomerName.SelectedIndex = ItemIndex;


        objBl.Fill_Seach_DetailOrderBy("View_SalesChalid", dtgSalesDetailsEdit, "H_Sales_ID", "C_Cust_ID", H_Sales_ID, C_Cust_ID, "SrNo asc");
    }
    protected void dtgSalesMaster_Init(object sender, EventArgs e)
    {

    }
    protected void dtgSalesMaster_ItemDataBound(object sender, DataGridItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.SelectedItem || e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            imgbuttonEdit = (ImageButton)e.Item.Cells[0].FindControl("imgEditButton");
            imgbuttonDelete = (ImageButton)e.Item.Cells[1].FindControl("imgDeleteButton");
            imgbuttonDelete.Attributes["OnClick"] = "JavaScript:return ConfirmDelete('" + e.Item.Cells[6].Text.Replace("'", "\\'").Trim() + "','Entry')";
            imgbuttonEdit.Attributes["OnClick"] = "JavaScript:return ConfirmEdit('" + e.Item.Cells[6].Text.Replace("'", "\\'").Trim() + "','Entry')";

            if (hdnParameterGroupId.Value.ToString().Trim() != e.Item.Cells[2].Text.Replace("&nbsp;", "").ToString().Trim() && itemFound == false)
            {
                itemCounter += 1;
            }
            else
            {
                itemFound = true;

            }
        }
    }
    protected void dtgSalesMaster_PageIndexChanged(object source, DataGridPageChangedEventArgs e)
    {

    }
    protected void dtgSalesMaster_SelectedIndexChanged(object sender, EventArgs e)
    {

    }
    protected void rbtnListSupplier_Donor_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (rb_Cust_Patients.SelectedIndex == 1)
        {
            drp_CustomerName.SelectedIndex = 0;

            btn_L_AddPatientDetails.Enabled = true;
            //BindPatinet();

        }
        else
        {
            drp_CustomerName.SelectedIndex = 0;
            btn_L_AddPatientDetails.Enabled = false;
            //BindCustomers();


        }
    }
    protected void btn_L_AddPatientDetails_Click(object sender, EventArgs e)
    {
        hdnPModeType.Value = "1";
        lblStatus.Text = "Add Mode"; 
        ModalPopupExtender1.Show();
    }
    protected void btn_P_Cancel_Click(object sender, EventArgs e)
    {
        //ClearPopUp();
        ModalPopupExtender1.Hide();
    }
    protected void PatientClear()
    {
        txt_PatientName.Text = "";
        txt_PatientAddress.Text = "";
        txt_PatientMobNo.Text = "";
        rb_PatientSex.SelectedIndex = -1;
        txt_PatientAge.Text = "";
        txt_PatientHB.Text = "";
        txt_PatientWardNo.Text = "";
        txt_PatientBedNo.Text = "";
        txt_PatientDoctorsName.Text = "";
        txt_PatientIndoorRegNo.Text = "";
        txt_PatientDiagonosis.Text = "";
        txt_PatientRemark.Text = "";
       

    }
    protected void btn_PatientSave_Click(object sender, EventArgs e)
    {

        if (hdnPModeType .Value == "2")
        {
            try
            {
                String ParameterValue = "" + "|" + txt_PatientName.Text + "|" + "" + "|" + "" + "|" + txt_PatientAddress.Text + "|" + txt_PatientMobNo.Text + "|" + rb_PatientSex.SelectedItem.Text + "|" + txt_PatientAge.Text + "|" + txt_PatientHB.Text + "|" + txt_PatientWardNo.Text + "|" + txt_PatientBedNo.Text + "|" + txt_PatientIndoorRegNo.Text + "|" + txt_PatientDoctorsName.Text + "|" + txt_PatientDiagonosis.Text + "|" + "" + "|" + txt_PatientRemark.Text + "|" + "" + "|" + "1";
                objdb.ByProcedure("Fill_TempSalesDetails", ParameterValue);
                txt_MasterPatientName.Text = txt_PatientName.Text;

                lbPatientMsg.Text = "Patient Has Updated Succussefully";
                lbPatientMsg.ForeColor = System.Drawing.Color.Blue;
                PatientClear();
                hdnModeType.Value = "1";
                lblStatus.Text = "Add Mode"; 
            }
            catch
            {
                lbPatientMsg.Text = "Patient Not Updated!Try Again";
                lbPatientMsg.ForeColor = System.Drawing.Color.Red;
            }
            ModalPopupExtender.Hide();
        

        }
        else if ( hdnPModeType .Value == "1")
        {


            try
            {
              
                objdb.ByProcedure("Fill_Customer_Master", "" + "|" + txt_PatientName.Text + "|" + HospitalID + "|" + Hospital_Name + "|" + txt_PatientAddress.Text + "|" + txt_PatientMobNo.Text + "|" + rb_PatientSex.SelectedItem.Text + "|" + txt_PatientAge.Text + "|" + txt_PatientHB.Text + "|" + txt_PatientWardNo.Text + "|" + txt_PatientBedNo.Text + "|" + txt_PatientIndoorRegNo.Text + "|" + txt_PatientDoctorsName.Text + "|" + txt_PatientDiagonosis.Text + "|" + "Patient" + "|" + txt_PatientRemark.Text + "|" + LoginUserName + "|" + "0");
                //String TempPatientID = "";
                //TempPatientID = objdb.BySingleValue("SELECT  Cast( Max(Customer_ID)AS VARCHAR ) FROM Customer_Master where Hospital_ID='" + HospitalID + "' and  Customer_ID='"+LoginUserName +"'");
                //PatientID = Convert.ToString(int.Parse(TempPatientID))+1;
                //txt_MasterPatientName.Text = txt_PatientName.Text;
                lbPatientMsg.Text = "Patient Has Saved Succussefully";
                lbPatientMsg.ForeColor = System.Drawing.Color.Blue;
                PatientClear();
                hdnModeType.Value = "1";
                lblStatus.Text = "Add Mode"; 
            }
            catch
            {
                lbPatientMsg.Text = "Patient Not Saved!Try Again";
                lbPatientMsg.ForeColor = System.Drawing.Color.Red ;

            }
            PatientClear();
            hdnModeType.Value = "1";
            lblStatus.Text = "Add Mode";

                ModalPopupExtender.Hide();

            
        }
    }
    protected void btn_PatientUpdate_Click(object sender, EventArgs e)
    {
        try
        {
            int k = 0;
            DataSet ds = objdb.ByText("SELECT   Customer_Master.Customer_ID, Customer_Master.Customer_Name, Customer_Master.Customer_Address,Customer_Master.Customer_Mobile, Customer_Master.Sex, Customer_Master.Age,  Customer_Master.Hemglobin, Customer_Master.WardNo, Customer_Master.BedNo, Customer_Master.IndoorReg_No,   Customer_Master.Doctors_Name, Customer_Master.Diagnosis, Customer_Master.Remarks FROM   Customer_Master INNER JOIN   SalesInvoice_Master ON Customer_Master.Customer_ID = SalesInvoice_Master.Customer_ID where  SalesInvoice_Master.Sales_ID='" + Session["H_Sales_ID"].ToString() + "'");
            for (k = 0; k < ds.Tables[0].Rows.Count; k++)
            {
                hdnPatientId1.Value = ds.Tables[0].Rows[0][0].ToString();
                txt_PatientName.Text = ds.Tables[0].Rows[0][1].ToString();
                txt_PatientAddress.Text = ds.Tables[0].Rows[0][2].ToString();
                txt_PatientMobNo.Text = ds.Tables[0].Rows[0][3].ToString();
                String PatientSex = ds.Tables[0].Rows[0][4].ToString();
                if (PatientSex == "Male")
                {
                    rb_PatientSex.SelectedIndex = 0;
                }
                else if (PatientSex == "Female")
                {
                    rb_PatientSex.SelectedIndex = 1;
                }

                txt_PatientAge.Text = ds.Tables[0].Rows[0][5].ToString();
                txt_PatientHB.Text = ds.Tables[0].Rows[0][6].ToString();
                txt_PatientWardNo.Text = ds.Tables[0].Rows[0][7].ToString();
                txt_PatientBedNo.Text = ds.Tables[0].Rows[0][8].ToString();
                txt_PatientIndoorRegNo.Text = ds.Tables[0].Rows[0][9].ToString();
                txt_PatientDoctorsName.Text = ds.Tables[0].Rows[0][10].ToString();
                txt_PatientDiagonosis.Text = ds.Tables[0].Rows[0][11].ToString();
                txt_PatientRemark.Text = ds.Tables[0].Rows[0][12].ToString();

            }
            hdnModeType.Value = "2";
            lblStatus.Text = "Update Mode";
        }
        catch
        { }
    }
    protected void drp_CustomerName_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (rb_Cust_Patients.SelectedIndex == 1)
        {
            BindPatinet();
        }
        else
        {
            BindCustomers();

        }

    }
}
