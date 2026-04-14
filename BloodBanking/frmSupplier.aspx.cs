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
using DBClass;
using MSMGMTSYSTEM;
using System.Data.OracleClient;
using System.Data.SqlClient;
using System.Data;

public partial class frmSupplier : System.Web.UI.Page
{
    ImageButton imgbuttonEdit = new ImageButton();
    ImageButton imgbuttonDelete = new ImageButton();
    int itemCounter;
    Boolean itemFound;
    Database objdb;
    MainClass objBl = new MainClass();
    String Hos_ID = "10";
    String Hos_Name = "Surya Hospital";
    String User_Name = "Chetan";
    protected void Page_Load(object sender, EventArgs e)
    {
        Manager.DbType = "mssql";
        objdb = Manager.CreateDatabase(ConfigurationManager.ConnectionStrings["BPCS"].ToString());
        if (!Page.IsPostBack)
        {
            ViewState["OrderBy"] = "";
            hdnsearch.Value = "";
            //objBl.Fill_Seach_ListValues("PARAMETER_GROUP_MASTER", DropDownList2, "PARAMETER_GROUP_ID,GroupCode", " ", "-", "PARAMETER_GROUP_ID", "-Select-");
            objBl.Fill_Seach_DetailOrderBy("View_SupplierMaster", dtgParameter, "S_Hos_ID", Hos_ID,"Supplier_ID desc");

            hdnSearchVal.Value = drpSearchList.SelectedItem.Value;
            objBl.Fill_Count_of_Grid(dtgParameter, drpPageCount);
            EnableLinks();
        }
        cmdClearSearch.Attributes["OnClick"] = "JavaScript:return ClearSearchText();";
        OkButton.Attributes["OnClick"] = "JavaScript:return SupplierValidationOnOk();";
        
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

    protected void cmdAddNew_Click(object sender, ImageClickEventArgs e)
    {
        ClearTextBoxes();
        lblHeader.Text = "Supplier Details (Add)";
        //hdnModeType.Value = "1";
        ModalPopupExtender.Show(); 
    }
    protected void cmdClearSearch_Click(object sender, ImageClickEventArgs e)
    {
        hdnsearch.Value = txtSearchText.Text.ToString().Trim();
        txtSearchText.Text = "";
        dtgParameter.CurrentPageIndex = 0;
        dtgParameter.SelectedIndex = -1;
        ViewState["OrderBy"] = "";
        GridUtils.ResetColumnHeadersSort(dtgParameter, 0);
        ViewState["OrderBy"] = "";
        objBl.Fill_Seach_DetailOrderBy("View_SupplierMaster", dtgParameter, "S_Hos_ID", Hos_ID, "Supplier_ID desc" );
        objBl.Fill_Count_of_Grid(dtgParameter, drpPageCount);
    }
    protected void cmdSearch_Click(object sender, ImageClickEventArgs e)
    {
        hdnsearch.Value = txtSearchText.Text.ToString().Trim();
        dtgParameter.CurrentPageIndex = 0;
        dtgParameter.SelectedIndex = -1;
        ViewState["OrderBy"] = "";
        GridUtils.ResetColumnHeadersSort(dtgParameter, 0);
        ViewState["OrderBy"] = "";
        hdnSearchVal.Value = drpSearchList.SelectedItem.Value.ToString().Trim();
        objBl.Fill_Seach_DetailOrderBy("View_SupplierMaster", dtgParameter, "S_Hos_ID", Hos_ID, "Supplier_ID desc");
        objBl.Fill_Count_of_Grid(dtgParameter, drpPageCount);
    }
    protected void OkButton_Click(object sender, EventArgs e)
    {
        String Supplier_Name = txt_SupplierName.Text.ToString();
        Supplier_Name = Supplier_Name.TrimStart();
        Supplier_Name = Supplier_Name.TrimEnd();

        if (hdnModeType.Value == "2")
        {
            String ParameterString = hdnParameterGroupId.Value + "|" + Supplier_Name + "|" + txt_SupplierAddress.Text.ToString() + "|" + txt_ContactNo.Text.ToString() + "|" + Hos_ID + "|" + Hos_Name + "|" + txt_EmailID.Text + "|" + System.DBNull.Value + "|" + "" + "|" + "Supplier" + "|" + "" + "|" + "" + "|" + "" + "|" + User_Name + "|" + txt_Remark.Text + "|" + "1";
            objdb.ByProcedure("Fill_Supplier_Master", ParameterString);
            objBl.Fill_Seach_DetailOrderBy("View_SupplierMaster", dtgParameter, "S_Hos_ID", Hos_ID, "Supplier_ID desc");
            dtgParameter.SelectedIndex = 0;
            ModalPopupExtender.Hide();
            ClearTextBoxes();   
        }
        else
        {
            Boolean Exist = CheckForDuplicasy();
            if (Exist == true)
            {
                lblError.Text = "Supplier Name " + txt_SupplierName.Text + " already Exist";
                return;
            }
            else
            {
                lblError.Text = "";
            }
           
            String ParameterString = hdnSuppId.Value + "|" + Supplier_Name + "|" + txt_SupplierAddress.Text.ToString() + "|" + txt_ContactNo.Text.ToString() + "|" +Hos_ID + "|"+Hos_Name  +"|"+txt_EmailID .Text +"|"+System .DBNull .Value +"|" +""+"|"+"Supplier"+"|"+""+"|" +""+"|" +""+"|"+User_Name +"|"+txt_Remark .Text +"|"+"0";
            objdb.ByProcedure("Fill_Supplier_Master", ParameterString);
            objBl.Fill_Seach_DetailOrderBy("View_SupplierMaster", dtgParameter, "S_Hos_ID", Hos_ID, "Supplier_ID desc");
            dtgParameter.SelectedIndex = 0;
            ModalPopupExtender.Hide();
            ClearTextBoxes();
            //if (lblStatus.Text.Trim().Substring(0, 5) != "Error")
            //{
            //    ModalPopupExtender.Hide();
            //}
        }
    }
    public Boolean CheckForDuplicasy()
    {
        int RowCount=0;

        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["BPCS"].ToString());
        SqlDataAdapter da = new SqlDataAdapter();
        SqlCommand cmd = new SqlCommand();
        cmd.CommandText = "CheckRedudencySupplier_Master";
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.Add("Supplier_Name", SqlDbType.VarChar);
        String Supplier_Name = txt_SupplierName.Text.ToString();
        Supplier_Name = Supplier_Name.TrimStart().ToUpper();
        Supplier_Name = Supplier_Name.TrimEnd();
        cmd.Parameters["Supplier_Name"].Value = Supplier_Name;
        cmd.Connection = con;

        da.SelectCommand = cmd;

        DataSet ds = new DataSet();
        da.Fill(ds);

        if (ds.Tables[0].Rows.Count > 0)
        {
            return true ;
        }
        else
        {
            return false;
        }

    
    }
    public void ClearTextBoxes()
    {
        lblStatus.Text = "Add Mode";
        hdnModeType.Value = "1";
        txt_SupplierName.Text = "";
        txt_SupplierAddress.Text = "";
        txt_ContactNo.Text = "";
        txt_EmailID.Text = "";
        txt_Remark.Text = "";
        
    }
    public void DisplayDetails(DataGridCommandEventArgs e)
    {
        txt_SupplierName.Text = e.Item.Cells[3].Text.ToString();
        txt_SupplierAddress.Text = e.Item.Cells[4].Text.ToString();
        txt_ContactNo.Text = e.Item.Cells[5].Text.ToString();
        txt_EmailID.Text = e.Item.Cells[6].Text.ToString();
        txt_Remark.Text = e.Item.Cells[7].Text.ToString();
        hdnModeType.Value = "2";
        hdnParameterGroupId.Value = e.Item.Cells[2].Text.Trim().Replace("&nbsp;", "");
        lblHeader.Text = "Supplier Details (Edit)";
      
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
        if (e.CommandName == "Delete")
        {
            lblStatus.Text = "Delete Mode";
            String SuppId = e.Item.Cells[2].Text.ToString().Trim();
            String SuppName = "";
            String SuppAdd = "";
            String MobNo = "";
            String Mode = "2";
            String ParameterDetails = SuppId + "|" + SuppName + "|" + SuppAdd + "|" + MobNo + "|" + Mode;
            objdb.ByProcedure("Fill_Supplier_Master",  ParameterDetails);
            objBl.Fill_Seach_DetailOrderBy("View_SupplierMaster", dtgParameter, "S_Hos_ID", Hos_ID, "Supplier_ID desc");
            objBl.Fill_Count_of_Grid(dtgParameter, drpPageCount);
            ClearTextBoxes();
        }
    }
   
    protected void dtgParameter_ItemDataBound(object sender, DataGridItemEventArgs e)
    {
     
        if (e.Item.ItemType == ListItemType.SelectedItem || e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            imgbuttonEdit = (ImageButton)e.Item.Cells[0].FindControl("imgEditButton");
            imgbuttonDelete = (ImageButton)e.Item.Cells[1].FindControl("imgDeleteButton");
            imgbuttonDelete.Attributes["OnClick"] = "JavaScript:return ConfirmDelete('" + e.Item.Cells[3].Text.Replace("'", "\\'").Trim() + "','Supplier')";
            imgbuttonEdit.Attributes["OnClick"] = "JavaScript:return ConfirmEdit('" + e.Item.Cells[3].Text.Replace("'", "\\'").Trim() + "','Supplier')";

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
                objBl.Fill_Seach_DetailOrderBy("View_SupplierMaster", dtgParameter, drpSearchList.SelectedValue, txtSearchText.Text.ToString().ToUpper().Trim().Replace("'", "''"), "Blood_Name asc");
            }
            else
            {

                objBl.Fill_Seach_DetailOrderBy("View_SupplierMaster", dtgParameter, hdnSearchVal.Value.ToString().Trim(), txtSearchText.Text.ToString().ToUpper().Trim().Replace("'", "''"), "Blood_Name asc");
            }
        }
        else
        {
            if (hdnSearchVal.Value.ToString().Trim() == drpSearchList.SelectedItem.Value.ToString().Trim())
            {
                objBl.Fill_Seach_DetailOrderBy("View_SupplierMaster", dtgParameter, drpSearchList.SelectedValue, "", "Blood_Name asc");
            }
            else
            {
                objBl.Fill_Seach_DetailOrderBy("View_SupplierMaster", dtgParameter, hdnSearchVal.Value.ToString().Trim(), "", "Blood_Name asc");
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
                objBl.Fill_Seach_DetailOrderBy("View_SupplierMaster", dtgParameter, drpSearchList.SelectedValue, txtSearchText.Text.ToString().ToUpper().Trim().Replace("'", "''"), ViewState["OrderBy"].ToString().Trim());
            }
            else
            {

                objBl.Fill_Seach_DetailOrderBy("View_SupplierMaster", dtgParameter, hdnSearchVal.Value.ToString().Trim(), txtSearchText.Text.ToString().ToUpper().Trim().Replace("'", "''"), ViewState["OrderBy"].ToString().Trim());

            }
        }
        else
        {
            if (hdnSearchVal.Value.ToString().Trim() == drpSearchList.SelectedItem.Value.ToString().Trim())
            {
                objBl.Fill_Seach_DetailOrderBy("View_SupplierMaster", dtgParameter, drpSearchList.SelectedValue, "", ViewState["OrderBy"].ToString().Trim());
            }
            else
            {
                objBl.Fill_Seach_DetailOrderBy("View_SupplierMaster", dtgParameter, hdnSearchVal.Value.ToString().Trim(), "", ViewState["OrderBy"].ToString().Trim());
            }
        }
    }

    protected void drpPageCount_TextChanged(object sender, EventArgs e)
    {
        
    }
    protected void drpPageCount_SelectedIndexChanged(object sender, EventArgs e)
    {
        dtgParameter.CurrentPageIndex = Convert.ToInt32(drpPageCount.SelectedItem.Value);
        if (hdnsearch.Value.ToString().Trim() == txtSearchText.Text.ToString().Trim())
        {
            if (hdnSearchVal.Value.ToString().Trim() == drpSearchList.SelectedItem.Value.ToString().Trim())
            {
                objBl.Fill_Seach_DetailOrderBy("View_SupplierMaster", dtgParameter, drpSearchList.SelectedValue, txtSearchText.Text.ToString().ToUpper().Trim().Replace("'", "''"), "Supplier_Name asc");
            }
            else
            {

                objBl.Fill_Seach_DetailOrderBy("View_SupplierMaster", dtgParameter, hdnSearchVal.Value.ToString().Trim(), txtSearchText.Text.ToString().ToUpper().Trim().Replace("'", "''"), "Supplier_Name asc");
            }
        }
        else
        {
            if (hdnSearchVal.Value.ToString().Trim() == drpSearchList.SelectedItem.Value.ToString().Trim())
            {
                objBl.Fill_Seach_DetailOrderBy("View_SupplierMaster", dtgParameter, drpSearchList.SelectedValue, "", "Supplier_Name asc");
            }
            else
            {
                objBl.Fill_Seach_DetailOrderBy("View_SupplierMaster", dtgParameter, hdnSearchVal.Value.ToString().Trim(), "", "Supplier_Name asc");
            }
        }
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
                objBl.Fill_Seach_DetailOrderBy("View_SupplierMaster", dtgParameter, drpSearchList.SelectedValue, txtSearchText.Text.ToString().ToUpper().Trim().Replace("'", "''"), "Supplier_Name asc");
            }
            else
            {

                objBl.Fill_Seach_DetailOrderBy("View_SupplierMaster", dtgParameter, hdnSearchVal.Value.ToString().Trim(), txtSearchText.Text.ToString().ToUpper().Trim().Replace("'", "''"), "Supplier_Name asc");

            }
        }
        else
        {
            if (hdnSearchVal.Value.ToString().Trim() == drpSearchList.SelectedItem.Value.ToString().Trim())
            {
                objBl.Fill_Seach_DetailOrderBy("View_SupplierMaster", dtgParameter, drpSearchList.SelectedValue, "", "Supplier_Name asc");
            }
            else
            {
                objBl.Fill_Seach_DetailOrderBy("View_SupplierMaster", dtgParameter, hdnSearchVal.Value.ToString().Trim(), "", "Supplier_Name asc");
            }
        }

        drpPageCount.SelectedIndex = dtgParameter.CurrentPageIndex;
        EnableLinks();
    }
}
