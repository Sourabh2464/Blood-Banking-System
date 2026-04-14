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
using System.Data.SqlClient;
using System.Data;
using System.Data.OracleClient;

public partial class frmCustomer : System.Web.UI.Page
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
            objBl.Fill_Seach_DetailOrderBy("View_CustomerMaster", dtgParameter, "Hospital_ID", Hos_ID, "Customer_ID desc");
            hdnSearchVal.Value = drpSearchList.SelectedItem.Value;
            objBl.Fill_Count_of_Grid(dtgParameter, drpPageCount);
            EnableLinks();
        }
        cmdClearSearch.Attributes["OnClick"] = "JavaScript:return ClearSearchText();";
        OkButton.Attributes["OnClick"] = "JavaScript:return CustomerValidationOnOk();";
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
        lblHeader.Text = "Customer Details (Add)";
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
        objBl.Fill_Seach_DetailOrderBy("View_CustomerMaster", dtgParameter, "Hospital_ID", Hos_ID, "Customer_ID desc");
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
        objBl.Fill_Seach_DetailOrderBy("View_CustomerMaster", dtgParameter, "Hospital_ID", Hos_ID, "Customer_ID desc");
        //objBl.Fill_Seach_DetailOrderBy("View_CustomerMaster", dtgParameter, drpSearchList.SelectedValue, txtSearchText.Text.ToString().Trim().Replace("'", "''"), "Customer_Name asc");
        objBl.Fill_Count_of_Grid(dtgParameter, drpPageCount);
    }
    protected void OkButton_Click(object sender, EventArgs e)
    {
           

            if (hdnModeType.Value == "2")
            {
                String ParameterString = hdnParameterGroupId.Value + "|" + txt_CustomerName .Text + "|" + "" + "|" + "" + "|" + txt_CustomerAddress .Text + "|" + txt_ContactNo .Text + "|" + "" + "|" + "" + "|" + "" + "|" + "" + "|" + "" + "|" + "" + "|" + "" + "|" + "" + "|" + "" + "|" + txt_Remark .Text + "|" + "" + "|" + "1";
                objdb.ByProcedure("Fill_Customer_Master", ParameterString);
                objBl.Fill_Seach_DetailOrderBy("View_CustomerMaster", dtgParameter, "Hospital_ID", Hos_ID, "Customer_ID desc");
                dtgParameter.SelectedIndex = 0;
                ModalPopupExtender.Hide();
                ClearTextBoxes();
            }
            else
            {

                Boolean Exist = CheckForDuplicasy();
                if (Exist == true)
                {
                    lblError.Text = "Customer Name " + txt_CustomerName.Text + " already Exist";
                    return;
                }
                else
                {
                    lblError.Text = "";
                }

                String Customer_Name = txt_CustomerName.Text.TrimStart();
                Customer_Name = Customer_Name.TrimEnd();
                String ParameterString = "" + "|" + txt_CustomerName .Text + "|" + Hos_ID  + "|" + Hos_Name  + "|" + txt_CustomerAddress .Text + "|" + txt_ContactNo .Text + "|" + "" + "|" + "" + "|" + "" + "|" + "" + "|" + "" + "|" + "" + "|" + "" + "|" + "" + "|" + "Customer" + "|" + txt_Remark.Text  + "|" + User_Name  + "|" + "0";
                objdb.ByProcedure("Fill_Customer_Master", ParameterString);
                objBl.Fill_Seach_DetailOrderBy("View_CustomerMaster", dtgParameter, "Hospital_ID", Hos_ID, "Customer_ID desc");
                dtgParameter.SelectedIndex = 0;
                objBl.Fill_Count_of_Grid(dtgParameter, drpPageCount);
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

        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["BPCS"].ToString());
        SqlDataAdapter da = new SqlDataAdapter();
        SqlCommand cmd = new SqlCommand();
        cmd.CommandText = "CheckRedudencyCustomer_Master";
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.Add("Customer_Name", SqlDbType.VarChar);
        String Customer_Name = txt_CustomerName.Text.ToUpper().TrimStart();
        Customer_Name = Customer_Name.TrimEnd();
        cmd.Parameters["Customer_Name"].Value = Customer_Name;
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

    public void ClearTextBoxes()
    {
        lblStatus.Text = "Add Mode";
        hdnModeType.Value = "1";
        txt_ContactNo.Text = "";
        txt_CustomerAddress.Text = "";
        txt_CustomerName.Text = "";
        txt_Remark.Text = "";
    }
    protected void CancelButton_Click(object sender, EventArgs e)
    {
        lblError.Text = "";
    }
    protected void drpPageCount_SelectedIndexChanged(object sender, EventArgs e)
    {
        dtgParameter.CurrentPageIndex = Convert.ToInt32(drpPageCount.SelectedItem.Value);
        if (hdnsearch.Value.ToString().Trim() == txtSearchText.Text.ToString().Trim())
        {
            if (hdnSearchVal.Value.ToString().Trim() == drpSearchList.SelectedItem.Value.ToString().Trim())
            {
                objBl.Fill_Seach_DetailOrderBy("View_CustomerMaster", dtgParameter, "Hospital_ID", Hos_ID, "Customer_ID desc");
            }
            else
            {

                objBl.Fill_Seach_DetailOrderBy("View_CustomerMaster", dtgParameter, "Hospital_ID", Hos_ID, "Customer_ID desc");
            }
        }
        else
        {
            if (hdnSearchVal.Value.ToString().Trim() == drpSearchList.SelectedItem.Value.ToString().Trim())
            {
                objBl.Fill_Seach_DetailOrderBy("View_CustomerMaster", dtgParameter, "Hospital_ID", Hos_ID, "Customer_ID desc");
            }
            else
            {
                objBl.Fill_Seach_DetailOrderBy("View_CustomerMaster", dtgParameter, "Hospital_ID", Hos_ID, "Customer_ID desc");
            }
        }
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
            String CustId = e.Item.Cells[2].Text.ToString().Trim();
           
            String Mode = "2";
            String ParameterDetails = CustId + "|" + txt_CustomerName.Text + "|" + Hos_ID + "|" + Hos_Name + "|" + txt_CustomerAddress.Text + "|" + txt_ContactNo.Text + "|" + "" + "|" + "" + "|" + "" + "|" + "" + "|" + "" + "|" + "" + "|" + "" + "|" + "" + "|" + "Customer" + "|" + txt_Remark.Text + "|" + User_Name + "|" + Mode;
            objdb.ByProcedure("Fill_Customer_Master", ParameterDetails);
            objBl.Fill_Seach_DetailOrderBy("View_CustomerMaster", dtgParameter, "Hospital_ID", Hos_ID, "Customer_ID desc");
            objBl.Fill_Count_of_Grid(dtgParameter, drpPageCount);
            ClearTextBoxes();
        }
    }
    public void DisplayDetails(DataGridCommandEventArgs e)
    {
        txt_CustomerName.Text = e.Item.Cells[3].Text.ToString();
        txt_CustomerAddress.Text = e.Item.Cells[4].Text.ToString();
        txt_ContactNo.Text = e.Item.Cells[5].Text.ToString();
        txt_Remark.Text = e.Item.Cells[6].Text.ToString();
        hdnModeType.Value = "2";
        hdnParameterGroupId.Value = e.Item.Cells[2].Text.Trim().Replace("&nbsp;", "");
        lblHeader.Text = "Supplier Details (Edit)";

    }
    protected void dtgParameter_ItemDataBound(object sender, DataGridItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.SelectedItem || e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            imgbuttonEdit = (ImageButton)e.Item.Cells[0].FindControl("imgEditButton");
            imgbuttonDelete = (ImageButton)e.Item.Cells[1].FindControl("imgDeleteButton");
            imgbuttonDelete.Attributes["OnClick"] = "JavaScript:return ConfirmDelete('" + e.Item.Cells[3].Text.Replace("'", "\\'").Trim() + "','Customer')";
            imgbuttonEdit.Attributes["OnClick"] = "JavaScript:return ConfirmEdit('" + e.Item.Cells[3].Text.Replace("'", "\\'").Trim() + "','Customer')";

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
                objBl.Fill_Seach_DetailOrderBy("View_CustomerMaster", dtgParameter, "Hospital_ID", Hos_ID, "Customer_ID desc");
            }
            else
            {

                objBl.Fill_Seach_DetailOrderBy("View_CustomerMaster", dtgParameter, "Hospital_ID", Hos_ID, "Customer_ID desc");
            }
        }
        else
        {
            if (hdnSearchVal.Value.ToString().Trim() == drpSearchList.SelectedItem.Value.ToString().Trim())
            {
                objBl.Fill_Seach_DetailOrderBy("View_CustomerMaster", dtgParameter, "Hospital_ID", Hos_ID, "Customer_ID desc");
            }
            else
            {
                 objBl.Fill_Seach_DetailOrderBy("View_CustomerMaster", dtgParameter, "Hospital_ID", Hos_ID, "Customer_ID desc");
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
                objBl.Fill_Seach_DetailOrderBy("Customer_Master", dtgParameter, "Hospital_ID", Hos_ID , ViewState["OrderBy"].ToString().Trim());
            }
            else
            {

                objBl.Fill_Seach_DetailOrderBy("Customer_Master", dtgParameter, "Hospital_ID", Hos_ID, ViewState["OrderBy"].ToString().Trim());

            }
        }
        else
        {
            if (hdnSearchVal.Value.ToString().Trim() == drpSearchList.SelectedItem.Value.ToString().Trim())
            {
                objBl.Fill_Seach_DetailOrderBy("Customer_Master", dtgParameter, "Hospital_ID", Hos_ID, ViewState["OrderBy"].ToString().Trim());
            }
            else
            {
                objBl.Fill_Seach_DetailOrderBy("Customer_Master", dtgParameter, "Hospital_ID", Hos_ID, ViewState["OrderBy"].ToString().Trim());
            }
        }

        drpPageCount.SelectedIndex = dtgParameter.CurrentPageIndex;
        EnableLinks();
    }

    protected void OnColSortSelected(object source, DataGridSortCommandEventArgs e)
    {
        GridUtils.ResetColumnHeadersSort(dtgParameter, 1);

        ViewState["OrderBy"] = (GridUtils.OnColSortSelection(dtgParameter, e));

        if (hdnsearch.Value.ToString().Trim() == txtSearchText.Text.ToString().Trim())
        {
            if (hdnSearchVal.Value.ToString().Trim() == drpSearchList.SelectedItem.Value.ToString().Trim())
            {
                objBl.Fill_Seach_DetailOrderBy("View_CustomerMaster", dtgParameter, drpSearchList.SelectedValue, txtSearchText.Text.ToString().ToUpper().Trim().Replace("'", "''"), ViewState["OrderBy"].ToString().Trim());
            }
            else
            {

                objBl.Fill_Seach_DetailOrderBy("View_CustomerMaster", dtgParameter, hdnSearchVal.Value.ToString().Trim(), txtSearchText.Text.ToString().ToUpper().Trim().Replace("'", "''"), ViewState["OrderBy"].ToString().Trim());

            }
        }
        else
        {
            if (hdnSearchVal.Value.ToString().Trim() == drpSearchList.SelectedItem.Value.ToString().Trim())
            {
                objBl.Fill_Seach_DetailOrderBy("View_CustomerMaster", dtgParameter, drpSearchList.SelectedValue, "", ViewState["OrderBy"].ToString().Trim());
            }
            else
            {
                objBl.Fill_Seach_DetailOrderBy("View_CustomerMaster", dtgParameter, hdnSearchVal.Value.ToString().Trim(), "", ViewState["OrderBy"].ToString().Trim());
            }
        }
    }
}
