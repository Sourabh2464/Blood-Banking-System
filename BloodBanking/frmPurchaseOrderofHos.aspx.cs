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
using System.Data;

public partial class frmPurchaseOrderofHos : System.Web.UI.Page
{
    ImageButton imgbuttonEdit = new ImageButton();
    ImageButton imgbuttonDelete = new ImageButton();
    int itemCounter;
    Boolean itemFound;
    Database objdb;
    MainClass objBl = new MainClass();
    public static int ModeType;
    String P_Hos_Lab_BloodBank_ID = "";
    String PHos_Lab_BloodBank_Name = "";
    String HospitalInitial = "RH";  
    String UserName = "chetan";
    protected void Page_Load(object sender, EventArgs e)
    {
        Manager.DbType = "mssql";
        objdb = Manager.CreateDatabase(ConfigurationManager.ConnectionStrings["BPCS"].ToString());
        if (!Page.IsPostBack)
        {

            P_Hos_Lab_BloodBank_ID = Session["Hospital_ID"].ToString();
            PHos_Lab_BloodBank_Name = Session["Hospital_Name"].ToString();
            Session["EditAndAdd"] = "false";
            Session["Mode"] = "Save";
            Session["Sr_No"] = "0";
            Session["Total"] = "0";
            Session["PurChildMode"] = "Save";
            Session["C_H_Purchase_ID"] = "0";
            Session["C_Supplier_ID"] = "0";
            ModeType = 0;
            Enable_disable_View(ModeType);
            ModalPopupExtender.Hide();
           // objBl.Fill_Seach_DetailOrderBy("View_PurchaseMaster", dtgPurchaseMaster,  "Supplier_Type",  "Supplier", "Purchase_ID desc");
            objBl.Fill_Seach_DetailOrderBy("View_PurchaseMaster", dtgPurchaseMaster, "P_Hos_Lab_BloodBank_ID", "Supplier_Type","'"+ P_Hos_Lab_BloodBank_ID +"'", "'Supplier'", "Purchase_ID desc");
            //objBl.Fill_Seach_DetailOrderBy("Purchase_Child", dtgPurchaseDetailsEdit, "C_H_Purchase_ID", "C_Supplier_ID", C_H_Purchase_ID, C_Supplier_ID, "SrNo asc");
            BindSupplierDDL();
            BindBloodGroup();
            BindBGType();

        }
        else
        {
            P_Hos_Lab_BloodBank_ID = Session["Hospital_ID"].ToString();
            PHos_Lab_BloodBank_Name = Session["Hospital_Name"].ToString();
        }

        OkButton.Attributes["OnClick"] = "JavaScript:return ValidatePurchaseOnOK()";
        btnsave.Attributes["OnClick"] = "JavaScript:return PurchaseValidationOnSave()";
        txt_BloodGroupQty.Attributes.Add("onkeypress", "check_float(event,document.getElementById('" + txt_BloodGroupQty.ClientID + "').value)");
        txt_PacketQty.Attributes.Add("onkeypress", "check_float(event,document.getElementById('" + txt_PacketQty.ClientID + "').value)");
        txt_BloodGroupRate.Attributes.Add("onkeypress", "check_float(event,document.getElementById('" + txt_BloodGroupRate.ClientID + "').value)");
    }

    public void BindBGType()
    {

        objBl.Fill_Seach_ListValues("View_BGType_Master", drp_BGroupe_Type, "BGTypeID,BGType", " ", "-", "BGTypeID", "-Select-");
    }

    public void BindSupplierDDL()
    {

        objBl.Fill_Seach_ListValues("View_SupplierMaster", drp_SupplierName, "Supplier_ID,Supplier_Name", "Supplier_Status", "Supplier", "Supplier_ID", "-Select-");
    }

    public void BindBloodGroup()
    {

        objBl.Fill_Seach_ListValues("View_BloodGroupMaster", drp_BloodGroup_Name_List, "Blood_ID,Blood_Name", " ", "-", "Blood_Name", "-Select-");
            
    }
    public String GenerateHospitalPurchaseID()
    {

        SqlDataAdapter da = new SqlDataAdapter();
        SqlCommand cmd = new SqlCommand();
        cmd.CommandText = "select Max(Purchase_ID) from Purchase_Master where P_Hos_Lab_BloodBank_ID=" + P_Hos_Lab_BloodBank_ID + "and Supplier_Type='Supplier'";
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


        String PurchaseID = P_Hos_Lab_BloodBank_ID + "/S-" + HospitalInitial + "/" + Count;
        return PurchaseID;
    }


   
    public void FillStockMaster()
    {
        


        int MaxCount = 0;
        SqlConnection con=new SqlConnection(ConfigurationManager.ConnectionStrings["BPCS"].ToString());
        SqlDataAdapter da = new SqlDataAdapter(("select max(Purchase_ID) from Purchase_Master where Supplier_Type='Supplier'"), con);
        DataSet ds = new DataSet();
        da.Fill(ds);
        if (ds.Tables[0].Rows.Count > 0)
        {
            MaxCount=Convert.ToInt16(ds.Tables[0].Rows[0].ItemArray[0].ToString());
        }

        String C_H_Purchase_ID = "";
        String C_Supplier_ID = "";

        SqlDataAdapter da1 = new SqlDataAdapter("select HPurchase_ID,Supplier_ID from Purchase_Master where Purchase_ID=" + MaxCount, con);
        DataSet ds1 = new DataSet();
        da1.Fill(ds1);
        if (ds1.Tables[0].Rows.Count > 0)
        {
            C_H_Purchase_ID = ds1.Tables[0].Rows[0].ItemArray[0].ToString();
            C_Supplier_ID = ds1.Tables[0].Rows[0].ItemArray[1].ToString();
        }

        
        SqlCommand cmd = new SqlCommand();
        cmd.Connection = con;
        cmd.CommandText = "select * from Purchase_Child where C_H_Purchase_ID=@C_H_Purchase_ID and C_Supplier_ID=@C_Supplier_ID";
        cmd.Parameters.Add("@C_H_Purchase_ID", SqlDbType.NChar);
        cmd.Parameters.Add("@C_Supplier_ID", SqlDbType.Int);
        cmd.Parameters["@C_H_Purchase_ID"].Value = C_H_Purchase_ID;
        cmd.Parameters["@C_Supplier_ID"].Value=Convert.ToInt16(C_Supplier_ID);

        SqlDataAdapter da2 = new SqlDataAdapter();
        da2.SelectCommand = cmd;
        DataSet ds2 = new DataSet();
         da2.Fill(ds2);

         String SrNo = "";
         String Stock_ID = "0";
         String Batch_ID = "";
         String B_Hos_Lab_BloodBank_ID = P_Hos_Lab_BloodBank_ID;
         String B_Hos_Lab_BloodBank_Name = PHos_Lab_BloodBank_Name;
         String BloodGroup_Name = "";
         String BloodGroup_Qty = "0.0";
         String BloodGroup_Unit = "";
         String BloodGroup_Packet_Qty = "0.0";
         String BloodGroup_Packet_Unit = "";
         String Packing_Date = "1/1/2009";
         String Expriy_Date = "1/1/2009";
         String Hos_User_ID = "";
         String Stock_Entry_Date = "1/1/2009";
         String Status = "";
         String @Flag = "0";
         String  BGTypeID ="";
	     String  BGType ="";
		 String  SegmentNo ="";
	     String  PurchaseChargType ="";
	     String SalesChargeType ="";
         String ParameterValue = "";

         if (ds2.Tables[0].Rows.Count > 0)
         {
             for (int i = 0; i < ds2.Tables[0].Rows.Count; i++)
             {
                 SrNo = ds2.Tables[0].Rows[i].ItemArray[0].ToString();
                 Batch_ID = ds2.Tables[0].Rows[i].ItemArray[5].ToString();
                 
                 B_Hos_Lab_BloodBank_ID = P_Hos_Lab_BloodBank_ID;
                 B_Hos_Lab_BloodBank_Name = PHos_Lab_BloodBank_Name;
                 BloodGroup_Name = ds2.Tables[0].Rows[i].ItemArray[7].ToString();
                 BloodGroup_Qty = ds2.Tables[0].Rows[i].ItemArray[8].ToString();
                 BloodGroup_Unit = ds2.Tables[0].Rows[i].ItemArray[9].ToString();
                 BloodGroup_Packet_Qty = ds2.Tables[0].Rows[i].ItemArray[10].ToString();
                 BloodGroup_Packet_Unit = ds2.Tables[0].Rows[i].ItemArray[11].ToString();
                 Packing_Date = ds2.Tables[0].Rows[i].ItemArray[13].ToString();
                 Expriy_Date = ds2.Tables[0].Rows[i].ItemArray[14].ToString();
                 Hos_User_ID = "1";
                 Stock_Entry_Date = DateTime.Now.Date.ToString();
                 Status = "Pending";
                 BGTypeID = ds2.Tables[0].Rows[i].ItemArray[3].ToString();
                 BGType = ds2.Tables[0].Rows[i].ItemArray[4].ToString();
                 SegmentNo = ds2.Tables[0].Rows[i].ItemArray[6].ToString();
                 PurchaseChargType = ds2.Tables[0].Rows[i].ItemArray[16].ToString();
                 SalesChargeType = ds2.Tables[0].Rows[i].ItemArray[17].ToString();
                 string BloodGroup_Rate = ds2.Tables[0].Rows[i].ItemArray[12].ToString();

                 ParameterValue = SrNo + "|" + Stock_ID + "|" + Batch_ID + "|" + B_Hos_Lab_BloodBank_ID + "|" + B_Hos_Lab_BloodBank_Name + "|" + BloodGroup_Name + "|" + BloodGroup_Qty + "|" + BloodGroup_Unit + "|" + BloodGroup_Packet_Qty + "|" + BloodGroup_Packet_Unit + "|" + Packing_Date + "|" + Expriy_Date + "|" + Hos_User_ID + "|" + Stock_Entry_Date + "|" + Status + "|" + BloodGroup_Rate + "|" + BGTypeID + "|" + BGType + "|" + SegmentNo + "|" + PurchaseChargType + "|" + SalesChargeType + "|" + Flag;
                 objdb.ByProcedure("Fill_BloodBank_Stock_Master", ParameterValue);

             }
         }
    }
    public void ClearTempData()
    {
        String SrNo = "0";
        String P_Batch_ID = "";
        String PBloodGroup_Name = "";
        String PBloodGroup_Qty = "0.0";
        String PBloodGroup_Qty_Unit = "";
        String PBloodGroup_Packet_Qty = "0.0";
        String PBloodGroup_Packet_Unit = "";
        String PBloodGroup_Rate = "0.0";
        String P_Packing_Date = "1/1/2009";
        String P_Expriy_Date = "1/1/2009";
        String P_Remarks = "";
        String P_UserID = "";
        String Flag = "5";
        String C_H_Purchase_ID = "";
        String C_Supplier_ID = "";
        String BGTypeID = "";
        String BGType = "";
        String P_SegmentNo = "";
        String Charges_Type = "";
        String Supplier_Accept_Status = "";
       //String  ParameterValue = SrNo.ToString() + "|" + C_H_Purchase_ID + "|" + C_Supplier_ID + "|" + P_Batch_ID + "|" + PBloodGroup_Name + "|" + PBloodGroup_Qty + "|" + PBloodGroup_Qty_Unit + "|" + PBloodGroup_Packet_Qty + "|" + PBloodGroup_Packet_Unit + "|" + PBloodGroup_Rate + "|" + P_Packing_Date + "|" + P_Expriy_Date + "|" + P_Remarks + "|" + P_UserID + "|" + Flag;
       String ParameterValue = SrNo.ToString() + "|" + C_H_Purchase_ID + "|" + C_Supplier_ID + "|" + P_Batch_ID + "|" + PBloodGroup_Name + "|" + PBloodGroup_Qty + "|" + PBloodGroup_Qty_Unit + "|" + PBloodGroup_Packet_Qty + "|" + PBloodGroup_Packet_Unit + "|" + PBloodGroup_Rate + "|" + P_Packing_Date + "|" + P_Expriy_Date + "|" + P_Remarks + "|" + P_UserID + "|" + BGTypeID + "|" + BGType + "|" + P_SegmentNo + "|" + Charges_Type + "|" + Supplier_Accept_Status + "|" + Flag;
        objdb.ByProcedure("Fill_TempPurchaseDetails", ParameterValue);


    }
  
    public void ClearTextBoxes()
    {
        dtgPurchaseDetailsEdit.Visible = false;
        dtgPurchaseDetails.Visible = true;
        txt_PurchaseInvoiceDate.Text = "";
        txt_PurchaseInvoiceNo.Text = "";
        drp_SupplierName.SelectedIndex = 0;
        txt_TotalInvoiceAmount.Text = "";
        txt_Batch_ID.Text = "";
        txt_BloodExpiryDate.Text = "";
        txt_BloodGroupQty.Text = "";
        txt_BloodGroupRate.Text = "";
        txt_BloodPakingDate.Text = "";
        txt_PacketQty.Text = "";
        
    }
    public void ClearPopUp()
    {
        txt_Batch_ID.Text = "";
        txt_BloodExpiryDate.Text = "";
        txt_BloodGroupQty.Text = "";
        txt_BloodGroupRate.Text = "";
        txt_BloodPakingDate.Text = "";
        txt_PacketQty.Text = "";
        drp_BGroupe_Type.SelectedIndex = 0;
        txtSegmentNo.Text = "";
        drp_BloodGroup_Name_List.SelectedIndex = 0;
    }
    protected void btnaddnew_Click(object sender, EventArgs e)
    {
       
        Session["Mode"] = "Save";
        Session["Sr_No"] = "0";
        Session["PurChildMode"] = "Save";
        Session["Total"] = "0";
        Session["C_H_Purchase_ID"] = "0";
        Session["C_Supplier_ID"] = "0";
        dtgPurchaseDetailsEdit.DataSource = null;
        dtgPurchaseDetailsEdit.DataBind();
        dtgPurchaseDetails.DataSource = null;
        dtgPurchaseDetails.DataBind();
        ModeType = 1;
        mltView.SetActiveView(vwDetail);
        txt_TotalInvoiceAmount.Text = "0";
        ClearTextBoxes();
       // objBl.Fill_Seach_DetailOrderBy("View_TempPurchaseDetails", dtgPurchaseDetails, "", "", "SR_No asc");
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
    protected void LinkButton1_Click(object sender, EventArgs e)
    {
        if (Session["Mode"].ToString() == "Edit")
        {
            Session["EditAndAdd"] = "true";
            Session["PurChildMode"] = "Save";
        }
        ModalPopupExtender.Show();
        
    }
    protected void btnokdetail_Click(object sender, EventArgs e)
    {

    }
    protected void CancelButton_Click(object sender, EventArgs e)
    {

        lblStatus.Text = "Add Mode";
        ClearPopUp();
    }

    protected void drpitemname_SelectedIndexChanged(object sender, EventArgs e)
    {

    }
    protected void CancelButton_Click1(object sender, EventArgs e)
    {

    }
   
    protected void dtgPurchaseDetails_ItemCommand(object source, DataGridCommandEventArgs e)
    {
        if (e.CommandName == "Select")
        {
            lblStatus.Text = "Edit Mode";
            DisplayDetails(e);
            ModalPopupExtender.Show();
            
        }
        if (e.CommandName == "Delete")
        {
            hdnParameterGroupId.Value = e.Item.Cells[2].Text.ToString();
            String SrNo=hdnParameterGroupId.Value.ToString();
            String C_H_Purchase_ID = "";
            String C_Supplier_ID = "";
           String P_Batch_ID=txt_Batch_ID.Text.ToString();
           String PBloodGroup_Name = "";
           String PBloodGroup_Qty = "0.0";
           String PBloodGroup_Qty_Unit ="0.0";
           String PBloodGroup_Packet_Qty = "0.0";
           String PBloodGroup_Packet_Unit = "";
           String PBloodGroup_Rate = "0.0";
           String P_Packing_Date = "1/1/2009";
           String P_Expriy_Date = "1/1/2009";
           String P_Remarks="";
           String P_UserID="";
           String Flag = "2";
           String BGTypeID = "";
           String BGType = "";
           String P_SegmentNo = "";
           String Charges_Type = "";
           String Supplier_Accept_Status = "";
       

           String ParameterValue = SrNo.ToString() + "|" + C_H_Purchase_ID + "|" + C_Supplier_ID + "|" + P_Batch_ID + "|" + PBloodGroup_Name + "|" + PBloodGroup_Qty + "|" + PBloodGroup_Qty_Unit + "|" + PBloodGroup_Packet_Qty + "|" + PBloodGroup_Packet_Unit + "|" + PBloodGroup_Rate + "|" + P_Packing_Date + "|" + P_Expriy_Date + "|" + P_Remarks + "|" + P_UserID + "|" + BGTypeID + "|" + BGType + "|" + P_SegmentNo + "|" + Charges_Type + "|" + Supplier_Accept_Status + "|" + Flag;

             objdb.ByProcedure("Fill_TempPurchaseDetails", ParameterValue);
            objBl.Fill_Seach_DetailOrderBy("View_TempPurchaseDetails", dtgPurchaseDetails, "", "", "SR_No asc");
        }


    }
    public void DisplayDetails(DataGridCommandEventArgs e)
    {
        txt_Batch_ID.Text = e.Item.Cells[3].Text.ToString();
        //drp_BloodGroup_Name_List.SelectedValue = e.Item.Cells[4];
        
        String BGType = e.Item.Cells[5].Text.ToString();
        ListItem BGTypeLI = drp_BGroupe_Type.Items.FindByText(BGType);
        int BGTypeInedex = drp_BGroupe_Type.Items.IndexOf(BGTypeLI);
        drp_BGroupe_Type.SelectedIndex = BGTypeInedex;

        txtSegmentNo.Text = e.Item.Cells[6].Text.ToString();

        String BGName = e.Item.Cells[7].Text.ToString();
        ListItem BGNameLI = drp_BloodGroup_Name_List.Items.FindByText(BGName);
        int BGNameInedex = drp_BloodGroup_Name_List.Items.IndexOf(BGNameLI);
        drp_BloodGroup_Name_List.SelectedIndex = BGNameInedex;



        txt_BloodGroupQty.Text = e.Item.Cells[8].Text.ToString();
        //drp_BloodGroupQTYUnit.SelectedValue = e.Item.Cells[6].Text.ToString();
        //drp_PacketUnit.SelectedValue = e.Item.Cells[7].Text.ToString();
        txt_PacketQty.Text = e.Item.Cells[10].Text.ToString();
        txt_BloodGroupRate.Text = e.Item.Cells[12].Text.ToString();
        txt_BloodPakingDate.Text = e.Item.Cells[13].Text.Substring(0, 10).ToString();
        txt_BloodExpiryDate.Text = e.Item.Cells[14].Text.Substring(0, 10).ToString();

        String ChargeType = e.Item.Cells[17].Text.ToString();
        if (ChargeType.ToUpper() == "FREE")
        {
            chkApplyCharges.Checked = false;
        }
        else
        {
            chkApplyCharges.Checked = true;
        }

        hdnModeType.Value = "2";
        hdnParameterGroupId.Value = e.Item.Cells[2].Text.Trim().Replace("&nbsp;", "");
        lblHeader.Text = "Purchase Details (Edit)";
        Session["BGRate"] = e.Item.Cells[12].Text;

    }
    protected void dtgPurchaseDetails_ItemDataBound(object sender, DataGridItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.SelectedItem || e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            imgbuttonEdit = (ImageButton)e.Item.Cells[0].FindControl("imgEditButton");
            imgbuttonDelete = (ImageButton)e.Item.Cells[1].FindControl("imgDeleteButton");
            imgbuttonDelete.Attributes["OnClick"] = "JavaScript:return ConfirmDelete('','Purchased Blood Group Entry')";
            imgbuttonEdit.Attributes["OnClick"] = "JavaScript:return ConfirmEdit('','Purchased Blood Group Entry')";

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
    protected void dtgPurchaseDetails_PageIndexChanged(object source, DataGridPageChangedEventArgs e)
    {

    }
    protected void OnColSortSelected(object source, DataGridSortCommandEventArgs e)
    {

    }
    public void FetchTempPurchasetable(DataGridCommandEventArgs e)
    {
        Session["Sr_No"] = e.Item.Cells[2].Text.ToString();
        String SrNo = "0";
        
        String C_H_Purchase_ID = e.Item.Cells[2].Text.ToString();
        String C_Supplier_ID = e.Item.Cells[3].Text.ToString();
        //String P_Batch_ID = "";
        //String PBloodGroup_Name = "";
        //String PBloodGroup_Qty = "0.0";
        //String PBloodGroup_Qty_Unit = "";
        //String PBloodGroup_Packet_Qty = "0.0";
        //String PBloodGroup_Packet_Unit = "";
        //String PBloodGroup_Rate = "0.0";
        //String P_Packing_Date = "1/1/2009";
        //String P_Expriy_Date = "1/1/2009";
        //String P_Remarks = "";
        //String P_UserID = "";
        //String Flag = "6";

        //  CODE TO FILL HEADER INFORAMTION ON EDIT

        txt_PurchaseInvoiceNo.Text = C_H_Purchase_ID;//e.Item.Cells[4].Text.ToString();
        txt_TotalInvoiceAmount.Text = e.Item.Cells[8].Text.ToString();
        String SupplierName = e.Item.Cells[5].Text.ToString();

        int Index = drp_SupplierName.Items.IndexOf(new ListItem(SupplierName, C_Supplier_ID));
        if (Index > 0)
        {
            drp_SupplierName.SelectedIndex = Index;
        }
        txt_PurchaseInvoiceDate.Text = e.Item.Cells[10].Text.Substring(0, e.Item.Cells[10].Text.LastIndexOf("/") + 5).ToString();
        
        //  CODE TO FILL HEADER INFORAMTION ON EDIT
        
        SrNo = hdnParameterGroupId.Value.ToString();
        //String ParameterValue = SrNo.ToString() + "|" + C_H_Purchase_ID + "|" + C_Supplier_ID + "|" + P_Batch_ID + "|" + PBloodGroup_Name + "|" + PBloodGroup_Qty + "|" + PBloodGroup_Qty_Unit + "|" + PBloodGroup_Packet_Qty + "|" + PBloodGroup_Packet_Unit + "|" + PBloodGroup_Rate + "|" + P_Packing_Date + "|" + P_Expriy_Date + "|" + P_Remarks + "|" + P_UserID + "|" + Flag;
        C_H_Purchase_ID = "'" + C_H_Purchase_ID + "'";
        objBl.Fill_Seach_DetailOrderBy("Purchase_Child", dtgPurchaseDetailsEdit, "C_H_Purchase_ID", "C_Supplier_ID", C_H_Purchase_ID, C_Supplier_ID, "SrNo asc");

        //Flag = "2";
        //ParameterValue = SrNo.ToString() + "|" + C_H_Purchase_ID + "|" + C_Supplier_ID + "|" + P_Batch_ID + "|" + PBloodGroup_Name + "|" + PBloodGroup_Qty + "|" + PBloodGroup_Qty_Unit + "|" + PBloodGroup_Packet_Qty + "|" + PBloodGroup_Packet_Unit + "|" + PBloodGroup_Rate + "|" + P_Packing_Date + "|" + P_Expriy_Date + "|" + P_Remarks + "|" + P_UserID + "|" + Flag;
        //objBl.Fill_Seach_DetailOrderBy("View_TempPurchaseDetails", dtgPurchaseDetails, "", "", "SR_No");
    }
    protected void dtgPurchaseMaster_ItemCommand(object source, DataGridCommandEventArgs e)
    {
        if (e.CommandName == "Select")
        {
          Session["Mode"] = "Edit";
          Session["C_H_Purchase_ID"] = e.Item.Cells[2].Text.ToString();
          Session["C_Supplier_ID"] = e.Item.Cells[3].Text.ToString();
          Session["Purchase_ID"] = e.Item.Cells[4].Text.ToString();
          Session["HPurchase_ID"] = e.Item.Cells[2].Text.ToString();
          Session["Supplier_ID"] = e.Item.Cells[3].Text.ToString();
          Session["Total"] = e.Item.Cells[8].Text.ToString();
          FetchTempPurchasetable(e);
          mltView.SetActiveView(vwDetail);
          dtgPurchaseDetails.Visible = false;
          dtgPurchaseDetailsEdit.Visible = true;
        }
        if (e.CommandName == "Delete")
        {
            String Purchase_ID = e.Item.Cells[4].Text.ToString();
            String HPurchase_ID ="";
               String Supplier_ID ="";
               String Supplier_Name ="";
             
              String  Purchase_Date ="1/1/2009";
              String TotalPrice ="0.0";
              String Remarks  ="";
              String BillEntry_Date ="1/1/2009";
              String Flag = "2";
              String Reason = "";
              String Supplier_Type_Status = "";
              String Supplier_Type = "";
              String UserName = "";

              String ParameterValue = Purchase_ID + "|" + HPurchase_ID + "|" + Supplier_ID + "|" + Supplier_Name + "|" + P_Hos_Lab_BloodBank_ID + "|" + PHos_Lab_BloodBank_Name + "|" + Purchase_Date + "|" + TotalPrice + "|" + Remarks + "|" + BillEntry_Date + "|" + Reason + "|" + Supplier_Type_Status + "|" + Supplier_Type + "|" + UserName + "|" +Flag;
            objdb.ByProcedure("Fill_Purchase_Purchase_Master", ParameterValue);
            objBl.Fill_Seach_DetailOrderBy("View_PurchaseMaster", dtgPurchaseMaster, "P_Hos_Lab_BloodBank_ID", "Supplier_Type", "'" + P_Hos_Lab_BloodBank_ID + "'", "'Supplier'", "Purchase_ID desc");

        }
    }

   

    public void DisplayDetailsOfMaster(DataGridCommandEventArgs e)
    {

    }
    protected void dtgPurchaseMaster_ItemDataBound(object sender, DataGridItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.SelectedItem || e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            imgbuttonEdit = (ImageButton)e.Item.Cells[0].FindControl("imgEditButton");
            imgbuttonDelete = (ImageButton)e.Item.Cells[1].FindControl("imgDeleteButton");
            imgbuttonDelete.Attributes["OnClick"] = "JavaScript:return ConfirmDelete('','Purchase Entry')";
            imgbuttonEdit.Attributes["OnClick"] = "JavaScript:return ConfirmEdit('','Purchase Entry')";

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
    protected void dtgPurchaseMaster_PageIndexChanged(object source, DataGridPageChangedEventArgs e)
    {

    }
    protected void dtgPurchaseMaster_SortCommand(object source, DataGridSortCommandEventArgs e)
    {

    }
    protected void dtgPurchaseMaster_Init(object sender, EventArgs e)
    {

    }
    protected void dtgPurchaseDetailsEdit_ItemCommand(object source, DataGridCommandEventArgs e)
    {
        if (e.CommandName == "Select")
        {
            lblStatus.Text = "Edit Mode";
            DisplayDetailsToEdit(e);
            ModalPopupExtender.Show();
        }

        if (e.CommandName == "Delete")
        {
            String SrNo = e.Item.Cells[2].Text.ToString();
            String Rate=e.Item.Cells[14].Text.ToString();
            String C_H_Purchase_ID = Session["C_H_Purchase_ID"].ToString();
            C_H_Purchase_ID = "'" + C_H_Purchase_ID + "'";
            String C_Supplier_ID = Session["C_Supplier_ID"].ToString();
            String P_Batch_ID = "";
            String PBloodGroup_Name = "";
            String PBloodGroup_Qty = "0.0";
            String PBloodGroup_Qty_Unit = "";
            String PBloodGroup_Packet_Qty = "0.0";
            String PBloodGroup_Packet_Unit = "";
            String PBloodGroup_Rate = "0.0";
            String P_Packing_Date = "1/1/2009";
            String P_Expriy_Date = "1/1/2009";
            String P_Remarks = "";
            String P_UserID = "";
            String Flag = "2";
            String BGTypeID = "";
            String BGType = "";
            String P_SegmentNo = "";
            String Charges_Type = "";
            String Supplier_Accept_Status = "";

            String ParameterValue = SrNo.ToString() + "|" + C_H_Purchase_ID + "|" + C_Supplier_ID + "|" + P_Batch_ID + "|" + PBloodGroup_Name + "|" + PBloodGroup_Qty + "|" + PBloodGroup_Qty_Unit + "|" + PBloodGroup_Packet_Qty + "|" + PBloodGroup_Packet_Unit + "|" + PBloodGroup_Rate + "|" + P_Packing_Date + "|" + P_Expriy_Date + "|" + P_Remarks + "|" + P_UserID + "|" + BGTypeID + "|" + BGType + "|" + P_SegmentNo + "|" + Charges_Type + "|" + Supplier_Accept_Status + "|" + Flag;
           // String ParameterValue = SrNo + "|" + C_H_Purchase_ID + "|" + C_Supplier_ID + "|" + P_Batch_ID + "|" + PBloodGroup_Name + "|" + PBloodGroup_Qty + "|" + PBloodGroup_Qty_Unit + "|" + PBloodGroup_Packet_Qty + "|" + PBloodGroup_Packet_Unit + "|" + PBloodGroup_Rate + "|" + P_Packing_Date + "|" + P_Expriy_Date + "|" + P_Remarks + "|" + P_UserID + "|" + Flag;
            objdb.ByProcedure("Fill_Purchase_Child", ParameterValue);

            objBl.Fill_Seach_DetailOrderBy("Purchase_Child", dtgPurchaseDetailsEdit, "C_H_Purchase_ID", "C_Supplier_ID", C_H_Purchase_ID, C_Supplier_ID, "SrNo asc");

            Session["Total"] = Convert.ToInt16(Session["Total"].ToString()) - Convert.ToInt16(Rate);
            txt_TotalInvoiceAmount.Text = Session["Total"].ToString();

        }
    }
    public void DisplayDetailsToEdit(DataGridCommandEventArgs e)
    {
        Session["PurChildMode"] = "Edit";
        Session["EditAndAdd"] = "false";
        Session["C_H_Purchase_ID"]=e.Item.Cells[3].Text.ToString();
        Session["C_Supplier_ID"]=e.Item.Cells[4].Text.ToString();
        Session["SrNo"] = e.Item.Cells[2].Text.ToString();
        Session["BGRate"] = e.Item.Cells[14].Text.ToString();
        txt_Batch_ID.Text = e.Item.Cells[5].Text.ToString();
        //drp_BloodGroup_Name_List.SelectedValue = e.Item.Cells[4];
        txt_BloodGroupQty.Text = e.Item.Cells[10].Text.ToString();
        //drp_BloodGroupQTYUnit.SelectedValue = e.Item.Cells[6].Text.ToString();
        //drp_PacketUnit.SelectedValue = e.Item.Cells[7].Text.ToString();
        txt_PacketQty.Text = e.Item.Cells[12].Text.ToString();
        txt_BloodGroupRate.Text = e.Item.Cells[14].Text.ToString();
        txt_BloodPakingDate.Text = e.Item.Cells[15].Text.Substring(0, 10).ToString();
        txt_BloodExpiryDate.Text = e.Item.Cells[16].Text.Substring(0, 10).ToString();

        String BGName = e.Item.Cells[9].Text.ToString();
         ListItem BGNameLI = drp_BloodGroup_Name_List.Items.FindByText(BGName);
        int BGNameIndex=drp_BloodGroup_Name_List.Items.IndexOf(BGNameLI);
        drp_BloodGroup_Name_List.SelectedIndex=BGNameIndex;


        String BGType = e.Item.Cells[7].Text.ToString();
        ListItem BGTypeLI = drp_BGroupe_Type.Items.FindByText(BGType);
        int BGTypeInedex = drp_BGroupe_Type.Items.IndexOf(BGTypeLI);
        drp_BGroupe_Type.SelectedIndex = BGTypeInedex;

        txtSegmentNo.Text = e.Item.Cells[8].Text.ToString();

        String ChargeType = e.Item.Cells[19].Text.ToString();
        if (ChargeType.ToUpper() == "FREE")
        {
            chkApplyCharges.Checked = false;
        }
        else
        {
            chkApplyCharges.Checked = true;
        }

     //   hdnModeType.Value = "2";
        hdnParameterGroupId.Value = e.Item.Cells[2].Text.Trim().Replace("&nbsp;", "");
        lblHeader.Text = "Purchase Details (Edit)";
    }
    protected void dtgPurchaseMaster_SelectedIndexChanged(object sender, EventArgs e)
    {
        dtgPurchaseDetails.Visible = false;

    }

    protected void rbtnDonor_CheckedChanged(object sender, EventArgs e)
    {
        
    }

   
    protected void dtgPurchaseDetails_SelectedIndexChanged(object sender, EventArgs e)
    {

    }
    protected void OkButton_Click(object sender, ImageClickEventArgs e)
    {
        if (Page.IsValid)
        {
            String SrNo = "0";
            String C_H_Purchase_ID = "";
            String C_Supplier_ID = "";
            String P_Batch_ID = txt_Batch_ID.Text.ToString();
            String PBloodGroup_Name = drp_BloodGroup_Name_List.SelectedItem.Text.ToString();
            String PBloodGroup_Qty = txt_BloodGroupQty.Text.ToString();
            String PBloodGroup_Qty_Unit = drp_BloodGroupQTYUnit.SelectedItem.Text.ToString();
            String PBloodGroup_Packet_Qty = "1";
            String PBloodGroup_Packet_Unit = "ml";
            String PBloodGroup_Rate = txt_BloodGroupRate.Text.ToString();
            String P_Packing_Date = txt_BloodPakingDate.Text.ToString();
            String P_Expriy_Date = txt_BloodExpiryDate.Text.ToString();
            String P_Remarks = "";
            String P_UserID = "";
            String Flag = "0";
            String Stock_ID = "0";
            String B_Hos_Lab_BloodBank_ID = P_Hos_Lab_BloodBank_ID;
            String B_Hos_Lab_BloodBank_Name = PHos_Lab_BloodBank_Name;
            String Stock_Entry_Date = DateTime.Now.Date.ToString();
            String Status = "Pending";


            String BGTypeID = drp_BGroupe_Type.SelectedValue.ToString();
            String BGType = drp_BGroupe_Type.SelectedItem.Text.ToString();
            String P_SegmentNo = txtSegmentNo.Text.ToString();
            String Charges_Type = "";
            if (chkApplyCharges.Checked == true)
                Charges_Type = "Payable";
            else
                Charges_Type = "Free";

            String Supplier_Accept_Status = "Pending";
            String SalesChargesType = "";



            if (Session["EditAndAdd"].ToString() == "true" && Session["PurChildMode"].ToString() == "Save")
            {
                Flag = "0";
                C_H_Purchase_ID = Session["C_H_Purchase_ID"].ToString();
                //C_H_Purchase_ID = "'" + C_H_Purchase_ID + "'";
                C_Supplier_ID = Session["C_Supplier_ID"].ToString();
                String ParameterValue = SrNo.ToString() + "|" + C_H_Purchase_ID + "|" + C_Supplier_ID + "|" + P_Batch_ID + "|" + PBloodGroup_Name + "|" + PBloodGroup_Qty + "|" + PBloodGroup_Qty_Unit + "|" + PBloodGroup_Packet_Qty + "|" + PBloodGroup_Packet_Unit + "|" + PBloodGroup_Rate + "|" + P_Packing_Date + "|" + P_Expriy_Date + "|" + P_Remarks + "|" + P_UserID + "|" + BGTypeID + "|" + BGType + "|" + P_SegmentNo + "|" + Charges_Type + "|" + Supplier_Accept_Status + "|" + Flag;
                objdb.ByProcedure("[Fill_Purchase_Child]", ParameterValue);

                SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["BPCS"].ToString());
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "select max(SrNo) from Purchase_Child";
                cmd.Connection = con;
                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = cmd;
                DataSet ds = new DataSet();
                da.Fill(ds);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    SrNo = ds.Tables[0].Rows[0].ItemArray[0].ToString();
                }

                C_H_Purchase_ID = "'" + C_H_Purchase_ID + "'";
                ParameterValue = SrNo + "|" + Stock_ID + "|" + P_Batch_ID + "|" + B_Hos_Lab_BloodBank_ID + "|" + B_Hos_Lab_BloodBank_Name + "|" + PBloodGroup_Name + "|" + PBloodGroup_Qty + "|" + PBloodGroup_Qty_Unit + "|" + PBloodGroup_Packet_Qty + "|" + PBloodGroup_Packet_Unit + "|" + P_Packing_Date + "|" + P_Expriy_Date + "|" + P_UserID + "|" + Stock_Entry_Date + "|" + Status + "|" + PBloodGroup_Rate + "|" + BGTypeID + "|" + BGType + "|" + P_SegmentNo + "|" + Charges_Type + "|" + SalesChargesType + "|" + Flag;
                //ParameterValue = SrNo + "|" + Stock_ID + "|" + P_Batch_ID + "|" + B_Hos_Lab_BloodBank_ID + "|" + B_Hos_Lab_BloodBank_Name + "|" + PBloodGroup_Name + "|" + PBloodGroup_Qty + "|" + PBloodGroup_Qty_Unit + "|" + PBloodGroup_Packet_Qty + "|" + PBloodGroup_Packet_Unit + "|" + P_Packing_Date + "|" + P_Expriy_Date + "|" + P_UserID + "|" + Stock_Entry_Date + "|" + Status + "|" + PBloodGroup_Rate + "|" + Flag;
                objdb.ByProcedure("Fill_BloodBank_Stock_Master", ParameterValue);
                objBl.Fill_Seach_DetailOrderBy("Purchase_Child", dtgPurchaseDetailsEdit, "C_H_Purchase_ID", "C_Supplier_ID", C_H_Purchase_ID, C_Supplier_ID, "SrNo asc");
                int Total = Convert.ToInt16(Session["Total"].ToString()) + Convert.ToInt16(txt_BloodGroupRate.Text);
                Session["Total"] = Total.ToString();
                ModalPopupExtender.Hide();
            }


            if (Session["PurChildMode"].ToString() == "Edit" && Session["EditAndAdd"].ToString() == "false")
            {

                Flag = "1";
                C_H_Purchase_ID = Session["C_H_Purchase_ID"].ToString();
                C_Supplier_ID = Session["C_Supplier_ID"].ToString();
                SrNo = hdnParameterGroupId.Value.ToString();
                String ParameterValue = SrNo.ToString() + "|" + C_H_Purchase_ID + "|" + C_Supplier_ID + "|" + P_Batch_ID + "|" + PBloodGroup_Name + "|" + PBloodGroup_Qty + "|" + PBloodGroup_Qty_Unit + "|" + PBloodGroup_Packet_Qty + "|" + PBloodGroup_Packet_Unit + "|" + PBloodGroup_Rate + "|" + P_Packing_Date + "|" + P_Expriy_Date + "|" + P_Remarks + "|" + P_UserID + "|" + BGTypeID + "|" + BGType + "|" + P_SegmentNo + "|" + Charges_Type + "|" + Supplier_Accept_Status + "|" + Flag;
                objdb.ByProcedure("[Fill_Purchase_Child]", ParameterValue);


                C_H_Purchase_ID = Session["C_H_Purchase_ID"].ToString();
                C_H_Purchase_ID = "'" + C_H_Purchase_ID + "'";
                C_Supplier_ID = Session["C_Supplier_ID"].ToString();

                objBl.Fill_Seach_DetailOrderBy("Purchase_Child", dtgPurchaseDetailsEdit, "C_H_Purchase_ID", "C_Supplier_ID", C_H_Purchase_ID, C_Supplier_ID, "SrNo asc");

                SrNo = Session["SrNo"].ToString();
                ParameterValue = SrNo.ToString() + "|" + C_H_Purchase_ID + "|" + C_Supplier_ID + "|" + P_Batch_ID + "|" + PBloodGroup_Name + "|" + PBloodGroup_Qty + "|" + PBloodGroup_Qty_Unit + "|" + PBloodGroup_Packet_Qty + "|" + PBloodGroup_Packet_Unit + "|" + PBloodGroup_Rate + "|" + P_Packing_Date + "|" + P_Expriy_Date + "|" + P_Remarks + "|" + P_UserID + "|" + Flag;
                SrNo = Session["SrNo"].ToString();
                //String Stock_ID="0";
                //String B_Hos_Lab_BloodBank_ID = "2";
                //String B_Hos_Lab_BloodBank_Name = "BBName";
                //String Stock_Entry_Date = DateTime.Now.Date.ToString();
                //String Status = "Pending";


                ParameterValue = SrNo + "|" + Stock_ID + "|" + P_Batch_ID + "|" + B_Hos_Lab_BloodBank_ID + "|" + B_Hos_Lab_BloodBank_Name + "|" + PBloodGroup_Name + "|" + PBloodGroup_Qty + "|" + PBloodGroup_Qty_Unit + "|" + PBloodGroup_Packet_Qty + "|" + PBloodGroup_Packet_Unit + "|" + P_Packing_Date + "|" + P_Expriy_Date + "|" + P_UserID + "|" + Stock_Entry_Date + "|" + Status + "|" + PBloodGroup_Rate + "|" + BGTypeID + "|" + BGType + "|" + P_SegmentNo + "|" + Charges_Type + "|" + SalesChargesType + "|" + Flag;
                //ParameterValue = SrNo + "|" + Stock_ID + "|" + P_Batch_ID + "|" + B_Hos_Lab_BloodBank_ID + "|" + B_Hos_Lab_BloodBank_Name + "|" + PBloodGroup_Name + "|" + PBloodGroup_Qty + "|" + PBloodGroup_Qty_Unit + "|" + PBloodGroup_Packet_Qty + "|" + PBloodGroup_Packet_Unit + "|" + P_Packing_Date + "|" + P_Expriy_Date + "|" + P_UserID + "|" + Stock_Entry_Date + "|" + Status + "|" + PBloodGroup_Rate + "|" + Flag;
                objdb.ByProcedure("Fill_BloodBank_Stock_Master", ParameterValue);

                Session["PurChildMode"] = "Save";
                int Total = Convert.ToInt16(txt_BloodGroupRate.Text) - Convert.ToInt16(Session["BGRate"].ToString()) + Convert.ToInt16(Session["Total"].ToString());
                Session["Total"] = Total.ToString();
                txt_TotalInvoiceAmount.Text = Total.ToString();
                ModalPopupExtender.Hide();

            }
            else
            {
                if (dtgPurchaseDetails.Visible)
                {
                    if (hdnModeType.Value == "2")
                    {
                        Flag = "1";
                        SrNo = hdnParameterGroupId.Value.ToString();
                        String ParameterValue = SrNo.ToString() + "|" + C_H_Purchase_ID + "|" + C_Supplier_ID + "|" + P_Batch_ID + "|" + PBloodGroup_Name + "|" + PBloodGroup_Qty + "|" + PBloodGroup_Qty_Unit + "|" + PBloodGroup_Packet_Qty + "|" + PBloodGroup_Packet_Unit + "|" + PBloodGroup_Rate + "|" + P_Packing_Date + "|" + P_Expriy_Date + "|" + P_Remarks + "|" + P_UserID + "|" + BGTypeID + "|" + BGType + "|" + P_SegmentNo + "|" + Charges_Type + "|" + Supplier_Accept_Status + "|" + Flag;
                        objdb.ByProcedure("Fill_TempPurchaseDetails", ParameterValue);
                        objBl.Fill_Seach_DetailOrderBy("View_TempPurchaseDetails", dtgPurchaseDetails, "", "", "SR_No asc");
                        int Total = Convert.ToInt16(Session["Total"].ToString()) - Convert.ToInt16(Session["BGRate"].ToString()) + Convert.ToInt16(txt_BloodGroupRate.Text);
                        Session["Total"] = Total.ToString();
                        txt_TotalInvoiceAmount.Text = Total.ToString();
                        ModalPopupExtender.Hide();
                        hdnModeType.Value = "1";
                    }
                    else
                    {
                        String ParameterValue = SrNo.ToString() + "|" + C_H_Purchase_ID + "|" + C_Supplier_ID + "|" + P_Batch_ID + "|" + PBloodGroup_Name + "|" + PBloodGroup_Qty + "|" + PBloodGroup_Qty_Unit + "|" + PBloodGroup_Packet_Qty + "|" + PBloodGroup_Packet_Unit + "|" + PBloodGroup_Rate + "|" + P_Packing_Date + "|" + P_Expriy_Date + "|" + P_Remarks + "|" + P_UserID + "|" + BGTypeID + "|" + BGType + "|" + P_SegmentNo + "|" + Charges_Type + "|" + Supplier_Accept_Status + "|" + Flag;
                        objdb.ByProcedure("Fill_TempPurchaseDetails", ParameterValue);
                        objBl.Fill_Seach_DetailOrderBy("View_TempPurchaseDetails", dtgPurchaseDetails, "", "", "SR_No asc");
                        int Total = Convert.ToInt16(Session["Total"].ToString()) + Convert.ToInt16(txt_BloodGroupRate.Text);
                        //UpdatePanelHeader.Update();
                        Session["Total"] = Total.ToString();
                        txt_TotalInvoiceAmount.Text = Total.ToString();

                        ModalPopupExtender.Hide();

                    }
                }
            }
            lblStatus.Text = "Add Mode";
            ClearPopUp();
        }
    }
    protected void btnsave_Click(object sender, ImageClickEventArgs e)
    {
        String Purchase_ID = "0";
        String HPurchase_ID = GenerateHospitalPurchaseID();
        // HPurchase_ID = "'" + HPurchase_ID + "'";
        String Supplier_ID = drp_SupplierName.SelectedValue.ToString();
        String Supplier_Name = drp_SupplierName.SelectedItem.Text.ToString();

        String Purchase_Date = txt_PurchaseInvoiceDate.Text.ToString();
        String TotalPrice = Session["Total"].ToString();
        String Remarks = "Remark";
        String BillEntry_Date = "1/1/2009";
        String Flag = "0";
        String ParameterValue = "";
        String C_H_Purchase_ID = "";
        String C_Supplier_ID = "";
        String Reason = txtReason.Text.ToString();

        String SrNo = "0";
        String P_Batch_ID = "";
        String PBloodGroup_Name = "";
        String PBloodGroup_Qty = "0.0";
        String PBloodGroup_Qty_Unit = "";
        String PBloodGroup_Packet_Qty = "0.0";
        String PBloodGroup_Packet_Unit = "";
        String PBloodGroup_Rate = "0.0";
        String P_Packing_Date = "1/1/2009";
        String P_Expriy_Date = "1/1/2009";
        String P_Remarks = "";
        String P_UserID = "";

        String BGTypeID = "";
        String BGType = "";
        String P_SegmentNo = "";
        String Charges_Type = "";
        String Supplier_Accept_Status = "Clear";
        String Supplier_Type_Status = "Pending";
        String Supplier_Type = "Supplier";


        if (Session["Mode"].ToString() == "Edit")
        {
            Flag = "1";
            Purchase_ID = Session["Purchase_ID"].ToString();
            //prasad 


            ParameterValue = Purchase_ID + "|" + HPurchase_ID + "|" + Supplier_ID + "|" + Supplier_Name + "|" + P_Hos_Lab_BloodBank_ID + "|" + PHos_Lab_BloodBank_Name + "|" + Purchase_Date + "|" + TotalPrice + "|" + Remarks + "|" + BillEntry_Date + "|" + Reason + "|" + Supplier_Accept_Status + "|" + Supplier_Type + "|" + UserName + "|" + Flag;
            objdb.ByProcedure("Fill_Purchase_Purchase_Master", ParameterValue);


            HPurchase_ID = "'" + Session["C_H_Purchase_ID"].ToString() + "'";
            Supplier_ID = Session["Supplier_ID"].ToString();
            // Supplier_ID = "'" + Supplier_ID + "'";
            objBl.Fill_Seach_DetailOrderBy("Purchase_Child", dtgPurchaseDetailsEdit, "C_H_Purchase_ID", "C_Supplier_ID", HPurchase_ID, Supplier_ID, "SrNo asc");

            txt_TotalInvoiceAmount.Text = TotalPrice;

        }

        HPurchase_ID = HPurchase_ID.Replace("'", "");

        ParameterValue = Purchase_ID + "|" + HPurchase_ID + "|" + Supplier_ID + "|" + Supplier_Name + "|" + P_Hos_Lab_BloodBank_ID + "|" + PHos_Lab_BloodBank_Name + "|" + Purchase_Date + "|" + TotalPrice + "|" + Remarks + "|" + BillEntry_Date + "|" + Reason + "|" + Supplier_Accept_Status + "|" + Supplier_Type + "|" + UserName + "|" + Flag;
        String Session1 = Session["Mode"].ToString();
        if (Session["Mode"].ToString() == "Save")
        {
            objdb.ByProcedure("Fill_Purchase_Purchase_Master", ParameterValue);
            objBl.Fill_Seach_DetailOrderBy("View_PurchaseMaster", dtgPurchaseMaster, "P_Hos_Lab_BloodBank_ID", "Supplier_Type", "'" + P_Hos_Lab_BloodBank_ID + "'", "'Supplier'", "Purchase_ID desc");
            txt_TotalInvoiceAmount.Text = TotalPrice;

            int MaxCount = 0;
            SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["BPCS"].ToString());
            SqlDataAdapter da = new SqlDataAdapter(("select max(Purchase_ID) from Purchase_Master where Supplier_Type='Supplier'"), con);
            DataSet ds = new DataSet();
            da.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                MaxCount = Convert.ToInt16(ds.Tables[0].Rows[0].ItemArray[0].ToString());
            }



            SqlDataAdapter da1 = new SqlDataAdapter("select HPurchase_ID,Supplier_ID from Purchase_Master where Purchase_ID=" + MaxCount, con);
            DataSet ds1 = new DataSet();
            da1.Fill(ds1);
            if (ds1.Tables[0].Rows.Count > 0)
            {
                C_H_Purchase_ID = ds1.Tables[0].Rows[0].ItemArray[0].ToString();
                C_Supplier_ID = ds1.Tables[0].Rows[0].ItemArray[1].ToString();
            }


            Flag = "4";

            SrNo = hdnParameterGroupId.Value.ToString();
            ParameterValue = SrNo.ToString() + "|" + C_H_Purchase_ID + "|" + C_Supplier_ID + "|" + P_Batch_ID + "|" + PBloodGroup_Name + "|" + PBloodGroup_Qty + "|" + PBloodGroup_Qty_Unit + "|" + PBloodGroup_Packet_Qty + "|" + PBloodGroup_Packet_Unit + "|" + PBloodGroup_Rate + "|" + P_Packing_Date + "|" + P_Expriy_Date + "|" + P_Remarks + "|" + P_UserID + "|" + BGTypeID + "|" + BGType + "|" + P_SegmentNo + "|" + Charges_Type + "|" + Supplier_Accept_Status + "|" + Flag;
            objdb.ByProcedure("Fill_TempPurchaseDetails", ParameterValue);
            //objBl.Fill_Seach_DetailOrderBy("View_TempPurchaseDetails", dtgPurchaseDetails, "", "", "SR_No asc");


            objdb.ByProcedure("Fill_Purchase_Child", ParameterValue);

            FillStockMaster();



            Flag = "5";
            ParameterValue = SrNo.ToString() + "|" + C_H_Purchase_ID + "|" + C_Supplier_ID + "|" + P_Batch_ID + "|" + PBloodGroup_Name + "|" + PBloodGroup_Qty + "|" + PBloodGroup_Qty_Unit + "|" + PBloodGroup_Packet_Qty + "|" + PBloodGroup_Packet_Unit + "|" + PBloodGroup_Rate + "|" + P_Packing_Date + "|" + P_Expriy_Date + "|" + P_Remarks + "|" + P_UserID + "|" + BGTypeID + "|" + BGType + "|" + P_SegmentNo + "|" + Charges_Type + "|" + Supplier_Accept_Status + "|" + Flag;
            objdb.ByProcedure("Fill_TempPurchaseDetails", ParameterValue);

            objBl.Fill_Seach_DetailOrderBy("View_PurchaseMaster", dtgPurchaseMaster, "P_Hos_Lab_BloodBank_ID", "Supplier_Type", "'" + P_Hos_Lab_BloodBank_ID + "'", "'Supplier'", "Purchase_ID desc");
        }
    }
    protected void btnback_Click(object sender, ImageClickEventArgs e)
    {
        ModeType = 0;
        Enable_disable_View(ModeType);
        ClearTempData();
        objBl.Fill_Seach_DetailOrderBy("View_PurchaseMaster", dtgPurchaseMaster, "P_Hos_Lab_BloodBank_ID", "Supplier_Type", "'" + P_Hos_Lab_BloodBank_ID + "'", "'Supplier'", "Purchase_ID desc");
    }
}
