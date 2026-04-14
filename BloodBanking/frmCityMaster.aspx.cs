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
using DBClass;
using MSMGMTSYSTEM;
using System.Data.OracleClient;

public partial class frmCityMaster : System.Web.UI.Page
{
    ImageButton imgbuttonEdit = new ImageButton();
    ImageButton imgbuttonDelete = new ImageButton();
    int itemCounter;
    Boolean itemFound;
    Database objdb;
    //DataSet dssearch;
    MainClass objBl = new MainClass();
    protected void Page_Load(object sender, EventArgs e)
    {
        Manager.DbType = "mssql";
        objdb = Manager.CreateDatabase(ConfigurationManager .AppSettings  ["BPCS"].ToString());
        if (!Page.IsPostBack)
        {
            ViewState["OrderBy"] = "";
            hdnsearch.Value = "";
           // objBl.Fill_Seach_ListValues("District_Master", drp_DistrictName, "District_ID,District_Name", " ", "-", "District_ID", "-Select-");
            objBl.Fill_Seach_DetailOrderBy("View_CityMaster", dtgParameter, drpSearchList.SelectedValue, txtSearchText.Text.ToString().ToUpper().Trim().Replace("'", "''"), ViewState["OrderBy"].ToString().Trim());
            hdnSearchVal.Value = drpSearchList.SelectedItem.Value;
            objBl.Fill_Count_of_Grid(dtgParameter, drpPageCount);
            EnableLinks();
        }
        cmdClearSearch.Attributes["OnClick"] = "JavaScript:return ClearSearchText();";
        OkButton.Attributes["OnClick"] = "JavaScript:return CityValidationOnOk();";
    }

    public void ClearControls()
    {
        lblStatus.Text = "Add Mode";
        txt_City_Name .Text = "";
        drp_DistrictName.SelectedIndex = -1;
        lblHeader.Text = "Parameter Group Details (Add)";
        hdnModeType.Value = "1";
        ModalPopupExtender.Show();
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
        txt_City_Name .Text = e.Item.Cells[3].Text.Trim().Replace("&nbsp;", "");
        objBl.Fill_Seach_ListValues("District_Master", drp_DistrictName, "District_ID,District_Name", " ", "-", "District_ID", "-Select-");
        drp_DistrictName.SelectedValue= e.Item.Cells[4].Text.Trim().Replace("&nbsp;", "");

        drp_DistrictName.Enabled = false;
        lblHeader.Text = "Department Details (Edit)";
        hdnParameterGroupId.Value = e.Item.Cells[2].Text.Trim().Replace("&nbsp;", "");
        hdnModeType.Value = "2";
    }
    protected void cmdAddNew_Click(object sender, ImageClickEventArgs e)
    {
        objBl.Fill_Seach_DetailOrderBy("View_CityMaster", dtgParameter, drpSearchList.SelectedValue, txtSearchText.Text.ToString().ToUpper().Trim().Replace("'", "''"), ViewState["OrderBy"].ToString().Trim());
        ClearControls();
       
        objBl.Fill_Seach_ListValues("District_Master", drp_DistrictName, "District_ID,District_Name", " ", "-", "District_ID", "-Select-");

        //lblHeader.Text = "City Details (Add)";
        ////hdnModeType.Value = "1";
        //ModalPopupExtender.Show();  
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
        objBl.Fill_Seach_DetailOrderBy("View_CityMaster", dtgParameter, drpSearchList.SelectedValue, txtSearchText.Text.ToString().ToUpper().Trim().Replace("'", "''"), "City_The_Name asc");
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
        objBl.Fill_Seach_DetailOrderBy("View_CityMaster", dtgParameter, drpSearchList.SelectedValue, "", ViewState["OrderBy"].ToString().Trim());
        objBl.Fill_Count_of_Grid(dtgParameter, drpPageCount);
    }
    protected void OkButton_Click(object sender, EventArgs e)
    {
        Boolean Exist = CheckForDuplicasy();
        if (Exist == true)
        {
            lblError.Text = "City " + txt_City_Name.Text + " already Exist";
            return;
        }
        else
        {
            lblError.Text = "";
        }
        String City_Name = txt_City_Name.Text.TrimStart();
        City_Name = City_Name.TrimEnd();


            itemCounter = 0;
            itemFound = false;
            dtgParameter.SelectedIndex = -1;

            if (hdnModeType.Value == "2")
            {
                // ObjBlParameterGroup.UpdateParameterGroup(hdnParameterGroupId.Value, txtParameterId.Text.Trim(), txtParameterName.Text.Trim(), lblStatus);
                objdb.ByProcedure("Fill_City_The_Master", hdnParameterGroupId.Value + "|" + City_Name + "|" + "" + "|" + "" + "|" + "1");
                objBl.Fill_Seach_DetailOrderBy("View_CityMaster", dtgParameter, drpSearchList.SelectedValue, "", ViewState["OrderBy"].ToString().Trim());
                dtgParameter.SelectedIndex = itemCounter;
                if (lblStatus.Text.Trim().Substring(0, 5) != "Error")
                {
                    ModalPopupExtender.Hide();
                }
            }
            else
            {

                // ObjBlParameterGroup.CreateParameterGroup(hdnParameterGroupId.Value, txtParameterId.Text.Trim(), txtParameterName.Text.Trim(), hdnParameterGroupId, lblStatus);
                objdb.ByProcedure("Fill_City_The_Master", "" + "|" + City_Name + "|" + drp_DistrictName.SelectedValue.ToString() + "|" + drp_DistrictName.SelectedItem.Text + "|" + "0");
                objBl.Fill_Seach_DetailOrderBy("View_CityMaster", dtgParameter, drpSearchList.SelectedValue, "", ViewState["OrderBy"].ToString().Trim());
                dtgParameter.SelectedIndex = itemCounter;
                ModalPopupExtender.Hide();
                //if (lblStatus.Text.Trim().Substring(0, 5) != "Error")
                //{
                //    ModalPopupExtender.Hide();
                //}

            }
        
            objBl.Fill_Seach_DetailOrderBy("View_CityMaster", dtgParameter, drpSearchList.SelectedValue, txtSearchText.Text.ToString().ToUpper().Trim().Replace("'", "''"), ViewState["OrderBy"].ToString().Trim());
            objBl.Fill_Count_of_Grid(dtgParameter, drpPageCount);
            EnableLinks();
        
    
    }


    public Boolean CheckForDuplicasy()
    {

        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["BPCS"].ToString());
        SqlDataAdapter da = new SqlDataAdapter();
        SqlCommand cmd = new SqlCommand();
        cmd.CommandText = "CheckRedudencyCity_Master";
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.Add("City_Name", SqlDbType.VarChar);
        String City_Name = txt_City_Name.Text.TrimStart();
        City_Name = City_Name.TrimEnd();
        cmd.Parameters["City_Name"].Value = City_Name;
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
    protected void dtgParameter_ItemCommand(object source, DataGridCommandEventArgs e)
    {
        if (e.CommandName == "Select")
        {
            lblStatus.Text = "Edit Mode";
            DisplayDetails(e);
            ModalPopupExtender.Show();
        }
        else if (e.CommandName == "Delete")
        {
            lblStatus.Text = "Delete Mode";
            // ObjBlParameterGroup.DeleteParameterGroup(e.Item.Cells[2].Text, "", "", lblStatus);
            objdb.ByProcedure("Fill_City_The_Master", e.Item.Cells[2].Text + "|" + "" + "|" + "" + "|" + "" + "|" + "2");
            if (dtgParameter.Items.Count <= 1)
            {
                if (dtgParameter.CurrentPageIndex <= dtgParameter.PageCount && dtgParameter.CurrentPageIndex > 0)
                {
                    dtgParameter.CurrentPageIndex = dtgParameter.CurrentPageIndex - 1;
                }
            }

            objBl.Fill_Seach_DetailOrderBy("View_CityMaster", dtgParameter, drpSearchList.SelectedValue, "", ViewState["OrderBy"].ToString().Trim());
            dtgParameter.SelectedIndex = -1;


        }
        objBl.Fill_Seach_DetailOrderBy("View_CityMaster", dtgParameter, drpSearchList.SelectedValue, txtSearchText.Text.ToString().ToUpper().Trim().Replace("'", "''"), ViewState["OrderBy"].ToString().Trim());
        objBl.Fill_Count_of_Grid(dtgParameter, drpPageCount);
        EnableLinks();
    }
    protected void dtgParameter_ItemDataBound(object sender, DataGridItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.SelectedItem || e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            imgbuttonEdit = (ImageButton)e.Item.Cells[0].FindControl("imgEditButton");

            imgbuttonDelete = (ImageButton)e.Item.Cells[1].FindControl("imgDeleteButton");
            imgbuttonDelete.Attributes["OnClick"] = "JavaScript:return ConfirmDelete('" + e.Item.Cells[3].Text.Replace("'", "\\'").Trim() + "','City_The_ID')";
            imgbuttonEdit.Attributes["OnClick"] = "JavaScript:return ConfirmEdit('" + e.Item.Cells[3].Text.Replace("'", "\\'").Trim() + "','City_The_ID')";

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
                objBl.Fill_Seach_DetailOrderBy("View_CityMaster", dtgParameter, drpSearchList.SelectedValue, txtSearchText.Text.ToString().ToUpper().Trim().Replace("'", "''"), "City_The_Name asc");
            }
            else
            {

                objBl.Fill_Seach_DetailOrderBy("View_CityMaster", dtgParameter, hdnSearchVal.Value.ToString().Trim(), txtSearchText.Text.ToString().ToUpper().Trim().Replace("'", "''"), "City_The_Name asc");
            }
        }
        else
        {
            if (hdnSearchVal.Value.ToString().Trim() == drpSearchList.SelectedItem.Value.ToString().Trim())
            {
                objBl.Fill_Seach_DetailOrderBy("View_CityMaster", dtgParameter, drpSearchList.SelectedValue, "", "City_The_Name asc");
            }
            else
            {
                objBl.Fill_Seach_DetailOrderBy("View_CityMaster", dtgParameter, hdnSearchVal.Value.ToString().Trim(), "", "City_The_Name asc");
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
                objBl.Fill_Seach_DetailOrderBy("View_CityMaster", dtgParameter, drpSearchList.SelectedValue, txtSearchText.Text.ToString().ToUpper().Trim().Replace("'", "''"), ViewState["OrderBy"].ToString().Trim());
            }
            else
            {

                objBl.Fill_Seach_DetailOrderBy("View_CityMaster", dtgParameter, hdnSearchVal.Value.ToString().Trim(), txtSearchText.Text.ToString().ToUpper().Trim().Replace("'", "''"), ViewState["OrderBy"].ToString().Trim());

            }
        }
        else
        {
            if (hdnSearchVal.Value.ToString().Trim() == drpSearchList.SelectedItem.Value.ToString().Trim())
            {
                objBl.Fill_Seach_DetailOrderBy("View_CityMaster", dtgParameter, drpSearchList.SelectedValue, "", ViewState["OrderBy"].ToString().Trim());
            }
            else
            {
                objBl.Fill_Seach_DetailOrderBy("View_CityMaster", dtgParameter, hdnSearchVal.Value.ToString().Trim(), "", ViewState["OrderBy"].ToString().Trim());
            }
        }
    }
    protected void drpPageCount_SelectedIndexChanged(object sender, EventArgs e)
    {
        dtgParameter.CurrentPageIndex = Convert.ToInt32(drpPageCount.SelectedItem.Value);


        if (hdnsearch.Value.ToString().Trim() == txtSearchText.Text.ToString().Trim())
        {
            if (hdnSearchVal.Value.ToString().Trim() == drpSearchList.SelectedItem.Value.ToString().Trim())
            {
                objBl.Fill_Seach_DetailOrderBy("View_CityMaster", dtgParameter, drpSearchList.SelectedValue, txtSearchText.Text.ToString().ToUpper().Trim().Replace("'", "''"), ViewState["OrderBy"].ToString().Trim());
            }
            else
            {

                objBl.Fill_Seach_DetailOrderBy("View_CityMaster", dtgParameter, hdnSearchVal.Value.ToString().Trim(), txtSearchText.Text.ToString().ToUpper().Trim().Replace("'", "''"), ViewState["OrderBy"].ToString().Trim());
            }
        }
        else
        {
            if (hdnSearchVal.Value.ToString().Trim() == drpSearchList.SelectedItem.Value.ToString().Trim())
            {
                objBl.Fill_Seach_DetailOrderBy("View_CityMaster", dtgParameter, drpSearchList.SelectedValue, "", ViewState["OrderBy"].ToString().Trim());
            }
            else
            {
                objBl.Fill_Seach_DetailOrderBy("View_CityMaster", dtgParameter, hdnSearchVal.Value.ToString().Trim(), "", ViewState["OrderBy"].ToString().Trim());
            }
        }
        EnableLinks();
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
                objBl.Fill_Seach_DetailOrderBy("View_CityMaster", dtgParameter, drpSearchList.SelectedValue, txtSearchText.Text.ToString().ToUpper().Trim().Replace("'", "''"), ViewState["OrderBy"].ToString().Trim());
            }
            else
            {

                objBl.Fill_Seach_DetailOrderBy("View_CityMaster", dtgParameter, hdnSearchVal.Value.ToString().Trim(), txtSearchText.Text.ToString().ToUpper().Trim().Replace("'", "''"), ViewState["OrderBy"].ToString().Trim());

            }
        }
        else
        {
            if (hdnSearchVal.Value.ToString().Trim() == drpSearchList.SelectedItem.Value.ToString().Trim())
            {
                objBl.Fill_Seach_DetailOrderBy("View_CityMaster", dtgParameter, drpSearchList.SelectedValue, "", ViewState["OrderBy"].ToString().Trim());
            }
            else
            {
                objBl.Fill_Seach_DetailOrderBy("View_CityMaster", dtgParameter, hdnSearchVal.Value.ToString().Trim(), "", ViewState["OrderBy"].ToString().Trim());
            }
        }

        drpPageCount.SelectedIndex = dtgParameter.CurrentPageIndex;
        EnableLinks();
    }
}
