using System;
using System.Data;
using System.Data.SqlClient ;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using DBClass;
using MSMGMTSYSTEM;
using System.Data.OracleClient;

public partial class FrmUser_Registration : System.Web.UI.Page
{
    ImageButton imgbuttonEdit = new ImageButton();
    ImageButton imgbuttonDelete = new ImageButton();
    int itemCounter;
    Boolean itemFound;
    Database objdb;
    //DataSet dssearch;
    String NewPass = "";
    MainClass objBl = new MainClass();
    public static int ModeType;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            //ModeType = 0;
            //Enable_disable_View(ModeType);
            ///////////////////////////////
            Manager.DbType = "mssql";
            objdb = Manager.CreateDatabase(ConfigurationManager.ConnectionStrings["BPCS"].ToString());
            if (!Page.IsPostBack)
            {
                ViewState["OrderBy"] = "";
                hdnsearch.Value = "";
                //   objBl.Fill_Seach_ListValues("District_Master", drp_District, "District_ID,District_Name", " ", "-", "District_ID", "-Select-");

                objBl.Fill_Seach_DetailOrderBy("View_Hos_Lab_BloodBank_User_Master", dtgParameter, drpSearchList.SelectedValue, txtSearchText.Text.ToString().ToUpper().Trim().Replace("'", "''"), "Hos_Lab_BloodBank_UserID asc");

                hdnSearchVal.Value = drpSearchList.SelectedItem.Value;
                objBl.Fill_Count_of_Grid(dtgParameter, drpPageCount);

                EnableLinks();
            }
            cmdClearSearch.Attributes["OnClick"] = "JavaScript:return ClearSearchText();";
            OkButton.Attributes["OnClick"] = "JavaScript:return UserValidationOnOk();";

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
    public void ClearControls()
    {
        lblStatus.Text = "Add Mode";
        txt_UserID .Text = "";
        drp_UserType.SelectedIndex = -1;
        drp_UserRole.SelectedIndex = -1;
        drp_Hos_Lab_BloodbankName.SelectedIndex = -1;
        txt_UserFirstName.Text = "";
        txt_UserMiddleName.Text = "";
        txt_User_Last_Name.Text = "";
        txt_UserAddress.Text = "";
        txt_PhoneNo.Text = "";
        txt_Password.Text = "";
        txt_Confirm.Text = "";
        txt_MobileNo.Text = "";
        txt_EmailingID.Text = "";
        rb_Status.SelectedIndex = -1;
        txt_Note.Text = "";
        hdnNewPass.Value = "";
        NewPass = "";
        txt_UserID.Enabled = true;

        lblHeader.Text = "Parameter Group Details (Add)";
        hdnModeType.Value = "1";
        //ModalPopupExtender.Show();
    }
    public void DisplayDetails(DataGridCommandEventArgs e)
    {
        txt_UserID .Text = e.Item.Cells[2].Text.Trim().Replace("&nbsp;", "");
        txt_Password .Text  = e.Item.Cells[7].Text.Trim().Replace("&nbsp;", "");
        Session ["NewPass"] = e.Item.Cells[7].Text.Trim().Replace("&nbsp;", "");
        //txt_Password.TextMode = TextBoxMode.Password;
        txt_UserFirstName .Text = e.Item.Cells[11].Text.Trim().Replace("&nbsp;", "");
        txt_UserMiddleName .Text = e.Item.Cells[12].Text.Trim().Replace("&nbsp;", "");
        txt_User_Last_Name .Text = e.Item.Cells[13].Text.Trim().Replace("&nbsp;", "");
        txt_UserAddress .Text = e.Item.Cells[14].Text.Trim().Replace("&nbsp;", "");
        txt_PhoneNo .Text = e.Item.Cells[15].Text.Trim().Replace("&nbsp;", "");
        txt_MobileNo .Text = e.Item.Cells[16].Text.Trim().Replace("&nbsp;", "");
        txt_EmailingID .Text = e.Item.Cells[17].Text.Trim().Replace("&nbsp;", "");
        txt_Note.Text  = e.Item.Cells[19].Text.Trim().Replace("&nbsp;", "");
        txt_UserID.Enabled = false ; 
        if (e.Item.Cells[18].Text == "Active")
        {
            rb_Status.SelectedIndex = 0;
        }
        else if (e.Item.Cells[18].Text == "Inactive")
        {
            rb_Status.SelectedIndex = 1;
        }

        try
        {
            objBl.Fill_Seach_ListValues("View_Hos_Lab_BloodBank_User_Master", drp_UserType, "Hos_User_Type_ID,Hos_User_Type_Name", "Hos_Lab_BloodBank_UserID", e.Item.Cells[2].Text, "Hos_Lab_BloodBank_UserID", "-Select-");
            drp_UserType.SelectedIndex = 1;
        }
        catch
        { }
        ////////////

        try
        {
            objBl.Fill_Seach_ListValues("View_Hos_Lab_BloodBank_User_Master", drp_UserRole, "Hos_User_Role_ID,Hos_User_Role_Name", "Hos_Lab_BloodBank_UserID", e.Item.Cells[2].Text, "Hos_Lab_BloodBank_UserID", "-Select-");
            drp_UserRole.SelectedIndex = 1;
        }
        catch
        { }
        /////////////

        try
        {
            objBl.Fill_Seach_ListValues("View_Hos_Lab_BloodBank_User_Master", drp_Hos_Lab_BloodbankName , "U_Hos_Lab_BloodBank_ID,U_Hos_Lab_BloodBank_Name", "Hos_Lab_BloodBank_UserID", e.Item.Cells[2].Text, "Hos_Lab_BloodBank_UserID", "-Select-");
            drp_Hos_Lab_BloodbankName.SelectedIndex = 1;
        }
        catch
        { }
        lblHeader.Text = "Department Details (Edit)";
        hdnParameterGroupId.Value = e.Item.Cells[2].Text.Trim().Replace("&nbsp;", "");
        hdnModeType.Value = "2";
        ModalPopupExtender.Show();
    }
  
    protected void cmdSearch_Click(object sender, ImageClickEventArgs e)
    {
        hdnsearch.Value = txtSearchText.Text.ToString().Trim();
        dtgParameter.CurrentPageIndex = 0;
        dtgParameter.SelectedIndex = -1;
        ViewState["OrderBy"] = "";
        hdnSearchVal.Value = drpSearchList.SelectedItem.Value.ToString().Trim();
        GridUtils.ResetColumnHeadersSort(dtgParameter, 0);
        ViewState["OrderBy"] = "";
        objBl.Fill_Seach_DetailOrderBy("View_Hos_Lab_BloodBank_User_Master", dtgParameter, drpSearchList.SelectedValue, txtSearchText.Text.ToString().ToUpper().Trim().Replace("'", "''"), "Hos_Lab_BloodBank_UserID asc");
        objBl.Fill_Count_of_Grid(dtgParameter, drpPageCount);
    }
    protected void cmdClearSearch_Click(object sender, ImageClickEventArgs e)
    {
        hdnsearch.Value = txtSearchText.Text.ToString().Trim();
        dtgParameter.CurrentPageIndex = 0;
        dtgParameter.SelectedIndex = -1;
        ViewState["OrderBy"] = "";
        GridUtils.ResetColumnHeadersSort(dtgParameter, 0);
        ViewState["OrderBy"] = "";
        objBl.Fill_Seach_DetailOrderBy("View_Hos_Lab_BloodBank_User_Master", dtgParameter, drpSearchList.SelectedValue, "", ViewState["OrderBy"].ToString().Trim());
        objBl.Fill_Count_of_Grid(dtgParameter, drpPageCount);
    }
    protected void cmdAddNew_Click(object sender, ImageClickEventArgs e)
    {
        objBl.Fill_Seach_ListValues("User_Type", drp_UserType, "UserType_ID,UserType_Name", " ", "-", "UserType_ID", "-Select-");
        objBl.Fill_Seach_ListValues("Hos_Lab_BloodBank_Regitration", drp_Hos_Lab_BloodbankName, "Hos_Lab_BloodBank_ID,Hos_Lab_BloodBank_Name", " ", "-", "Hos_Lab_BloodBank_ID", "-Select-");
        lblHeader.Text = "Area Details (Add)";
        //hdnModeType.Value = "1";
        ModalPopupExtender.Show(); 
    }
    protected void OkButton_Click(object sender, EventArgs e)
    {

        Boolean Exist = CheckForDuplicasy();
        if (Exist == true)
        {
            lblError.Text = " User With First Name " + txt_UserFirstName.Text + " already Exist";
            return;
        }
        else
        {
            lblError.Text = "";
        }


        String FName = txt_UserFirstName.Text.TrimStart();
        FName = FName.TrimEnd();

        itemCounter = 0;
        itemFound = false;
        dtgParameter.SelectedIndex = -1;
        if (txt_Password.Text == "")
        {
            NewPass = Session["NewPass"].ToString();
        }
        else
        {
            NewPass = txt_Password.Text;
        }


        if (hdnModeType.Value == "2")
        {
            SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["BPCS"].ToString());
            con.Open();
            String cmd = "";
            cmd = "UPDATE   Hos_Lab_BloodBank_User_Master SET    Hos_User_Type_ID ='" + drp_UserType.SelectedValue.ToString() + "', Hos_User_Type_Name ='" + drp_UserType.SelectedItem.Text + "', Hos_User_Role_ID ='" + drp_UserRole.SelectedValue.ToString() + "', Hos_User_Role_Name ='" + drp_UserRole.SelectedItem.ToString() + "', User_Password ='" + NewPass + "',   U_Hos_Lab_BloodBank_ID ='" + drp_Hos_Lab_BloodbankName.SelectedValue.ToString() + "', U_Hos_Lab_BloodBank_Name ='" + drp_Hos_Lab_BloodbankName.SelectedItem.Text + "', Hos_Lab_BloodBank_UserType ='" + drp_UserType.SelectedItem.Text + "', Hos_Lab_BloodBank_FUserName ='" + txt_UserFirstName.Text + "',   Hos_Lab_BloodBank_MUserName ='" + txt_UserMiddleName.Text + "', Hos_Lab_BloodBank_LUserName ='" + txt_User_Last_Name.Text + "', Hos_Lab_BloodBank_UserAddress ='" + txt_UserAddress.Text + "', User_PhoneNo ='" + txt_PhoneNo.Text + "', User_MobNo ='" + txt_MobileNo.Text + "', User_MailID ='" + txt_EmailingID.Text + "', User_Status ='" + rb_Status.SelectedItem.Text + "', Remaks ='" + txt_Note.Text + "' where Hos_Lab_BloodBank_UserID ='" + txt_UserID.Text + "'";
            SqlCommand cmd1 = new SqlCommand(cmd, con);
            int i = cmd1.ExecuteNonQuery();
            if (i == 1)
            {
                this.ClientScript.RegisterStartupScript(this.GetType(), "Some Title", "<script language=\"javaScript\">" + "alert('Record has Updated');" + "<" + "/script>");
                ClearControls();
                ModalPopupExtender.Hide();

            }
            else
            {
                this.ClientScript.RegisterStartupScript(this.GetType(), "Some Title", "<script language=\"javaScript\">" + "alert('Record Not Updated! Try Again');" + "<" + "/script>");
            }
            con.Close();

            objBl.Fill_Seach_DetailOrderBy("View_Hos_Lab_BloodBank_User_Master", dtgParameter, drpSearchList.SelectedValue, "", ViewState["OrderBy"].ToString().Trim());
            dtgParameter.SelectedIndex = itemCounter;
            if (lblStatus.Text.Trim().Substring(0, 5) != "Error")
            {
                ModalPopupExtender.Hide();
            }
        }
        else
        {

            /// ObjBlParameterGroup.CreateParameterGroup(hdnParameterGroupId.Value, txtParameterId.Text.Trim(), txtParameterName.Text.Trim(), hdnParameterGroupId, lblStatus);
            /// 
            SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["BPCS"].ToString());
            con.Open();
            String cmd = "";
            cmd = "INSERT INTO Hos_Lab_BloodBank_User_Master  (Hos_Lab_BloodBank_UserID, Hos_User_Type_ID, Hos_User_Type_Name, Hos_User_Role_ID, Hos_User_Role_Name, User_Password,  U_Hos_Lab_BloodBank_ID, U_Hos_Lab_BloodBank_Name, Hos_Lab_BloodBank_UserType, Hos_Lab_BloodBank_FUserName, Hos_Lab_BloodBank_MUserName, Hos_Lab_BloodBank_LUserName, Hos_Lab_BloodBank_UserAddress, User_PhoneNo, User_MobNo, User_MailID, User_Status, Remaks) VALUES  ('" + txt_UserID.Text + "','" + drp_UserType.SelectedValue.ToString() + "','" + drp_UserType.SelectedItem.Text + "','" + drp_UserRole.SelectedValue.ToString() + "','" + drp_UserRole.SelectedItem.Text + "','" + txt_Password.Text + "','" + drp_Hos_Lab_BloodbankName.SelectedValue.ToString() + "','" + drp_Hos_Lab_BloodbankName.SelectedItem.Text + "','" + drp_UserType.SelectedItem.Text + "','" + txt_UserFirstName.Text + "','" + txt_UserMiddleName.Text + "','" + txt_User_Last_Name.Text + "','" + txt_UserAddress.Text + "','" + txt_PhoneNo.Text + "','" + txt_MobileNo.Text + "','" + txt_EmailingID.Text + "','" + rb_Status.SelectedItem.Text + "','" + txt_Note.Text + "')";
            SqlCommand cmd1 = new SqlCommand(cmd, con);
            int i = cmd1.ExecuteNonQuery();
            if (i == 1)
            {
                this.ClientScript.RegisterStartupScript(this.GetType(), "Some Title", "<script language=\"javaScript\">" + "alert('Record has Saved');" + "<" + "/script>");
                ClearControls();
                objBl.Fill_Seach_DetailOrderBy("View_Hos_Lab_BloodBank_User_Master", dtgParameter, drpSearchList.SelectedValue, "", ViewState["OrderBy"].ToString().Trim());
                dtgParameter.SelectedIndex = itemCounter;
                ModalPopupExtender.Hide();


            }
            else
            {
                this.ClientScript.RegisterStartupScript(this.GetType(), "Some Title", "<script language=\"javaScript\">" + "alert('Record Not Saved! Try Again');" + "<" + "/script>");
            }
            con.Close();
            //objdb.ByProcedure("Fill_Hos_Lab_BloodBank_User_Master", txt_UserID.Text + "|" + drp_UserType.SelectedValue.ToString() + "|" + drp_UserType.SelectedItem.Text + "|" + drp_UserRole.SelectedValue.ToString() + "|" + drp_UserRole.SelectedItem.Text + "|" + txt_Password.Text + "|" + drp_Hos_Lab_BloodbankName.SelectedValue.ToString() + "|" + drp_Hos_Lab_BloodbankName.SelectedItem.Text + "|" + drp_UserType.SelectedItem.Text + "|" + txt_UserFirstName.Text + "|" + txt_UserMiddleName.Text + "|" + txt_User_Last_Name.Text + "|" + txt_UserAddress.Text + "|" + txt_PhoneNo.Text + "|" + txt_MobileNo.Text + "|" + txt_EmailingID.Text + "|" + rb_Status.SelectedItem.Text + "|" + txt_Note.Text + "|" + "0");

            objBl.Fill_Seach_DetailOrderBy("View_Hos_Lab_BloodBank_User_Master", dtgParameter, drpSearchList.SelectedValue, "", ViewState["OrderBy"].ToString().Trim());
            dtgParameter.SelectedIndex = itemCounter;
            ModalPopupExtender.Hide();
            //if (lblStatus.Text.Trim().Substring(0, 5) != "Error")
            //{
            //    ModalPopupExtender.Hide();
            //}

        }
        objBl.Fill_Seach_DetailOrderBy("View_Hos_Lab_BloodBank_User_Master", dtgParameter, drpSearchList.SelectedValue, txtSearchText.Text.ToString().ToUpper().Trim().Replace("'", "''"), ViewState["OrderBy"].ToString().Trim());
        objBl.Fill_Count_of_Grid(dtgParameter, drpPageCount);
        EnableLinks();
    }

    public Boolean CheckForDuplicasy()
    {

        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["BPCS"].ToString());
        SqlDataAdapter da = new SqlDataAdapter();
        SqlCommand cmd = new SqlCommand();
        cmd.CommandText = "CheckRedudencyHos_Lab_BloodBank_User_Master";
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.Add("@UserName", SqlDbType.VarChar);
        String FName = txt_UserFirstName.Text.TrimStart();
        FName = FName.TrimEnd();

        cmd.Parameters["@UserName"].Value = FName;
        cmd.Connection = con;

        da.SelectCommand = cmd;

        DataSet ds = new DataSet();
        da.Fill(ds);

        if (ds.Tables[0].Rows.Count > 0)
        {
            return true;
        }
        else
        {
            return false;
        }

    }

    protected void CancelButton_Click(object sender, EventArgs e)
    {
        lblError.Text = "";
    }
    protected void drpPageCount_SelectedIndexChanged(object sender, EventArgs e)
    {

    }
    protected void LinkCommand(object sender, CommandEventArgs e)
    {

    }
    protected void dtgParameter_ItemCommand(object source, DataGridCommandEventArgs e)
    {
        if (e.CommandName == "Select")
        {
            lblStatus.Text = "Edit Mode";
            DisplayDetails(e);

        }
        else if (e.CommandName == "Delete")
        {
            lblStatus.Text = "Delete Mode";
            SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["BPCS"].ToString());
            try
            {

                con.Open();
                String cmd = "";
                cmd = "DELETE FROM [BloodBankingManagement_DB].[dbo].[Hos_Lab_BloodBank_User_Master] WHERE Hos_Lab_BloodBank_UserID='"+e .Item .Cells [2].Text +"'";
                SqlCommand cmd1 = new SqlCommand(cmd, con);
                int i = cmd1.ExecuteNonQuery();
                if (i == 1)
                {
                    this.ClientScript.RegisterStartupScript(this.GetType(), "Some Title", "<script language=\"javaScript\">" + "alert('Record has deleted');" + "<" + "/script>");
                }
                else
                {
                    this.ClientScript.RegisterStartupScript(this.GetType(), "Some Title", "<script language=\"javaScript\">" + "alert('Record Not deleted! Try Again');" + "<" + "/script>");
                }
                con.Close();
            }
            catch 
            {
                this.ClientScript.RegisterStartupScript(this.GetType(), "Some Title", "<script language=\"javaScript\">" + "alert('Record Not Deleted! Try Again');" + "<" + "/script>");
            }

            if (dtgParameter.Items.Count <= 1)
            {
                if (dtgParameter.CurrentPageIndex <= dtgParameter.PageCount && dtgParameter.CurrentPageIndex > 0)
                {
                    dtgParameter.CurrentPageIndex = dtgParameter.CurrentPageIndex - 1;
                }
            }

            objBl.Fill_Seach_DetailOrderBy("View_Hos_Lab_BloodBank_User_Master", dtgParameter, drpSearchList.SelectedValue, "", ViewState["OrderBy"].ToString().Trim());
            dtgParameter.SelectedIndex = -1;
            //////////////////////


        }
        objBl.Fill_Seach_DetailOrderBy("View_Hos_Lab_BloodBank_User_Master", dtgParameter, drpSearchList.SelectedValue, txtSearchText.Text.ToString().ToUpper().Trim().Replace("'", "''"), ViewState["OrderBy"].ToString().Trim());
        objBl.Fill_Count_of_Grid(dtgParameter, drpPageCount);
        EnableLinks();
    }
    protected void dtgParameter_PageIndexChanged(object source, DataGridPageChangedEventArgs e)
    {
        dtgParameter.CurrentPageIndex = e.NewPageIndex;

        if (hdnsearch.Value.ToString().Trim() == txtSearchText.Text.ToString().Trim())
        {
            if (hdnSearchVal.Value.ToString().Trim() == drpSearchList.SelectedItem.Value.ToString().Trim())
            {
                objBl.Fill_Seach_DetailOrderBy("View_Hos_Lab_BloodBank_User_Master", dtgParameter, drpSearchList.SelectedValue, txtSearchText.Text.ToString().ToUpper().Trim().Replace("'", "''"), "Hos_Lab_BloodBank_UserID asc");
            }
            else
            {

                objBl.Fill_Seach_DetailOrderBy("View_Hos_Lab_BloodBank_User_Master", dtgParameter, hdnSearchVal.Value.ToString().Trim(), txtSearchText.Text.ToString().ToUpper().Trim().Replace("'", "''"), "Hos_Lab_BloodBank_UserID asc");
            }
        }
        else
        {
            if (hdnSearchVal.Value.ToString().Trim() == drpSearchList.SelectedItem.Value.ToString().Trim())
            {
                objBl.Fill_Seach_DetailOrderBy("View_Hos_Lab_BloodBank_User_Master", dtgParameter, drpSearchList.SelectedValue, "", "Hos_Lab_BloodBank_UserID asc");
            }
            else
            {
                objBl.Fill_Seach_DetailOrderBy("View_Hos_Lab_BloodBank_User_Master", dtgParameter, hdnSearchVal.Value.ToString().Trim(), "", "Hos_Lab_BloodBank_UserID asc");
            }
        }
    }
    protected void OnColSortSelected(object source, DataGridSortCommandEventArgs e)
    {
        GridUtils.ResetColumnHeadersSort(dtgParameter, 1);

        ViewState["OrderBy"] = (GridUtils.OnColSortSelection(dtgParameter, e));

        if (hdnsearch.Value.ToString().Trim() == txtSearchText.Text.ToString().Trim())
        {
            if (hdnSearchVal.Value.ToString().Trim() == drpSearchList.SelectedItem.Value.ToString().Trim())
            {
                objBl.Fill_Seach_DetailOrderBy("View_Hos_Lab_BloodBank_User_Master", dtgParameter, drpSearchList.SelectedValue, txtSearchText.Text.ToString().ToUpper().Trim().Replace("'", "''"), ViewState["OrderBy"].ToString().Trim());
            }
            else
            {

                objBl.Fill_Seach_DetailOrderBy("View_Hos_Lab_BloodBank_User_Master", dtgParameter, hdnSearchVal.Value.ToString().Trim(), txtSearchText.Text.ToString().ToUpper().Trim().Replace("'", "''"), ViewState["OrderBy"].ToString().Trim());

            }
        }
        else
        {
            if (hdnSearchVal.Value.ToString().Trim() == drpSearchList.SelectedItem.Value.ToString().Trim())
            {
                objBl.Fill_Seach_DetailOrderBy("View_Hos_Lab_BloodBank_User_Master", dtgParameter, drpSearchList.SelectedValue, "", ViewState["OrderBy"].ToString().Trim());
            }
            else
            {
                objBl.Fill_Seach_DetailOrderBy("View_Hos_Lab_BloodBank_User_Master", dtgParameter, hdnSearchVal.Value.ToString().Trim(), "", ViewState["OrderBy"].ToString().Trim());
            }
        }
    }
    protected void dtgParameter_ItemDataBound(object sender, DataGridItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.SelectedItem || e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            imgbuttonEdit = (ImageButton)e.Item.Cells[0].FindControl("imgEditButton");
            imgbuttonDelete = (ImageButton)e.Item.Cells[1].FindControl("imgDeleteButton");
            imgbuttonDelete.Attributes["OnClick"] = "JavaScript:return ConfirmDelete('" + e.Item.Cells[2].Text.Replace("'", "\\'").Trim() + "','Hos_Lab_BloodBank_UserID')";
            imgbuttonEdit.Attributes["OnClick"] = "JavaScript:return ConfirmEdit('" + e.Item.Cells[2].Text.Replace("'", "\\'").Trim() + "','Hos_Lab_BloodBank_UserID')";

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
    protected void drpSearchList_SelectedIndexChanged(object sender, EventArgs e)
    {

    }
    protected void drp_UserType_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drp_UserType.SelectedItem .Text == "-Select-")
        {
            objBl.Fill_Seach_ListValues("User_Type", drp_UserType, "UserType_ID,UserType_Name", " ", "-", "UserType_ID", "-Select-");
        }
        objBl.Fill_Seach_ListValues("User_Role", drp_UserRole, "User_Role_ID,User_Role_Name", "U_User_Type_id", drp_UserType .SelectedValue .ToString (), "User_Role_ID", "-Select-");
    }
    protected void drp_Hos_Lab_BloodbankName_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drp_Hos_Lab_BloodbankName.SelectedItem.Text == "-Select-")
        {
            objBl.Fill_Seach_ListValues("Hos_Lab_BloodBank_Regitration", drp_Hos_Lab_BloodbankName, "Hos_Lab_BloodBank_ID,Hos_Lab_BloodBank_Name", " ", "-", "Hos_Lab_BloodBank_ID", "-Select-");
        }
    }
    protected void drp_UserRole_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drp_UserRole.SelectedItem.Text == "-Select-")
        {
            objBl.Fill_Seach_ListValues("User_Role", drp_UserRole, "User_Role_ID,User_Role_Name", "U_User_Type_id", drp_UserType.SelectedValue.ToString(), "User_Role_ID", "-Select-");
        }
    }
}
