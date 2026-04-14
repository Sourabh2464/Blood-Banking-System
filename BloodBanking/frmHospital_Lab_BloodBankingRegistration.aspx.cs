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

public partial class frmHospital_Lab_BloodBankingRegistration : System.Web.UI.Page
{
    ImageButton imgbuttonEdit = new ImageButton();
    ImageButton imgbuttonDelete = new ImageButton();
    int itemCounter;
    Boolean itemFound;
    Database objdb;
    //DataSet dssearch;
    String HOS_id = "";
    String Area_id = "";
    String State_id = "";
    String District_ID = "";
    String City_ID = "";
    MainClass objBl = new MainClass();
    public static int ModeType;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            ModeType = 0;
            Enable_disable_View(ModeType);
            ///////////////////////////////
            Manager.DbType = "mssql";
            objdb = Manager.CreateDatabase(ConfigurationManager.ConnectionStrings["BPCS"].ToString());
            if (!Page.IsPostBack)
            {
                ViewState["OrderBy"] = "";
                hdnsearch.Value = "";
             //   objBl.Fill_Seach_ListValues("District_Master", drp_District, "District_ID,District_Name", " ", "-", "District_ID", "-Select-");
                
                objBl.Fill_Seach_DetailOrderBy("View_Hos_Lab_BloodBank_Regitration", dtgParameter, drpSearchList.SelectedValue, txtSearchText.Text.ToString().ToUpper().Trim().Replace("'", "''"), "Hos_Lab_BloodBank_Name asc");
               
                hdnSearchVal.Value = drpSearchList.SelectedItem.Value;
                objBl.Fill_Count_of_Grid(dtgParameter, drpPageCount);
               
                EnableLinks();
            }
            cmdClearSearch.Attributes["OnClick"] = "JavaScript:return ClearSearchText();";
            //btnsave .Attributes["OnClick"] = "JavaScript:return ValidateParameterGroup();";
            btn_Save.Attributes["OnClick"] = "JavaScript:return ValidateDropDownHospital_Lab_BloodBankingRegistration();";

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
    public void DisplayDetails(DataGridCommandEventArgs e)
    {
        objBl.Fill_Seach_ListValues("Hos_Lab_BloodBank_Regitration", drp_District, "Hos_Lab_BloodBank_District_ID,Hos_Lab_BloodBank_District", " ","-" , "Hos_Lab_BloodBank_ID", "-Select-");

        
        Area_id = "";
        HOS_id  = e.Item.Cells[2].Text.Trim().Replace("&nbsp;", "");
        txt_InitailCode .Text = e.Item.Cells[3].Text.Trim().Replace("&nbsp;", "");
       
         txt_Hospital_Lab_BloodBank_Name  .Text  = e.Item.Cells[7].Text.Trim().Replace("&nbsp;", "");
         txtOwnerName.Text = e.Item.Cells[8].Text.Trim().Replace("&nbsp;", "");
         txt_Hos_Lab_BloodBank_RegID .Text  = e.Item.Cells[9].Text.Trim().Replace("&nbsp;", "");
         txt_Address1 .Text  = e.Item.Cells[10].Text.Trim().Replace("&nbsp;", "");
         txt_Address2 .Text  = e.Item.Cells[11].Text.Trim().Replace("&nbsp;", "");

         State_id = e.Item.Cells[12].Text.Trim().Replace("&nbsp;", "");
         District_ID = e.Item.Cells[14].Text.Trim().Replace("&nbsp;", "");
         City_ID = e.Item.Cells[16].Text.Trim().Replace("&nbsp;", "");
          Area_id = e.Item.Cells[18].Text.Trim().Replace("&nbsp;", "");
          
       
          txt_ContactNo .Text  = e.Item.Cells[20].Text.Trim().Replace("&nbsp;", "");
          txt_EmailID.Text = e.Item.Cells[21].Text.Trim().Replace("&nbsp;", "");
          txt_WebSite.Text = e.Item.Cells[22].Text.Trim().Replace("&nbsp;", "");
          txt_CotactPerson.Text = e.Item.Cells[23].Text.Trim().Replace("&nbsp;", "");
          txt_MobNo.Text = e.Item.Cells[24].Text.Trim().Replace("&nbsp;", "");

          //objBl.Fill_Seach_ListValues("Hos_Lab_BloodBank_Regitration", drp_Type, "Hos_Lab_BloodBank_Type,Hos_Lab_BloodBank_Type", "Hos_Lab_BloodBank_ID", e.Item.Cells[2].Text, "Hos_Lab_BloodBank_ID","- Select -");
          if (e.Item.Cells[4].Text == "Goverment")
          {
              drp_Type.SelectedIndex = 1;
          }
          else if (e.Item.Cells[4].Text == "Private")
          {
              drp_Type.SelectedIndex = 2;
          }
          else if (e.Item.Cells[4].Text == "Semi Govt.")
          {
              drp_Type.SelectedIndex = 3;
          }
         ///////////////////
          if (e.Item.Cells[5].Text == "Hospital")
          {
              drp_WorkingArea .SelectedIndex = 1;
          }
          else if (e.Item.Cells[5].Text == "Lab")
          {
              drp_WorkingArea.SelectedIndex = 2;
          }
          else if (e.Item.Cells[5].Text == "Blood Bank")
          {
              drp_WorkingArea.SelectedIndex = 3;
          }
          else if (e.Item.Cells[5].Text == "Hospital/Lab")
          {
              drp_WorkingArea.SelectedIndex = 4;
          }
          else if (e.Item.Cells[5].Text == "Hospital/Blood Bank")
          {
              drp_WorkingArea.SelectedIndex = 5;
          }
          else if (e.Item.Cells[5].Text == "Blood Bank/ Lab")
          {
              drp_WorkingArea.SelectedIndex = 6;
          }
          else if (e.Item.Cells[5].Text == "Hospital/Lab/Blood Bank")
          {
              drp_WorkingArea.SelectedIndex = 7;
          }
          ////////////////////////////////
          if (e.Item.Cells[6].Text == "Heart")
          {
              drp_SpecializationArea .SelectedIndex = 1;
          }
          else if (e.Item.Cells[6].Text == "Cancer")
          {
              drp_SpecializationArea.SelectedIndex = 2;
          }
        ///////////////////////////
          if (e.Item.Cells[25].Text == "Active")
          {
              rb_Status.SelectedIndex = 0; 
          }
          else if (e.Item.Cells[25].Text == "Inactive")
          {
              rb_Status.SelectedIndex = 1;
          }
         //
          try
          {
              objBl.Fill_Seach_ListValues("Hos_Lab_BloodBank_Regitration", drp_District, "Hos_Lab_BloodBank_District_ID,Hos_Lab_BloodBank_District", "Hos_Lab_BloodBank_ID", e.Item.Cells[2].Text, "Hos_Lab_BloodBank_ID", "-Select-");

              drp_District.SelectedIndex = 1;
          }
          catch
          { }

          //drp_City.Enabled = true;
          //drp_Area.Enabled = true;
         /////////////////
          try
          {
              objBl.Fill_Seach_ListValues("Hos_Lab_BloodBank_Regitration", drp_City, "Hos_Lab_BloodBank_City_ID,Hos_Lab_BloodBank_City", "Hos_Lab_BloodBank_ID", e.Item.Cells[2].Text, "Hos_Lab_BloodBank_ID", "-Select-");
              drp_City.SelectedIndex = 1;
          }
          catch { }
          //////////////////////
          try
          {
              objBl.Fill_Seach_ListValues("Hos_Lab_BloodBank_Regitration", drp_Area, "Hos_Lab_BloodBank_Area_ID,Hos_Lab_BloodBank_Area", "Hos_Lab_BloodBank_ID", e.Item.Cells[2].Text, "Hos_Lab_BloodBank_ID", "-Select-");
              drp_Area.SelectedIndex = 1;
          }
          catch
          { }
         //
        //drp_DistrictName.Enabled = false;
        //lblHeader.Text = "Department Details (Edit)";
        hdnParameterGroupId.Value = e.Item.Cells[2].Text.Trim().Replace("&nbsp;", "");
        hdnModeType.Value = "2";
        ModeType = 1;
        Enable_disable_View(ModeType);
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

    public void ClearControls()
    {
        txt_InitailCode.Text = "";
        drp_Type.SelectedIndex = -1;
        drp_WorkingArea.SelectedIndex = -1;
        drp_SpecializationArea.SelectedIndex = -1;
        txt_Hospital_Lab_BloodBank_Name.Text = "";
        txtOwnerName.Text = "";
        txt_Hos_Lab_BloodBank_RegID.Text = "";
        txt_Address1.Text = "";
        txt_Address2.Text = "";
        State_id = "";
        drp_District.SelectedIndex = -1;
        District_ID = "";
        drp_City.SelectedIndex = -1;
        City_ID = "";
        drp_Area.SelectedIndex = -1;
        Area_id = "";
        txt_CotactPerson.Text = "";
        txt_EmailID.Text = "";
        txt_ContactNo.Text = "";
        txt_WebSite.Text = "";
        txt_MobNo.Text = "";
        rb_Status.SelectedIndex = -1;

        //hdnModeType.Value = "0";
        
    }
    protected void LinkCommand(object sender, CommandEventArgs e)
    {
          switch (e.CommandName.ToUpper())
        {
            case "FIRST":
                {
                    dtgParameter.CurrentPageIndex = 0;
                    break;
                }
            case "LAST":
                {
                    dtgParameter.CurrentPageIndex = dtgParameter.PageCount - 1;
                    break;
                }
            case "PREV":
                {
                    dtgParameter.CurrentPageIndex = dtgParameter.CurrentPageIndex - 1;
                    break;
                }
            case "NEXT":
                {
                    dtgParameter.CurrentPageIndex = dtgParameter.CurrentPageIndex + 1;
                    break;
                }
        }

        if (hdnsearch.Value.ToString().Trim() == txtSearchText.Text.ToString().Trim())
        {
            if (hdnSearchVal.Value.ToString().Trim() == drpSearchList.SelectedItem.Value.ToString().Trim())
            {
                objBl.Fill_Seach_DetailOrderBy("View_Hos_Lab_BloodBank_Regitration", dtgParameter, drpSearchList.SelectedValue, txtSearchText.Text.ToString().ToUpper().Trim().Replace("'", "''"), ViewState["OrderBy"].ToString().Trim());
            }
            else
            {

                objBl.Fill_Seach_DetailOrderBy("View_Hos_Lab_BloodBank_Regitration", dtgParameter, hdnSearchVal.Value.ToString().Trim(), txtSearchText.Text.ToString().ToUpper().Trim().Replace("'", "''"), ViewState["OrderBy"].ToString().Trim());

            }
        }
        else
        {
            if (hdnSearchVal.Value.ToString().Trim() == drpSearchList.SelectedItem.Value.ToString().Trim())
            {
                objBl.Fill_Seach_DetailOrderBy("View_Hos_Lab_BloodBank_Regitration", dtgParameter, drpSearchList.SelectedValue, "", ViewState["OrderBy"].ToString().Trim());
            }
            else
            {
                objBl.Fill_Seach_DetailOrderBy("View_Hos_Lab_BloodBank_Regitration", dtgParameter, hdnSearchVal.Value.ToString().Trim(), "", ViewState["OrderBy"].ToString().Trim());
            }
        }

        drpPageCount.SelectedIndex = dtgParameter.CurrentPageIndex;
        EnableLinks();
    }
    protected void drpPageCount_SelectedIndexChanged(object sender, EventArgs e)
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
                cmd = "DELETE FROM [BloodBankingManagement_DB].[dbo].[Hos_Lab_BloodBank_Regitration]   WHERE [Hos_Lab_BloodBank_ID]='" + e.Item.Cells[2].Text + "'";
                SqlCommand cmd1 = new SqlCommand(cmd, con);
                int i= cmd1.ExecuteNonQuery();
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
            catch(Exception ex)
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

            objBl.Fill_Seach_DetailOrderBy("View_Hos_Lab_BloodBank_Regitration", dtgParameter, drpSearchList.SelectedValue, "", ViewState["OrderBy"].ToString().Trim());
            dtgParameter.SelectedIndex = -1;


        }
        objBl.Fill_Seach_DetailOrderBy("View_Hos_Lab_BloodBank_Regitration", dtgParameter, drpSearchList.SelectedValue, txtSearchText.Text.ToString().ToUpper().Trim().Replace("'", "''"), ViewState["OrderBy"].ToString().Trim());
        objBl.Fill_Count_of_Grid(dtgParameter, drpPageCount);
        EnableLinks();
    }
    protected void dtgParameter_ItemDataBound(object sender, DataGridItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.SelectedItem || e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            imgbuttonEdit = (ImageButton)e.Item.Cells[0].FindControl("imgEditButton");
            imgbuttonDelete = (ImageButton)e.Item.Cells[1].FindControl("imgDeleteButton");
            imgbuttonDelete.Attributes["OnClick"] = "JavaScript:return ConfirmDelete('" + e.Item.Cells[2].Text.Replace("'", "\\'").Trim() + "','Hos_Lab_BloodBank_ID')";
            imgbuttonEdit.Attributes["OnClick"] = "JavaScript:return ConfirmEdit('" + e.Item.Cells[2].Text.Replace("'", "\\'").Trim() + "','Hos_Lab_BloodBank_ID')";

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
    protected void dtgParameter_PageIndexChanged(object source, DataGridPageChangedEventArgs e)
    {
        dtgParameter.CurrentPageIndex = e.NewPageIndex;

        if (hdnsearch.Value.ToString().Trim() == txtSearchText.Text.ToString().Trim())
        {
            if (hdnSearchVal.Value.ToString().Trim() == drpSearchList.SelectedItem.Value.ToString().Trim())
            {
                objBl.Fill_Seach_DetailOrderBy("View_Hos_Lab_BloodBank_Regitration", dtgParameter, drpSearchList.SelectedValue, txtSearchText.Text.ToString().ToUpper().Trim().Replace("'", "''"), "Hos_Lab_BloodBank_Name asc");
            }
            else
            {

                objBl.Fill_Seach_DetailOrderBy("View_Hos_Lab_BloodBank_Regitration", dtgParameter, hdnSearchVal.Value.ToString().Trim(), txtSearchText.Text.ToString().ToUpper().Trim().Replace("'", "''"), "Hos_Lab_BloodBank_Name asc");
            }
        }
        else
        {
            if (hdnSearchVal.Value.ToString().Trim() == drpSearchList.SelectedItem.Value.ToString().Trim())
            {
                objBl.Fill_Seach_DetailOrderBy("View_Hos_Lab_BloodBank_Regitration", dtgParameter, drpSearchList.SelectedValue, "", "Hos_Lab_BloodBank_Name asc");
            }
            else
            {
                objBl.Fill_Seach_DetailOrderBy("View_Hos_Lab_BloodBank_Regitration", dtgParameter, hdnSearchVal.Value.ToString().Trim(), "", "Hos_Lab_BloodBank_Name asc");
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
                objBl.Fill_Seach_DetailOrderBy("View_Hos_Lab_BloodBank_Regitration", dtgParameter, drpSearchList.SelectedValue, txtSearchText.Text.ToString().ToUpper().Trim().Replace("'", "''"), ViewState["OrderBy"].ToString().Trim());
            }
            else
            {

                objBl.Fill_Seach_DetailOrderBy("View_Hos_Lab_BloodBank_Regitration", dtgParameter, hdnSearchVal.Value.ToString().Trim(), txtSearchText.Text.ToString().ToUpper().Trim().Replace("'", "''"), ViewState["OrderBy"].ToString().Trim());

            }
        }
        else
        {
            if (hdnSearchVal.Value.ToString().Trim() == drpSearchList.SelectedItem.Value.ToString().Trim())
            {
                objBl.Fill_Seach_DetailOrderBy("View_Hos_Lab_BloodBank_Regitration", dtgParameter, drpSearchList.SelectedValue, "", ViewState["OrderBy"].ToString().Trim());
            }
            else
            {
                objBl.Fill_Seach_DetailOrderBy("View_Hos_Lab_BloodBank_Regitration", dtgParameter, hdnSearchVal.Value.ToString().Trim(), "", ViewState["OrderBy"].ToString().Trim());
            }
        }

    }
    protected void cmdAddNew_Click(object sender, ImageClickEventArgs e)
    {
        objBl.Fill_Seach_ListValues("District_Master", drp_District, "District_ID,District_Name", " ", "-", "District_ID", "-Select-");
        ClearControls();
        hdnModeType.Value = "1";
        ModeType = 1;
        Enable_disable_View(ModeType);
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
        objBl.Fill_Seach_DetailOrderBy("View_Hos_Lab_BloodBank_Regitration", dtgParameter, drpSearchList.SelectedValue, txtSearchText.Text.ToString().ToUpper().Trim().Replace("'", "''"), "Hos_Lab_BloodBank_Name asc");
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
        objBl.Fill_Seach_DetailOrderBy("View_Hos_Lab_BloodBank_Regitration", dtgParameter, drpSearchList.SelectedValue, "", ViewState["OrderBy"].ToString().Trim());
        objBl.Fill_Count_of_Grid(dtgParameter, drpPageCount);
    }

    
 
    protected void drp_District_TextChanged(object sender, EventArgs e)
    {
        //if (drp_District.Text == "-Select-")
        //{
        //objBl.Fill_Seach_ListValues("District_Master", drp_District, "District_ID,District_Name", " ", "-", "District_ID", "-Select-");   
        //}
    }
    protected void drp_City_SelectedIndexChanged(object sender, EventArgs e)
    {
        objBl.Fill_Seach_ListValues("Area_Master", drp_Area, "Area_ID,Area_Name", "ACity_The_ID", drp_City.SelectedValue.ToString(), "Area_Name", "-Select-");
        Area_id = drp_Area.SelectedValue.ToString();
        

    }
    protected void drp_District_SelectedIndexChanged(object sender, EventArgs e)

    {
        if (drp_District.SelectedItem .Text == "-Select-")
        {
            objBl.Fill_Seach_ListValues("District_Master", drp_District, "District_ID,District_Name", " ", "-", "District_ID", "-Select-");
            District_ID = drp_District.SelectedValue.ToString();
        }
       
            hdndistrict.Value = drp_District.SelectedItem.Value.ToString();
            objBl.Fill_Seach_ListValues("City_The_Master", drp_City, "City_The_ID,City_The_Name", "CDistrict_ID", hdndistrict.Value, "City_The_Name", "-Select-");
            City_ID = drp_City.SelectedValue.ToString();
            //fillcobbo();
          
      
        
    }
    public void fillcobbo()
    {
        if (drp_District.SelectedItem.Text == "-Select-")
        {
            objBl.Fill_Seach_ListValues("District_Master", drp_District, "District_ID,District_Name", " ", "-", "District_ID", "-Select-");
        }
    }
    protected void btn_Save_Click(object sender, ImageClickEventArgs e)
    {
        Boolean Exist = CheckForDuplicasy();
        if (Exist == true)
        {
            lblError.Text = "Hospital Name " + txt_Hospital_Lab_BloodBank_Name.Text + " already Exist";
            return;
        }
        else
        {
            lblError.Text = "";
        }

        String BloodBank_Name = txt_Hospital_Lab_BloodBank_Name.Text.TrimStart();
        BloodBank_Name = BloodBank_Name.TrimEnd();

      
            ModeType = 1;
            Enable_disable_View(ModeType);

            itemCounter = 0;
            itemFound = false;
            dtgParameter.SelectedIndex = -1;

            if (hdnModeType.Value == "2")
            {


                SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["BPCS"].ToString());
                con.Open();
                String cmd = "";
                cmd = "UPDATE [BloodBankingManagement_DB].[dbo].[Hos_Lab_BloodBank_Regitration] SET [Hos_Lab_BloodBank_UniqueID] ='" + txt_InitailCode.Text + "',[Hos_Lab_BloodBank_Type] ='" + drp_Type.SelectedItem.Text + "',[Hos_Lab_BloodBank_Working_Area] ='" + drp_WorkingArea.SelectedItem.Text + "',[Hos_Lab_BloodBank_Specilazation] = '" + drp_SpecializationArea.SelectedItem.Text + "',[Hos_Lab_BloodBank_Name] ='" + txt_Hospital_Lab_BloodBank_Name.Text + "',[Hos_Lab_BloodBank_Owner] = '" + txtOwnerName.Text + "',[Hos_Lab_BloodBank_Reg_No] = '" + txt_Hos_Lab_BloodBank_RegID.Text + "',[Hos_Lab_BloodBank_Address1] = '" + txt_Address1.Text + "',[Hos_Lab_BloodBank_Address2] ='" + txt_Address2.Text + "',[Hos_Lab_BloodBank_State_ID] ='1' ,[Hos_Lab_BloodBank_State] ='Maharashtra' ,[Hos_Lab_BloodBank_District_ID] ='" + drp_District.SelectedValue.ToString() + "',[Hos_Lab_BloodBank_District] = '" + drp_District.SelectedItem.Text + "' ,[Hos_Lab_BloodBank_City_ID] ='" + drp_City.SelectedValue.ToString() + "'  ,[Hos_Lab_BloodBank_City] ='" + drp_City.SelectedItem.Text + "',[Hos_Lab_BloodBank_Area_ID] ='" + drp_Area.SelectedValue.ToString() + "',[Hos_Lab_BloodBank_Area] ='" + drp_Area.SelectedItem.Text + "'  ,[Hos_Lab_BloodBank_ContactNo] = '" + txt_ContactNo.Text + "',[Hos_Lab_BloodBank_EmailID] = '" + txt_EmailID.Text + "' ,[Hos_Lab_BloodBank_WebSite] ='" + txt_WebSite.Text + "'  ,[Hos_Lab_BloodBank_ContactPerson] ='" + txt_CotactPerson.Text + "' ,[Hos_Lab_BloodBank_MobNo] ='" + txt_MobNo.Text + "',[Hos_Lab_BloodBank_Status] = '" + rb_Status.SelectedItem.Text + "'  WHERE Hos_Lab_BloodBank_ID= '" + hdnParameterGroupId.Value + "'";
                SqlCommand cmd1 = new SqlCommand(cmd, con);
                int i = cmd1.ExecuteNonQuery();
                if (i == 1)
                {
                    this.ClientScript.RegisterStartupScript(this.GetType(), "Some Title", "<script language=\"javaScript\">" + "alert('Record has Updated');" + "<" + "/script>");
                    ClearControls();
                    ModeType = 0;
                    Enable_disable_View(ModeType);

                }
                else
                {
                    this.ClientScript.RegisterStartupScript(this.GetType(), "Some Title", "<script language=\"javaScript\">" + "alert('Record Not Updated! Try Again');" + "<" + "/script>");
                }
                con.Close();
                //////////////

                objBl.Fill_Seach_DetailOrderBy("View_Hos_Lab_BloodBank_Regitration", dtgParameter, drpSearchList.SelectedValue, "", ViewState["OrderBy"].ToString().Trim());
                dtgParameter.SelectedIndex = itemCounter;
                //objdb.ByProcedure("Fill_Hos_Lab_BloodBank_Regitration", hdnParameterGroupId.Value + "|" + txt_InitailCode.Text + "|" + "" + "|" + "" + "|" + "1");
                //objBl.Fill_Seach_DetailOrderBy("View_Hos_Lab_BloodBank_Regitration", dtgParameter, drpSearchList.SelectedValue, "", ViewState["OrderBy"].ToString().Trim());
                //dtgParameter.SelectedIndex = itemCounter;

            }
            else if (hdnModeType.Value == "1")
            {

                SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["BPCS"].ToString());
                con.Open();
                String cmd = "";
                cmd = "INSERT INTO [BloodBankingManagement_DB].[dbo].[Hos_Lab_BloodBank_Regitration]([Hos_Lab_BloodBank_UniqueID] ,[Hos_Lab_BloodBank_Type] ,[Hos_Lab_BloodBank_Working_Area],[Hos_Lab_BloodBank_Specilazation]  ,[Hos_Lab_BloodBank_Name],[Hos_Lab_BloodBank_Owner],[Hos_Lab_BloodBank_Reg_No],[Hos_Lab_BloodBank_Address1],[Hos_Lab_BloodBank_Address2],[Hos_Lab_BloodBank_State_ID],[Hos_Lab_BloodBank_State] ,[Hos_Lab_BloodBank_District_ID],[Hos_Lab_BloodBank_District],[Hos_Lab_BloodBank_City_ID],[Hos_Lab_BloodBank_City] ,[Hos_Lab_BloodBank_Area_ID] ,[Hos_Lab_BloodBank_Area] ,[Hos_Lab_BloodBank_ContactNo] ,[Hos_Lab_BloodBank_EmailID] ,[Hos_Lab_BloodBank_WebSite] ,[Hos_Lab_BloodBank_ContactPerson]  ,[Hos_Lab_BloodBank_MobNo] ,[Hos_Lab_BloodBank_Status])  VALUES  ('" + txt_InitailCode.Text + "','" + drp_Type.SelectedItem.Text + "','" + drp_WorkingArea.SelectedItem.Text + "','" + drp_SpecializationArea.SelectedItem.Text + "','" + txt_Hospital_Lab_BloodBank_Name.Text + "','" + txtOwnerName.Text + "','" + txt_Hos_Lab_BloodBank_RegID.Text + "','" + txt_Address1.Text + "','" + txt_Address2.Text + "','1','Maharashtra' ,'" + drp_District.SelectedValue.ToString() + "','" + drp_District.SelectedItem.Text + "','" + drp_City.SelectedValue.ToString() + "','" + drp_City.SelectedItem.Text + "' ,'" + drp_Area.SelectedValue.ToString() + "','" + drp_Area.SelectedItem.Text + "','" + txt_ContactNo.Text + "' ,'" + txt_EmailID.Text + "','" + txt_WebSite.Text + "','" + txt_CotactPerson.Text + "' ,'" + txt_MobNo.Text + "','" + rb_Status.SelectedItem.Text + "')";
                SqlCommand cmd1 = new SqlCommand(cmd, con);
                int i = cmd1.ExecuteNonQuery();
                if (i == 1)
                {
                    this.ClientScript.RegisterStartupScript(this.GetType(), "Some Title", "<script language=\"javaScript\">" + "alert('Record has Saved');" + "<" + "/script>");
                    ClearControls();
                    ModeType = 1;
                    Enable_disable_View(ModeType);

                }
                else
                {
                    this.ClientScript.RegisterStartupScript(this.GetType(), "Some Title", "<script language=\"javaScript\">" + "alert('Record Not Saved! Try Again');" + "<" + "/script>");
                }
                con.Close();
                //////////////

                objBl.Fill_Seach_DetailOrderBy("View_Hos_Lab_BloodBank_Regitration", dtgParameter, drpSearchList.SelectedValue, "", ViewState["OrderBy"].ToString().Trim());
                dtgParameter.SelectedIndex = itemCounter;



            }
        
        objBl.Fill_Seach_DetailOrderBy("View_Hos_Lab_BloodBank_Regitration", dtgParameter, drpSearchList.SelectedValue, txtSearchText.Text.ToString().ToUpper().Trim().Replace("'", "''"), ViewState["OrderBy"].ToString().Trim());
        objBl.Fill_Count_of_Grid(dtgParameter, drpPageCount);
        EnableLinks();
    }

    public Boolean CheckForDuplicasy()
    {

        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["BPCS"].ToString());
        SqlDataAdapter da = new SqlDataAdapter();
        SqlCommand cmd = new SqlCommand();
        cmd.CommandText = "CheckRedudencyHos_Lab_BloodBank_Regitration";
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.Add("Hos_Lab_BloodBank_Name", SqlDbType.VarChar);
        String BloodBank_Name = txt_Hospital_Lab_BloodBank_Name.Text.TrimStart();
        BloodBank_Name = BloodBank_Name.TrimEnd();
        cmd.Parameters["Hos_Lab_BloodBank_Name"].Value = BloodBank_Name;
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

    protected void btn_Back_Click(object sender, ImageClickEventArgs e)
    {
        lblError.Text = "";
        ModeType = 0;
        Enable_disable_View(ModeType);
    }
    protected void drp_Type_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (!IsPostBack == true)
        {
            drp_Type.Items.Clear();
            drp_Type.Items.Add("-Select-");
            drp_Type.Items.Add("Goverment");
            drp_Type.Items.Add("Private");
            drp_Type.Items.Add("Semi Govt.");
        }
    }
    protected void drp_Type_TextChanged(object sender, EventArgs e)
    {
       
    }
    protected void drp_WorkingArea_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (!IsPostBack == true)
        {
            drp_WorkingArea.Items.Clear();
            drp_WorkingArea.Items.Add("-Select-");
            drp_WorkingArea.Items.Add("Hospital");
            drp_WorkingArea.Items.Add("Lab");
            drp_WorkingArea.Items.Add("Blood Bank");
            drp_WorkingArea.Items.Add("Hospital/Lab");
            drp_WorkingArea.Items.Add("Hospital/Blood Bank");
            drp_WorkingArea.Items.Add("Blood Bank/ Lab");
            drp_WorkingArea.Items.Add("Hospital/Lab/Blood Bank");
        }
    }
    protected void drp_SpecializationArea_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (!IsPostBack == true)
        {
            drp_SpecializationArea.Items.Clear();
            drp_SpecializationArea.Items.Add("-Select-");
            drp_SpecializationArea.Items.Add("Heart");
            drp_SpecializationArea.Items.Add("Cancer");
        }
    }
    protected void drp_Area_SelectedIndexChanged(object sender, EventArgs e)
    {
        
    }
}
