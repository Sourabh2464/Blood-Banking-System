using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Text.RegularExpressions;
using DBClass;
using MSMGMTSYSTEM;
using System.Data.OracleClient;
using AjaxControlToolkit;

public partial class Default2 : System.Web.UI.Page
{

    Boolean itemFound;
    Database objdb;
    //DataSet dssearch;

    MainClass objBl = new MainClass();
    public static int ModeType;
    CheckBox AddToSMS;
    String UserName;
    static int Flag = 0;
    protected void Page_Load(object sender, EventArgs e)
    {
        UserName = Session["Hos_User_Type_ID"].ToString ();
        Manager.DbType = "mssql";
        objdb = Manager.CreateDatabase(ConfigurationManager.ConnectionStrings["BPCS"].ToString());
        if (!Page.IsPostBack)
        {
            ViewState["OrderBy"] = "";

            try
            {
                Flag = 0;

                drp_District.DataSource = (objdb.ByText("SELECT  Distinct [Hos_Lab_BloodBank_District_ID] ,[Hos_Lab_BloodBank_District] FROM [BloodBankingManagement_DB].[dbo].[Hos_Lab_BloodBank_Regitration]").Tables[0]);
                drp_District.DataValueField = "Hos_Lab_BloodBank_District_ID";
                drp_District.DataTextField = "Hos_Lab_BloodBank_District";
                drp_District.DataBind();
                drp_District.Items.Insert(0, new ListItem("-Select-", ""));
            }
            catch
            { }
            ////////////////////////

            try
            {

                drp_City.DataSource = (objdb.ByText("SELECT  Distinct  Hos_Lab_BloodBank_City_ID, Hos_Lab_BloodBank_City FROM  Hos_Lab_BloodBank_Regitration ").Tables[0]);
                drp_City.DataValueField = "Hos_Lab_BloodBank_City_ID";
                drp_City.DataTextField = "Hos_Lab_BloodBank_City";
                drp_City.DataBind();
                drp_City.Items.Insert(0, new ListItem("-Select-", ""));

            }
            catch
            { }
            ///////////////


            try
            {
                //if (drp_District.SelectedItem.Text != "-Select-")
                //{
                drp_Area.DataSource = (objdb.ByText("SELECT  Distinct   Hos_Lab_BloodBank_Area_ID, Hos_Lab_BloodBank_Area FROM    Hos_Lab_BloodBank_Regitration ").Tables[0]);
                drp_Area.DataValueField = "Hos_Lab_BloodBank_Area_ID";
                drp_Area.DataTextField = "Hos_Lab_BloodBank_Area";
                drp_Area.DataBind();
                drp_Area.Items.Insert(0, new ListItem("-Select-", ""));
                //}
            }
            catch
            { }
            ////////////

            try
            {
                //if (drp_District.SelectedItem.Text != "-Select-")
                //{
                drp_Hospital.DataSource = (objdb.ByText("SELECT  Distinct   Hos_Lab_BloodBank_ID, Hos_Lab_BloodBank_Name   FROM    Hos_Lab_BloodBank_Regitration ").Tables[0]);
                drp_Hospital.DataValueField = "Hos_Lab_BloodBank_ID";
                drp_Hospital.DataTextField = "Hos_Lab_BloodBank_Name";
                drp_Hospital.DataBind();
                drp_Hospital.Items.Insert(0, new ListItem("-Select-", ""));
                //}
            }
            catch
            { }
            ///////
            try
            {
                //if (drp_District.SelectedItem.Text != "-Select-")
                //{
                drp_BloodGroup.DataSource = (objdb.ByText("SELECT Distinct  BloodBank_Stock_Master.BloodGroup_Name FROM  Hos_Lab_BloodBank_Regitration INNER JOIN   BloodBank_Stock_Master ON Hos_Lab_BloodBank_Regitration.Hos_Lab_BloodBank_ID = BloodBank_Stock_Master.B_Hos_Lab_BloodBank_ID Where   (BloodBank_Stock_Master.Status = 'Pending') ").Tables[0]);
                drp_BloodGroup.DataValueField = "BloodGroup_Name";
                drp_BloodGroup.DataTextField = "BloodGroup_Name";
                drp_BloodGroup.DataBind();
                drp_BloodGroup.Items.Insert(0, new ListItem("-Select-", ""));
                //}
            }
            catch
            { }

            //////////////////

            try
            {
                //if (drp_District.SelectedItem.Text != "-Select-")
                //{
                drp_BloodGroupType.DataSource = (objdb.ByText("SELECT Distinct BloodBank_Stock_Master.BGTypeID, BloodBank_Stock_Master.BGTypeName FROM  Hos_Lab_BloodBank_Regitration INNER JOIN   BloodBank_Stock_Master ON Hos_Lab_BloodBank_Regitration.Hos_Lab_BloodBank_ID = BloodBank_Stock_Master.B_Hos_Lab_BloodBank_ID Where   (BloodBank_Stock_Master.Status = 'Pending') ").Tables[0]);
                drp_BloodGroupType.DataValueField = "BGTypeID";
                drp_BloodGroupType.DataTextField = "BGTypeName";
                drp_BloodGroupType.DataBind();
                drp_BloodGroupType.Items.Insert(0, new ListItem("-Select-", ""));
                //}
            }
            catch
            { }
            objBl.Fill_Count_of_Grid(dtgParameter, drpPageCount);

            EnableLinks();
        }
          
    }
    public void EnableLinks()
    {
        lnkFirst.Enabled = true;
        lnkLast.Enabled = true;

        lnkPr.Enabled = true;
        lnkNxt.Enabled = true;
        if (dtgParameter.CurrentPageIndex == 0)
        {
            lnkFirst.Enabled = false;
            lnkPr.Enabled = false;
        }

        if (dtgParameter.CurrentPageIndex == dtgParameter.PageCount - 1)
        {
            lnkLast.Enabled = false;
            lnkNxt.Enabled = false;
        }

    }
    protected void btnSearch_Click(object sender, ImageClickEventArgs e)
    {
        string strSelFormula;
        strSelFormula = "";
        if (drp_District.SelectedItem.Text != "-Select-")
        {
            if (strSelFormula == "")
            {
                strSelFormula = "Hos_Lab_BloodBank_District_ID= ('" + drp_District.SelectedValue + "')";
                dtgParameter.DataSource = (objdb.ByText("SELECT * from View_MasterSearch where " + strSelFormula + "").Tables[0]);
                dtgParameter.DataBind();
            }
            else
            {
                strSelFormula = strSelFormula + " and Hos_Lab_BloodBank_District_ID = ('" + drp_District.SelectedValue + "')";
                dtgParameter.DataSource = (objdb.ByText("SELECT * from View_MasterSearch where " + strSelFormula + "").Tables[0]);
                dtgParameter.DataBind();
            }
        }
        if (drp_City.SelectedItem.Text != "-Select-")
        {
            if (strSelFormula == "")
            {
                strSelFormula = "Hos_Lab_BloodBank_City_ID= ('" + drp_City.SelectedValue + "')";
                dtgParameter.DataSource = (objdb.ByText("SELECT * from View_MasterSearch where " + strSelFormula + "").Tables[0]);
                dtgParameter.DataBind();
            }
            else
            {
                strSelFormula = strSelFormula + " and Hos_Lab_BloodBank_City_ID = ('" + drp_City.SelectedValue + "')";
                dtgParameter.DataSource = (objdb.ByText("SELECT * from View_MasterSearch where " + strSelFormula + "").Tables[0]);
                dtgParameter.DataBind();
            }
        }


        if (drp_Area.SelectedItem.Text != "-Select-")
        {
            if (strSelFormula == "")
            {
                strSelFormula = "Hos_Lab_BloodBank_Area_ID= ('" + drp_Area.SelectedValue + "')";
                dtgParameter.DataSource = (objdb.ByText("SELECT * from View_MasterSearch where " + strSelFormula + "").Tables[0]);
                dtgParameter.DataBind();
            }
            else
            {
                strSelFormula = strSelFormula + " and Hos_Lab_BloodBank_Area_ID = ('" + drp_Area.SelectedValue + "')";
                dtgParameter.DataSource = (objdb.ByText("SELECT * from View_MasterSearch where " + strSelFormula + "").Tables[0]);
                dtgParameter.DataBind();
            }
        }

        if (drp_BloodGroup.SelectedItem.Text != "-Select-")
        {
            if (strSelFormula == "")
            {
                strSelFormula = "BloodGroup_Name= ('" + drp_BloodGroup.SelectedItem.Text + "')";
                dtgParameter.DataSource = (objdb.ByText("SELECT * from View_MasterSearch where " + strSelFormula + "").Tables[0]);
                dtgParameter.DataBind();
            }
            else
            {
                strSelFormula = strSelFormula + " and BloodGroup_Name = ('" + drp_BloodGroup.SelectedItem.Text + "')";
                dtgParameter.DataSource = (objdb.ByText("SELECT * from View_MasterSearch where " + strSelFormula + "").Tables[0]);
                dtgParameter.DataBind();
            }
        }

        if (drp_Hospital.SelectedItem.Text != "-Select-")
        {
            if (strSelFormula == "")
            {
                strSelFormula = "Hos_Lab_BloodBank_ID= ('" + drp_Hospital.SelectedValue + "')";
                dtgParameter.DataSource = (objdb.ByText("SELECT * from View_MasterSearch where " + strSelFormula + "").Tables[0]);
                dtgParameter.DataBind();
            }
            else
            {
                strSelFormula = strSelFormula + " and Hos_Lab_BloodBank_ID = ('" + drp_Hospital.SelectedValue + "')";
                dtgParameter.DataSource = (objdb.ByText("SELECT * from View_MasterSearch where " + strSelFormula + "").Tables[0]);
                dtgParameter.DataBind();
            }
        }

        if (drp_BloodGroupType.SelectedItem.Text != "-Select-")
        {
            if (strSelFormula == "")
            {
                strSelFormula = "BGTypeName= ('" + drp_BloodGroupType.SelectedItem.Text + "')";
                dtgParameter.DataSource = (objdb.ByText("SELECT * from View_MasterSearch where " + strSelFormula + "").Tables[0]);
                dtgParameter.DataBind();
            }
            else
            {
                strSelFormula = strSelFormula + " and BGTypeName = ('" + drp_BloodGroupType.SelectedItem.Text + "')";
                dtgParameter.DataSource = (objdb.ByText("SELECT * from View_MasterSearch where " + strSelFormula + "").Tables[0]);
                dtgParameter.DataBind();
            }
        }

    }
    protected void btn_ClearSearch_Click(object sender, ImageClickEventArgs e)
    {
        try
        {

            drp_District.DataSource = (objdb.ByText("SELECT  Distinct [Hos_Lab_BloodBank_District_ID] ,[Hos_Lab_BloodBank_District] FROM [BloodBankingManagement_DB].[dbo].[Hos_Lab_BloodBank_Regitration]").Tables[0]);
            drp_District.DataValueField = "Hos_Lab_BloodBank_District_ID";
            drp_District.DataTextField = "Hos_Lab_BloodBank_District";
            drp_District.DataBind();
            drp_District.Items.Insert(0, new ListItem("-Select-", ""));
        }
        catch
        { }
        ////////////////////////

        try
        {

            drp_City.DataSource = (objdb.ByText("SELECT  Distinct  Hos_Lab_BloodBank_City_ID, Hos_Lab_BloodBank_City FROM  Hos_Lab_BloodBank_Regitration ").Tables[0]);
            drp_City.DataValueField = "Hos_Lab_BloodBank_City_ID";
            drp_City.DataTextField = "Hos_Lab_BloodBank_City";
            drp_City.DataBind();
            drp_City.Items.Insert(0, new ListItem("-Select-", ""));

        }
        catch
        { }
        ///////////////


        try
        {
            //if (drp_District.SelectedItem.Text != "-Select-")
            //{
            drp_Area.DataSource = (objdb.ByText("SELECT  Distinct   Hos_Lab_BloodBank_Area_ID, Hos_Lab_BloodBank_Area FROM    Hos_Lab_BloodBank_Regitration ").Tables[0]);
            drp_Area.DataValueField = "Hos_Lab_BloodBank_Area_ID";
            drp_Area.DataTextField = "Hos_Lab_BloodBank_Area";
            drp_Area.DataBind();
            drp_Area.Items.Insert(0, new ListItem("-Select-", ""));
            //}
        }
        catch
        { }
        ////////////

        try
        {
            //if (drp_District.SelectedItem.Text != "-Select-")
            //{
            drp_Hospital.DataSource = (objdb.ByText("SELECT  Distinct   Hos_Lab_BloodBank_ID, Hos_Lab_BloodBank_Name   FROM    Hos_Lab_BloodBank_Regitration ").Tables[0]);
            drp_Hospital.DataValueField = "Hos_Lab_BloodBank_ID";
            drp_Hospital.DataTextField = "Hos_Lab_BloodBank_Name";
            drp_Hospital.DataBind();
            drp_Hospital.Items.Insert(0, new ListItem("-Select-", ""));
            //}
        }
        catch
        { }
        ///////
        try
        {
            //if (drp_District.SelectedItem.Text != "-Select-")
            //{
            drp_BloodGroup.DataSource = (objdb.ByText("SELECT Distinct  BloodBank_Stock_Master.BloodGroup_Name FROM  Hos_Lab_BloodBank_Regitration INNER JOIN   BloodBank_Stock_Master ON Hos_Lab_BloodBank_Regitration.Hos_Lab_BloodBank_ID = BloodBank_Stock_Master.B_Hos_Lab_BloodBank_ID Where   (BloodBank_Stock_Master.Status = 'Pending') ").Tables[0]);
            drp_BloodGroup.DataValueField = "BloodGroup_Name";
            drp_BloodGroup.DataTextField = "BloodGroup_Name";
            drp_BloodGroup.DataBind();
            drp_BloodGroup.Items.Insert(0, new ListItem("-Select-", ""));
            //}
        }
        catch
        { }

        //////////////////

        try
        {
            //if (drp_District.SelectedItem.Text != "-Select-")
            //{
            drp_BloodGroupType.DataSource = (objdb.ByText("SELECT Distinct BloodBank_Stock_Master.BGTypeID, BloodBank_Stock_Master.BGTypeName FROM  Hos_Lab_BloodBank_Regitration INNER JOIN   BloodBank_Stock_Master ON Hos_Lab_BloodBank_Regitration.Hos_Lab_BloodBank_ID = BloodBank_Stock_Master.B_Hos_Lab_BloodBank_ID Where   (BloodBank_Stock_Master.Status = 'Pending') ").Tables[0]);
            drp_BloodGroupType.DataValueField = "BGTypeID";
            drp_BloodGroupType.DataTextField = "BGTypeName";
            drp_BloodGroupType.DataBind();
            drp_BloodGroupType.Items.Insert(0, new ListItem("-Select-", ""));
            //}
        }
        catch
        { }

        /////////////

        try
        {
            dtgParameter.DataSource = null;

            dtgParameter.DataBind();

        }
        catch
        { }
    }
    protected void dtgParameter_ItemCommand(object source, DataGridCommandEventArgs e)
    {
        if (e.CommandName == "AddToSMS")
        {

            String RowIndex = e.Item.ItemIndex.ToString();
            String CompleteMessage = "";

            String Hosp_Name = "Hospital Name -" + e.Item.Cells[3].Text.ToString();
            String Address1 = "Address -" + e.Item.Cells[4].Text.ToString();
            String AreaName = "Area -" + e.Item.Cells[11].Text.ToString();
            String City = "City -" + e.Item.Cells[9].Text.ToString();
            String BGTypeName = "Blood Group Type -" + e.Item.Cells[13].Text.ToString();
            String BGName = "Blood Group Name -" + e.Item.Cells[14].Text.ToString();
            String BGQty = " Quantity -" + e.Item.Cells[15].Text.ToString();
            CompleteMessage = Hosp_Name + Address1 + AreaName + City + BGTypeName + BGName + BGQty;

            if (((CheckBox)dtgParameter.FindControl("ADDTOSMS")).Checked)
            {
                SelectedItemsForSMS.Items.Add(new ListItem(CompleteMessage, RowIndex));
            }
            else
            {
                SelectedItemsForSMS.Items.RemoveAt(SelectedItemsForSMS.Items.IndexOf(SelectedItemsForSMS.Items.FindByValue(RowIndex)));
            }

            for (int i = 0; i < SelectedItemsForSMS.Items.Count; i++)
            {
                txt_SmsComposer.Text = SelectedItemsForSMS.Items[i].Text.ToString() + "\r\n";
            }
            
        }
    }
    protected void dtgParameter_ItemDataBound(object sender, DataGridItemEventArgs e)
    {
        try
        {
            if (e.Item.ItemType == ListItemType.SelectedItem || e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Header)
            {

                String ItemCount = e.Item.Cells.Count.ToString();
                AddToSMS = (CheckBox)e.Item.Cells[0].FindControl("ADDTOSMS");

                if (Flag == 1)
                {
                    AddToSMS.AutoPostBack = true;
                    AddToSMS.CheckedChanged += new EventHandler(AddToSMS_CheckedChanged);
                }
                Flag = 1;
               
            }
        }
        catch
        { }
    }
   

   public void AddToSMS_CheckedChanged(object sender, EventArgs e)
    {
        CheckBox chk= (CheckBox) sender;
        DataGridItem DGI = (DataGridItem)chk.NamingContainer;
        String Retrived=DGI.Cells[3].Text.ToString();

       
        String RowIndex = DGI.ItemIndex.ToString();
        String CompleteMessage = "";

        String Hosp_Name = "Hospital Name -" + DGI.Cells[3].Text.ToString();
        String Address1 = "Address -" + DGI.Cells[4].Text.ToString();
        String AreaName = "Area -" + DGI.Cells[11].Text.ToString();
        String City = "City -" + DGI.Cells[9].Text.ToString();
        String BGTypeName = "Blood Group Type -" + DGI.Cells[13].Text.ToString();
        String BGName = "Blood Group Name -" + DGI.Cells[14].Text.ToString();
        String BGQty = " Quantity -" + DGI.Cells[15].Text.ToString();
        CompleteMessage = Hosp_Name + Address1 + AreaName + City + BGTypeName + BGName + BGQty;

        if (chk.Checked)
        {
            SelectedItemsForSMS.Items.Add(new ListItem(CompleteMessage, RowIndex));
        }
        else
        {
            SelectedItemsForSMS.Items.RemoveAt(SelectedItemsForSMS.Items.IndexOf(SelectedItemsForSMS.Items.FindByValue(RowIndex)));
            txt_SmsComposer.Text = "";
        }

        for (int i = 0; i < SelectedItemsForSMS.Items.Count; i++)
        {
            txt_SmsComposer.Text = txt_SmsComposer.Text + SelectedItemsForSMS.Items[i].Text.ToString() + "\r\n";
        }
    }

    
    protected void dtgParameter_PageIndexChanged(object source, DataGridPageChangedEventArgs e)
    {

    }
    protected void OnColSortSelected(object source, DataGridSortCommandEventArgs e)
    {

    }
    protected void drpPageCount_SelectedIndexChanged(object sender, EventArgs e)
    {

    }
    protected void LinkCommand(object sender, CommandEventArgs e)
    {

    }
    
    protected void btn_SendSMS_Click(object sender, ImageClickEventArgs e)
    {

        if (txt_SmsComposer .Text  == "")
        {
             this.ClientScript.RegisterStartupScript(this.GetType(), "Some Title", "<script language=\"javaScript\">" + "alert('Please Check on List');" + "<" + "/script>");
        }
        else 
        {
            String URL = "http://bulksms.mysmsmantra.com:";
            String PortNo = "8080/WebSMS/SMSAPI.jsp?";
            String UserName = "username=Lohit&password=1144229040&sendername=Lohit S.&mobileno=";
            String MobileNo = txt_MobNo.Text + "&message=";
            String Message = txt_SmsComposer.Text.ToString();

            String FinalURL = URL + PortNo + UserName + MobileNo + Message;

            try
            {

                String EntryDate = System.DateTime.Now.ToString("MM/dd/yyyy");
                System.Net.HttpWebRequest myReq = (System.Net.HttpWebRequest)System.Net.WebRequest.Create(FinalURL);
                System.Net.HttpWebResponse myResp = (System.Net.HttpWebResponse)myReq.GetResponse();
                System.IO.StreamReader respStreamReader = new System.IO.StreamReader(myResp.GetResponseStream());
                string responseString = respStreamReader.ReadToEnd();
                respStreamReader.Close();
                myResp.Close();

                this.ClientScript.RegisterStartupScript(this.GetType(), "Some Title", "<script language=\"javaScript\">" + "alert('Massage Has Been Sent');" + "<" + "/script>");
               
                objdb.ByProcedure("Fill_OutBoxCotact", "" + "|" + txt_ContactName.Text + "|" + "" + "|" + "Send" + "|" + "" + "|" + txt_MobNo.Text + "|" + txt_SmsComposer.Text + "|" + "" + "|" + UserName + "|" + EntryDate + "|" + "0");
                txt_ContactName.Text = "";
                txt_MobNo.Text = "";
                txt_SmsComposer.Text = "";
                SelectedItemsForSMS.Text = "";
                SelectedItemsForSMS.Items.Clear();
                SelectedItemsForSMS.SelectedIndex = -1;


                try
                {
                    dtgParameter.DataSource = null;

                    dtgParameter.DataBind();

                }
                catch
                { }
                //inform the user
                //lblResult.Text = responseString;

            }
            catch
            {

                this.ClientScript.RegisterStartupScript(this.GetType(), "Some Title", "<script language=\"javaScript\">" + "alert('Massage Failed ! Try Again');" + "<" + "/script>");
                //if sending request or getting response is not successful Ozeki NG SMS Gateway Server may do not run
                //lblResult.Text = "SMS Gateway Server is not running!";

            }
        }
       
    }
    protected void btn_Addcontact_Click(object sender, EventArgs e)
    {
        lblHeader.Text = "Area Details (Add)";
        hdnModeType.Value = "1";
        ModalPopupExtender.Show();  
    }
    protected void OkButton_Click(object sender, EventArgs e)
    {
        try
        {
            String EntryDate = System.DateTime.Now.ToString("MM/dd/yyyy");
            objdb.ByProcedure("Fill_OutBoxCotact", "" + "|" +  txt_ContactPerson .Text + "|" + txt_Address .Text  + "|" + drp_Type .SelectedItem .Text  + "|" + txt_Email .Text  + "|" + txt_ContactNo .Text + "|" + txt_Note .Text + "|" + "" + "|" +UserName+ "|" + EntryDate + "|" + "0");
            this.ClientScript.RegisterStartupScript(this.GetType(), "Some Title", "<script language=\"javaScript\">" + "alert('Record Has Saved');" + "<" + "/script>");
            txt_ContactPerson.Text = "";
            txt_Address.Text = "";
            drp_Type.SelectedIndex = 0;
            txt_Email.Text = "";
            txt_MobNo.Text = "";
            txt_Note.Text = "";
            ModalPopupExtender.Hide();
        }
        catch
        {
            this.ClientScript.RegisterStartupScript(this.GetType(), "Some Title", "<script language=\"javaScript\">" + "alert('Record  Not Saved');" + "<" + "/script>");
        }
      
       

    }
    protected void CancelButton_Click(object sender, EventArgs e)
    {

    }
}
