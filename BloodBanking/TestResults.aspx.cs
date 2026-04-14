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

public partial class TestResults : System.Web.UI.Page
{
    ImageButton imgbuttonEdit = new ImageButton();
    ImageButton imgbuttonDelete = new ImageButton();
    int itemCounter;
    Boolean itemFound;
    Database objdb;
    MainClass objBl = new MainClass();
    public static int ModeType;
    String B_Hos_Lab_BloodBank_ID = "";
    String B_Hos_Lab_BloodBank_Name = "";
    String HospitalInitial = "RH";
    String UserName = "chetan";
    protected void Page_Load(object sender, EventArgs e)
    {
        objdb = Manager.CreateDatabase(ConfigurationManager.ConnectionStrings["BPCS"].ToString());
        if (!IsPostBack)
        {

            B_Hos_Lab_BloodBank_ID =   Session["Hospital_ID"].ToString();
            B_Hos_Lab_BloodBank_Name = Session["Hospital_Name"].ToString();
            btnSubmit.Attributes["OnClick"] = "JavaScript:return TestValidationOnOk();";
            objBl.Fill_Seach_DetailOrderBy("View_PendingDonors", dtgPurchaseMaster, "P_Hos_Lab_BloodBank_ID", B_Hos_Lab_BloodBank_ID, "SrNo desc");
        }
        else
        {
            B_Hos_Lab_BloodBank_ID = Session["Hospital_ID"].ToString();
            B_Hos_Lab_BloodBank_Name = Session["Hospital_Name"].ToString();
        }

    }
    protected void dtgPurchaseMaster_Init(object sender, EventArgs e)
    {

    }
    protected void dtgPurchaseMaster_ItemCommand(object source, DataGridCommandEventArgs e)
    {
        if (e.CommandName == "Accept")
        {
            Session["AcceptSRNO"] = e.Item.Cells[2].Text.ToString();
            Session["AcceptBatchID"] = e.Item.Cells[7].Text.ToString();
            Session["AcceptBGTypeID"] = e.Item.Cells[5].Text.ToString();
            Session["AcceptBGTypeName"] = e.Item.Cells[6].Text.ToString();
            Session["AcceptBGName"] = e.Item.Cells[9].Text.ToString();
            Session["AcceptBGQTY"] = e.Item.Cells[10].Text.ToString();
            Session["AcceptBGPackQTY"] = e.Item.Cells[12].Text.ToString();
            Session["AcceptBGPackQTYUnit"] = e.Item.Cells[13].Text.ToString();
            Session["AcceptPacking_Date"] = e.Item.Cells[15].Text.ToString();
            Session["AcceptExpriy_Date"] = e.Item.Cells[16].Text.ToString();
            Session["AcceptHos_User_ID"] = e.Item.Cells[20].Text.ToString();
            Session["AcceptBloodGroup_Rate"]=e.Item.Cells[14].Text.ToString();
            Session["AcceptPurchaseChargType"]=e.Item.Cells[18].Text.ToString();
            Session["AcceptSegmentNo"]=e.Item.Cells[8].Text.ToString();

            Session["AcceptDonorID"] = e.Item.Cells[4].Text.ToString();
            Session["AcceptDonorName"] = e.Item.Cells[21].Text.ToString();
            Session["AcceptHospID"] = e.Item.Cells[22].Text.ToString();
            Session["AcceptHospName"] = e.Item.Cells[23].Text.ToString();

            
            btnSubmit.Text = "Accept";
            ModalPopupExtender2.Show();
        }
        if (e.CommandName == "Discard")
        {
            Session["AcceptSRNO"] = e.Item.Cells[2].Text.ToString();
            Session["AcceptDonorID"] = e.Item.Cells[4].Text.ToString();
            Session["AcceptDonorName"] = e.Item.Cells[21].Text.ToString();
            Session["AcceptHospID"] = e.Item.Cells[22].Text.ToString();
            Session["AcceptHospName"] = e.Item.Cells[23].Text.ToString();
            btnSubmit.Text = "Discard";
            ModalPopupExtender2.Show();
        }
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
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
       
        
       
        String Stock_Entry_Date = "1/1/2009";
        String Status = "Pending";
        String SalesChargeType = "";
        String Stock_ID = "";
        String Flag = "0";
        String BloodGroup_Unit = "ml";
        String Supplier_Accept_Status = "Accept";
        String C_H_Purchase_ID = "";
        String C_Supplier_ID = "";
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

       
           String T_Donor_ID = Session["AcceptDonorID"].ToString();
           String  T_Donor_Name =Session["AcceptDonorName"].ToString();
           String  T_Hos_ID =Session["AcceptHospID"].ToString();
           String  T_Hos_Name =Session["AcceptHospName"].ToString();
           String  T_Reason =txtReasons.Text;
           String  T_Status ="";
		 



        if (btnSubmit.Text == "Accept")
        {
            Flag = "0";
            String ParameterValue = Session["AcceptSRNO"].ToString() + "|" + Stock_ID + "|" + Session["AcceptBatchID"].ToString() + "|" + B_Hos_Lab_BloodBank_ID + "|" + B_Hos_Lab_BloodBank_Name + "|" + Session["AcceptBGName"].ToString() + "|" + Session["AcceptBGQTY"].ToString() + "|" + BloodGroup_Unit + "|" + Session["AcceptBGPackQTY"].ToString() + "|" + Session["AcceptBGPackQTYUnit"].ToString() + "|" + Session["AcceptPacking_Date"].ToString() + "|" + Session["AcceptExpriy_Date"].ToString() + "|" + UserName + "|" + Stock_Entry_Date + "|" + Status + "|" + Session["AcceptBloodGroup_Rate"].ToString() + "|" + Session["AcceptBGTypeID"].ToString() + "|" + Session["AcceptBGTypeName"].ToString() + "|" + Session["AcceptSegmentNo"].ToString() + "|" + Session["AcceptPurchaseChargType"].ToString() + "|" + SalesChargeType + "|" + Flag;
            objdb.ByProcedure("Fill_BloodBank_Stock_Master", ParameterValue);
            Flag = "7";
            ParameterValue = Session["AcceptSRNO"].ToString() + "|" + C_H_Purchase_ID + "|" + C_Supplier_ID + "|" + P_Batch_ID + "|" + PBloodGroup_Name + "|" + PBloodGroup_Qty + "|" + PBloodGroup_Qty_Unit + "|" + PBloodGroup_Packet_Qty + "|" + PBloodGroup_Packet_Unit + "|" + PBloodGroup_Rate + "|" + P_Packing_Date + "|" + P_Expriy_Date + "|" + P_Remarks + "|" + P_UserID + "|" + BGTypeID + "|" + BGType + "|" + P_SegmentNo + "|" + Charges_Type + "|" + Supplier_Accept_Status + "|" + Flag;
            objdb.ByProcedure("Fill_Purchase_Child", ParameterValue);

            Flag = "0";
            T_Status = "Accept";
            ParameterValue=T_Donor_ID+"|"+T_Donor_Name+"|"+T_Hos_ID+"|"+T_Hos_Name+"|"+T_Reason+"|"+T_Status+"|"+ Flag;
            objdb.ByProcedure("Fill_TestReasons", ParameterValue);
            
        }
        if (btnSubmit.Text == "Discard")
        {
            Flag = "7";
            Supplier_Accept_Status = "Discard";
            String  ParameterValue = Session["AcceptSRNO"].ToString() + "|" + C_H_Purchase_ID + "|" + C_Supplier_ID + "|" + P_Batch_ID + "|" + PBloodGroup_Name + "|" + PBloodGroup_Qty + "|" + PBloodGroup_Qty_Unit + "|" + PBloodGroup_Packet_Qty + "|" + PBloodGroup_Packet_Unit + "|" + PBloodGroup_Rate + "|" + P_Packing_Date + "|" + P_Expriy_Date + "|" + P_Remarks + "|" + P_UserID + "|" + BGTypeID + "|" + BGType + "|" + P_SegmentNo + "|" + Charges_Type + "|" + Supplier_Accept_Status + "|" + Flag;
            objdb.ByProcedure("Fill_Purchase_Child", ParameterValue);

            Flag = "0";
            T_Status = "Discard";
            ParameterValue = T_Donor_ID + "|" + T_Donor_Name + "|" + T_Hos_ID + "|" + T_Hos_Name + "|" + T_Reason + "|" + T_Status + "|" + Flag;
            objdb.ByProcedure("Fill_TestReasons", ParameterValue);
        }

        objBl.Fill_Seach_DetailOrderBy("View_PendingDonors", dtgPurchaseMaster, "P_Hos_Lab_BloodBank_ID", B_Hos_Lab_BloodBank_ID, "SrNo desc");     
        ModalPopupExtender2.Hide();

        
    }
    protected void btnCancel_Click(object sender, EventArgs e)
    {
        ModalPopupExtender2.Hide();
        
    }
}
