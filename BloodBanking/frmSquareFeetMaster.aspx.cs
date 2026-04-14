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
using System.Web.Configuration;
using DBClass;
using MSMGMTSYSTEM;
using System.Data.OracleClient;


public partial class frmSquareFeetMaster : System.Web.UI.Page
{
    ImageButton imgbuttonEdit = new ImageButton();
    ImageButton imgbuttonDelete = new ImageButton();
    int itemCounter;
    Boolean itemFound;
    Database objdb;
    MainClass objBl = new MainClass();    
    protected void Page_Load(object sender, EventArgs e)
    {
        Manager.DbType = "mssql";
        objdb = Manager.CreateDatabase(ConfigurationSettings.AppSettings["BPCS"].ToString());
        if (!Page.IsPostBack)
        {
            if (hdnid.Value == "")
            {
                hdnid.Value = "SQ1";
            }
            Autogenrate();
            ViewState["OrderBy"] = "";
            hdnsearch.Value = "";
           // objBl.Fill_Seach_ListValues("PARAMETER_GROUP_MASTER", drpparametergroup, "PARAMETER_GROUP_ID,PRAMETER_GROUP_NAME", " ", "-", "PARAMETER_GROUP_ID", "-Select-");
            objBl.Fill_Seach_DetailOrderBy("VW_SQFIT_MASTER", dtgParameter, drpSearchList.SelectedValue, txtSearchText.Text.ToString().ToUpper().Trim().Replace("'", "''"), ViewState["OrderBy"].ToString().Trim());
            hdnSearchVal.Value = drpSearchList.SelectedItem.Value;
            objBl.Fill_Count_of_Grid(dtgParameter, drpPageCount);
            EnableLinks();
        }
        if (hdnid.Value == "")
        {
            hdnid.Value = "SQ 1";
        }
        Autogenrate();
        cmdClearSearch.Attributes["OnClick"] = "JavaScript:return ClearSearchText();";
        OkButton.Attributes["OnClick"] = "JavaScript:return ValidationSquareFit();";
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
        objBl.Fill_Seach_DetailOrderBy("VW_SQFIT_MASTER", dtgParameter, drpSearchList.SelectedValue, txtSearchText.Text.ToString().ToUpper().Trim().Replace("'", "''"), "SQT_FT_ID asc");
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
        objBl.Fill_Seach_DetailOrderBy("VW_SQFIT_MASTER", dtgParameter, drpSearchList.SelectedValue, "", ViewState["OrderBy"].ToString().Trim());
        objBl.Fill_Count_of_Grid(dtgParameter, drpPageCount);
    }
    protected void cmdAddNew_Click(object sender, ImageClickEventArgs e)
    {
        ClearControls();
    }
    public void ClearControls()
    {
        lblStatus.Text = "Add Mode";
        txt_name.Text = "";
        txt_from.Text = "";
        txt_to.Text = "";       
        lblHeader.Text = "Sqr Fit Details (Add)";
        hdnModeType.Value = "1";
        ModalPopupExtender.Show();
    }
    private void InitializeComponent()
    {
        //change dtgParameter name with your grid name.
        this.dtgParameter.SortCommand += new System.Web.UI.WebControls.DataGridSortCommandEventHandler(this.OnColSortSelected);
        this.Load += new System.EventHandler(this.Page_Load);
    }
    public void HideDataGridCols(DataGridItemEventArgs e)
    {
        if (e.Item.Cells.Count > 2)
        {
            e.Item.Cells[2].Visible = false;

        }
    }
    public void DisplayDetails(DataGridCommandEventArgs e)
    {
        txt_name.Text = e.Item.Cells[3].Text.Trim().Replace("&nbsp;", "");
        txt_from.Text = e.Item.Cells[4].Text.Trim().Replace("&nbsp;", "");
        txt_to.Text = e.Item.Cells[5].Text.Trim().Replace("&nbsp;", "");
        string Status = e.Item.Cells[6].Text.Trim().Replace("&nbsp;", "");
        if (Status == "Y")
        { 
         RdActive.Checked=true;
         RdInactive.Checked = false;
        }
        else
        {
            RdInactive.Checked = true;
            RdActive.Checked = false;
        }
        lblHeader.Text = "Department Details (Edit)";
        hdnParameterGroupId.Value = e.Item.Cells[2].Text.Trim().Replace("&nbsp;", "");
        hdnModeType.Value = "2";
    }
    public void Autogenrate()
    {
        try
        {
            string id = objdb.BySingleValue("select top 1 cast (SR_NO as varchar) from SQT_FT_MASTER order by SR_NO desc");
            int i = int.Parse(id);
            i += 1;
            hdnid.Value = "SQ " + i.ToString();

        }
        catch
        { }
    }
    protected void OkButton_Click(object sender, EventArgs e)
    {
        itemCounter = 0;
        itemFound = false;
        dtgParameter.SelectedIndex = -1;

        if (hdnModeType.Value == "2")
        {
            // ObjBlParameterGroup.UpdateParameterGroup(hdnParameterGroupId.Value, txtParameterId.Text.Trim(), txtParameterName.Text.Trim(), lblStatus);
             string Rdbutton;
             if (RdActive.Checked == true)
             {
                 Rdbutton = "Y";
             }
             else
             {
                 Rdbutton = "N";
             }
             objdb.ByProcedure("Fill_SqFitMaster",hdnParameterGroupId.Value+ "|" + txt_name.Text + "|" + txt_from.Text + "|" + txt_to.Text + "|" + Rdbutton.ToString()+ "|" + "1");
            objBl.Fill_Seach_DetailOrderBy("VW_SQFIT_MASTER", dtgParameter, drpSearchList.SelectedValue, "", ViewState["OrderBy"].ToString().Trim());
            dtgParameter.SelectedIndex = itemCounter;
            if (lblStatus.Text.Trim().Substring(0, 5) != "Error")
            {
                ModalPopupExtender.Hide();
            }
        }
        else
        {
            // ObjBlParameterGroup.CreateParameterGroup(hdnParameterGroupId.Value, txtParameterId.Text.Trim(), txtParameterName.Text.Trim(), hdnParameterGroupId, lblStatus);
            string Rdbutton;
            if (RdActive.Checked == true)
            {
                Rdbutton = "Y";
            }
            else
            {
                Rdbutton = "N";
            }
            objdb.ByProcedure("Fill_SqFitMaster",hdnid.Value+ "|" + txt_name.Text + "|" + txt_from.Text+ "|" + txt_to.Text + "|" + Rdbutton.ToString() + "|" + "0");
            objBl.Fill_Seach_DetailOrderBy("VW_SQFIT_MASTER", dtgParameter, drpSearchList.SelectedValue, "", ViewState["OrderBy"].ToString().Trim());
            dtgParameter.SelectedIndex = itemCounter;
            if (lblStatus.Text.Trim().Substring(0, 5) != "Error")
            {
                ModalPopupExtender.Hide();
            }

        }
        objBl.Fill_Seach_DetailOrderBy("VW_SQFIT_MASTER", dtgParameter, drpSearchList.SelectedValue, txtSearchText.Text.ToString().ToUpper().Trim().Replace("'", "''"), ViewState["OrderBy"].ToString().Trim());
        objBl.Fill_Count_of_Grid(dtgParameter, drpPageCount);
        EnableLinks();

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
            objdb.ByProcedure("Fill_SqFitMaster",e.Item.Cells[2].Text+"|"+ txt_name.Text+"|"+txt_from + "|" + txt_to.Text + "|" + "" + "|" + "2");
            if (dtgParameter.Items.Count <= 1)
            {
                if (dtgParameter.CurrentPageIndex <= dtgParameter.PageCount && dtgParameter.CurrentPageIndex > 0)
                {
                    dtgParameter.CurrentPageIndex = dtgParameter.CurrentPageIndex - 1;
                }
            }

            objBl.Fill_Seach_DetailOrderBy("VW_SQFIT_MASTER", dtgParameter, drpSearchList.SelectedValue, "", ViewState["OrderBy"].ToString().Trim());
            dtgParameter.SelectedIndex = -1;


        }
        objBl.Fill_Seach_DetailOrderBy("VW_SQFIT_MASTER", dtgParameter, drpSearchList.SelectedValue, txtSearchText.Text.ToString().ToUpper().Trim().Replace("'", "''"), ViewState["OrderBy"].ToString().Trim());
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
                objBl.Fill_Seach_DetailOrderBy("VW_SQFIT_MASTER", dtgParameter, drpSearchList.SelectedValue, txtSearchText.Text.ToString().ToUpper().Trim().Replace("'", "''"), "PARAMETER_CHILD_ID asc");
            }
            else
            {

                objBl.Fill_Seach_DetailOrderBy("VW_SQFIT_MASTER", dtgParameter, hdnSearchVal.Value.ToString().Trim(), txtSearchText.Text.ToString().ToUpper().Trim().Replace("'", "''"), "PARAMETER_CHILD_ID asc");
            }
        }
        else
        {
            if (hdnSearchVal.Value.ToString().Trim() == drpSearchList.SelectedItem.Value.ToString().Trim())
            {
                objBl.Fill_Seach_DetailOrderBy("VW_SQFIT_MASTER", dtgParameter, drpSearchList.SelectedValue, "", "PARAMETER_CHILD_ID asc");
            }
            else
            {
                objBl.Fill_Seach_DetailOrderBy("VW_SQFIT_MASTER", dtgParameter, hdnSearchVal.Value.ToString().Trim(), "", "PARAMETER_CHILD_ID asc");
            }
        }

    }
    public  void OnColSortSelected(object source, DataGridSortCommandEventArgs e)
    {
        GridUtils.ResetColumnHeadersSort(dtgParameter, 1);

        ViewState["OrderBy"] = (GridUtils.OnColSortSelection(dtgParameter, e));

        if (hdnsearch.Value.ToString().Trim() == txtSearchText.Text.ToString().Trim())
        {
            if (hdnSearchVal.Value.ToString().Trim() == drpSearchList.SelectedItem.Value.ToString().Trim())
            {
                objBl.Fill_Seach_DetailOrderBy("VW_SQFIT_MASTER", dtgParameter, drpSearchList.SelectedValue, txtSearchText.Text.ToString().ToUpper().Trim().Replace("'", "''"), ViewState["OrderBy"].ToString().Trim());
            }
            else
            {

                objBl.Fill_Seach_DetailOrderBy("VW_SQFIT_MASTER", dtgParameter, hdnSearchVal.Value.ToString().Trim(), txtSearchText.Text.ToString().ToUpper().Trim().Replace("'", "''"), ViewState["OrderBy"].ToString().Trim());

            }
        }
        else
        {
            if (hdnSearchVal.Value.ToString().Trim() == drpSearchList.SelectedItem.Value.ToString().Trim())
            {
                objBl.Fill_Seach_DetailOrderBy("VW_SQFIT_MASTER", dtgParameter, drpSearchList.SelectedValue, "", ViewState["OrderBy"].ToString().Trim());
            }
            else
            {
                objBl.Fill_Seach_DetailOrderBy("VW_SQFIT_MASTER", dtgParameter, hdnSearchVal.Value.ToString().Trim(), "", ViewState["OrderBy"].ToString().Trim());
            }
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
    
    protected void dtgParameter_ItemDataBound(object sender, DataGridItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.SelectedItem || e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            imgbuttonEdit = (ImageButton)e.Item.Cells[0].FindControl("imgEditButton");
            imgbuttonDelete = (ImageButton)e.Item.Cells[1].FindControl("imgDeleteButton");
            imgbuttonDelete.Attributes["OnClick"] = "JavaScript:return ConfirmDelete('" + e.Item.Cells[3].Text.Replace("'", "\\'").Trim() + "','Sqr Fit')";
            imgbuttonEdit.Attributes["OnClick"] = "JavaScript:return ConfirmEdit('" + e.Item.Cells[3].Text.Replace("'", "\\'").Trim() + "','Sqr Fit')";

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
    protected void drpPageCount_SelectedIndexChanged(object sender, EventArgs e)
    {
        dtgParameter.CurrentPageIndex = Convert.ToInt32(drpPageCount.SelectedItem.Value);


        if (hdnsearch.Value.ToString().Trim() == txtSearchText.Text.ToString().Trim())
        {
            if (hdnSearchVal.Value.ToString().Trim() == drpSearchList.SelectedItem.Value.ToString().Trim())
            {
                objBl.Fill_Seach_DetailOrderBy("VW_SQFIT_MASTER", dtgParameter, drpSearchList.SelectedValue, txtSearchText.Text.ToString().ToUpper().Trim().Replace("'", "''"), ViewState["OrderBy"].ToString().Trim());
            }
            else
            {

                objBl.Fill_Seach_DetailOrderBy("VW_SQFIT_MASTER", dtgParameter, hdnSearchVal.Value.ToString().Trim(), txtSearchText.Text.ToString().ToUpper().Trim().Replace("'", "''"), ViewState["OrderBy"].ToString().Trim());
            }
        }
        else
        {
            if (hdnSearchVal.Value.ToString().Trim() == drpSearchList.SelectedItem.Value.ToString().Trim())
            {
                objBl.Fill_Seach_DetailOrderBy("VW_SQFIT_MASTER", dtgParameter, drpSearchList.SelectedValue, "", ViewState["OrderBy"].ToString().Trim());
            }
            else
            {
                objBl.Fill_Seach_DetailOrderBy("VW_SQFIT_MASTER", dtgParameter, hdnSearchVal.Value.ToString().Trim(), "", ViewState["OrderBy"].ToString().Trim());
            }
        }
        EnableLinks();
    }
    protected void LinkCommand(object sender, System.Web.UI.WebControls.CommandEventArgs e)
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
                objBl.Fill_Seach_DetailOrderBy("VW_SQFIT_MASTER", dtgParameter, drpSearchList.SelectedValue, txtSearchText.Text.ToString().ToUpper().Trim().Replace("'", "''"), ViewState["OrderBy"].ToString().Trim());
            }
            else
            {

                objBl.Fill_Seach_DetailOrderBy("VW_SQFIT_MASTER", dtgParameter, hdnSearchVal.Value.ToString().Trim(), txtSearchText.Text.ToString().ToUpper().Trim().Replace("'", "''"), ViewState["OrderBy"].ToString().Trim());

            }
        }
        else
        {
            if (hdnSearchVal.Value.ToString().Trim() == drpSearchList.SelectedItem.Value.ToString().Trim())
            {
                objBl.Fill_Seach_DetailOrderBy("VW_SQFIT_MASTER", dtgParameter, drpSearchList.SelectedValue, "", ViewState["OrderBy"].ToString().Trim());
            }
            else
            {
                objBl.Fill_Seach_DetailOrderBy("VW_SQFIT_MASTER", dtgParameter, hdnSearchVal.Value.ToString().Trim(), "", ViewState["OrderBy"].ToString().Trim());
            }
        }

        drpPageCount.SelectedIndex = dtgParameter.CurrentPageIndex;
        EnableLinks();
    }   
    
}
