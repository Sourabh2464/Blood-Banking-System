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

public partial class Donor : System.Web.UI.Page
{
    ImageButton imgbuttonEdit = new ImageButton();
    ImageButton imgbuttonDelete = new ImageButton();
    int itemCounter;
    Boolean itemFound;
    Database objdb;
    MainClass objBl = new MainClass();
    public static int ModeType;
    String  D_Hos_ID="2";
    String  D_Hos_Name="RH";
    String Supplier_ID = "17";
    String Supplier_Name = "pp";
    String P_Hos_Lab_BloodBank_ID = "2";
    String PHos_Lab_BloodBank_Name = "BBName";
    String HospitalInitial = "RH";
    String UserName = "chetan";
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            Manager.DbType = "mssql";
            objdb = Manager.CreateDatabase(ConfigurationManager.ConnectionStrings["BPCS"].ToString());
            if (!IsPostBack)
            {
                P_Hos_Lab_BloodBank_ID = Session["Hospital_ID"].ToString();
                PHos_Lab_BloodBank_Name = Session["Hospital_Name"].ToString();

                Session["DonorChildMode"] = "Save";
                Session["DonorMasterMode"] = "Save";
                objBl.Fill_Seach_DetailOrderBy("View_OnlyDonorsFromPurchase_Master", dtgPurchaseMaster, "P_Hos_Lab_BloodBank_ID", P_Hos_Lab_BloodBank_ID, "Purchase_ID desc");
                BindBloodGroup();
                BindBGType();

                OkButton.Attributes["OnClick"] = "JavaScript:return DonorValidationOnOk()";
                btnsave.Attributes["OnClick"] = "JavaScript:return DonorValidationOnSave()";
                btnSaveDonor.Attributes["OnClick"] = "JavaScript:return DonorInformationValidationOnSave()";
                txtSegmentNo.Attributes.Add("onkeypress", "varifyIntiger(event,document.getElementById('" + txtSegmentNo.ClientID + "').value)");
                txt_Age.Attributes.Add("onkeypress", "varifyIntiger(event,document.getElementById('" + txt_Age.ClientID + "').value)");
                txt_BloodGroupQty.Attributes.Add("onkeypress", "check_float(event,document.getElementById('" + txt_BloodGroupQty.ClientID + "').value)");
                txt_PacketQty.Attributes.Add("onkeypress", "check_float(event,document.getElementById('" + txt_PacketQty.ClientID + "').value)");
                txt_BloodGroupRate.Attributes.Add("onkeypress", "check_float(event,document.getElementById('" + txt_BloodGroupRate.ClientID + "').value)");
                EnableDisableFinalSave();

            }
            else
            {
                P_Hos_Lab_BloodBank_ID = Session["Hospital_ID"].ToString();
                PHos_Lab_BloodBank_Name = Session["Hospital_Name"].ToString();
            }
        }
        catch (Exception Ex)
        {
        }

    }

    public void EnableDisableFinalSave()
    {
        //try
        //{
        //    if ((dtgPurchaseDetails.Items.Count > 0 && lnkUpdateDonorDetails.Enabled) || Session["DonorMasterMode"].ToString() == "Edit")
        //    {
        //        btnsave.Enabled = true;
        //        btnsave.ToolTip = "Please Click to save the record";
        //    }
        //    else
        //    {
        //        btnsave.Enabled = false;
        //        btnsave.ToolTip = "Please Add Some Entries By Clicking 'Add Details' Link To Save This Transcation";
        //    }
        //}
        //catch (Exception Ex)
        //{
        //}

    }
    public void BindBGType()
    {

        objBl.Fill_Seach_ListValues("View_BGType_Master", drp_BGroupe_Type, "BGTypeID,BGType", " ", "-", "BGTypeID", "-Select-");
    }

    public void BindBloodGroup()
    {

        objBl.Fill_Seach_ListValues("View_BloodGroupMaster", drp_BloodGroup_Name_List, "Blood_ID,Blood_Name", " ", "-", "Blood_Name", "-Select-");

    }
    public String GenerateHospitalPurchaseID()
    {
        try
        {
            SqlDataAdapter da = new SqlDataAdapter();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "select Max(Purchase_ID) from Purchase_Master where P_Hos_Lab_BloodBank_ID=" + P_Hos_Lab_BloodBank_ID + "and Supplier_Type='Donor'";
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


            String PurchaseID = P_Hos_Lab_BloodBank_ID + "/D-" + HospitalInitial + "/" + Count;
            return PurchaseID;
        }
        catch (Exception Ex)
        {
            return "";
        }
    }
    
   
  
    
    protected void dtgPurchaseMaster_Init(object sender, EventArgs e)
    {

    }
    protected void dtgPurchaseMaster_ItemCommand(object source, DataGridCommandEventArgs e)
    {
        try
        {
            if (e.CommandName == "Select")
            {
                lnkUpdateDonorDetails.Enabled = true;
                lnkAdddonorDetails.Enabled = false;
                lnkAddBloodDetails.Enabled = false;
                Session["DonorMasterMode"] = "Edit";
                Session["DonorHPurchase_ID"] = e.Item.Cells[2].Text.ToString();
                Session["DonorSupplier_ID"] = e.Item.Cells[3].Text.ToString();
                FetchDetailsToEdit(e);
                dtgPurchaseDetailsEdit.Visible = true;
                dtgPurchaseDetails.Visible = false;
                EnableDisableFinalSave();
            }
            if (e.CommandName == "Delete")
            {
                String Purchase_ID = e.Item.Cells[4].Text.ToString();
                String HPurchase_ID = "";
                String Supplier_ID = "";
                String Supplier_Name = "";
                String P_Hos_Lab_BloodBank_ID = "";
                String PHos_Lab_BloodBank_Name = "";
                String Purchase_Date = "1/1/2009";
                String TotalPrice = "0.0";
                String Remarks = "";
                String BillEntry_Date = "1/1/2009";
                String Flag = "2";
                String Reason = "";
                String Supplier_Type_Status = "";
                String Supplier_Type = "";
                String UserName = "";

                String ParameterValue = Purchase_ID + "|" + HPurchase_ID + "|" + Supplier_ID + "|" + Supplier_Name + "|" + P_Hos_Lab_BloodBank_ID + "|" + PHos_Lab_BloodBank_Name + "|" + Purchase_Date + "|" + TotalPrice + "|" + Remarks + "|" + BillEntry_Date + "|" + Reason + "|" + Supplier_Type_Status + "|" + Supplier_Type + "|" + UserName + "|" + Flag;
                objdb.ByProcedure("Fill_Purchase_Purchase_Master", ParameterValue);
                objBl.Fill_Seach_DetailOrderBy("View_PurchaseMaster", dtgPurchaseMaster, "Supplier_Type", "Donor", "Purchase_ID desc");
            }
        }
        catch (Exception Ex)
        {
        }
    }
    public void FetchDetailsToEdit(DataGridCommandEventArgs e)
    {
        try
        {
            String C_H_Purchase_ID = e.Item.Cells[2].Text.ToString();

            /* REPLACE THIS LINE AFTER SUPPLIER MASTER COMPLETES (NOT SURE TO REPLACE THIS OR NOT)
                C_Supplier_ID = Session["DonorMaxID"].ToString();
             */
            C_H_Purchase_ID = "'" + C_H_Purchase_ID + "'";
            String C_Supplier_ID = e.Item.Cells[3].Text.ToString();
            Session["DonorIDToEdit"] = C_Supplier_ID.ToString();
            Session["DonorNameToEdit"] = e.Item.Cells[5].Text.ToString();
            Session["HPurchase_ID"] = C_H_Purchase_ID;
            Session["Purchase_ID"] = e.Item.Cells[4].Text.ToString();
            txt_PurchaseInvoiceDate.Text = e.Item.Cells[7].Text.Substring(0, e.Item.Cells[7].Text.LastIndexOf("/") + 5);
            objBl.Fill_Seach_DetailOrderBy("Purchase_Child", dtgPurchaseDetailsEdit, "C_H_Purchase_ID", "C_Supplier_ID", C_H_Purchase_ID, C_Supplier_ID, "SrNo asc");

            SqlDataAdapter da = new SqlDataAdapter();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "select DonorChild_ID from Donor_Child where DC_Donor_id=" + C_Supplier_ID;
            cmd.Connection = new SqlConnection(ConfigurationManager.ConnectionStrings["BPCS"].ToString());
            da.SelectCommand = cmd;
            DataSet ds = new DataSet();
            da.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                lnkAdddonorDetails.Enabled = false;
                lnkUpdateDonorDetails.Enabled = true;


            }
            else
            {
                lnkAdddonorDetails.Enabled = true;
                lnkUpdateDonorDetails.Enabled = false;
            }

            mltView.SetActiveView(vwDetail);
        }
        catch (Exception Ex)
        {
        }
    }
    protected void dtgPurchaseMaster_ItemDataBound(object sender, DataGridItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.SelectedItem || e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            imgbuttonEdit = (ImageButton)e.Item.Cells[0].FindControl("imgEditButton");
            imgbuttonDelete = (ImageButton)e.Item.Cells[1].FindControl("imgDeleteButton");
            imgbuttonDelete.Attributes["OnClick"] = "JavaScript:return ConfirmDelete('" + e.Item.Cells[5].Text.Replace("'", "\\'").Trim() + "','Donor')";
            imgbuttonEdit.Attributes["OnClick"] = "JavaScript:return ConfirmEdit('" + e.Item.Cells[5].Text.Replace("'", "\\'").Trim() + "','Donor')";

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
    protected void dtgPurchaseMaster_SelectedIndexChanged(object sender, EventArgs e)
    {

    }
    protected void dtgPurchaseMaster_SortCommand(object source, DataGridSortCommandEventArgs e)
    {

    }

    protected void lnkAdddonorDetails_Click(object sender, EventArgs e)
    {
        try
        {
            mltView.ActiveViewIndex = 2;
            ClearDonorInforamtion();
            Session["UpdateDonorDetails"] = "Save";
        }
        catch (Exception Ex)
        {
        }
        
    }
   
    protected void lnkAddBloodDetails_Click(object sender, EventArgs e)
    {
        ModalPopupExtender.Show();

    }
   
    protected void dtgPurchaseDetailsEdit_ItemCommand(object source, DataGridCommandEventArgs e)
    {
        try
        {
            if (e.CommandName == "Select")
            {
                lblStatus.Text = "Edit Mode";
                Session["DonorChildMode"] = "Edit";
                DisplayDetailsToEdit(e);
                ModalPopupExtender.Show();
            }

            if (e.CommandName == "Delete")
            {
                String SrNo = e.Item.Cells[2].Text.ToString();
                String Rate = e.Item.Cells[14].Text.ToString();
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

                //    Session["Total"] = Convert.ToInt16(Session["Total"].ToString()) - Convert.ToInt16(Rate);
                // txt_TotalInvoiceAmount.Text = Session["Total"].ToString();

            }
        }
        catch (Exception Ex)
        {
        }
    }
    public void DisplayDetailsToEdit(DataGridCommandEventArgs e)
    {
        try
        {
            Session["DonorChildMode"] = "Edit";
            Session["C_H_Purchase_ID"] = e.Item.Cells[3].Text.ToString();
            Session["C_Supplier_ID"] = e.Item.Cells[4].Text.ToString();
            Session["SrNo"] = e.Item.Cells[2].Text.ToString();
            Session["BGRate"] = e.Item.Cells[14].Text.ToString();
            txt_Batch_ID.Text = e.Item.Cells[5].Text.ToString();
            //drp_BloodGroup_Name_List.SelectedValue = e.Item.Cells[4];
            txt_BloodGroupQty.Text = e.Item.Cells[10].Text.ToString();
            //drp_BloodGroupQTYUnit.SelectedValue = e.Item.Cells[6].Text.ToString();
            //drp_PacketUnit.SelectedValue = e.Item.Cells[7].Text.ToString();
            txt_PacketQty.Text = e.Item.Cells[12].Text.ToString();
            txt_BloodGroupRate.Text = e.Item.Cells[14].Text.ToString();
            txt_DateofBirth.Text = e.Item.Cells[15].Text.Substring(0, 10).ToString();
            txt_BloodExpiryDate.Text = e.Item.Cells[16].Text.Substring(0, 10).ToString();
            txt_BloodPakingDate.Text = e.Item.Cells[15].Text.Substring(0, 10).ToString();
            String BGName = e.Item.Cells[9].Text.ToString();
            ListItem BGNameLI = drp_BloodGroup_Name_List.Items.FindByText(BGName);
            int BGNameIndex = drp_BloodGroup_Name_List.Items.IndexOf(BGNameLI);
            drp_BloodGroup_Name_List.SelectedIndex = BGNameIndex;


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
        catch (Exception Ex)
        {
        }
    }
  
    public void ClearPopUp()
    {
        txt_Batch_ID.Text = "";
        txt_BloodPakingDate.Text = "";
        txt_BloodExpiryDate.Text = "";
        txt_BloodGroupQty.Text = "";
        txt_BloodGroupRate.Text = "";
        txt_DateofBirth.Text = "";
        //txt_PacketQty.Text = "";
        drp_BGroupe_Type.SelectedIndex = 0;
        txtSegmentNo.Text = "";
        drp_BloodGroup_Name_List.SelectedIndex = 0;
    }
    protected void dtgPurchaseDetails_SelectedIndexChanged(object sender, EventArgs e)
    {

    }
    protected void OnColSortSelected(object source, DataGridSortCommandEventArgs e)
    {

    }
    protected void dtgPurchaseDetails_PageIndexChanged(object source, DataGridPageChangedEventArgs e)
    {

    }
    protected void dtgPurchaseDetails_ItemDataBound(object sender, DataGridItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.SelectedItem || e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            imgbuttonEdit = (ImageButton)e.Item.Cells[0].FindControl("imgEditButton");
            imgbuttonDelete = (ImageButton)e.Item.Cells[1].FindControl("imgDeleteButton");
            imgbuttonDelete.Attributes["OnClick"] = "JavaScript:return ConfirmDelete('" + e.Item.Cells[5].Text.Replace("'", "\\'").Trim() + "','Blood Donated Entry')";
            imgbuttonEdit.Attributes["OnClick"] = "JavaScript:return ConfirmEdit('" + e.Item.Cells[5].Text.Replace("'", "\\'").Trim() + "','Blood Donated Entry')";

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
    protected void dtgPurchaseDetailsEdit_ItemDataBound(object sender, DataGridItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.SelectedItem || e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            imgbuttonEdit = (ImageButton)e.Item.Cells[0].FindControl("imgEditButton");
            imgbuttonDelete = (ImageButton)e.Item.Cells[1].FindControl("imgDeleteButton");
            imgbuttonDelete.Attributes["OnClick"] = "JavaScript:return ConfirmDelete('" + e.Item.Cells[7].Text.Replace("'", "\\'").Trim() + "','Blood Donated Entry')";
            imgbuttonEdit.Attributes["OnClick"] = "JavaScript:return ConfirmEdit('" + e.Item.Cells[7].Text.Replace("'", "\\'").Trim() + "','Blood Donated Entry')";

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
    protected void dtgPurchaseDetails_ItemCommand(object source, DataGridCommandEventArgs e)
    {
        try
        {
            if (e.CommandName == "Select")
            {
                lblStatus.Text = "Edit Mode";
                Session["DonorChildMode"] = "Edit";
                DisplayDetails(e);
                ModalPopupExtender.Show();

            }
            if (e.CommandName == "Delete")
            {

                hdnParameterGroupId.Value = e.Item.Cells[2].Text.ToString();
                String SrNo = hdnParameterGroupId.Value.ToString();
                String C_H_Purchase_ID = "";
                String C_Supplier_ID = "";
                String P_Batch_ID = txt_Batch_ID.Text.ToString();
                String PBloodGroup_Name = "";
                String PBloodGroup_Qty = "0.0";
                String PBloodGroup_Qty_Unit = "0.0";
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

                objdb.ByProcedure("Fill_TempPurchaseDetails", ParameterValue);
                objBl.Fill_Seach_DetailOrderBy("View_TempPurchaseDetails", dtgPurchaseDetails, "", "", "SR_No asc");
                EnableDisableFinalSave();
            }
        }
        catch (Exception Ex)
        {
        }
    }
    public void DisplayDetails(DataGridCommandEventArgs e)
    {
        try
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
            txt_DateofBirth.Text = e.Item.Cells[13].Text.Substring(0, 10).ToString();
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
            //Session["BGRate"] = e.Item.Cells[12].Text;
        }
        catch (Exception Ex)
        {
        }
    }

    public void FetchDonorHeaderDetails(object sender,EventArgs e)
    {
        try
        {
            String DonorID = Session["DonorIDToEdit"].ToString();
            SqlDataAdapter da = new SqlDataAdapter();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "select * from Supplier_Master where Supplier_ID=" + DonorID;
            cmd.Connection = new SqlConnection(ConfigurationManager.ConnectionStrings["BPCS"].ToString());
            da.SelectCommand = cmd;
            DataSet ds = new DataSet();
            da.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                txt_DonorName.Text = ds.Tables[0].Rows[0].ItemArray[1].ToString();
                txt_DonorAddress.Text = ds.Tables[0].Rows[0].ItemArray[2].ToString();
                txt_MobNo.Text = ds.Tables[0].Rows[0].ItemArray[3].ToString();
                txt_EmailAddress.Text = ds.Tables[0].Rows[0].ItemArray[6].ToString();
                txt_DateofBirth.Text = ds.Tables[0].Rows[0].ItemArray[7].ToString().Substring(0, ds.Tables[0].Rows[0].ItemArray[7].ToString().LastIndexOf("/") + 5);
                String Sex = ds.Tables[0].Rows[0].ItemArray[8].ToString();
                drp_Sex.SelectedIndex = drp_Sex.Items.IndexOf(drp_Sex.Items.FindByText(Sex));
                String CampStatus = ds.Tables[0].Rows[0].ItemArray[10].ToString();
                if (CampStatus == "CAMP")
                {
                    chk_BloodFromCamp.Checked = true;
                    chk_BloodFromCamp_CheckedChanged(sender, e);
                }
                else
                {
                    chk_BloodFromCamp.Checked = false;
                    chk_BloodFromCamp_CheckedChanged(sender, e);
                }
                txt_BloodFromCamp.Text = ds.Tables[0].Rows[0].ItemArray[11].ToString();


            }
        }
        catch (Exception Ex)
        {
        }
    }

    public void FetchDonorHeaderDetailsWithoutFinalSave(object sender, EventArgs e)
    {
        try
        {
            String DonorID = Session["DonorMaxID"].ToString();
            SqlDataAdapter da = new SqlDataAdapter();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "select * from Supplier_Master where Supplier_ID=" + DonorID;
            cmd.Connection = new SqlConnection(ConfigurationManager.ConnectionStrings["BPCS"].ToString());
            da.SelectCommand = cmd;
            DataSet ds = new DataSet();
            da.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                txt_DonorName.Text = ds.Tables[0].Rows[0].ItemArray[1].ToString();
                txt_DonorAddress.Text = ds.Tables[0].Rows[0].ItemArray[2].ToString();
                txt_MobNo.Text = ds.Tables[0].Rows[0].ItemArray[3].ToString();
                txt_EmailAddress.Text = ds.Tables[0].Rows[0].ItemArray[6].ToString();
                txt_DateofBirth.Text = ds.Tables[0].Rows[0].ItemArray[7].ToString().Substring(0, ds.Tables[0].Rows[0].ItemArray[7].ToString().LastIndexOf("/") + 5);
                String Sex = ds.Tables[0].Rows[0].ItemArray[8].ToString();
                drp_Sex.SelectedIndex = drp_Sex.Items.IndexOf(drp_Sex.Items.FindByText(Sex));
                String CampStatus = ds.Tables[0].Rows[0].ItemArray[10].ToString();
                if (CampStatus == "CAMP")
                {
                    chk_BloodFromCamp.Checked = true;
                    chk_BloodFromCamp_CheckedChanged(sender, e);
                }
                else
                {
                    chk_BloodFromCamp.Checked = false;
                    chk_BloodFromCamp_CheckedChanged(sender, e);
                }
                txt_BloodFromCamp.Text = ds.Tables[0].Rows[0].ItemArray[11].ToString();


            }
        }
        catch (Exception Ex)
        {
        }
    }

    protected void lnkUpdateDonorDetails_Click(object sender, EventArgs e)
    {
        try
        {
            mltView.ActiveViewIndex = 2;
            Session["UpdateDonorDetails"] = "Edit";
            if (Session["DonorMasterMode"].ToString() == "Edit")
            {
                Session["UpdateDonorDetails"] = "Edit";
                String DonorID = Session["DonorIDToEdit"].ToString();
                FetchDonorHeaderDetails(sender, e);
                SqlDataAdapter da = new SqlDataAdapter();
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "select * from Donor_Child where DC_Donor_id=" + DonorID;
                cmd.Connection = new SqlConnection(ConfigurationManager.ConnectionStrings["BPCS"].ToString());
                da.SelectCommand = cmd;
                DataSet ds = new DataSet();
                da.Fill(ds);
                int Count = 0;
                if (ds.Tables[0].Rows.Count > 0)
                {
                    txt_Age.Text = ds.Tables[0].Rows[0].ItemArray[5].ToString();
                    txt_weight.Text = ds.Tables[0].Rows[0].ItemArray[6].ToString();
                    txt_Height.Text = ds.Tables[0].Rows[0].ItemArray[7].ToString();
                    txt_Hemoglobin.Text = ds.Tables[0].Rows[0].ItemArray[8].ToString();
                    txt_BloodGroupRH.Text = ds.Tables[0].Rows[0].ItemArray[9].ToString();
                    String Eaten_L14Hr = ds.Tables[0].Rows[0].ItemArray[10].ToString();
                    if (Eaten_L14Hr == "1")
                        ChkEaten4HRS.Checked = true;
                    else
                        ChkEaten4HRS.Checked = false;

                    String Slept_L3N = ds.Tables[0].Rows[0].ItemArray[11].ToString();
                    if (Slept_L3N == "1")
                        ChkSleptWell.Checked = true;
                    else
                        ChkSleptWell.Checked = false;

                    String Aspirin_L3D = ds.Tables[0].Rows[0].ItemArray[12].ToString();
                    if (Aspirin_L3D == "1")
                        chkAspirin_L3D.Checked = true;
                    else
                        chkAspirin_L3D.Checked = false;

                    String Medicine_at_Paresent = ds.Tables[0].Rows[0].ItemArray[13].ToString();
                    if (Medicine_at_Paresent == "1")
                        chkMedicine_at_Paresent.Checked = true;
                    else
                        chkMedicine_at_Paresent.Checked = false;

                    String DonatedBlood_L3M = ds.Tables[0].Rows[0].ItemArray[14].ToString();
                    if (DonatedBlood_L3M == "1")
                        chkDonatedBlood_L3M.Checked = true;
                    else
                        chkDonatedBlood_L3M.Checked = false;

                    String Discomfort_DuringPrior = ds.Tables[0].Rows[0].ItemArray[15].ToString();
                    if (Discomfort_DuringPrior == "1")
                        chkDiscomfort_DuringPrior.Checked = true;
                    else
                        chkDiscomfort_DuringPrior.Checked = false;

                    String Jaundice = ds.Tables[0].Rows[0].ItemArray[16].ToString();
                    if (Jaundice == "1")
                        chkJaundice.Checked = true;
                    else
                        chkJaundice.Checked = false;

                    String Pos_HBsAg = ds.Tables[0].Rows[0].ItemArray[17].ToString();
                    if (Pos_HBsAg == "1")
                        chkPos_HBsAg.Checked = true;
                    else
                        chkPos_HBsAg.Checked = false;

                    String Janndice_L1Y = ds.Tables[0].Rows[0].ItemArray[18].ToString();
                    if (Janndice_L1Y == "1")
                        chkJanndice_L1Y.Checked = true;
                    else
                        chkJanndice_L1Y.Checked = false;

                    String Malaria_OR_AntiM_Drugs = ds.Tables[0].Rows[0].ItemArray[19].ToString();
                    if (Malaria_OR_AntiM_Drugs == "1")
                        chkMalaria_OR_AntiM_Drugs.Checked = true;
                    else
                        chkMalaria_OR_AntiM_Drugs.Checked = false;


                    String AIDS = ds.Tables[0].Rows[0].ItemArray[20].ToString();
                    if (AIDS == "1")
                        chkAIDS.Checked = true;
                    else
                        chkAIDS.Checked = false;


                    String NightSweats_6Mon = ds.Tables[0].Rows[0].ItemArray[21].ToString();
                    if (NightSweats_6Mon == "1")
                        chkNightSweats_6Mon.Checked = true;
                    else
                        chkNightSweats_6Mon.Checked = false;

                    String Diarrhoea_6Mon = ds.Tables[0].Rows[0].ItemArray[22].ToString();
                    if (Diarrhoea_6Mon == "1")
                        chkDiarrhoea_6Mon.Checked = true;
                    else
                        chkDiarrhoea_6Mon.Checked = false;

                    String Unexplained_6Mon = ds.Tables[0].Rows[0].ItemArray[22].ToString();
                    if (Unexplained_6Mon == "1")
                        chkUnexplained_6Mon.Checked = true;
                    else
                        chkUnexplained_6Mon.Checked = false;

                    String SwollenGland_6Mon = ds.Tables[0].Rows[0].ItemArray[23].ToString();
                    if (SwollenGland_6Mon == "1")
                        chkSwollenGland_6Mon.Checked = true;
                    else
                        chkSwollenGland_6Mon.Checked = false;

                    String PersistentFeaver_6Mon = ds.Tables[0].Rows[0].ItemArray[24].ToString();
                    if (PersistentFeaver_6Mon == "1")
                        chkPersistentFeaver_6Mon.Checked = true;
                    else
                        chkPersistentFeaver_6Mon.Checked = false;

                    String Typhoid_12Mon = ds.Tables[0].Rows[0].ItemArray[25].ToString();
                    if (Typhoid_12Mon == "1")
                        chkTyphoid_12Mon.Checked = true;
                    else
                        chkTyphoid_12Mon.Checked = false;


                    String Measles_6Mon = ds.Tables[0].Rows[0].ItemArray[26].ToString();
                    if (Measles_6Mon == "1")
                        chkMeasles_6Mon.Checked = true;
                    else
                        chkMeasles_6Mon.Checked = false;

                    String Mumps_6Mon = ds.Tables[0].Rows[0].ItemArray[27].ToString();
                    if (Mumps_6Mon == "1")
                        chkMumps_6Mon.Checked = true;
                    else
                        chkMumps_6Mon.Checked = false;

                    String ChickentPox_6Mon = ds.Tables[0].Rows[0].ItemArray[28].ToString();
                    if (ChickentPox_6Mon == "1")
                        chkChickentPox_6Mon.Checked = true;
                    else
                        chkChickentPox_6Mon.Checked = false;

                    String Cholear_15D = ds.Tables[0].Rows[0].ItemArray[29].ToString();
                    if (Cholear_15D == "1")
                        chkCholear_15D.Checked = true;
                    else
                        chkCholear_15D.Checked = false;

                    String Typhoid_15D = ds.Tables[0].Rows[0].ItemArray[30].ToString();
                    if (Typhoid_15D == "1")
                        chkTyphoid_15D.Checked = true;
                    else
                        chkTyphoid_15D.Checked = false;


                    String Diptheria_15D = ds.Tables[0].Rows[0].ItemArray[31].ToString();
                    if (Diptheria_15D == "1")
                        chkDiptheria_15D.Checked = true;
                    else
                        chkDiptheria_15D.Checked = false;


                    String Plague_15D = ds.Tables[0].Rows[0].ItemArray[32].ToString();
                    if (Plague_15D == "1")
                        chkPlague_15D.Checked = true;
                    else
                        chkPlague_15D.Checked = false;

                    String Tetanus_15D = ds.Tables[0].Rows[0].ItemArray[33].ToString();
                    if (Tetanus_15D == "1")
                        chkTetanus_15D.Checked = true;
                    else
                        chkTetanus_15D.Checked = false;

                    String Gammaglobulin_15D = ds.Tables[0].Rows[0].ItemArray[34].ToString();
                    if (Gammaglobulin_15D == "1")
                        chkGammaglobulin_15D.Checked = true;
                    else
                        chkGammaglobulin_15D.Checked = false;


                    String Accident_6Mon = ds.Tables[0].Rows[0].ItemArray[35].ToString();
                    if (Accident_6Mon == "1")
                        chkAccident_6Mon.Checked = true;
                    else
                        chkAccident_6Mon.Checked = false;

                    String Operation_6Mon = ds.Tables[0].Rows[0].ItemArray[36].ToString();
                    if (Operation_6Mon == "1")
                        chkOperation_6Mon.Checked = true;
                    else
                        chkOperation_6Mon.Checked = false;

                    String DentalProc_6Mon = ds.Tables[0].Rows[0].ItemArray[37].ToString();
                    if (DentalProc_6Mon == "1")
                        chkDentalProc_6Mon.Checked = true;
                    else
                        chkDentalProc_6Mon.Checked = false;

                    String Blood = ds.Tables[0].Rows[0].ItemArray[38].ToString();
                    if (Blood == "1")
                        chkBlood.Checked = true;
                    else
                        chkBlood.Checked = false;

                    String ReceivedBlood_Com_6Mon = ds.Tables[0].Rows[0].ItemArray[39].ToString();
                    if (ReceivedBlood_Com_6Mon == "1")
                        chkReceivedBlood_Com_6Mon.Checked = true;
                    else
                        chkReceivedBlood_Com_6Mon.Checked = false;


                    String Tattoo_6Mon = ds.Tables[0].Rows[0].ItemArray[40].ToString();
                    if (Tattoo_6Mon == "1")
                        chkTattoo_6Mon.Checked = true;
                    else
                        chkTattoo_6Mon.Checked = false;

                    String Acupuncture_6Mon = ds.Tables[0].Rows[0].ItemArray[41].ToString();
                    if (Acupuncture_6Mon == "1")
                        chkAcupuncture_6Mon.Checked = true;
                    else
                        chkAcupuncture_6Mon.Checked = false;

                    String EarPiercing_6Mon = ds.Tables[0].Rows[0].ItemArray[42].ToString();
                    if (EarPiercing_6Mon == "1")
                        chkEarPiercing_6Mon.Checked = true;
                    else
                        chkEarPiercing_6Mon.Checked = false;

                    String HO_Alcohol_24H = ds.Tables[0].Rows[0].ItemArray[43].ToString();
                    if (HO_Alcohol_24H == "1")
                        chkHO_Alcohol_24H.Checked = true;
                    else
                        chkHO_Alcohol_24H.Checked = false;

                    String HO_DogBiteVac_1Y = ds.Tables[0].Rows[0].ItemArray[44].ToString();
                    if (HO_DogBiteVac_1Y == "1")
                        chkHO_DogBiteVac_1Y.Checked = true;
                    else
                        chkHO_DogBiteVac_1Y.Checked = false;


                    String HO_RabiesVaccination_1Y = ds.Tables[0].Rows[0].ItemArray[45].ToString();
                    if (HO_RabiesVaccination_1Y == "1")
                        chkHO_RabiesVaccination_1Y.Checked = true;
                    else
                        chkHO_RabiesVaccination_1Y.Checked = false;

                    String Allergy = ds.Tables[0].Rows[0].ItemArray[46].ToString();
                    if (Allergy == "1")
                        chkAllergy.Checked = true;
                    else
                        chkAllergy.Checked = false;

                    String Amoebaisis = ds.Tables[0].Rows[0].ItemArray[47].ToString();
                    if (Amoebaisis == "1")
                        chkAmoebaisis.Checked = true;
                    else
                        chkAmoebaisis.Checked = false;

                    String ColdCough = ds.Tables[0].Rows[0].ItemArray[48].ToString();
                    if (ColdCough == "1")
                        chkColdCough.Checked = true;
                    else
                        chkColdCough.Checked = false;

                    String LungDisease = ds.Tables[0].Rows[0].ItemArray[49].ToString();
                    if (LungDisease == "1")
                        chkLungDisease.Checked = true;
                    else
                        chkLungDisease.Checked = false;

                    String EndocrineDiscorders = ds.Tables[0].Rows[0].ItemArray[50].ToString();
                    if (EndocrineDiscorders == "1")
                        chkEndocrineDiscorders.Checked = true;
                    else
                        chkEndocrineDiscorders.Checked = false;


                    String Eplilepsy = ds.Tables[0].Rows[0].ItemArray[51].ToString();
                    if (Eplilepsy == "1")
                        chkEplilepsy.Checked = true;
                    else
                        chkEplilepsy.Checked = false;

                    String Influenza = ds.Tables[0].Rows[0].ItemArray[52].ToString();
                    if (Influenza == "1")
                        chkInfluenza.Checked = true;
                    else
                        chkInfluenza.Checked = false;

                    String Tuberculosis = ds.Tables[0].Rows[0].ItemArray[53].ToString();
                    if (Tuberculosis == "1")
                        chkTuberculosis.Checked = true;
                    else
                        chkTuberculosis.Checked = false;

                    String KidneyDisease = ds.Tables[0].Rows[0].ItemArray[54].ToString();
                    if (KidneyDisease == "1")
                        chkKidneyDisease.Checked = true;
                    else
                        chkKidneyDisease.Checked = false;

                    String PolycythemiaVera = ds.Tables[0].Rows[0].ItemArray[55].ToString();
                    if (PolycythemiaVera == "1")
                        chkPolycythemiaVera.Checked = true;
                    else
                        chkPolycythemiaVera.Checked = false;

                    String Fever = ds.Tables[0].Rows[0].ItemArray[56].ToString();
                    if (Fever == "1")
                        chkFever.Checked = true;
                    else
                        chkFever.Checked = false;

                    String Gonorrhoea = ds.Tables[0].Rows[0].ItemArray[57].ToString();
                    if (Gonorrhoea == "1")
                        chkGonorrhoea.Checked = true;
                    else
                        chkGonorrhoea.Checked = false;

                    String HeartDisease = ds.Tables[0].Rows[0].ItemArray[58].ToString();
                    if (HeartDisease == "1")
                        chkHeartDisease.Checked = true;
                    else
                        chkHeartDisease.Checked = false;

                    String BleedingTendency = ds.Tables[0].Rows[0].ItemArray[59].ToString();
                    if (BleedingTendency == "1")
                        chkBleedingTendency.Checked = true;
                    else
                        chkBleedingTendency.Checked = false;


                    String Asthma = ds.Tables[0].Rows[0].ItemArray[60].ToString();
                    if (Asthma == "1")
                        chkAsthma.Checked = true;
                    else
                        chkAsthma.Checked = false;

                    String Leprosy = ds.Tables[0].Rows[0].ItemArray[61].ToString();
                    if (Leprosy == "1")
                        chkLeprosy.Checked = true;
                    else
                        chkLeprosy.Checked = false;


                    String Schizophrenia = ds.Tables[0].Rows[0].ItemArray[62].ToString();
                    if (Schizophrenia == "1")
                        chkSchizophrenia.Checked = true;
                    else
                        chkSchizophrenia.Checked = false;


                    String FaintingAttack = ds.Tables[0].Rows[0].ItemArray[63].ToString();
                    if (FaintingAttack == "1")
                        chkFaintingAttack.Checked = true;
                    else
                        chkFaintingAttack.Checked = false;


                    String Diabetes = ds.Tables[0].Rows[0].ItemArray[64].ToString();
                    if (Diabetes == "1")
                        chkDiabetes.Checked = true;
                    else
                        chkDiabetes.Checked = false;


                    String Syphilis = ds.Tables[0].Rows[0].ItemArray[65].ToString();
                    if (Syphilis == "1")
                        chkSyphilis.Checked = true;
                    else
                        chkSyphilis.Checked = false;


                    String LiverDiseases = ds.Tables[0].Rows[0].ItemArray[66].ToString();
                    if (LiverDiseases == "1")
                        chkLiverDiseases.Checked = true;
                    else
                        chkLiverDiseases.Checked = false;

                    String SkinDiseases = ds.Tables[0].Rows[0].ItemArray[67].ToString();
                    if (SkinDiseases == "1")
                        chkSkinDiseases.Checked = true;
                    else
                        chkSkinDiseases.Checked = false;

                    String Gout = ds.Tables[0].Rows[0].ItemArray[68].ToString();
                    if (Gout == "1")
                        chkGout.Checked = true;
                    else
                        chkGout.Checked = false;

                    String Cancer = ds.Tables[0].Rows[0].ItemArray[69].ToString();
                    if (Cancer == "1")
                        chkCancer.Checked = true;
                    else
                        chkCancer.Checked = false;


                    String HighBP = ds.Tables[0].Rows[0].ItemArray[70].ToString();
                    if (HighBP == "1")
                        chkHighBP.Checked = true;
                    else
                        chkHighBP.Checked = false;

                    String UnexplainedWtLoss = ds.Tables[0].Rows[0].ItemArray[71].ToString();
                    if (UnexplainedWtLoss == "1")
                        chkUnexplainedWtLoss.Checked = true;
                    else
                        chkUnexplainedWtLoss.Checked = false;

                    String W_Pregnant = ds.Tables[0].Rows[0].ItemArray[72].ToString();
                    if (W_Pregnant == "1")
                        chkW_Pregnant.Checked = true;
                    else
                        chkW_Pregnant.Checked = false;

                    String W_ChildLess_L6months = ds.Tables[0].Rows[0].ItemArray[73].ToString();
                    if (W_ChildLess_L6months == "1")
                        chkW_ChildLess_L6months.Checked = true;
                    else
                        chkW_ChildLess_L6months.Checked = false;

                    String W_Abortion_6Mon = ds.Tables[0].Rows[0].ItemArray[74].ToString();
                    if (W_Abortion_6Mon == "1")
                        chkW_Abortion_6Mon.Checked = true;
                    else
                        chkW_Abortion_6Mon.Checked = false;

                    String FDA_REQ = ds.Tables[0].Rows[0].ItemArray[75].ToString();
                    if (FDA_REQ == "1")
                        chkFDA_REQ.Checked = true;
                    else
                        chkFDA_REQ.Checked = false;

                    String S_MedianCubital_Vein = ds.Tables[0].Rows[0].ItemArray[76].ToString();
                    if (S_MedianCubital_Vein == "1")
                        chkS_MedianCubital_Vein.Checked = true;
                    else
                        chkS_MedianCubital_Vein.Checked = false;

                    String S_Lateral_Vain = ds.Tables[0].Rows[0].ItemArray[77].ToString();
                    if (S_Lateral_Vain == "1")
                        chkS_Lateral_Vain.Checked = true;
                    else
                        chkS_Lateral_Vain.Checked = false;

                    String Middle_Cubital_Vein = ds.Tables[0].Rows[0].ItemArray[78].ToString();
                    if (Middle_Cubital_Vein == "1")
                        chkMiddle_Cubital_Vein.Checked = true;
                    else
                        chkMiddle_Cubital_Vein.Checked = false;


                    String Voluntary_Donor = ds.Tables[0].Rows[0].ItemArray[79].ToString();
                    if (Voluntary_Donor == "1")
                        chkVoluntary_Donor.Checked = true;
                    else
                        chkVoluntary_Donor.Checked = false;

                    String Regular_Vol_Donor = ds.Tables[0].Rows[0].ItemArray[80].ToString();
                    if (Regular_Vol_Donor == "1")
                        chkRegular_Vol_Donor.Checked = true;
                    else
                        chkRegular_Vol_Donor.Checked = false;

                    String Replacement_Donor = ds.Tables[0].Rows[0].ItemArray[81].ToString();
                    if (Replacement_Donor == "1")
                        chkReplacement_Donor.Checked = true;
                    else
                        chkReplacement_Donor.Checked = false;



                    String BloodPressure = ds.Tables[0].Rows[0].ItemArray[82].ToString();
                    txt_BloodPressure.Text = BloodPressure;

                    String PulseRate = ds.Tables[0].Rows[0].ItemArray[83].ToString();
                    txt_PulseRate.Text = PulseRate;

                    String Temperature = ds.Tables[0].Rows[0].ItemArray[84].ToString();
                    txt_Temperature.Text = Temperature;

                    String VenipunctureSite = ds.Tables[0].Rows[0].ItemArray[85].ToString();
                    txt_Venipuncture_Site.Text = VenipunctureSite;

                    String PedalOedema = ds.Tables[0].Rows[0].ItemArray[86].ToString();
                    txt_PedalOedema.Text = PedalOedema;

                    String Clubbing = ds.Tables[0].Rows[0].ItemArray[87].ToString();
                    txt_Clubbing.Text = Clubbing;

                    String Lymphadenopathy = ds.Tables[0].Rows[0].ItemArray[88].ToString();
                    txt_Lymphadenopathy.Text = Lymphadenopathy;

                    String Volume = ds.Tables[0].Rows[0].ItemArray[89].ToString();
                    txt_Volume.Text = Volume;


                
                }
            }
        else
        {
            Session["UpdateDonorDetails"] = "Edit";
                String DonorID = Session["DonorMaxID"].ToString();
                FetchDonorHeaderDetailsWithoutFinalSave(sender, e);
                SqlDataAdapter da = new SqlDataAdapter();
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "select * from Donor_Child where DC_Donor_id=" + DonorID;
                cmd.Connection = new SqlConnection(ConfigurationManager.ConnectionStrings["BPCS"].ToString());
                da.SelectCommand = cmd;
                DataSet ds = new DataSet();
                da.Fill(ds);
                int Count = 0;
                if (ds.Tables[0].Rows.Count > 0)
                {
                    txt_Age.Text = ds.Tables[0].Rows[0].ItemArray[5].ToString();
                    txt_weight.Text = ds.Tables[0].Rows[0].ItemArray[6].ToString();
                    txt_Height.Text = ds.Tables[0].Rows[0].ItemArray[7].ToString();
                    txt_Hemoglobin.Text = ds.Tables[0].Rows[0].ItemArray[8].ToString();
                    txt_BloodGroupRH.Text = ds.Tables[0].Rows[0].ItemArray[9].ToString();
                    String Eaten_L14Hr = ds.Tables[0].Rows[0].ItemArray[10].ToString();
                    if (Eaten_L14Hr == "1")
                        ChkEaten4HRS.Checked = true;
                    else
                        ChkEaten4HRS.Checked = false;

                    String Slept_L3N = ds.Tables[0].Rows[0].ItemArray[11].ToString();
                    if (Slept_L3N == "1")
                        ChkSleptWell.Checked = true;
                    else
                        ChkSleptWell.Checked = false;

                    String Aspirin_L3D = ds.Tables[0].Rows[0].ItemArray[12].ToString();
                    if (Aspirin_L3D == "1")
                        chkAspirin_L3D.Checked = true;
                    else
                        chkAspirin_L3D.Checked = false;

                    String Medicine_at_Paresent = ds.Tables[0].Rows[0].ItemArray[13].ToString();
                    if (Medicine_at_Paresent == "1")
                        chkMedicine_at_Paresent.Checked = true;
                    else
                        chkMedicine_at_Paresent.Checked = false;

                    String DonatedBlood_L3M = ds.Tables[0].Rows[0].ItemArray[14].ToString();
                    if (DonatedBlood_L3M == "1")
                        chkDonatedBlood_L3M.Checked = true;
                    else
                        chkDonatedBlood_L3M.Checked = false;

                    String Discomfort_DuringPrior = ds.Tables[0].Rows[0].ItemArray[15].ToString();
                    if (Discomfort_DuringPrior == "1")
                        chkDiscomfort_DuringPrior.Checked = true;
                    else
                        chkDiscomfort_DuringPrior.Checked = false;

                    String Jaundice = ds.Tables[0].Rows[0].ItemArray[16].ToString();
                    if (Jaundice == "1")
                        chkJaundice.Checked = true;
                    else
                        chkJaundice.Checked = false;

                    String Pos_HBsAg = ds.Tables[0].Rows[0].ItemArray[17].ToString();
                    if (Pos_HBsAg == "1")
                        chkPos_HBsAg.Checked = true;
                    else
                        chkPos_HBsAg.Checked = false;

                    String Janndice_L1Y = ds.Tables[0].Rows[0].ItemArray[18].ToString();
                    if (Janndice_L1Y == "1")
                        chkJanndice_L1Y.Checked = true;
                    else
                        chkJanndice_L1Y.Checked = false;

                    String Malaria_OR_AntiM_Drugs = ds.Tables[0].Rows[0].ItemArray[19].ToString();
                    if (Malaria_OR_AntiM_Drugs == "1")
                        chkMalaria_OR_AntiM_Drugs.Checked = true;
                    else
                        chkMalaria_OR_AntiM_Drugs.Checked = false;


                    String AIDS = ds.Tables[0].Rows[0].ItemArray[20].ToString();
                    if (AIDS == "1")
                        chkAIDS.Checked = true;
                    else
                        chkAIDS.Checked = false;


                    String NightSweats_6Mon = ds.Tables[0].Rows[0].ItemArray[21].ToString();
                    if (NightSweats_6Mon == "1")
                        chkNightSweats_6Mon.Checked = true;
                    else
                        chkNightSweats_6Mon.Checked = false;

                    String Diarrhoea_6Mon = ds.Tables[0].Rows[0].ItemArray[22].ToString();
                    if (Diarrhoea_6Mon == "1")
                        chkDiarrhoea_6Mon.Checked = true;
                    else
                        chkDiarrhoea_6Mon.Checked = false;

                    String Unexplained_6Mon = ds.Tables[0].Rows[0].ItemArray[22].ToString();
                    if (Unexplained_6Mon == "1")
                        chkUnexplained_6Mon.Checked = true;
                    else
                        chkUnexplained_6Mon.Checked = false;

                    String SwollenGland_6Mon = ds.Tables[0].Rows[0].ItemArray[23].ToString();
                    if (SwollenGland_6Mon == "1")
                        chkSwollenGland_6Mon.Checked = true;
                    else
                        chkSwollenGland_6Mon.Checked = false;

                    String PersistentFeaver_6Mon = ds.Tables[0].Rows[0].ItemArray[24].ToString();
                    if (PersistentFeaver_6Mon == "1")
                        chkPersistentFeaver_6Mon.Checked = true;
                    else
                        chkPersistentFeaver_6Mon.Checked = false;

                    String Typhoid_12Mon = ds.Tables[0].Rows[0].ItemArray[25].ToString();
                    if (Typhoid_12Mon == "1")
                        chkTyphoid_12Mon.Checked = true;
                    else
                        chkTyphoid_12Mon.Checked = false;


                    String Measles_6Mon = ds.Tables[0].Rows[0].ItemArray[26].ToString();
                    if (Measles_6Mon == "1")
                        chkMeasles_6Mon.Checked = true;
                    else
                        chkMeasles_6Mon.Checked = false;

                    String Mumps_6Mon = ds.Tables[0].Rows[0].ItemArray[27].ToString();
                    if (Mumps_6Mon == "1")
                        chkMumps_6Mon.Checked = true;
                    else
                        chkMumps_6Mon.Checked = false;

                    String ChickentPox_6Mon = ds.Tables[0].Rows[0].ItemArray[28].ToString();
                    if (ChickentPox_6Mon == "1")
                        chkChickentPox_6Mon.Checked = true;
                    else
                        chkChickentPox_6Mon.Checked = false;

                    String Cholear_15D = ds.Tables[0].Rows[0].ItemArray[29].ToString();
                    if (Cholear_15D == "1")
                        chkCholear_15D.Checked = true;
                    else
                        chkCholear_15D.Checked = false;

                    String Typhoid_15D = ds.Tables[0].Rows[0].ItemArray[30].ToString();
                    if (Typhoid_15D == "1")
                        chkTyphoid_15D.Checked = true;
                    else
                        chkTyphoid_15D.Checked = false;


                    String Diptheria_15D = ds.Tables[0].Rows[0].ItemArray[31].ToString();
                    if (Diptheria_15D == "1")
                        chkDiptheria_15D.Checked = true;
                    else
                        chkDiptheria_15D.Checked = false;


                    String Plague_15D = ds.Tables[0].Rows[0].ItemArray[32].ToString();
                    if (Plague_15D == "1")
                        chkPlague_15D.Checked = true;
                    else
                        chkPlague_15D.Checked = false;

                    String Tetanus_15D = ds.Tables[0].Rows[0].ItemArray[33].ToString();
                    if (Tetanus_15D == "1")
                        chkTetanus_15D.Checked = true;
                    else
                        chkTetanus_15D.Checked = false;

                    String Gammaglobulin_15D = ds.Tables[0].Rows[0].ItemArray[34].ToString();
                    if (Gammaglobulin_15D == "1")
                        chkGammaglobulin_15D.Checked = true;
                    else
                        chkGammaglobulin_15D.Checked = false;


                    String Accident_6Mon = ds.Tables[0].Rows[0].ItemArray[35].ToString();
                    if (Accident_6Mon == "1")
                        chkAccident_6Mon.Checked = true;
                    else
                        chkAccident_6Mon.Checked = false;

                    String Operation_6Mon = ds.Tables[0].Rows[0].ItemArray[36].ToString();
                    if (Operation_6Mon == "1")
                        chkOperation_6Mon.Checked = true;
                    else
                        chkOperation_6Mon.Checked = false;

                    String DentalProc_6Mon = ds.Tables[0].Rows[0].ItemArray[37].ToString();
                    if (DentalProc_6Mon == "1")
                        chkDentalProc_6Mon.Checked = true;
                    else
                        chkDentalProc_6Mon.Checked = false;

                    String Blood = ds.Tables[0].Rows[0].ItemArray[38].ToString();
                    if (Blood == "1")
                        chkBlood.Checked = true;
                    else
                        chkBlood.Checked = false;

                    String ReceivedBlood_Com_6Mon = ds.Tables[0].Rows[0].ItemArray[39].ToString();
                    if (ReceivedBlood_Com_6Mon == "1")
                        chkReceivedBlood_Com_6Mon.Checked = true;
                    else
                        chkReceivedBlood_Com_6Mon.Checked = false;


                    String Tattoo_6Mon = ds.Tables[0].Rows[0].ItemArray[40].ToString();
                    if (Tattoo_6Mon == "1")
                        chkTattoo_6Mon.Checked = true;
                    else
                        chkTattoo_6Mon.Checked = false;

                    String Acupuncture_6Mon = ds.Tables[0].Rows[0].ItemArray[41].ToString();
                    if (Acupuncture_6Mon == "1")
                        chkAcupuncture_6Mon.Checked = true;
                    else
                        chkAcupuncture_6Mon.Checked = false;

                    String EarPiercing_6Mon = ds.Tables[0].Rows[0].ItemArray[42].ToString();
                    if (EarPiercing_6Mon == "1")
                        chkEarPiercing_6Mon.Checked = true;
                    else
                        chkEarPiercing_6Mon.Checked = false;

                    String HO_Alcohol_24H = ds.Tables[0].Rows[0].ItemArray[43].ToString();
                    if (HO_Alcohol_24H == "1")
                        chkHO_Alcohol_24H.Checked = true;
                    else
                        chkHO_Alcohol_24H.Checked = false;

                    String HO_DogBiteVac_1Y = ds.Tables[0].Rows[0].ItemArray[44].ToString();
                    if (HO_DogBiteVac_1Y == "1")
                        chkHO_DogBiteVac_1Y.Checked = true;
                    else
                        chkHO_DogBiteVac_1Y.Checked = false;


                    String HO_RabiesVaccination_1Y = ds.Tables[0].Rows[0].ItemArray[45].ToString();
                    if (HO_RabiesVaccination_1Y == "1")
                        chkHO_RabiesVaccination_1Y.Checked = true;
                    else
                        chkHO_RabiesVaccination_1Y.Checked = false;

                    String Allergy = ds.Tables[0].Rows[0].ItemArray[46].ToString();
                    if (Allergy == "1")
                        chkAllergy.Checked = true;
                    else
                        chkAllergy.Checked = false;

                    String Amoebaisis = ds.Tables[0].Rows[0].ItemArray[47].ToString();
                    if (Amoebaisis == "1")
                        chkAmoebaisis.Checked = true;
                    else
                        chkAmoebaisis.Checked = false;

                    String ColdCough = ds.Tables[0].Rows[0].ItemArray[48].ToString();
                    if (ColdCough == "1")
                        chkColdCough.Checked = true;
                    else
                        chkColdCough.Checked = false;

                    String LungDisease = ds.Tables[0].Rows[0].ItemArray[49].ToString();
                    if (LungDisease == "1")
                        chkLungDisease.Checked = true;
                    else
                        chkLungDisease.Checked = false;

                    String EndocrineDiscorders = ds.Tables[0].Rows[0].ItemArray[50].ToString();
                    if (EndocrineDiscorders == "1")
                        chkEndocrineDiscorders.Checked = true;
                    else
                        chkEndocrineDiscorders.Checked = false;


                    String Eplilepsy = ds.Tables[0].Rows[0].ItemArray[51].ToString();
                    if (Eplilepsy == "1")
                        chkEplilepsy.Checked = true;
                    else
                        chkEplilepsy.Checked = false;

                    String Influenza = ds.Tables[0].Rows[0].ItemArray[52].ToString();
                    if (Influenza == "1")
                        chkInfluenza.Checked = true;
                    else
                        chkInfluenza.Checked = false;

                    String Tuberculosis = ds.Tables[0].Rows[0].ItemArray[53].ToString();
                    if (Tuberculosis == "1")
                        chkTuberculosis.Checked = true;
                    else
                        chkTuberculosis.Checked = false;

                    String KidneyDisease = ds.Tables[0].Rows[0].ItemArray[54].ToString();
                    if (KidneyDisease == "1")
                        chkKidneyDisease.Checked = true;
                    else
                        chkKidneyDisease.Checked = false;

                    String PolycythemiaVera = ds.Tables[0].Rows[0].ItemArray[55].ToString();
                    if (PolycythemiaVera == "1")
                        chkPolycythemiaVera.Checked = true;
                    else
                        chkPolycythemiaVera.Checked = false;

                    String Fever = ds.Tables[0].Rows[0].ItemArray[56].ToString();
                    if (Fever == "1")
                        chkFever.Checked = true;
                    else
                        chkFever.Checked = false;

                    String Gonorrhoea = ds.Tables[0].Rows[0].ItemArray[57].ToString();
                    if (Gonorrhoea == "1")
                        chkGonorrhoea.Checked = true;
                    else
                        chkGonorrhoea.Checked = false;

                    String HeartDisease = ds.Tables[0].Rows[0].ItemArray[58].ToString();
                    if (HeartDisease == "1")
                        chkHeartDisease.Checked = true;
                    else
                        chkHeartDisease.Checked = false;

                    String BleedingTendency = ds.Tables[0].Rows[0].ItemArray[59].ToString();
                    if (BleedingTendency == "1")
                        chkBleedingTendency.Checked = true;
                    else
                        chkBleedingTendency.Checked = false;


                    String Asthma = ds.Tables[0].Rows[0].ItemArray[60].ToString();
                    if (Asthma == "1")
                        chkAsthma.Checked = true;
                    else
                        chkAsthma.Checked = false;

                    String Leprosy = ds.Tables[0].Rows[0].ItemArray[61].ToString();
                    if (Leprosy == "1")
                        chkLeprosy.Checked = true;
                    else
                        chkLeprosy.Checked = false;


                    String Schizophrenia = ds.Tables[0].Rows[0].ItemArray[62].ToString();
                    if (Schizophrenia == "1")
                        chkSchizophrenia.Checked = true;
                    else
                        chkSchizophrenia.Checked = false;


                    String FaintingAttack = ds.Tables[0].Rows[0].ItemArray[63].ToString();
                    if (FaintingAttack == "1")
                        chkFaintingAttack.Checked = true;
                    else
                        chkFaintingAttack.Checked = false;


                    String Diabetes = ds.Tables[0].Rows[0].ItemArray[64].ToString();
                    if (Diabetes == "1")
                        chkDiabetes.Checked = true;
                    else
                        chkDiabetes.Checked = false;


                    String Syphilis = ds.Tables[0].Rows[0].ItemArray[65].ToString();
                    if (Syphilis == "1")
                        chkSyphilis.Checked = true;
                    else
                        chkSyphilis.Checked = false;


                    String LiverDiseases = ds.Tables[0].Rows[0].ItemArray[66].ToString();
                    if (LiverDiseases == "1")
                        chkLiverDiseases.Checked = true;
                    else
                        chkLiverDiseases.Checked = false;

                    String SkinDiseases = ds.Tables[0].Rows[0].ItemArray[67].ToString();
                    if (SkinDiseases == "1")
                        chkSkinDiseases.Checked = true;
                    else
                        chkSkinDiseases.Checked = false;

                    String Gout = ds.Tables[0].Rows[0].ItemArray[68].ToString();
                    if (Gout == "1")
                        chkGout.Checked = true;
                    else
                        chkGout.Checked = false;

                    String Cancer = ds.Tables[0].Rows[0].ItemArray[69].ToString();
                    if (Cancer == "1")
                        chkCancer.Checked = true;
                    else
                        chkCancer.Checked = false;


                    String HighBP = ds.Tables[0].Rows[0].ItemArray[70].ToString();
                    if (HighBP == "1")
                        chkHighBP.Checked = true;
                    else
                        chkHighBP.Checked = false;

                    String UnexplainedWtLoss = ds.Tables[0].Rows[0].ItemArray[71].ToString();
                    if (UnexplainedWtLoss == "1")
                        chkUnexplainedWtLoss.Checked = true;
                    else
                        chkUnexplainedWtLoss.Checked = false;

                    String W_Pregnant = ds.Tables[0].Rows[0].ItemArray[72].ToString();
                    if (W_Pregnant == "1")
                        chkW_Pregnant.Checked = true;
                    else
                        chkW_Pregnant.Checked = false;

                    String W_ChildLess_L6months = ds.Tables[0].Rows[0].ItemArray[73].ToString();
                    if (W_ChildLess_L6months == "1")
                        chkW_ChildLess_L6months.Checked = true;
                    else
                        chkW_ChildLess_L6months.Checked = false;

                    String W_Abortion_6Mon = ds.Tables[0].Rows[0].ItemArray[74].ToString();
                    if (W_Abortion_6Mon == "1")
                        chkW_Abortion_6Mon.Checked = true;
                    else
                        chkW_Abortion_6Mon.Checked = false;

                    String FDA_REQ = ds.Tables[0].Rows[0].ItemArray[75].ToString();
                    if (FDA_REQ == "1")
                        chkFDA_REQ.Checked = true;
                    else
                        chkFDA_REQ.Checked = false;

                    String S_MedianCubital_Vein = ds.Tables[0].Rows[0].ItemArray[76].ToString();
                    if (S_MedianCubital_Vein == "1")
                        chkS_MedianCubital_Vein.Checked = true;
                    else
                        chkS_MedianCubital_Vein.Checked = false;

                    String S_Lateral_Vain = ds.Tables[0].Rows[0].ItemArray[77].ToString();
                    if (S_Lateral_Vain == "1")
                        chkS_Lateral_Vain.Checked = true;
                    else
                        chkS_Lateral_Vain.Checked = false;

                    String Middle_Cubital_Vein = ds.Tables[0].Rows[0].ItemArray[78].ToString();
                    if (Middle_Cubital_Vein == "1")
                        chkMiddle_Cubital_Vein.Checked = true;
                    else
                        chkMiddle_Cubital_Vein.Checked = false;


                    String Voluntary_Donor = ds.Tables[0].Rows[0].ItemArray[79].ToString();
                    if (Voluntary_Donor == "1")
                        chkVoluntary_Donor.Checked = true;
                    else
                        chkVoluntary_Donor.Checked = false;

                    String Regular_Vol_Donor = ds.Tables[0].Rows[0].ItemArray[80].ToString();
                    if (Regular_Vol_Donor == "1")
                        chkRegular_Vol_Donor.Checked = true;
                    else
                        chkRegular_Vol_Donor.Checked = false;

                    String Replacement_Donor = ds.Tables[0].Rows[0].ItemArray[81].ToString();
                    if (Replacement_Donor == "1")
                        chkReplacement_Donor.Checked = true;
                    else
                        chkReplacement_Donor.Checked = false;



                    String BloodPressure = ds.Tables[0].Rows[0].ItemArray[82].ToString();
                    txt_BloodPressure.Text = BloodPressure;

                    String PulseRate = ds.Tables[0].Rows[0].ItemArray[83].ToString();
                    txt_PulseRate.Text = PulseRate;

                    String Temperature = ds.Tables[0].Rows[0].ItemArray[84].ToString();
                    txt_Temperature.Text = Temperature;

                    String VenipunctureSite = ds.Tables[0].Rows[0].ItemArray[85].ToString();
                    txt_Venipuncture_Site.Text = VenipunctureSite;

                    String PedalOedema = ds.Tables[0].Rows[0].ItemArray[86].ToString();
                    txt_PedalOedema.Text = PedalOedema;

                    String Clubbing = ds.Tables[0].Rows[0].ItemArray[87].ToString();
                    txt_Clubbing.Text = Clubbing;

                    String Lymphadenopathy = ds.Tables[0].Rows[0].ItemArray[88].ToString();
                    txt_Lymphadenopathy.Text = Lymphadenopathy;

                    String Volume = ds.Tables[0].Rows[0].ItemArray[89].ToString();
                    txt_Volume.Text = Volume;

                }
        }
           
        }
        catch (Exception Ex)
        {
        }
    }
    protected void chk_BloodFromCamp_CheckedChanged(object sender, EventArgs e)
    {
        if (chk_BloodFromCamp.Checked)
            txt_BloodFromCamp.Enabled = true;
        else
            txt_BloodFromCamp.Enabled = false;
    }
    protected void btnsave_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            String Purchase_ID = "0";

            String HPurchase_ID = GenerateHospitalPurchaseID();
            // HPurchase_ID = "'" + HPurchase_ID + "'";

            String Purchase_Date = txt_PurchaseInvoiceDate.Text.ToString();
            String TotalPrice = "0.0";
            String Remarks = "Remark";
            String BillEntry_Date = "1/1/2009";
            String Flag = "0";
            String ParameterValue = "";
            String C_H_Purchase_ID = "";
            String C_Supplier_ID = "";
            String Reason = txtreason.Text.ToString();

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
            String Supplier_Accept_Status = "Pending";
            String Supplier_Type_Status = "Pending";
            String Supplier_Type = "Donor";


            if (Session["DonorMasterMode"].ToString() == "Edit")
            {

                //CODE TO UPDATE THE DONOR INFORMATION IN SUPPLIER MASTER LIKE(NAME ,ADDRESS, MOBNO.) HERE



                Flag = "1";
                Purchase_ID = Session["Purchase_ID"].ToString();

                ParameterValue = Purchase_ID + "|" + Session["HPurchase_ID"].ToString() + "|" + Session["DonorIDToEdit"].ToString() + "|" + Session["DonorNameToEdit"].ToString() + "|" + P_Hos_Lab_BloodBank_ID + "|" + PHos_Lab_BloodBank_Name + "|" + Purchase_Date + "|" + TotalPrice + "|" + Remarks + "|" + BillEntry_Date + "|" + Reason + "|" + Supplier_Accept_Status + "|" + Supplier_Type + "|" + UserName + "|" + Flag;
                objdb.ByProcedure("Fill_Purchase_Purchase_Master", ParameterValue);

                HPurchase_ID = Session["HPurchase_ID"].ToString();
                C_Supplier_ID = Session["DonorIDToEdit"].ToString();

                // HPurchase_ID = "'" + HPurchase_ID + "'";
                objBl.Fill_Seach_DetailOrderBy("Purchase_Child", dtgPurchaseDetailsEdit, "C_H_Purchase_ID", "C_Supplier_ID", HPurchase_ID, C_Supplier_ID, "SrNo asc");


            }

            HPurchase_ID = HPurchase_ID.Replace("'", "");

            /* REPLACE THIS LINE AFTER SUPPLIER MASTER COMPLETES
            ParameterValue = Purchase_ID + "|" + HPurchase_ID + "|" + Session["DonorMaxID"].ToString() + "|" + Supplier_Name + "|" + P_Hos_Lab_BloodBank_ID + "|" + PHos_Lab_BloodBank_Name + "|" + Purchase_Date + "|" + TotalPrice + "|" + Remarks + "|" + BillEntry_Date + "|" + Reason + "|" + Supplier_Accept_Status + "|" + Supplier_Type + "|" + UserName + "|" + Flag;
            */




            if (Session["DonorMasterMode"].ToString() == "Save")
            {
                ParameterValue = Purchase_ID + "|" + HPurchase_ID + "|" + Session["DonorMaxID"].ToString() + "|" + Session["DonorName"].ToString() + "|" + P_Hos_Lab_BloodBank_ID + "|" + PHos_Lab_BloodBank_Name + "|" + Purchase_Date + "|" + TotalPrice + "|" + Remarks + "|" + BillEntry_Date + "|" + Reason + "|" + Supplier_Accept_Status + "|" + Supplier_Type + "|" + UserName + "|" + Flag;
                objdb.ByProcedure("Fill_Purchase_Purchase_Master", ParameterValue);
                objBl.Fill_Seach_DetailOrderBy("View_PurchaseMaster", dtgPurchaseMaster, "Supplier_Type", "Donor", "Purchase_ID desc");

                //int MaxCount = 0;
                //SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["BPCS"].ToString());
                //prasad
                //SqlDataAdapter da = new SqlDataAdapter(("select max(Purchase_ID) from Purchase_Master where "), con);
                //DataSet ds = new DataSet();
                //da.Fill(ds);
                //if (ds.Tables[0].Rows.Count > 0)
                //{
                //    MaxCount = Convert.ToInt16(ds.Tables[0].Rows[0].ItemArray[0].ToString());
                //}



                //SqlDataAdapter da1 = new SqlDataAdapter("select HPurchase_ID,Supplier_ID from Purchase_Master where Purchase_ID=" + MaxCount, con);
                //DataSet ds1 = new DataSet();
                //da1.Fill(ds1);
                //if (ds1.Tables[0].Rows.Count > 0)
                //{
                //    C_H_Purchase_ID = ds1.Tables[0].Rows[0].ItemArray[0].ToString();
                //    C_Supplier_ID = ds1.Tables[0].Rows[0].ItemArray[1].ToString();
                //}

                C_H_Purchase_ID = HPurchase_ID;

                C_Supplier_ID = Session["DonorMaxID"].ToString();
                //C_Supplier_ID = Supplier_ID;

                Flag = "4";

                SrNo = hdnParameterGroupId.Value.ToString();
                ParameterValue = SrNo.ToString() + "|" + C_H_Purchase_ID + "|" + C_Supplier_ID + "|" + P_Batch_ID + "|" + PBloodGroup_Name + "|" + PBloodGroup_Qty + "|" + PBloodGroup_Qty_Unit + "|" + PBloodGroup_Packet_Qty + "|" + PBloodGroup_Packet_Unit + "|" + PBloodGroup_Rate + "|" + P_Packing_Date + "|" + P_Expriy_Date + "|" + P_Remarks + "|" + P_UserID + "|" + BGTypeID + "|" + BGType + "|" + P_SegmentNo + "|" + Charges_Type + "|" + Supplier_Accept_Status + "|" + Flag;
                objdb.ByProcedure("Fill_TempPurchaseDetails", ParameterValue);
                //objBl.Fill_Seach_DetailOrderBy("View_TempPurchaseDetails", dtgPurchaseDetails, "", "", "SR_No asc");


                objdb.ByProcedure("Fill_Purchase_Child", ParameterValue);

                Flag = "5";
                ParameterValue = SrNo.ToString() + "|" + C_H_Purchase_ID + "|" + C_Supplier_ID + "|" + P_Batch_ID + "|" + PBloodGroup_Name + "|" + PBloodGroup_Qty + "|" + PBloodGroup_Qty_Unit + "|" + PBloodGroup_Packet_Qty + "|" + PBloodGroup_Packet_Unit + "|" + PBloodGroup_Rate + "|" + P_Packing_Date + "|" + P_Expriy_Date + "|" + P_Remarks + "|" + P_UserID + "|" + BGTypeID + "|" + BGType + "|" + P_SegmentNo + "|" + Charges_Type + "|" + Supplier_Accept_Status + "|" + Flag;
                objdb.ByProcedure("Fill_TempPurchaseDetails", ParameterValue);

                objBl.Fill_Seach_DetailOrderBy("View_PurchaseMaster", dtgPurchaseMaster, "Supplier_Type", "Donor", "Purchase_ID desc");
            }
        }
        catch (Exception Ex) { }
    }
    protected void btnback_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            objBl.Fill_Seach_DetailOrderBy("View_PurchaseMaster", dtgPurchaseMaster, "Supplier_Type", "Donor", "Purchase_ID desc");
            Session["DonorMasterMode"] = "Save";
            mltView.SetActiveView(vwMaster);
            lnkAddBloodDetails.Enabled = true;
            lnkUpdateDonorDetails.Enabled = false;
            ClearTempData();
        }
        catch (Exception EX) { }
    }
    public void ClearTempData()
    {
        try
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
    catch (Exception EX) { }

    }
    protected void btnaddnew_Click(object sender, ImageClickEventArgs e)
    {
       try
       {
        lnkAddBloodDetails.Enabled = false;
        lnkAdddonorDetails.Enabled = true;
        lnkUpdateDonorDetails.Enabled = false;
        txtreason.Text = "";
        txt_PurchaseInvoiceDate.Text = "";
        dtgPurchaseDetailsEdit.Visible = false;
        dtgPurchaseDetails.Visible = true;
        dtgPurchaseDetails.DataSource = null;
        dtgPurchaseDetails.DataBind();
        mltView.SetActiveView(vwDetail);
        }
        catch (Exception EX) { }
    }
    protected void btnSaveDonor_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            String D_Hos_ID = P_Hos_Lab_BloodBank_ID;
            String D_Hos_Name = PHos_Lab_BloodBank_Name;
            String DonormaxID = "";
            String Supplier_ID = "";
            String Supplier_Name = txt_DonorName.Text;
            String Supplier_Address = txt_DonorAddress.Text;
            String MobNo = txt_MobNo.Text;
            String S_Hos_ID = P_Hos_Lab_BloodBank_ID;
            String S_Hos_Name = PHos_Lab_BloodBank_Name;
            String S_Email_ID = txt_EmailAddress.Text;
            String DateofBirth = txt_DateofBirth.Text;
            String Sex = drp_Sex.SelectedItem.Text;
            String Supplier_Status = "Donor";
            String Blood_Come_Status = "";
            if (chk_BloodFromCamp.Checked)
            {
                Blood_Come_Status = "CAMP";
            }
            String CampLocation = txt_BloodFromCamp.Text;
            String AcceptStatus = "Pending";
            String User_Name = UserName;
            String S_Remark = "remarks";
            String SupplierFlag = "0";

            String DonorChild_ID = "0";
            String DC_Donor_id = "";
            String DC_Donor_Name = "";
            if (Session["DonorMasterMode"].ToString() == "Edit")
            {
                if (Session["UpdateDonorDetails"].ToString() == "Edit")
                {
                    SupplierFlag = "1";
                    String SupplierParameters = Session["DonorIDToEdit"].ToString() + "|" + Supplier_Name + "|" + Supplier_Address + "|" + MobNo + "|" + S_Hos_ID + "|" + S_Hos_Name + "|" + S_Email_ID + "|" + DateofBirth + "|" + Sex + "|" + Supplier_Status + "|" + Blood_Come_Status + "|" + CampLocation + "|" + AcceptStatus + "|" + User_Name + "|" + S_Remark + "|" + SupplierFlag;
                    objdb.ByProcedure("Fill_Supplier_Master", SupplierParameters);


                    SqlCommand cmd = new SqlCommand();
                    try
                    {
                        cmd.CommandText = "update Donor_Child set DC_Donor_Name='" + Supplier_Name + "' where DC_Donor_id='" + Session["DonorIDToEdit"].ToString() + "'";
                        cmd.Connection = new SqlConnection(ConfigurationManager.ConnectionStrings["BPCS"].ToString());
                        cmd.Connection.Open();
                        cmd.ExecuteNonQuery();
                        cmd.Connection.Close();

                        cmd.CommandText = "update Purchase_master set Supplier_Name='" + Supplier_Name + "' where Supplier_ID='" + Session["DonorIDToEdit"].ToString() + "'";
                        cmd.Connection = new SqlConnection(ConfigurationManager.ConnectionStrings["BPCS"].ToString());
                        cmd.Connection.Open();
                        cmd.ExecuteNonQuery();
                        cmd.Connection.Close();

                    }
                    catch (Exception ex)
                    {
                        cmd.Connection.Close();
                    }
                }
            }

            string master_Mode = Session["DonorMasterMode"].ToString();
            if (Session["DonorMasterMode"].ToString() == "Save")
            {
                if (Session["UpdateDonorDetails"].ToString() == "Edit")
                {
                    SupplierFlag = "1";
                    String SupplierParameters = Session["DonorMaxId"].ToString() + "|" + Supplier_Name + "|" + Supplier_Address + "|" + MobNo + "|" + S_Hos_ID + "|" + S_Hos_Name + "|" + S_Email_ID + "|" + DateofBirth + "|" + Sex + "|" + Supplier_Status + "|" + Blood_Come_Status + "|" + CampLocation + "|" + AcceptStatus + "|" + User_Name + "|" + S_Remark + "|" + SupplierFlag;
                    objdb.ByProcedure("Fill_Supplier_Master", SupplierParameters);

                    SqlCommand cmd = new SqlCommand();
                    try
                    {
                     cmd.CommandText = "update Donor_Child set DC_Donor_Name='" + Supplier_Name + "' where DC_Donor_id='" + Session["DonorMaxId"].ToString() + "'";
                    cmd.Connection = new SqlConnection(ConfigurationManager.ConnectionStrings["BPCS"].ToString());
                    cmd.Connection.Open();
                    cmd.ExecuteNonQuery();
                    cmd.Connection.Close();

                   

                    }
                    catch(Exception ex)
                    {
                        cmd.Connection.Close();
                    }
                }
            }

            if (Session["UpdateDonorDetails"].ToString() == "Save")
            {

                lnkAddBloodDetails.Enabled = true;
                String SupplierParameters = Supplier_ID + "|" + Supplier_Name + "|" + Supplier_Address + "|" + MobNo + "|" + S_Hos_ID + "|" + S_Hos_Name + "|" + S_Email_ID + "|" + DateofBirth + "|" + Sex + "|" + Supplier_Status + "|" + Blood_Come_Status + "|" + CampLocation + "|" + AcceptStatus + "|" + User_Name + "|" + S_Remark + "|" + SupplierFlag;
                objdb.ByProcedure("Fill_Supplier_Master", SupplierParameters);


                SqlDataAdapter da = new SqlDataAdapter();
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "select Max( Supplier_ID) from Supplier_Master ";
                cmd.Connection = new SqlConnection(ConfigurationManager.ConnectionStrings["BPCS"].ToString());
                da.SelectCommand = cmd;
                DataSet ds = new DataSet();
                da.Fill(ds);

                if (ds.Tables[0].Rows.Count > 0)
                    DonormaxID = ds.Tables[0].Rows[0].ItemArray[0].ToString();
                /* Replace this line to get max id hospital wise 
                 * DonormaxID = objdb.BySingleValue("select Max( cast (Supplier_ID as  varchar(50))) from Supplier_Master where S_Hos_ID=" + D_Hos_ID);
                 * 
                 */
                Session["DonorMaxId"] = DonormaxID.ToString();
                Session["DonorName"] = txt_DonorName.Text;
            }


            DC_Donor_id = Session["DonorMaxID"].ToString();
            DC_Donor_Name = Session["DonorName"].ToString();

            String Age = txt_Age.Text.ToString();
            String Weight = txt_weight.Text.ToString();
            String Height = txt_Height.Text.ToString();
            String HB = txt_Hemoglobin.Text.ToString();
            String BloodGroupRH = txt_BloodGroupRH.Text.ToString();



            String Eaten_L14Hr = "";
            if (ChkEaten4HRS.Checked == true)
                Eaten_L14Hr = "1";
            else
                Eaten_L14Hr = "0";

            String Slept_L3N = "";
            if (ChkSleptWell.Checked == true)
                Slept_L3N = "1";
            else
                Slept_L3N = "0";


            String Aspirin_L3D = "";
            if (chkAspirin_L3D.Checked == true)
                Aspirin_L3D = "1";
            else
                Aspirin_L3D = "0";

            String Medicine_at_Paresent = "";
            if (chkMedicine_at_Paresent.Checked == true)
                Medicine_at_Paresent = "1";
            else
                Medicine_at_Paresent = "0";

            String DonatedBlood_L3M = "";
            if (chkDonatedBlood_L3M.Checked == true)
                DonatedBlood_L3M = "1";
            else
                DonatedBlood_L3M = "0";

            String Discomfort_DuringPrior = "";
            if (chkDiscomfort_DuringPrior.Checked == true)
                Discomfort_DuringPrior = "1";
            else
                Discomfort_DuringPrior = "0";

            String Jaundice = "";
            if (chkJaundice.Checked == true)
                Jaundice = "1";
            else
                Jaundice = "0";

            String Pos_HBsAg = "";
            if (chkPos_HBsAg.Checked == true)
                Pos_HBsAg = "1";
            else
                Pos_HBsAg = "0";

            String Janndice_L1Y = "";
            if (chkJanndice_L1Y.Checked == true)
                Janndice_L1Y = "1";
            else
                Janndice_L1Y = "0";


            String Malaria_OR_AntiM_Drugs = "";
            if (chkMalaria_OR_AntiM_Drugs.Checked == true)
                Malaria_OR_AntiM_Drugs = "1";
            else
                Malaria_OR_AntiM_Drugs = "0";


            String AIDS = "";
            if (chkAIDS.Checked == true)
                AIDS = "1";
            else
                AIDS = "0";


            String NightSweats_6Mon = "";
            if (chkNightSweats_6Mon.Checked == true)
                NightSweats_6Mon = "1";
            else
                NightSweats_6Mon = "0";

            String Diarrhoea_6Mon = "";
            if (chkDiarrhoea_6Mon.Checked == true)
                Diarrhoea_6Mon = "1";
            else
                Diarrhoea_6Mon = "0";


            String Unexplained_6Mon = "";
            if (chkUnexplained_6Mon.Checked == true)
                Unexplained_6Mon = "1";
            else
                Unexplained_6Mon = "0";


            String SwollenGland_6Mon = "";
            if (chkSwollenGland_6Mon.Checked == true)
                SwollenGland_6Mon = "1";
            else
                SwollenGland_6Mon = "0";

            String PersistentFeaver_6Mon = "";
            if (chkPersistentFeaver_6Mon.Checked == true)
                PersistentFeaver_6Mon = "1";
            else
                PersistentFeaver_6Mon = "0";

            String Typhoid_12Mon = "";
            if (chkTyphoid_12Mon.Checked == true)
                Typhoid_12Mon = "1";
            else
                Typhoid_12Mon = "0";

            String Measles_6Mon = "";
            if (chkMeasles_6Mon.Checked == true)
                Measles_6Mon = "1";
            else
                Measles_6Mon = "0";

            String Mumps_6Mon = "";
            if (chkMumps_6Mon.Checked == true)
                Mumps_6Mon = "1";
            else
                Mumps_6Mon = "0";

            String ChickentPox_6Mon = "";
            if (chkMumps_6Mon.Checked == true)
                Mumps_6Mon = "1";
            else
                Mumps_6Mon = "0";

            String Cholear_15D = "";
            if (chkCholear_15D.Checked == true)
                Cholear_15D = "1";
            else
                Cholear_15D = "0";

            String Typhoid_15D = "";
            if (chkTyphoid_15D.Checked == true)
                Typhoid_15D = "1";
            else
                Typhoid_15D = "0";

            String Diptheria_15D = "";
            if (chkDiptheria_15D.Checked == true)
                Diptheria_15D = "1";
            else
                Diptheria_15D = "0";


            String Plague_15D = "";
            if (chkPlague_15D.Checked == true)
                Plague_15D = "1";
            else
                Plague_15D = "0";


            String Tetanus_15D = "";
            if (chkTetanus_15D.Checked == true)
                Tetanus_15D = "1";
            else
                Tetanus_15D = "0";

            String Gammaglobulin_15D = "";
            if (chkGammaglobulin_15D.Checked == true)
                Gammaglobulin_15D = "1";
            else
                Gammaglobulin_15D = "0";


            String Accident_6Mon = "";
            if (chkAccident_6Mon.Checked == true)
                Accident_6Mon = "1";
            else
                Accident_6Mon = "0";


            String Operation_6Mon = "";
            if (chkOperation_6Mon.Checked == true)
                Operation_6Mon = "1";
            else
                Operation_6Mon = "0";

            String DentalProc_6Mon = "";
            if (chkDentalProc_6Mon.Checked == true)
                DentalProc_6Mon = "1";
            else
                DentalProc_6Mon = "0";

            String Blood = "";
            if (chkBlood.Checked == true)
                Blood = "1";
            else
                Blood = "0";

            String ReceivedBlood_Com_6Mon = "";
            if (chkReceivedBlood_Com_6Mon.Checked == true)
                ReceivedBlood_Com_6Mon = "1";
            else
                ReceivedBlood_Com_6Mon = "0";

            String Tattoo_6Mon = "";
            if (chkTattoo_6Mon.Checked == true)
                Tattoo_6Mon = "1";
            else
                Tattoo_6Mon = "0";


            String Acupuncture_6Mon = "";
            if (chkAcupuncture_6Mon.Checked == true)
                Acupuncture_6Mon = "1";
            else
                Acupuncture_6Mon = "0";

            String EarPiercing_6Mon = "";
            if (chkEarPiercing_6Mon.Checked == true)
                EarPiercing_6Mon = "1";
            else
                EarPiercing_6Mon = "0";

            String HO_Alcohol_24H = "";
            if (chkHO_Alcohol_24H.Checked == true)
                HO_Alcohol_24H = "1";
            else
                HO_Alcohol_24H = "0";

            String HO_DogBiteVac_1Y = "";
            if (chkHO_DogBiteVac_1Y.Checked == true)
                HO_DogBiteVac_1Y = "1";
            else
                HO_DogBiteVac_1Y = "0";

            String HO_RabiesVaccination_1Y = "";
            if (chkHO_RabiesVaccination_1Y.Checked == true)
                HO_RabiesVaccination_1Y = "1";
            else
                HO_RabiesVaccination_1Y = "0";

            String Allergy = "";
            if (chkAllergy.Checked == true)
                Allergy = "1";
            else
                Allergy = "0";

            String Amoebaisis = "";
            if (chkAmoebaisis.Checked == true)
                Amoebaisis = "1";
            else
                Amoebaisis = "0";

            String ColdCough = "";
            if (chkColdCough.Checked == true)
                ColdCough = "1";
            else
                ColdCough = "0";

            String LungDisease = "";
            if (chkLungDisease.Checked == true)
                LungDisease = "1";
            else
                LungDisease = "0";

            String EndocrineDiscorders = "";
            if (chkEndocrineDiscorders.Checked == true)
                EndocrineDiscorders = "1";
            else
                EndocrineDiscorders = "0";

            String Eplilepsy = "";
            if (chkEplilepsy.Checked == true)
                Eplilepsy = "1";
            else
                Eplilepsy = "0";

            String Influenza = "";
            if (chkInfluenza.Checked == true)
                Influenza = "1";
            else
                Influenza = "0";

            String Tuberculosis = "";
            if (chkTuberculosis.Checked == true)
                Tuberculosis = "1";
            else
                Tuberculosis = "0";

            String KidneyDisease = "";
            if (chkKidneyDisease.Checked == true)
                KidneyDisease = "1";
            else
                KidneyDisease = "0";

            String PolycythemiaVera = "";
            if (chkPolycythemiaVera.Checked == true)
                PolycythemiaVera = "1";
            else
                PolycythemiaVera = "0";

            String Fever = "";
            if (chkFever.Checked == true)
                Fever = "1";
            else
                Fever = "0";

            String Gonorrhoea = "";
            if (chkGonorrhoea.Checked == true)
                Gonorrhoea = "1";
            else
                Gonorrhoea = "0";

            String HeartDisease = "";
            if (chkHeartDisease.Checked == true)
                HeartDisease = "1";
            else
                HeartDisease = "0";

            String BleedingTendency = "";
            if (chkBleedingTendency.Checked == true)
                BleedingTendency = "1";
            else
                BleedingTendency = "0";


            String Asthma = "";
            if (chkAsthma.Checked == true)
                Asthma = "1";
            else
                Asthma = "0";

            String Leprosy = "";
            if (chkLeprosy.Checked == true)
                Leprosy = "1";
            else
                Leprosy = "0";

            String Schizophrenia = "";
            if (chkSchizophrenia.Checked == true)
                Schizophrenia = "1";
            else
                Schizophrenia = "0";



            String FaintingAttack = "";
            if (chkFaintingAttack.Checked == true)
                FaintingAttack = "1";
            else
                FaintingAttack = "0";


            String Diabetes = "";
            if (chkDiabetes.Checked == true)
                Diabetes = "1";
            else
                Diabetes = "0";

            String Syphilis = "";
            if (chkSyphilis.Checked == true)
                Syphilis = "1";
            else
                Syphilis = "0";


            String LiverDiseases = "";
            if (chkLiverDiseases.Checked == true)
                LiverDiseases = "1";
            else
                LiverDiseases = "0";



            String SkinDiseases = "";
            if (chkSkinDiseases.Checked == true)
                SkinDiseases = "1";
            else
                SkinDiseases = "0";



            String Gout = "";
            if (chkGout.Checked == true)
                Gout = "1";
            else
                Gout = "0";

            String Cancer = "";
            if (chkCancer.Checked == true)
                Cancer = "1";
            else
                Cancer = "0";

            String HighBP = "";
            if (chkHighBP.Checked == true)
                HighBP = "1";
            else
                HighBP = "0";


            String UnexplainedWtLoss = "";
            if (chkUnexplainedWtLoss.Checked == true)
                UnexplainedWtLoss = "1";
            else
                UnexplainedWtLoss = "0";

            String W_Pregnant = "";
            if (chkW_Pregnant.Checked == true)
                W_Pregnant = "1";
            else
                W_Pregnant = "0";


            String W_ChildLess_L6months = "";
            if (chkW_ChildLess_L6months.Checked == true)
                W_ChildLess_L6months = "1";
            else
                W_ChildLess_L6months = "0";


            String W_Abortion_6Mon = "";
            if (chkW_Abortion_6Mon.Checked == true)
                W_Abortion_6Mon = "1";
            else
                W_Abortion_6Mon = "0";

            String FDA_REQ = "";
            if (chkFDA_REQ.Checked == true)
                FDA_REQ = "1";
            else
                FDA_REQ = "0";

            String S_MedianCubital_Vein = "";
            if (chkS_MedianCubital_Vein.Checked == true)
                S_MedianCubital_Vein = "1";
            else
                S_MedianCubital_Vein = "0";

            String S_Lateral_Vain = "";
            if (chkS_Lateral_Vain.Checked == true)
                S_Lateral_Vain = "1";
            else
                S_Lateral_Vain = "0";

            String Middle_Cubital_Vein = "";
            if (chkMiddle_Cubital_Vein.Checked == true)
                Middle_Cubital_Vein = "1";
            else
                Middle_Cubital_Vein = "0";


            String Voluntary_Donor = "";
            if (chkVoluntary_Donor.Checked == true)
                Voluntary_Donor = "1";
            else
                Voluntary_Donor = "0";

            String Regular_Vol_Donor = "";
            if (chkRegular_Vol_Donor.Checked == true)
                Regular_Vol_Donor = "1";
            else
                Regular_Vol_Donor = "0";

            String Replacement_Donor = "";
            if (chkReplacement_Donor.Checked == true)
                Replacement_Donor = "1";
            else
                Replacement_Donor = "0";

            String BloodPressure = txt_BloodPressure.Text;


            String PulseRate = txt_PulseRate.Text;


            String Temperature = txt_Temperature.Text;


            String VenipunctureSite = txt_Venipuncture_Site.Text;



            String PedalOedema = txt_PedalOedema.Text;


            String Clubbing = txt_Clubbing.Text;


            String Lymphadenopathy = txt_Lymphadenopathy.Text;


            String Volume = txt_Volume.Text;

            String Flag = "0";
            String ParameterValue = "";
            if (Session["DonorMasterMode"].ToString() == "Save")
            {
                if (Session["UpdateDonorDetails"].ToString() == "Edit" && lnkUpdateDonorDetails.Enabled)
                {
                    Flag = "1";
                    ParameterValue = DonorChild_ID + "|" + Session["DonorMaxID"].ToString() + "|" + Supplier_Name + "|" + D_Hos_ID + "|" + D_Hos_Name + "|" + Age + "|" + Weight + "|" + Height + "|" + HB + "|" + BloodGroupRH + "|" + Eaten_L14Hr + "|" + Slept_L3N + "|" + Aspirin_L3D + "|" + Medicine_at_Paresent + "|" + DonatedBlood_L3M + "|" + Discomfort_DuringPrior + "|" + Jaundice + "|" + Pos_HBsAg + "|" + Janndice_L1Y + "|" + Malaria_OR_AntiM_Drugs + "|" + AIDS + "|" + NightSweats_6Mon + "|" + Diarrhoea_6Mon + "|" + Unexplained_6Mon + "|" + SwollenGland_6Mon + "|" + PersistentFeaver_6Mon + "|" + Typhoid_12Mon + "|" + Measles_6Mon + "|" + Mumps_6Mon + "|" + ChickentPox_6Mon + "|" + Cholear_15D + "|" + Typhoid_15D + "|" + Diptheria_15D + "|" + Plague_15D + "|" + Tetanus_15D + "|" + Gammaglobulin_15D + "|" + Accident_6Mon + "|" + Operation_6Mon + "|" + DentalProc_6Mon + "|" + Blood + "|" + ReceivedBlood_Com_6Mon + "|" + Tattoo_6Mon + "|" + Acupuncture_6Mon + "|" + EarPiercing_6Mon + "|" + HO_Alcohol_24H + "|" + HO_DogBiteVac_1Y + "|" + HO_RabiesVaccination_1Y + "|" + Allergy + "|" + Amoebaisis + "|" + ColdCough + "|" + LungDisease + "|" + EndocrineDiscorders + "|" + Eplilepsy + "|" + Influenza + "|" + Tuberculosis + "|" + KidneyDisease + "|" + PolycythemiaVera + "|" + Fever + "|" + Gonorrhoea + "|" + HeartDisease + "|" + BleedingTendency + "|" + Asthma + "|" + Leprosy + "|" + Schizophrenia + "|" + FaintingAttack + "|" + Diabetes + "|" + Syphilis + "|" + LiverDiseases + "|" + SkinDiseases + "|" + Gout + "|" + Cancer + "|" + HighBP + "|" + UnexplainedWtLoss + "|" + W_Pregnant + "|" + W_ChildLess_L6months + "|" + W_Abortion_6Mon + "|" + FDA_REQ + "|" + S_MedianCubital_Vein + "|" + S_Lateral_Vain + "|" + Middle_Cubital_Vein + "|" + Voluntary_Donor + "|" + Regular_Vol_Donor + "|" + Replacement_Donor + "|" + BloodPressure + "|" + PulseRate + "|" + Temperature + "|" + VenipunctureSite + "|" + PedalOedema + "|" + Clubbing + "|" + Lymphadenopathy + "|" + Volume + "|" + Flag;
                    Session["DonorName"] = Supplier_Name;
                }
            }
            if (Session["DonorMasterMode"].ToString() == "Edit")
            {
                if (Session["UpdateDonorDetails"].ToString() == "Edit" && lnkUpdateDonorDetails.Enabled)
                {
                    Flag = "1";
                    ParameterValue = DonorChild_ID + "|" + Session["DonorIDToEdit"].ToString() + "|" + Supplier_Name + "|" + D_Hos_ID + "|" + D_Hos_Name + "|" + Age + "|" + Weight + "|" + Height + "|" + HB + "|" + BloodGroupRH + "|" + Eaten_L14Hr + "|" + Slept_L3N + "|" + Aspirin_L3D + "|" + Medicine_at_Paresent + "|" + DonatedBlood_L3M + "|" + Discomfort_DuringPrior + "|" + Jaundice + "|" + Pos_HBsAg + "|" + Janndice_L1Y + "|" + Malaria_OR_AntiM_Drugs + "|" + AIDS + "|" + NightSweats_6Mon + "|" + Diarrhoea_6Mon + "|" + Unexplained_6Mon + "|" + SwollenGland_6Mon + "|" + PersistentFeaver_6Mon + "|" + Typhoid_12Mon + "|" + Measles_6Mon + "|" + Mumps_6Mon + "|" + ChickentPox_6Mon + "|" + Cholear_15D + "|" + Typhoid_15D + "|" + Diptheria_15D + "|" + Plague_15D + "|" + Tetanus_15D + "|" + Gammaglobulin_15D + "|" + Accident_6Mon + "|" + Operation_6Mon + "|" + DentalProc_6Mon + "|" + Blood + "|" + ReceivedBlood_Com_6Mon + "|" + Tattoo_6Mon + "|" + Acupuncture_6Mon + "|" + EarPiercing_6Mon + "|" + HO_Alcohol_24H + "|" + HO_DogBiteVac_1Y + "|" + HO_RabiesVaccination_1Y + "|" + Allergy + "|" + Amoebaisis + "|" + ColdCough + "|" + LungDisease + "|" + EndocrineDiscorders + "|" + Eplilepsy + "|" + Influenza + "|" + Tuberculosis + "|" + KidneyDisease + "|" + PolycythemiaVera + "|" + Fever + "|" + Gonorrhoea + "|" + HeartDisease + "|" + BleedingTendency + "|" + Asthma + "|" + Leprosy + "|" + Schizophrenia + "|" + FaintingAttack + "|" + Diabetes + "|" + Syphilis + "|" + LiverDiseases + "|" + SkinDiseases + "|" + Gout + "|" + Cancer + "|" + HighBP + "|" + UnexplainedWtLoss + "|" + W_Pregnant + "|" + W_ChildLess_L6months + "|" + W_Abortion_6Mon + "|" + FDA_REQ + "|" + S_MedianCubital_Vein + "|" + S_Lateral_Vain + "|" + Middle_Cubital_Vein + "|" + Voluntary_Donor + "|" + Regular_Vol_Donor + "|" + Replacement_Donor + "|" + BloodPressure + "|" + PulseRate + "|" + Temperature + "|" + VenipunctureSite + "|" + PedalOedema + "|" + Clubbing + "|" + Lymphadenopathy + "|" + Volume + "|" + Flag;
                }
            }
            if (lnkAdddonorDetails.Enabled)
            {
                Flag = "0";
                ParameterValue = DonorChild_ID + "|" + DC_Donor_id + "|" + DC_Donor_Name + "|" + D_Hos_ID + "|" + D_Hos_Name + "|" + Age + "|" + Weight + "|" + Height + "|" + HB + "|" + BloodGroupRH + "|" + Eaten_L14Hr + "|" + Slept_L3N + "|" + Aspirin_L3D + "|" + Medicine_at_Paresent + "|" + DonatedBlood_L3M + "|" + Discomfort_DuringPrior + "|" + Jaundice + "|" + Pos_HBsAg + "|" + Janndice_L1Y + "|" + Malaria_OR_AntiM_Drugs + "|" + AIDS + "|" + NightSweats_6Mon + "|" + Diarrhoea_6Mon + "|" + Unexplained_6Mon + "|" + SwollenGland_6Mon + "|" + PersistentFeaver_6Mon + "|" + Typhoid_12Mon + "|" + Measles_6Mon + "|" + Mumps_6Mon + "|" + ChickentPox_6Mon + "|" + Cholear_15D + "|" + Typhoid_15D + "|" + Diptheria_15D + "|" + Plague_15D + "|" + Tetanus_15D + "|" + Gammaglobulin_15D + "|" + Accident_6Mon + "|" + Operation_6Mon + "|" + DentalProc_6Mon + "|" + Blood + "|" + ReceivedBlood_Com_6Mon + "|" + Tattoo_6Mon + "|" + Acupuncture_6Mon + "|" + EarPiercing_6Mon + "|" + HO_Alcohol_24H + "|" + HO_DogBiteVac_1Y + "|" + HO_RabiesVaccination_1Y + "|" + Allergy + "|" + Amoebaisis + "|" + ColdCough + "|" + LungDisease + "|" + EndocrineDiscorders + "|" + Eplilepsy + "|" + Influenza + "|" + Tuberculosis + "|" + KidneyDisease + "|" + PolycythemiaVera + "|" + Fever + "|" + Gonorrhoea + "|" + HeartDisease + "|" + BleedingTendency + "|" + Asthma + "|" + Leprosy + "|" + Schizophrenia + "|" + FaintingAttack + "|" + Diabetes + "|" + Syphilis + "|" + LiverDiseases + "|" + SkinDiseases + "|" + Gout + "|" + Cancer + "|" + HighBP + "|" + UnexplainedWtLoss + "|" + W_Pregnant + "|" + W_ChildLess_L6months + "|" + W_Abortion_6Mon + "|" + FDA_REQ + "|" + S_MedianCubital_Vein + "|" + S_Lateral_Vain + "|" + Middle_Cubital_Vein + "|" + Voluntary_Donor + "|" + Regular_Vol_Donor + "|" + Replacement_Donor + "|" + BloodPressure + "|" + PulseRate + "|" + Temperature + "|" + VenipunctureSite + "|" + PedalOedema + "|" + Clubbing + "|" + Lymphadenopathy + "|" + Volume + "|" + Flag;
            }
            objdb.ByProcedure("Fill_Donor_Child", ParameterValue);
            Session["UpdateDonorDetails"] = "Save";
            //String DonormaxID = objdb.BySingleValue("select Max( cast (DonorChild_ID as  varchar(50))) from Donor_Child where D_Hos_ID=" + D_Hos_ID);
            //Session["DonorMaxID"] = DonormaxID.ToString();
            //Session["DonorName"] = txt_DonorName.Text;
            //Session["FromDonor"] = "true";
            // Response.Redirect("frmPurchaseOrderofHos.aspx");
            lnkAdddonorDetails.Enabled = false;
            lnkUpdateDonorDetails.Enabled = true;
            lnkAddBloodDetails.Enabled = true;
            ClearDonorInforamtion();
            EnableDisableFinalSave();
        }
        catch (Exception ex)
        {

        }
    }
    public void ClearDonorInforamtion()
    {
        try
        {
            txt_DonorName.Text = "";
            txt_MobNo.Text = "";
            txt_EmailAddress.Text = "";
            txt_DonorAddress.Text = "";
            txt_DateofBirth.Text = "";
            txt_Age.Text = "";
            txt_weight.Text = "";
            txt_Height.Text = "";
            txt_Hemoglobin.Text = "";
            txt_BloodGroupRH.Text = "";

            ChkEaten4HRS.Checked = false;


            ChkSleptWell.Checked = false;


            chkAspirin_L3D.Checked = false;


            chkMedicine_at_Paresent.Checked = false;


            chkDonatedBlood_L3M.Checked = false;


            chkDiscomfort_DuringPrior.Checked = false;


            chkJaundice.Checked = false;


            chkPos_HBsAg.Checked = false;


            chkJanndice_L1Y.Checked = false;


            chkMalaria_OR_AntiM_Drugs.Checked = false;



            chkAIDS.Checked = false;



            chkNightSweats_6Mon.Checked = false;


            chkDiarrhoea_6Mon.Checked = false;


            chkUnexplained_6Mon.Checked = false;


            chkSwollenGland_6Mon.Checked = false;


            chkPersistentFeaver_6Mon.Checked = false;


            chkTyphoid_12Mon.Checked = false;



            chkMeasles_6Mon.Checked = false;


            chkMumps_6Mon.Checked = false;


            chkChickentPox_6Mon.Checked = false;

            chkCholear_15D.Checked = false;


            chkTyphoid_15D.Checked = false;



            chkDiptheria_15D.Checked = false;



            chkPlague_15D.Checked = false;


            chkTetanus_15D.Checked = false;


            chkGammaglobulin_15D.Checked = false;



            chkAccident_6Mon.Checked = false;


            chkOperation_6Mon.Checked = false;


            chkDentalProc_6Mon.Checked = false;


            chkBlood.Checked = false;


            chkReceivedBlood_Com_6Mon.Checked = false;



            chkTattoo_6Mon.Checked = false;


            chkAcupuncture_6Mon.Checked = false;


            chkEarPiercing_6Mon.Checked = false;


            chkHO_Alcohol_24H.Checked = false;

            chkHO_DogBiteVac_1Y.Checked = false;



            chkHO_RabiesVaccination_1Y.Checked = false;


            chkAllergy.Checked = false;


            chkAmoebaisis.Checked = false;


            chkColdCough.Checked = false;


            chkLungDisease.Checked = false;


            chkEndocrineDiscorders.Checked = false;


            chkEplilepsy.Checked = false;

            chkInfluenza.Checked = false;

            chkTuberculosis.Checked = false;


            chkKidneyDisease.Checked = false;


            chkPolycythemiaVera.Checked = false;


            chkFever.Checked = false;


            chkGonorrhoea.Checked = false;


            chkHeartDisease.Checked = false;


            chkBleedingTendency.Checked = false;



            chkAsthma.Checked = false;


            chkLeprosy.Checked = false;



            chkSchizophrenia.Checked = false;



            chkFaintingAttack.Checked = false;



            chkDiabetes.Checked = false;



            chkSyphilis.Checked = false;



            chkLiverDiseases.Checked = false;


            chkSkinDiseases.Checked = false;

            chkGout.Checked = false;


            chkCancer.Checked = false;


            chkHighBP.Checked = false;


            chkUnexplainedWtLoss.Checked = false;

            chkW_Pregnant.Checked = false;


            chkW_ChildLess_L6months.Checked = false;


            chkW_Abortion_6Mon.Checked = false;

            chkFDA_REQ.Checked = false;

            chkS_MedianCubital_Vein.Checked = false;


            chkS_Lateral_Vain.Checked = false;


            chkMiddle_Cubital_Vein.Checked = false;

            chkVoluntary_Donor.Checked = false;


            chkRegular_Vol_Donor.Checked = false;


            chkReplacement_Donor.Checked = false;



            txt_BloodPressure.Text = "";

            txt_PulseRate.Text = "";

            txt_Temperature.Text = "";

            txt_Venipuncture_Site.Text = "";

            txt_PedalOedema.Text = "";

            txt_Clubbing.Text = "";

            txt_Lymphadenopathy.Text = "";

            txt_Volume.Text = "";
        }
        catch (Exception Ex)
        {
        }

    }
    protected void btnBackDonor_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            mltView.SetActiveView(vwDetail);
            EnableDisableFinalSave();
            ClearDonorInforamtion();
        }
        catch (Exception Ex)
        {
        }
    }
    protected void CancelButton_Click(object sender, ImageClickEventArgs e)
    {

    }
    protected void OkButton_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            String SrNo = "0";
            String C_H_Purchase_ID = "";
            String C_Supplier_ID = "";
            String P_Batch_ID = txt_Batch_ID.Text.ToString();
            String PBloodGroup_Name = drp_BloodGroup_Name_List.SelectedItem.Text.ToString();
            String PBloodGroup_Qty = txt_BloodGroupQty.Text.ToString();
            String PBloodGroup_Qty_Unit = drp_BloodGroupQTYUnit.SelectedItem.Text.ToString();
            String PBloodGroup_Packet_Qty = txt_PacketQty.Text.ToString();
            String PBloodGroup_Packet_Unit = drp_PacketUnit.SelectedItem.Text.ToString();
            String PBloodGroup_Rate = txt_BloodGroupRate.Text.ToString();
            String P_Packing_Date = txt_BloodPakingDate.Text;
            String P_Expriy_Date = txt_BloodExpiryDate.Text.ToString();
            String P_Remarks = "";
            String P_UserID = "";
            String Flag = "0";
            String Stock_ID = "0";
            String B_Hos_Lab_BloodBank_ID = "2";
            String B_Hos_Lab_BloodBank_Name = "BBName";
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

            if (Session["DonorMasterMode"].ToString() == "Edit")
            {
                if (Session["DonorChildMode"].ToString() == "Edit")
                {
                    Flag = "1";
                    SrNo = hdnParameterGroupId.Value.ToString();
                    String ParameterValue = SrNo.ToString() + "|" + C_H_Purchase_ID + "|" + C_Supplier_ID + "|" + P_Batch_ID + "|" + PBloodGroup_Name + "|" + PBloodGroup_Qty + "|" + PBloodGroup_Qty_Unit + "|" + PBloodGroup_Packet_Qty + "|" + PBloodGroup_Packet_Unit + "|" + PBloodGroup_Rate + "|" + P_Packing_Date + "|" + P_Expriy_Date + "|" + P_Remarks + "|" + P_UserID + "|" + BGTypeID + "|" + BGType + "|" + P_SegmentNo + "|" + Charges_Type + "|" + Supplier_Accept_Status + "|" + Flag;
                    objdb.ByProcedure("Fill_Purchase_Child", ParameterValue);
                    objBl.Fill_Seach_DetailOrderBy("Purchase_Child", dtgPurchaseDetailsEdit, "C_H_Purchase_ID", "C_Supplier_ID", "'" + Session["DonorHPurchase_ID"].ToString() + "'", Session["DonorSupplier_ID"].ToString(), "SrNo asc");
                    //objBl.Fill_Seach_DetailOrderBy("View_PurchaseChild", dtgPurchaseDetailsEdit, "", "", "SrNo desc");         
                    //int Total = Convert.ToInt16(Session["Total"].ToString()) - Convert.ToInt16(Session["BGRate"].ToString()) + Convert.ToInt16(txt_BloodGroupRate.Text);
                    //Session["Total"] = Total.ToString();
                    //txt_TotalInvoiceAmount.Text = Total.ToString();
                    ModalPopupExtender.Hide();
                    hdnModeType.Value = "1";
                    Session["DonorChildMode"] = "Save";
                }

            }
            else
            {
                if (Session["DonorChildMode"].ToString() == "Edit")
                {
                    Flag = "1";
                    SrNo = hdnParameterGroupId.Value.ToString();
                    String ParameterValue = SrNo.ToString() + "|" + C_H_Purchase_ID + "|" + C_Supplier_ID + "|" + P_Batch_ID + "|" + PBloodGroup_Name + "|" + PBloodGroup_Qty + "|" + PBloodGroup_Qty_Unit + "|" + PBloodGroup_Packet_Qty + "|" + PBloodGroup_Packet_Unit + "|" + PBloodGroup_Rate + "|" + P_Packing_Date + "|" + P_Expriy_Date + "|" + P_Remarks + "|" + P_UserID + "|" + BGTypeID + "|" + BGType + "|" + P_SegmentNo + "|" + Charges_Type + "|" + Supplier_Accept_Status + "|" + Flag;
                    objdb.ByProcedure("Fill_TempPurchaseDetails", ParameterValue);
                    //objBl.Fill_Seach_DetailOrderBy("View_TempPurchaseDetails", dtgPurchaseDetails, "C_H_Purchase_ID", "C_Supplier_ID", C_H_Purchase_ID, C_Supplier_ID, "SrNo asc");
                    objBl.Fill_Seach_DetailOrderBy("View_TempPurchaseDetails", dtgPurchaseDetails, "", "", "SR_No desc");
                    //int Total = Convert.ToInt16(Session["Total"].ToString()) - Convert.ToInt16(Session["BGRate"].ToString()) + Convert.ToInt16(txt_BloodGroupRate.Text);
                    //Session["Total"] = Total.ToString();
                    //txt_TotalInvoiceAmount.Text = Total.ToString();
                    ModalPopupExtender.Hide();
                    hdnModeType.Value = "1";
                    Session["DonorChildMode"] = "Save";
                }
                else
                {
                    String ParameterValue = SrNo.ToString() + "|" + C_H_Purchase_ID + "|" + C_Supplier_ID + "|" + P_Batch_ID + "|" + PBloodGroup_Name + "|" + PBloodGroup_Qty + "|" + PBloodGroup_Qty_Unit + "|" + PBloodGroup_Packet_Qty + "|" + PBloodGroup_Packet_Unit + "|" + PBloodGroup_Rate + "|" + P_Packing_Date + "|" + P_Expriy_Date + "|" + P_Remarks + "|" + P_UserID + "|" + BGTypeID + "|" + BGType + "|" + P_SegmentNo + "|" + Charges_Type + "|" + Supplier_Accept_Status + "|" + Flag;
                    objdb.ByProcedure("Fill_TempPurchaseDetails", ParameterValue);
                    //objBl.Fill_Seach_DetailOrderBy("View_TempPurchaseDetails", dtgPurchaseDetails, "C_H_Purchase_ID", "C_Supplier_ID", C_H_Purchase_ID, C_Supplier_ID, "SrNo asc");
                    objBl.Fill_Seach_DetailOrderBy("View_TempPurchaseDetails", dtgPurchaseDetails, "", "", "SR_No desc");
                    //int Total = Convert.ToInt16(Session["Total"].ToString()) + Convert.ToInt16(txt_BloodGroupRate.Text);
                    //UpdatePanelHeader.Update();
                    //Session["Total"] = Total.ToString();
                    //txt_TotalInvoiceAmount.Text = Total.ToString();

                    ModalPopupExtender.Hide();

                }
            }

            ClearPopUp();
            EnableDisableFinalSave();

        }
        catch (Exception Ex)
        {
        }
    }
  
   
}

