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
using System.Data.SqlClient;

public partial class frmPatientInfo : System.Web.UI.Page
{
    ImageButton imgbuttonEdit = new ImageButton();
    ImageButton imgbuttonDelete = new ImageButton();
    public static int PatientSessionItemCounter;
    public static int ItemCounter;
    Boolean itemFound;
    Database objdb;
    MainClass objBl = new MainClass();
    public static int ModeType;
    String Supplier_ID = "17";
    String Supplier_Name = "pp";
    String C_Hos_Lab_BloodBank_ID = "2";
    String C_Hos_Lab_BloodBank_Name = "BBName";
    String HospitalInitial = "RH";
    String UserName = "chetan";
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            objdb = Manager.CreateDatabase(ConfigurationManager.ConnectionStrings["BPCS"].ToString());
            C_Hos_Lab_BloodBank_ID = Session["Hospital_ID"].ToString();
            C_Hos_Lab_BloodBank_Name = Session["Hospital_Name"].ToString();
            if (!IsPostBack)
            {
                Session["PatientMode"] = "Save";
                Session["PatientSalesDetailsMode"] = "Save";
                Session["PatientMasterMode"] = "Save";
                Session["SrNo"] = "0";
                Session["PatientSalesTotal"] = "0";
                EnableDisableFinalSave();
                objBl.Fill_Seach_DetailOrderBy("View_OnlyPatientFromSalesInvoice_Master", dtgSalesMaster, "C_Hos_Lab_BloodBank_ID", C_Hos_Lab_BloodBank_ID, "Sales_ID asc");
                BindBGType();
                OkButton.Attributes["OnClick"] = "JavaScript:return PatientValidationOnOk();";
                btnSavePatientDetails.Attributes["OnClick"] = "JavaScript:return PatientInformationValidationOnSave();";
                btnsave.Attributes["OnClick"] = "JavaScript:return PatientValidationOnSave();";

            }
        }
        catch (Exception Ex)
        {
        }
    }
    public void EnableDisableFinalSave()
    {
        try
        {
            if ((dtgSalesDetails.Items.Count > 0 && btn_PatientUpdate.Enabled) || Session["PatientMasterMode"].ToString() == "Edit")
            {
                btnsave.Enabled = true;
                btnsave.ToolTip = "Please Click to save the record";
            }
            else
            {
                btnsave.Enabled = false;
                btnsave.ToolTip = "Please Add Some Entries By Clicking 'Add Details' Link To Save This Transcation";
            }
        }
        catch (Exception Ex)
        {
        }

    }
    public void BindBGType()
    {
        try
        {
            objBl.Fill_Seach_ListValues("View_HospWiseAvailabeStock", drp_BloodGroup_Type, "BGTypeID,BGTypeName", "B_Hos_Lab_BloodBank_ID", C_Hos_Lab_BloodBank_ID, "BGTypeID", "-Select-");
        }
        catch (Exception Ex)
        {
        }

    }
    protected void btn_L_AddPatientDetails_Click(object sender, EventArgs e)
    {
        try
        {
            mltView.SetActiveView(vwvPatientDetails);
            Session["PatientMode"] = "Save";
        }
        catch (Exception Ex)
        {
        }
    }
    protected void btnBackToHeader_Click(object sender, EventArgs e)
    {
        mltView.ActiveViewIndex = 0;
    }
   
    protected void PatientClear()
    {
        txt_PatientName.Text = "";
        txt_PatientAddress.Text = "";
        txt_PatientMobNo.Text = "";
        drp_Sex.SelectedIndex = -1;
        txt_PatientAge.Text = "";
        txt_PatientHB.Text = "";
        txt_PatientWardNo.Text = "";
        txt_PatientBedNo.Text = "";
        txt_PatientDoctorsName.Text = "";
        txt_PatientIndoorRegNo.Text = "";
        txt_PatientDiagonosis.Text = "";
        txt_PatientRemark.Text = "";


    }
    public String GenerateHospitalSalesID()
    {
        try
        {
            SqlDataAdapter da = new SqlDataAdapter();
            SqlCommand cmd = new SqlCommand();
            String Customer_Type = "";

            Customer_Type = "Patient";
            cmd.CommandText = "select Max(Sales_ID) from SalesInvoice_Master where C_Hos_Lab_BloodBank_ID=" + C_Hos_Lab_BloodBank_ID + " and Customer_Type='" + Customer_Type + "'";
            cmd.Connection = new SqlConnection(ConfigurationManager.ConnectionStrings["BPCS"].ToString());
            da.SelectCommand = cmd;
            DataSet ds = new DataSet();
            da.Fill(ds);
            int Count = 0;
            if (ds.Tables[0].Rows.Count > 0)
            {
                String CountID = ds.Tables[0].Rows[0].ItemArray[0].ToString();
                if (CountID != "")
                    Count = int.Parse(CountID);
                Count++;
            }


            String PurchaseID = C_Hos_Lab_BloodBank_ID + "/SUPP-" + HospitalInitial + "/" + Count;
            return PurchaseID;
        }
        catch (Exception Ex)
        {
            return "";
        }
    }
    
    public void UpdateStockMaster()
    {
        try
        {
            int MaxCount = 0;
            SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["BPCS"].ToString());
            String Customer_Type = "Patient";



            SqlDataAdapter da = new SqlDataAdapter(("select max(Sales_ID) from SalesInvoice_Master where Customer_Type='" + Customer_Type + "'"), con);
            DataSet ds = new DataSet();
            da.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                MaxCount = Convert.ToInt16(ds.Tables[0].Rows[0].ItemArray[0].ToString());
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
            cmd.Parameters["@C_Cust_ID"].Value = Convert.ToInt16(Customer_ID);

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
            String SalesChargeType = "";

            String BloodGroup_Rate = "0.0";
            String @Flag = "4";
            String ParameterValue = "";
            String BGTypeID = "";
            String BGType = "";
            String SegmentNo = "";
            String PurchaseChargType = "";
            if (chkApplyCharges.Checked)
                SalesChargeType = "Payable";
            else
                SalesChargeType = "Free";


            if (ds2.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < ds2.Tables[0].Rows.Count; i++)
                {
                    Stock_ID = ds2.Tables[0].Rows[i].ItemArray[18].ToString();
                    ParameterValue = SrNo + "|" + Stock_ID + "|" + Batch_ID + "|" + B_Hos_Lab_BloodBank_ID + "|" + B_Hos_Lab_BloodBank_Name + "|" + BloodGroup_Name + "|" + BloodGroup_Qty + "|" + BloodGroup_Unit + "|" + BloodGroup_Packet_Qty + "|" + BloodGroup_Packet_Unit + "|" + Packing_Date + "|" + Expriy_Date + "|" + Hos_User_ID + "|" + Stock_Entry_Date + "|" + Status + "|" + BloodGroup_Rate + "|" + BGTypeID + "|" + BGType + "|" + SegmentNo + "|" + PurchaseChargType + "|" + SalesChargeType + "|" + Flag;
                    objdb.ByProcedure("Fill_BloodBank_Stock_Master", ParameterValue);

                }
            }
        }
        catch (Exception Ex)
        {
        }
    }
   
   

    public void ClearPopUp()
    {
        txt_SegmentNo.Text = "";
        txt_BloodExpiryDate.Text = "";
        txt_BloodPakingDate.Text = "";
        txt_SalesEntryDate.Text = "";
        txt_BloodGroupRate.Text = "";
        txt_BloodGroupQty.Text = "";
        txt_PacketQty.Text = "";

        drp_BloodGroup_Type.SelectedIndex = 0;
        drp_BloodGroup_Name_List.Items.Clear();
        drp_BloodGroup_Name_List.Items.Add(new ListItem("-Select-", "-Select-"));
        drp_BloodGroup_Name_List.SelectedIndex = 0;
        drp_Batch_ID.Items.Clear();
        drp_Batch_ID.Items.Add(new ListItem("-Select-", "-Select-"));
        drp_Batch_ID.SelectedIndex = 0;


    }

    protected void CancelButton_Click(object sender, EventArgs e)
    {

    }
    protected void btnaddnew_Click(object sender, EventArgs e)
    {
       
    }
    protected void btn_PatientUpdate_Click(object sender, EventArgs e)
    {
        try
        {
            mltView.SetActiveView(vwvPatientDetails);
            Session["PatientMode"] = "Edit";
            SqlDataAdapter da = new SqlDataAdapter();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "select * from Customer_Master where Customer_ID='" + Session["PatientIDToEdit"].ToString() + "'";
            cmd.Connection = new SqlConnection(ConfigurationManager.ConnectionStrings["BPCS"].ToString());
            da.SelectCommand = cmd;
            DataSet ds = new DataSet();
            da.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                txt_PatientName.Text = ds.Tables[0].Rows[0].ItemArray[3].ToString();
                txt_PatientAddress.Text = ds.Tables[0].Rows[0].ItemArray[4].ToString();
                txt_PatientMobNo.Text = ds.Tables[0].Rows[0].ItemArray[5].ToString();
                String Sex = ds.Tables[0].Rows[0].ItemArray[6].ToString();
                drp_Sex.SelectedIndex = drp_Sex.Items.IndexOf(drp_Sex.Items.FindByText(Sex));
                txt_PatientAge.Text = ds.Tables[0].Rows[0].ItemArray[7].ToString();
                txt_PatientHB.Text = ds.Tables[0].Rows[0].ItemArray[8].ToString();
                txt_PatientWardNo.Text = ds.Tables[0].Rows[0].ItemArray[9].ToString();
                txt_PatientBedNo.Text = ds.Tables[0].Rows[0].ItemArray[10].ToString();
                txt_PatientIndoorRegNo.Text = ds.Tables[0].Rows[0].ItemArray[11].ToString();
                txt_PatientDoctorsName.Text = ds.Tables[0].Rows[0].ItemArray[12].ToString();
                txt_PatientDiagonosis.Text = ds.Tables[0].Rows[0].ItemArray[13].ToString();
                txt_PatientRemark.Text = ds.Tables[0].Rows[0].ItemArray[15].ToString();

            }
        }
        catch (Exception Ex)
        {
        }

    }
    protected void LinkButton1_Click(object sender, EventArgs e)
    {
        ModalPopupExtender.Show();
    }
    protected void chkApplyCharges_CheckedChanged(object sender, EventArgs e)
    {

    }
    protected void drp_BloodGroup_Type_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            //objBl.Fill_Seach_ListValues("View_BloodBankStockMaster", drp_BloodGroup_Name_List, "BloodGroup_Name,BloodGroup_Name", "BGTypeName", "Status", drp_BloodGroup_Type.SelectedItem.Text.ToString(), "Pending", "Stock_ID ASC", "-Select-");
            DataSet ds = new DataSet();
            ds = objdb.ByCursor("GetDistinctBloodGroups", drp_BloodGroup_Type.SelectedValue.ToString());
            drp_BloodGroup_Name_List.DataSource = ds.Tables[0];
            drp_BloodGroup_Name_List.Items.Clear();
            drp_BloodGroup_Name_List.Items.Add(new ListItem("-Select-", "-Select-"));
            drp_BloodGroup_Name_List.DataBind();
        }
        catch (Exception Ex)
        {
        }
    }
    protected void drp_BloodGroup_Name_List_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (Session["PatientMasterMode"].ToString() == "Save")
            {
                if (Session["PatientSalesDetailsMode"].ToString() == "Edit")
                {
                    int i = 0;
                    while (i < PatientSessionItemCounter)
                    {
                        // String SessionBatches=Session["BatchID" + PatientSessionItemCounter].ToString()
                        if (Session["PatientBatchID" + i].ToString() == Session["BatchID"].ToString())
                        {
                            
                            Session["PatientBatchID" + i] = "";
                        }
                        i++;
                    }
                }
            }
        }
        catch (Exception Ex)
        {
        }
            try
            {
            objBl.Fill_Seach_ListValuesTwoParam("View_AvailableStock", drp_Batch_ID, "Stock_ID,Batch_ID", "BloodGroup_Name", "BGTypeName", "'" + drp_BloodGroup_Name_List.SelectedItem.Text.ToString() + "'", "'" + drp_BloodGroup_Type.SelectedItem.Text.ToString() + "'", "Stock_ID DESC", "-Select-");
            
                int ItemIndex = 0;
                for (int i = 0; i < PatientSessionItemCounter; i++)
                {
                    ListItem LI = drp_Batch_ID.Items.FindByText(Session["PatientBatchID" + i].ToString());
                    ItemIndex = drp_Batch_ID.Items.IndexOf(LI);
                    if (ItemIndex != -1)
                        drp_Batch_ID.Items.RemoveAt(ItemIndex);
                    ItemIndex = 0;
                }
            }
            catch
            {
            }
        
    }
    protected void drp_Batch_ID_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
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
                txt_SegmentNo.Text = ds.Tables[0].Rows[0].ItemArray[3].ToString();
                txt_BloodGroupQty.Text = ds.Tables[0].Rows[0].ItemArray[9].ToString();
                txt_BloodGroupRate.Text = ds.Tables[0].Rows[0].ItemArray[18].ToString();
                txt_PacketQty.Text = ds.Tables[0].Rows[0].ItemArray[11].ToString();
                String Packeddate = ds.Tables[0].Rows[0].ItemArray[13].ToString();
                txt_BloodPakingDate.Text = ds.Tables[0].Rows[0].ItemArray[13].ToString().Substring(0, ds.Tables[0].Rows[0].ItemArray[13].ToString().LastIndexOf("/") + 5); ;
                txt_BloodExpiryDate.Text = ds.Tables[0].Rows[0].ItemArray[14].ToString().Substring(0, ds.Tables[0].Rows[0].ItemArray[14].ToString().LastIndexOf("/") + 5);


            }
        }
        catch (Exception Ex)
        {
        }
    }

    public void FetchChildDetails(DataGridCommandEventArgs e)
    {
        try
        {
            Session["SalesTotal"] = e.Item.Cells[9].Text.ToString();
            String SalesTotal = Session["SalesTotal"].ToString();
            txt_TotalInvoiceAmount.Text = e.Item.Cells[9].Text.ToString();
            String H_Sales_ID = e.Item.Cells[3].Text.ToString();
            String C_Cust_ID = e.Item.Cells[4].Text.ToString();
            String CustomerName = e.Item.Cells[5].Text.ToString();
            String SalesDate = e.Item.Cells[8].Text.ToString().Substring(0, e.Item.Cells[8].Text.ToString().LastIndexOf("/") + 5);
            txt_SalesInvoiceNo.Text = H_Sales_ID;
            txt_salesInvoiceDate.Text = SalesDate;

            //ListItem LI = drp_CustomerName.Items.FindByText(CustomerName);
            //int ItemIndex = 0;
            //ItemIndex = drp_CustomerName.Items.IndexOf(LI);
            //drp_CustomerName.SelectedIndex = ItemIndex;

            H_Sales_ID = "'" + H_Sales_ID + "'";
            C_Cust_ID = "'" + C_Cust_ID + "'";
            objBl.Fill_Seach_DetailOrderBy("View_SalesChalid", dtgSalesDetailsEdit, "H_Sales_ID", "C_Cust_ID", H_Sales_ID, C_Cust_ID, "SrNo asc");
        }
        catch (Exception Ex)
        {
        }
    }

    protected void dtgSalesMaster_ItemCommand(object source, DataGridCommandEventArgs e)
    {
        try
        {
            if (e.CommandName == "Select")
            {
                PatientSessionItemCounter = 0;
                dtgSalesDetailsEdit.Visible = true;
                dtgSalesDetails.Visible = false;
                Session["PatientMasterMode"] = "Edit";
                Session["H_Sales_ID"] = e.Item.Cells[3].Text.ToString();
                Session["C_Cust_ID"] = e.Item.Cells[4].Text.ToString();
                Session["PatientIDToEdit"] = e.Item.Cells[4].Text.ToString();
                Session["Sales_ID"] = e.Item.Cells[2].Text.ToString();
                Session["SalesTotal"] = e.Item.Cells[10].Text.ToString();
                String SalesTotal = Session["PatientSalesTotal"].ToString();
                mltView.SetActiveView(vwDetail);
                FetchChildDetails(e);
                btn_L_AddPatientDetails.Enabled = false;
                btn_PatientUpdate.Enabled = true;
                LinkButton1.Enabled = false;
                ClearPopUp();
                //objBl.Fill_Seach_DetailOrderBy("View_SalesChalid", dtgSalesDetailsEdit, "", "", "SrNo asc");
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
                Session["C_Cust_ID"] = e.Item.Cells[4].Text.ToString();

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
                        StockIDs[i] = ds.Tables[0].Rows[i].ItemArray[18].ToString();
                    }
                }

                String BGTypeID = "";
                String BGType = "";
                String SegmentNo = "";
                String PurchaseChargType = "";
                String SalesChargeType = "";

                for (int j = 0; j < i; j++)
                {
                    ParameterValue = SrNo + "|" + StockIDs[j].ToString() + "|" + Batch_ID + "|" + B_Hos_Lab_BloodBank_ID + "|" + B_Hos_Lab_BloodBank_Name + "|" + BloodGroup_Name + "|" + BloodGroup_Qty + "|" + BloodGroup_Unit + "|" + BloodGroup_Packet_Qty + "|" + BloodGroup_Packet_Unit + "|" + Packing_Date + "|" + Expriy_Date + "|" + Hos_User_ID + "|" + Stock_Entry_Date + "|" + Status + "|" + BloodGroup_Rate + "|" + BGTypeID + "|" + BGType + "|" + SegmentNo + "|" + PurchaseChargType + "|" + SalesChargeType + "|" + Flag;
                    objdb.ByProcedure("Fill_BloodBank_Stock_Master", ParameterValue);
                }

                String SalesID = e.Item.Cells[2].Text.ToString();
                String H_Sales_ID = txt_SalesInvoiceNo.Text;
                //prasad prasad
                String Customer_ID = e.Item.Cells[4].Text.ToString();
                String Customer_Name = e.Item.Cells[5].Text.ToString();
                //String C_Hos_Lab_BloodBank_ID = "2";
                //String C_Hos_Lab_BloodBank_Name = "BBName";
                String Sales_Date = "1/1/2009";
                String Total_SalesPrice = "0.0";
                String Remarks = "";
                String Sales_EntryDate = "1/1/2009";
                Flag = "2";
                String Reason = "";
                String Customer_Type = "";
                String User_Name = "";

                ParameterValue = SalesID.ToString() + "|" + H_Sales_ID + "|" + Customer_ID + "|" + Customer_Name + "|" + C_Hos_Lab_BloodBank_ID + "|" + C_Hos_Lab_BloodBank_Name + "|" + Sales_Date + "|" + Session["PatientSalesTotal"].ToString() + "|" + Remarks + "|" + Sales_EntryDate + "|" + Reason + "|" + Customer_Type + "|" + User_Name + "|" + Flag;
                objdb.ByProcedure("Fill_SalesInvoice_Master", ParameterValue);
                objBl.Fill_Seach_DetailOrderBy("View_OnlyPatientFromSalesInvoice_Master", dtgSalesMaster, "C_Hos_Lab_BloodBank_ID", C_Hos_Lab_BloodBank_ID, "Sales_ID asc");
                //objBl.Fill_Seach_DetailOrderBy("View_SalesInvoiceMaster", dtgSalesMaster, "", "", "Sales_ID asc");
            }
        }
        catch (Exception Ex)
        {
        }
    }
    protected void dtgSalesMaster_PageIndexChanged(object source, DataGridPageChangedEventArgs e)
    {

    }
    protected void dtgSalesMaster_SelectedIndexChanged(object sender, EventArgs e)
    {

    }
    protected void dtgPurchaseMaster_SortCommand(object source, DataGridSortCommandEventArgs e)
    {

    }
    protected void dtgSalesMaster_ItemDataBound(object sender, DataGridItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.SelectedItem || e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            imgbuttonEdit = (ImageButton)e.Item.Cells[0].FindControl("imgEditButton");
            imgbuttonDelete = (ImageButton)e.Item.Cells[1].FindControl("imgDeleteButton");
            imgbuttonDelete.Attributes["OnClick"] = "JavaScript:return ConfirmDelete('" + e.Item.Cells[5].Text.Replace("'", "\\'").Trim() + "','Patient')";
            imgbuttonEdit.Attributes["OnClick"] = "JavaScript:return ConfirmEdit('" + e.Item.Cells[5].Text.Replace("'", "\\'").Trim() + "','Patient')";

            if (hdnParameterGroupId.Value.ToString().Trim() != e.Item.Cells[2].Text.Replace("&nbsp;", "").ToString().Trim() && itemFound == false)
            {
                ItemCounter += 1;
            }
            else
            {
                itemFound = true;

            }
        }
    }
    protected void dtgSalesMaster_Init(object sender, EventArgs e)
    {

    }
    protected void dtgSalesDetailsEdit_ItemCommand(object source, DataGridCommandEventArgs e)
    {
        try
        {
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

                String BGTypeID = "";
                String BGType = "";
                String SegmentNo = "";
                String PurchaseChargType = "";
                String SalesChargeType = "";
                if (chkApplyCharges.Checked)
                    SalesChargeType = "Payable";
                else
                    SalesChargeType = "Free";




                ParameterValue = SrNo + "|" + Stock_ID + "|" + Batch_ID + "|" + B_Hos_Lab_BloodBank_ID + "|" + B_Hos_Lab_BloodBank_Name + "|" + BloodGroup_Name + "|" + BloodGroup_Qty + "|" + BloodGroup_Unit + "|" + BloodGroup_Packet_Qty + "|" + BloodGroup_Packet_Unit + "|" + Packing_Date + "|" + Expriy_Date + "|" + Hos_User_ID + "|" + Stock_Entry_Date + "|" + Status + "|" + BloodGroup_Rate + "|" + BGTypeID + "|" + BGType + "|" + SegmentNo + "|" + PurchaseChargType + "|" + SalesChargeType + "|" + Flag;
                objdb.ByProcedure("Fill_BloodBank_Stock_Master", ParameterValue);

                String H_Sales_ID = "";
                String C_Cust_ID = "";
                String C_Batch_ID = "";
                String CBloodGroup_Name = "";
                String CBloodGroup_Qty = "0.0";
                String CBloodGroup_Qty_Unit = "";
                String CBloodGroup_Packet_Qty = "0.0";
                String CBloodGroup_Packet_Unit = "";
                String C_Packing_Date = "1/1/2009";
                String C_Expriy_Date = "1/1/2009";
                String C_Sales_Entry_Date = "1/1/2009";
                String C_Remarks = "";
                String C_UserID = "";

                String BGTypeName = drp_BloodGroup_Type.SelectedItem.Text.ToString();
                String C_SegmentNo = txt_SegmentNo.Text;
                String ChargesType = "";
                if (chkApplyCharges.Checked)
                {
                    ChargesType = "Payable";

                }
                else
                {
                    ChargesType = "Free";
                }


                Flag = "2";

                String SR_NO = e.Item.Cells[2].Text.ToString();
                if (Rate != "&nbsp;" || Rate == "")
                    Session["SalesTotal"] = Convert.ToInt16(Session["SalesTotal"].ToString()) - Convert.ToInt16(Rate);
                String SalesTotal = Session["SalesTotal"].ToString();

                String CBloodGroupRate = "0.0";
                ParameterValue = SR_NO + "|" + H_Sales_ID + "|" + C_Cust_ID + "|" + C_Batch_ID + "|" + CBloodGroup_Name + "|" + CBloodGroup_Qty + "|" + CBloodGroup_Qty_Unit + "|" + CBloodGroup_Packet_Qty + "|" + CBloodGroup_Packet_Unit + "|" + CBloodGroupRate + "|" + C_Packing_Date + "|" + C_Expriy_Date + "|" + C_Sales_Entry_Date + "|" + C_Remarks + "|" + C_UserID + "|" + Stock_ID + "|" + BGTypeID + "|" + BGType + "|" + SegmentNo + "|" + ChargesType + "|" + UserName + "|" + Flag;
                objdb.ByProcedure("Fill_Sales_Chalid", ParameterValue);

                H_Sales_ID = "'" + H_Sales_ID + "'";
                C_Cust_ID = "'" + C_Cust_ID + "'";
                objBl.Fill_Seach_DetailOrderBy("View_SalesChalid", dtgSalesDetailsEdit, "H_Sales_ID", "C_Cust_ID", H_Sales_ID, C_Cust_ID, "SrNo asc");
                //objBl.Fill_Seach_DetailOrderBy("View_SalesChalid", dtgSalesDetailsEdit, "", "", "SrNo asc");

                //   if(Rate!="&nbsp;" || Rate!="")
                //   Session["SalesTotal"] = Convert.ToInt16(Session["SalesTotal"].ToString()) - Convert.ToInt16(Rate);
                //SalesTotal = Session["SalesTotal"].ToString();
                txt_TotalInvoiceAmount.Text = Session["SalesTotal"].ToString();

            }
        }
        catch (Exception Ex)
        {
        }
    }
    protected void dtgPurchaseDetailsEdit_PageIndexChanged(object source, DataGridPageChangedEventArgs e)
    {

    }
    protected void OnColSortSelected(object source, DataGridSortCommandEventArgs e)
    {

    }
    protected void dtgPurchaseDetailsEdit_ItemDataBound(object sender, DataGridItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.SelectedItem || e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            imgbuttonEdit = (ImageButton)e.Item.Cells[0].FindControl("imgEditButton");
            imgbuttonDelete = (ImageButton)e.Item.Cells[1].FindControl("imgDeleteButton");
            imgbuttonDelete.Attributes["OnClick"] = "JavaScript:return ConfirmDelete('" + e.Item.Cells[6].Text.Replace("'", "\\'").Trim() + "','Blood Group Entry')";
            imgbuttonEdit.Attributes["OnClick"] = "JavaScript:return ConfirmEdit('" + e.Item.Cells[6].Text.Replace("'", "\\'").Trim() + "','Blood Group Entry')";

            if (hdnParameterGroupId.Value.ToString().Trim() != e.Item.Cells[2].Text.Replace("&nbsp;", "").ToString().Trim() && itemFound == false)
            {
                ItemCounter += 1;
            }
            else
            {
                itemFound = true;

            }
        }
    }
    public void DisplayDetails(DataGridCommandEventArgs e)
    {
        try
        {
            Session["SrNo"] = e.Item.Cells[2].Text.ToString();
            String BatchID = e.Item.Cells[5].Text.ToString();
            Session["BatchID"] = BatchID;
            String BGName = e.Item.Cells[7].Text.ToString();
            String BGType = e.Item.Cells[4].Text.ToString();
            Session["InitialBGType"] = BGType;
            String BGTypeID = e.Item.Cells[3].Text.ToString();
            txt_SegmentNo.Text = e.Item.Cells[6].Text.ToString();
            //String CBloodGrouP_Name = drp_BloodGroup_Name_List.SelectedItem.Text.ToString();
            txt_BloodGroupQty.Text = e.Item.Cells[8].Text.ToString();
            //drp_BloodGroupQTYUnit.SelectedItem.Text.ToString();
            txt_PacketQty.Text = e.Item.Cells[10].Text.ToString();
            //String CBloodGrouP_Packet_Unit = drp_PacketUnit.SelectedItem.Text.ToString();
            txt_BloodGroupRate.Text = e.Item.Cells[12].Text.ToString();
            txt_BloodPakingDate.Text = e.Item.Cells[13].Text.ToString().Substring(0, e.Item.Cells[13].Text.ToString().LastIndexOf("/") + 5); ;
            txt_BloodExpiryDate.Text = e.Item.Cells[14].Text.ToString().Substring(0, e.Item.Cells[14].Text.ToString().LastIndexOf("/") + 5); ;
            txt_SalesEntryDate.Text = e.Item.Cells[15].Text.ToString().Substring(0, e.Item.Cells[15].Text.ToString().LastIndexOf("/") + 5); ;


            ListItem BGTypeLI = drp_BloodGroup_Type.Items.FindByText(BGType);
            drp_BloodGroup_Type.SelectedIndex = drp_BloodGroup_Type.Items.IndexOf(BGTypeLI);
            drp_BloodGroup_Type_SelectedIndexChanged(this, e);


        
            

            ListItem LI = drp_BloodGroup_Name_List.Items.FindByText(BGName);
            int ItemIndex = 0;
            ItemIndex = drp_BloodGroup_Name_List.Items.IndexOf(LI);
            drp_BloodGroup_Name_List.SelectedIndex = ItemIndex;


            drp_BloodGroup_Name_List_SelectedIndexChanged(this, e);



            ItemIndex = 0;
            ListItem BLI = drp_Batch_ID.Items.FindByText(BatchID);
            ItemIndex = drp_Batch_ID.Items.IndexOf(BLI);
            drp_Batch_ID.SelectedIndex = ItemIndex;



            


             
            
        }
        catch (Exception ex)
        {
        }
    }
    protected void dtgSalesDetails_ItemCommand(object source, DataGridCommandEventArgs e)
    {
        try
        {
            if (e.CommandName == "Select")
            {
                Session["PatientSalesDetailsMode"] = "Edit";
                DisplayDetails(e);
                ModalPopupExtender.Show();
                EnableDisableFinalSave();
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
                String BatchID = e.Item.Cells[5].Text.ToString();
                String BGTypeID = drp_BloodGroup_Type.SelectedValue.ToString();
                String BGTypeName = drp_BloodGroup_Type.SelectedItem.Text.ToString();
                String C_SegmentNo = txt_SegmentNo.Text;
                String ChargesType = "";



                String ParameterValue = SR_NO + "|" + H_Sales_ID + "|" + C_Cust_ID + "|" + C_Batch_ID + "|" + CBloodGrouP_Name + "|" + CBloodGrouP_Qty + "|" + CBloodGrouP_Qty_Unit + "|" + CBloodGrouP_Packet_Qty + "|" + CBloodGrouP_Packet_Unit + "|" + CBloodGrouP_Rate + "|" + C_Packing_Date + "|" + C_Expriy_Date + "|" + C_Sales_Entry_Date + "|" + C_Remarks + "|" + C_UserID + "|" + StockID + "|" + BGTypeID + "|" + BGTypeName + "|" + C_SegmentNo + "|" + ChargesType + "|" + UserName + "|" + Flag;
                objdb.ByProcedure("Fill_TempSalesDetails", ParameterValue);
                objBl.Fill_Seach_DetailOrderBy("View_TempSalesChild", dtgSalesDetails, "", "", "");
                EnableDisableFinalSave();

                ClearPopUp();
                int i = 0;
                while (i < PatientSessionItemCounter)
                {
                    // String SessionBatches=Session["BatchID" + PatientSessionItemCounter].ToString()
                    if (Session["PatientBatchID" + i].ToString() == BatchID)
                    {
                        Session["PatientBatchID" + i] = "";
                    }
                    i++;
                }
            }
        }
        catch (Exception Ex)
        {
            ClearPopUp();
        }
    }
    protected void dtgSalesDetails_PageIndexChanged(object source, DataGridPageChangedEventArgs e)
    {

    }
    protected void dtgSalesDetails_ItemDataBound(object sender, DataGridItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.SelectedItem || e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            imgbuttonEdit = (ImageButton)e.Item.Cells[0].FindControl("imgEditButton");
            imgbuttonDelete = (ImageButton)e.Item.Cells[1].FindControl("imgDeleteButton");
            imgbuttonDelete.Attributes["OnClick"] = "JavaScript:return ConfirmDelete('" + e.Item.Cells[7].Text.Replace("'", "\\'").Trim() + "','Blood Group Entry')";
            imgbuttonEdit.Attributes["OnClick"] = "JavaScript:return ConfirmEdit('" + e.Item.Cells[7].Text.Replace("'", "\\'").Trim() + "','Blood Group Entry')";

            if (hdnParameterGroupId.Value.ToString().Trim() != e.Item.Cells[2].Text.Replace("&nbsp;", "").ToString().Trim() && itemFound == false)
            {
               ItemCounter += 1;
            }
            else
            {
                itemFound = true;

            }
        }
    }
    protected void btnsave_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            String Sales_ID = "";
            String H_Sales_ID = GenerateHospitalSalesID();
            String Customer_ID = Session["PatientIDToEdit"].ToString();
            String Customer_Name = Session["PatientName"].ToString();
            String Sales_Date = "1/1/2009";
            String Total_SalesPrice = "0.0";
            String Remarks = "";
            String Sales_EntryDate = "1/1/2009";
            String Flag = "0";
            String Reason = "";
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
            String Customer_Type = "";


            if (Session["PatientMasterMode"].ToString() == "Edit")
            {
                Flag = "1";

                String ParameterValue = Session["Sales_ID"].ToString() + "|" + Session["H_Sales_ID"].ToString() + "|" + Session["C_Cust_ID"].ToString() + "|" + Customer_Name + "|" + C_Hos_Lab_BloodBank_ID + "|" + C_Hos_Lab_BloodBank_Name + "|" + Sales_Date + "|" + Session["PatientSalesTotal"].ToString() + "|" + Remarks + "|" + Sales_EntryDate + "|" + Reason + "|" + Customer_Type + "|" + UserName + "|" + Flag;
                objdb.ByProcedure("Fill_SalesInvoice_Master", ParameterValue);

                SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["BPCS"].ToString());
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandText = "select * from Sales_Chalid where H_Sales_ID=@H_Sales_ID and C_Cust_ID=@C_Cust_ID";
                cmd.Parameters.Add("@H_Sales_ID", SqlDbType.NChar);
                cmd.Parameters.Add("@C_Cust_ID", SqlDbType.Int);
                cmd.Parameters["@H_Sales_ID"].Value = Session["H_Sales_ID"].ToString();
                cmd.Parameters["@C_Cust_ID"].Value = Convert.ToInt16(Session["C_Cust_ID"].ToString());

                SqlDataAdapter da2 = new SqlDataAdapter();
                da2.SelectCommand = cmd;
                DataSet ds2 = new DataSet();
                da2.Fill(ds2);
                String SrNo = "";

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
                String SalesChargeType = "";

                String BloodGroup_Rate = "0.0";


                String BGTypeID = "";
                String BGType = "";
                String SegmentNo = "";
                String PurchaseChargType = "";
                if (chkApplyCharges.Checked)
                    SalesChargeType = "Payable";
                else
                    SalesChargeType = "Free";


                if (ds2.Tables[0].Rows.Count > 0)
                {
                    for (int i = 0; i < ds2.Tables[0].Rows.Count; i++)
                    {
                        Flag = "4";
                        Stock_ID = ds2.Tables[0].Rows[i].ItemArray[18].ToString();
                        ParameterValue = SrNo + "|" + Stock_ID + "|" + Batch_ID + "|" + B_Hos_Lab_BloodBank_ID + "|" + B_Hos_Lab_BloodBank_Name + "|" + BloodGroup_Name + "|" + BloodGroup_Qty + "|" + BloodGroup_Unit + "|" + BloodGroup_Packet_Qty + "|" + BloodGroup_Packet_Unit + "|" + Packing_Date + "|" + Expriy_Date + "|" + Hos_User_ID + "|" + Stock_Entry_Date + "|" + Status + "|" + BloodGroup_Rate + "|" + BGTypeID + "|" + BGType + "|" + SegmentNo + "|" + PurchaseChargType + "|" + SalesChargeType + "|" + Flag;
                        objdb.ByProcedure("Fill_BloodBank_Stock_Master", ParameterValue);

                    }
                }

            }
            else
            {

                Customer_Type = "Patient";
                String ParameterValue = Sales_ID + "|" + H_Sales_ID + "|" + Customer_ID + "|" + Customer_Name + "|" + C_Hos_Lab_BloodBank_ID + "|" + C_Hos_Lab_BloodBank_Name + "|" + Sales_Date + "|" + Session["PatientSalesTotal"].ToString() + "|" + Remarks + "|" + Sales_EntryDate + "|" + Reason + "|" + Customer_Type + "|" + UserName + "|" + Flag;
                objdb.ByProcedure("Fill_SalesInvoice_Master", ParameterValue);

                int MaxCount = 0;
                SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["BPCS"].ToString());
                SqlDataAdapter da = new SqlDataAdapter(("select max(Sales_ID) from SalesInvoice_Master where Customer_Type='" + Customer_Type + "'"), con);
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

                String BGTypeID = drp_BloodGroup_Type.SelectedValue.ToString();
                String BGTypeName = drp_BloodGroup_Type.SelectedItem.Text.ToString();
                String C_SegmentNo = txt_SegmentNo.Text;
                String ChargesType = "";

                // SrNo = hdnParameterGroupId.Value.ToString();
                //ParameterValue = Sales_ID + "|" + H_Sales_ID + "|" + Customer_ID + "|" + Customer_Name + "|" + C_Hos_Lab_BloodBank_ID + "|" + C_Hos_Lab_BloodBank_Name + "|" + Sales_Date + "|" + Total_SalesPrice + "|" + Remarks + "|" + Sales_EntryDate + "|" + Flag;
                ParameterValue = SR_NO + "|" + H_Sales_ID + "|" + C_Cust_ID + "|" + C_Batch_ID + "|" + CBloodGrouP_Name + "|" + CBloodGrouP_Qty + "|" + CBloodGrouP_Qty_Unit + "|" + CBloodGrouP_Packet_Qty + "|" + CBloodGrouP_Packet_Unit + "|" + CBloodGrouP_Rate + "|" + C_Packing_Date + "|" + C_Expriy_Date + "|" + C_Sales_Entry_Date + "|" + C_Remarks + "|" + C_UserID + "|" + Stock_ID + "|" + BGTypeID + "|" + BGTypeName + "|" + C_SegmentNo + "|" + ChargesType + "|" + UserName + "|" + Flag;
                objdb.ByProcedure("Fill_TempSalesDetails", ParameterValue);

                ParameterValue = SR_NO + "|" + H_Sales_ID + "|" + C_Cust_ID + "|" + C_Batch_ID + "|" + CBloodGrouP_Name + "|" + CBloodGrouP_Qty + "|" + CBloodGrouP_Qty_Unit + "|" + CBloodGrouP_Packet_Qty + "|" + CBloodGrouP_Packet_Unit + "|" + CBloodGrouP_Rate + "|" + C_Packing_Date + "|" + C_Expriy_Date + "|" + C_Sales_Entry_Date + "|" + C_Remarks + "|" + C_UserID + "|" + Stock_ID + "|" + BGTypeID + "|" + BGTypeName + "|" + C_SegmentNo + "|" + ChargesType + "|" + UserName + "|" + Flag;
                objdb.ByProcedure("Fill_Sales_Chalid", ParameterValue);

                UpdateStockMaster();

                Flag = "5";


                ParameterValue = SR_NO + "|" + H_Sales_ID + "|" + C_Cust_ID + "|" + C_Batch_ID + "|" + CBloodGrouP_Name + "|" + CBloodGrouP_Qty + "|" + CBloodGrouP_Qty_Unit + "|" + CBloodGrouP_Packet_Qty + "|" + CBloodGrouP_Packet_Unit + "|" + CBloodGrouP_Rate + "|" + C_Packing_Date + "|" + C_Expriy_Date + "|" + C_Sales_Entry_Date + "|" + C_Remarks + "|" + C_UserID + "|" + Stock_ID + "|" + BGTypeID + "|" + BGTypeName + "|" + C_SegmentNo + "|" + ChargesType + "|" + UserName + "|" + Flag;
                objdb.ByProcedure("Fill_TempSalesDetails", ParameterValue);

                txt_SalesInvoiceNo.Text = H_Sales_ID;
            }
            LinkButton1.Enabled = false;
            txt_TotalInvoiceAmount.Text = Session["PatientSalesTotal"].ToString();
            Session["PatientMasterMode"] = "Edit";
        }
        catch (Exception Ex)
        {
        }
    }
    protected void btnback_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            Session["MasterMode"] = "Save";
            mltView.SetActiveView(vwMaster);
            objBl.Fill_Seach_DetailOrderBy("View_OnlyPatientFromSalesInvoice_Master", dtgSalesMaster, "C_Hos_Lab_BloodBank_ID", C_Hos_Lab_BloodBank_ID, "Sales_ID asc");
            //objBl.Fill_Seach_DetailOrderBy("View_SalesInvoiceMaster", dtgSalesMaster, "", "", "Sales_ID asc");
            btn_L_AddPatientDetails.Enabled = true;
            btn_PatientUpdate.Enabled = false;
            String SR_NO = "0";
            String H_Sales_ID = "";
            String C_Cust_ID = "";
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
            String BGTypeID = drp_BloodGroup_Type.SelectedValue.ToString();
            String BGTypeName = drp_BloodGroup_Type.SelectedItem.Text.ToString();
            String C_SegmentNo = txt_SegmentNo.Text;
            String ChargesType = "";
            String Flag = "5";

            String ParameterValue = SR_NO + "|" + H_Sales_ID + "|" + C_Cust_ID + "|" + C_Batch_ID + "|" + CBloodGrouP_Name + "|" + CBloodGrouP_Qty + "|" + CBloodGrouP_Qty_Unit + "|" + CBloodGrouP_Packet_Qty + "|" + CBloodGrouP_Packet_Unit + "|" + CBloodGrouP_Rate + "|" + C_Packing_Date + "|" + C_Expriy_Date + "|" + C_Sales_Entry_Date + "|" + C_Remarks + "|" + C_UserID + "|" + Stock_ID + "|" + BGTypeID + "|" + BGTypeName + "|" + C_SegmentNo + "|" + ChargesType + "|" + UserName + "|" + Flag;
            objdb.ByProcedure("Fill_TempSalesDetails", ParameterValue);
        }
        catch (Exception Ex)
        {
        }
    }
    protected void OkButton_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            String SR_NO = "0";
            String H_Sales_ID = "0";
            String C_Cust_ID = "0";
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
            String C_Remarks = "";
            String C_UserID = "";
            String Stock_ID = drp_Batch_ID.SelectedValue.ToString();

            String BGTypeID = drp_BloodGroup_Type.SelectedValue.ToString();
            String BGTypeName = drp_BloodGroup_Type.SelectedItem.Text.ToString();
            String C_SegmentNo = txt_SegmentNo.Text;
            String ChargesType = "";
            if (chkApplyCharges.Checked)
            {
                ChargesType = "Payable";

            }
            else
            {
                ChargesType = "Free";
                CBloodGrouP_Rate = "0";
            }


            String Flag = "0";


            try
            {

                if (Session["PatientMasterMode"].ToString() == "Save")
                {
                    if (Session["PatientSalesDetailsMode"].ToString() == "Edit")
                    {

                        Flag = "1";
                        Session["PatientBatchID" + PatientSessionItemCounter++] = drp_Batch_ID.SelectedItem.Text;
                        String ParameterValue = Session["SrNo"].ToString() + "|" + H_Sales_ID + "|" + C_Cust_ID + "|" + C_Batch_ID + "|" + CBloodGrouP_Name + "|" + CBloodGrouP_Qty + "|" + CBloodGrouP_Qty_Unit + "|" + CBloodGrouP_Packet_Qty + "|" + CBloodGrouP_Packet_Unit + "|" + CBloodGrouP_Rate + "|" + C_Packing_Date + "|" + C_Expriy_Date + "|" + C_Sales_Entry_Date + "|" + C_Remarks + "|" + C_UserID + "|" + Stock_ID + "|" + BGTypeID + "|" + BGTypeName + "|" + C_SegmentNo + "|" + ChargesType + "|" + UserName + "|" + Flag;
                        objdb.ByProcedure("Fill_TempSalesDetails", ParameterValue);
                        objBl.Fill_Seach_DetailOrderBy("View_TempSalesChild", dtgSalesDetails, "", "", "");
                        ModalPopupExtender.Hide();
                        Session["PatientSalesDetailsMode"] = "Save";

                    }
                    else
                    {

                        Session["PatientBatchID" + PatientSessionItemCounter++] = drp_Batch_ID.SelectedItem.Text;
                        // BatchID[PatientSessionItemCounter++] = drp_Batch_ID.SelectedItem.Text;
                        String ParameterValue = Session["SrNo"].ToString() + "|" + H_Sales_ID + "|" + C_Cust_ID + "|" + C_Batch_ID + "|" + CBloodGrouP_Name + "|" + CBloodGrouP_Qty + "|" + CBloodGrouP_Qty_Unit + "|" + CBloodGrouP_Packet_Qty + "|" + CBloodGrouP_Packet_Unit + "|" + CBloodGrouP_Rate + "|" + C_Packing_Date + "|" + C_Expriy_Date + "|" + C_Sales_Entry_Date + "|" + C_Remarks + "|" + C_UserID + "|" + Stock_ID + "|" + BGTypeID + "|" + BGTypeName + "|" + C_SegmentNo + "|" + ChargesType + "|" + UserName + "|" + Flag;
                        objdb.ByProcedure("Fill_TempSalesDetails", ParameterValue);
                        objBl.Fill_Seach_DetailOrderBy("View_TempSalesChild", dtgSalesDetails, "", "", "");
                        Session["PatientSalesTotal"] = Convert.ToInt16(Session["PatientSalesTotal"].ToString()) + Convert.ToInt16(CBloodGrouP_Rate);
                        String PatientSalesTotal = Session["PatientSalesTotal"].ToString();
                        ModalPopupExtender.Hide();
                    }
                }

                if (Session["PatientMasterMode"].ToString() == "Edit" && Session["PatientSalesDetailsMode"].ToString() == "EditAndAdd")
                {


                    String ParameterValue = SR_NO + "|" + Session["H_Sales_ID"].ToString() + "|" + Session["C_Cust_ID"].ToString() + "|" + C_Batch_ID + "|" + CBloodGrouP_Name + "|" + CBloodGrouP_Qty + "|" + CBloodGrouP_Qty_Unit + "|" + CBloodGrouP_Packet_Qty + "|" + CBloodGrouP_Packet_Unit + "|" + CBloodGrouP_Rate + "|" + C_Packing_Date + "|" + C_Expriy_Date + "|" + C_Sales_Entry_Date + "|" + C_Remarks + "|" + C_UserID + "|" + Stock_ID + "|" + BGTypeID + "|" + BGTypeName + "|" + C_SegmentNo + "|" + ChargesType + "|" + UserName + "|" + Flag;
                    objdb.ByProcedure("Fill_Sales_Chalid", ParameterValue);
                    H_Sales_ID = "'" + Session["H_Sales_ID"].ToString() + "'";
                    C_Cust_ID = "'" + Session["C_Cust_ID"].ToString() + "'";
                    objBl.Fill_Seach_DetailOrderBy("View_SalesChalid", dtgSalesDetailsEdit, "H_Sales_ID", "C_Cust_ID", H_Sales_ID, C_Cust_ID, "SrNo asc");
                    //objBl.Fill_Seach_DetailOrderBy("View_SalesChalid", dtgSalesDetailsEdit, "", "", "");
                    Session["PatientSalesTotal"] = Convert.ToInt16(Session["PatientSalesTotal"].ToString()) + Convert.ToInt16(CBloodGrouP_Rate);
                    String PatientSalesTotal = Session["PatientSalesTotal"].ToString();
                    Session["PatientSalesDetailsMode"] = "Save";
                    ModalPopupExtender.Hide();

                }
                if (Session["PatientMasterMode"].ToString() == "Edit" && Session["PatientSalesDetailsMode"].ToString() == "Edit")
                {
                    if (Session["InitialBGType"].ToString() != drp_BloodGroup_Type.SelectedItem.Text.ToString())
                    {
                        //WRITE CODE TO UPDATE (MEANS TO MAKE STATUS OF INITIAL BG TYPE PENDING TO REUSE IT AGAIN) STOCK MASTER
                    }

                    Flag = "1";
                    String ParameterValue = SR_NO + "|" + Session["H_Sales_ID"].ToString() + "|" + Session["C_Cust_ID"].ToString() + "|" + C_Batch_ID + "|" + CBloodGrouP_Name + "|" + CBloodGrouP_Qty + "|" + CBloodGrouP_Qty_Unit + "|" + CBloodGrouP_Packet_Qty + "|" + CBloodGrouP_Packet_Unit + "|" + CBloodGrouP_Rate + "|" + C_Packing_Date + "|" + C_Expriy_Date + "|" + C_Sales_Entry_Date + "|" + C_Remarks + "|" + C_UserID + "|" + Stock_ID + "|" + BGTypeID + "|" + BGTypeName + "|" + C_SegmentNo + "|" + ChargesType + "|" + UserName + "|" + Flag;
                    objdb.ByProcedure("Fill_Sales_Chalid", ParameterValue);
                    H_Sales_ID = "'" + Session["H_Sales_ID"].ToString() + "'";
                    C_Cust_ID = "'" + Session["C_Cust_ID"].ToString() + "'";
                    objBl.Fill_Seach_DetailOrderBy("View_SalesChalid", dtgSalesDetailsEdit, "H_Sales_ID", "C_Cust_ID", H_Sales_ID, C_Cust_ID, "SrNo asc");
                    //objBl.Fill_Seach_DetailOrderBy("View_SalesChalid", dtgSalesDetailsEdit, "", "", "");
                    Session["PatientSalesTotal"] = Convert.ToInt16(Session["PatientSalesTotal"].ToString()) + Convert.ToInt16(CBloodGrouP_Rate);
                    String PatientSalesTotal = Session["PatientSalesTotal"].ToString();
                    Session["PatientSalesDetailsMode"] = "Save";
                    ModalPopupExtender.Hide();
                }
            }
            catch (Exception Ex)
            {
                ClearPopUp();
            }
            EnableDisableFinalSave();
            ClearPopUp();
        }
        catch (Exception Ex)
        {
            ClearPopUp();
        }
    }
    protected void btnaddnew_Click(object sender, ImageClickEventArgs e)
    {

        try
        {
            String Sales_ID = "";
            String H_Sales_ID = GenerateHospitalSalesID();
            String Customer_ID = "1";
            String Customer_Name = "";
            String Sales_Date = "1/1/2009";
            String Total_SalesPrice = "0.0";
            String Remarks = "";
            String Sales_EntryDate = "1/1/2009";
            String Flag = "0";
            String Reason = "";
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
            String Customer_Type = "";
            String BGTypeID = "";
            String BGType = "";
            String BGTypeName = "";
            String C_SegmentNo = "";
            String PurchaseChargType = "";
            String ChargesType = "";
            String SalesChargeType = "";
            if (chkApplyCharges.Checked)
                SalesChargeType = "Payable";
            else
                SalesChargeType = "Free";
            Flag = "5";


            String ParameterValue = SR_NO + "|" + H_Sales_ID + "|" + C_Cust_ID + "|" + C_Batch_ID + "|" + CBloodGrouP_Name + "|" + CBloodGrouP_Qty + "|" + CBloodGrouP_Qty_Unit + "|" + CBloodGrouP_Packet_Qty + "|" + CBloodGrouP_Packet_Unit + "|" + CBloodGrouP_Rate + "|" + C_Packing_Date + "|" + C_Expriy_Date + "|" + C_Sales_Entry_Date + "|" + C_Remarks + "|" + C_UserID + "|" + Stock_ID + "|" + BGTypeID + "|" + BGTypeName + "|" + C_SegmentNo + "|" + ChargesType + "|" + UserName + "|" + Flag;
            objdb.ByProcedure("Fill_TempSalesDetails", ParameterValue);

            mltView.SetActiveView(vwDetail);
            btn_PatientUpdate.Enabled = false;
            LinkButton1.Enabled = false;
            btn_L_AddPatientDetails.Enabled = true;

            ClearHeaderDetails();
            ClearPopUp();
        }
        catch (Exception Ex)
        {
        }
    }

    public void ClearHeaderDetails()
    {
        dtgSalesDetailsEdit.Visible = false;
        txt_salesInvoiceDate.Text = "";
        txt_SalesInvoiceNo.Text = "";
        txt_TotalInvoiceAmount.Text = "";

            
    }
    protected void btnSavePatientDetails_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            if (Session["PatientMode"].ToString() == "Edit")
            {
                try
                {
                    String ParameterValue = Session["PatientIDToEdit"].ToString() + "|" + txt_PatientName.Text + "|" + "" + "|" + "" + "|" + txt_PatientAddress.Text + "|" + txt_PatientMobNo.Text + "|" + drp_Sex.SelectedItem.Text + "|" + txt_PatientAge.Text + "|" + txt_PatientHB.Text + "|" + txt_PatientWardNo.Text + "|" + txt_PatientBedNo.Text + "|" + txt_PatientIndoorRegNo.Text + "|" + txt_PatientDoctorsName.Text + "|" + txt_PatientDiagonosis.Text + "|" + "" + "|" + txt_PatientRemark.Text + "|" + "" + "|" + "1";
                    objdb.ByProcedure("Fill_Customer_Master", ParameterValue);
                    //txt_MasterPatientName.Text = txt_PatientName.Text;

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
            else if (Session["PatientMode"].ToString() == "Save")
            {


                try
                {

                    objdb.ByProcedure("Fill_Customer_Master", "" + "|" + txt_PatientName.Text + "|" + C_Hos_Lab_BloodBank_ID + "|" + C_Hos_Lab_BloodBank_Name + "|" + txt_PatientAddress.Text + "|" + txt_PatientMobNo.Text + "|" + drp_Sex.SelectedItem.Text + "|" + txt_PatientAge.Text + "|" + txt_PatientHB.Text + "|" + txt_PatientWardNo.Text + "|" + txt_PatientBedNo.Text + "|" + txt_PatientIndoorRegNo.Text + "|" + txt_PatientDoctorsName.Text + "|" + txt_PatientDiagonosis.Text + "|" + "Patient" + "|" + txt_PatientRemark.Text + "|" + Session["Hos_User_Type_Name"].ToString() + "|" + "0");
                    String TempPatientID = "";
                    TempPatientID = objdb.BySingleValue("SELECT  Cast( Max(Customer_ID)AS VARCHAR ) FROM Customer_Master where Hospital_ID='" + C_Hos_Lab_BloodBank_ID + "'");
                    Session["PatientIDToEdit"] = TempPatientID.ToString();
                    Session["PatientName"] = txt_PatientName.Text;
                    lbPatientMsg.Text = "Patient Has Saved Succussefully";
                    lbPatientMsg.ForeColor = System.Drawing.Color.Blue;
                    PatientClear();
                    hdnModeType.Value = "1";
                    lblStatus.Text = "Add Mode";
                    btn_L_AddPatientDetails.Enabled = false;
                    btn_PatientUpdate.Enabled = true;
                    LinkButton1.Enabled = true;
                }
                catch
                {
                    lbPatientMsg.Text = "Patient Not Saved!Try Again";
                    lbPatientMsg.ForeColor = System.Drawing.Color.Red;

                }
                PatientClear();
                hdnModeType.Value = "1";
                lblStatus.Text = "Add Mode";

                ModalPopupExtender.Hide();


            }
            EnableDisableFinalSave();
        }
        catch (Exception ex)
        {
        }
    }
    
}
