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
public partial class frmArea : System.Web.UI.Page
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
        objdb = Manager.CreateDatabase(ConfigurationManager.ConnectionStrings["BPCS"].ToString());
        if (!Page.IsPostBack)
        {
            ViewState["OrderBy"] = "";
            hdnsearch.Value = "";
            //objBl.Fill_Seach_ListValues("PARAMETER_GROUP_MASTER", DropDownList2, "PARAMETER_GROUP_ID,GroupCode", " ", "-", "PARAMETER_GROUP_ID", "-Select-");
            objBl.Fill_Seach_DetailOrderBy("View_Area_Master", dtgParameter, drpSearchList.SelectedValue, txtSearchText.Text.ToString().ToUpper().Trim().Replace("'", "''"), ViewState["OrderBy"].ToString().Trim());
            hdnSearchVal.Value = drpSearchList.SelectedItem.Value;
            objBl.Fill_Count_of_Grid(dtgParameter, drpPageCount);
            EnableLinks();
            BindDistrictDDL();
        }
        cmdClearSearch.Attributes["OnClick"] = "JavaScript:return ClearSearchText();";
        OkButton.Attributes["OnClick"] = "JavaScript:return AreaValidationOnOk();";
        cmdSearch.Attributes["OnClick"] = "JavaScript:return AreaValidationOnSearch();";
        
        //BindCityDDL();

    }

    public void BindDistrictDDL()
    {

        objBl.Fill_Seach_ListValues("View_DistrictMaster", drp_DistrictName, "District_ID,District_Name", " ", "-", "District_ID", "-Select-");
    }

   

    public void ClearControls()
    {
        drp_DistrictName.SelectedIndex = -1;
        drp_CityList.SelectedIndex = -1;
        lblStatus.Text = "Add Mode";
        txt_Area_Name .Text = "";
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
        //txt_BloodGroup_Name.Text = e.Item.Cells[3].Text.Trim().Replace("&nbsp;", "");

        //lblHeader.Text = "Department Details (Edit)";
        //hdnParameterGroupId.Value = e.Item.Cells[2].Text.Trim().Replace("&nbsp;", "");
        //hdnModeType.Value = "2";
    }
    protected void cmdAddNew_Click(object sender, ImageClickEventArgs e)
    {
        ClearControls();
        lblHeader.Text = "Area Details (Add)";
        hdnModeType.Value = "1";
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
        objBl.Fill_Seach_DetailOrderBy("View_Area_Master", dtgParameter, drpSearchList.SelectedValue, txtSearchText.Text.ToString().ToUpper().Trim().Replace("'", "''"), "Area_Name asc");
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
        objBl.Fill_Seach_DetailOrderBy("View_Area_Master", dtgParameter, drpSearchList.SelectedValue, "", ViewState["OrderBy"].ToString().Trim());
        objBl.Fill_Count_of_Grid(dtgParameter, drpPageCount);
    }
    protected void OkButton_Click(object sender, EventArgs e)
    {


        String Area_Name = txt_Area_Name.Text.TrimStart();
        Area_Name = Area_Name.TrimEnd();

            itemCounter = 0;
            itemFound = false;
            dtgParameter.SelectedIndex = -1;

            String ParameterValue = "";
            String Area_ID = "0";
            String ACity_The_ID = drp_CityList.SelectedValue.ToString();
            String ACity_The_Name =drp_CityList.SelectedItem.Text.ToString();
            String ADistrict_ID = drp_DistrictName.SelectedValue.ToString();
            String ADistrict_Name = drp_DistrictName.SelectedItem.Text.ToString();
            String Flag = "1";

            if (hdnModeType.Value == "2")
            {
                // ObjBlParameterGroup.UpdateParameterGroup(hdnParameterGroupId.Value, txtParameterId.Text.Trim(), txtParameterName.Text.Trim(), lblStatus);
                //  objdb.ByProcedure("Fill_BloodBankingManagement_DB", hdnParameterGroupId.Value + "|" + txt_BloodGroup_Name.Text + "|" + "1");
                Flag = "1";
                ParameterValue = hdnParameterGroupId.Value.ToString() + "|" + Area_Name + "|" + ACity_The_ID + "|" + ACity_The_Name + "|" + ADistrict_ID + "|" + ADistrict_Name + "|" + Flag;
                objdb.ByProcedure("Fill_Area_Master", ParameterValue);
                objBl.Fill_Seach_DetailOrderBy("View_Area_Master", dtgParameter, drpSearchList.SelectedValue, "", ViewState["OrderBy"].ToString().Trim());
                dtgParameter.SelectedIndex = itemCounter;
                hdnModeType.Value = "1";
                //if (lblStatus.Text.Trim().Substring(0, 5) != "Error")
                //{
                    ModalPopupExtender.Hide();
               // }
            }
            else
            {

                // ObjBlParameterGroup.CreateParameterGroup(hdnParameterGroupId.Value, txtParameterId.Text.Trim(), txtParameterName.Text.Trim(), hdnParameterGroupId, lblStatus);
                //objdb.ByProcedure("Fill_BloodBankingManagement_DB", "" + "|" + txt_BloodGroup_Name.Text + "|" + "0");

                Boolean Exist = CheckForDuplicasy();
                if (Exist == true)
                {
                    lblError.Text = "Customer Name " + txt_Area_Name.Text + " already Exist";
                    return;
                }
                else
                {
                    lblError.Text = "";
                }
                Flag = "0";
                ParameterValue = Area_ID + "|" + Area_Name + "|" + ACity_The_ID + "|" + ACity_The_Name + "|" + ADistrict_ID + "|" + ADistrict_Name + "|" + Flag;
                objdb.ByProcedure("Fill_Area_Master", ParameterValue);
                objBl.Fill_Seach_DetailOrderBy("View_Area_Master", dtgParameter, drpSearchList.SelectedValue, "", ViewState["OrderBy"].ToString().Trim());
                dtgParameter.SelectedIndex = itemCounter;
                ModalPopupExtender.Hide();
                //if (lblStatus.Text.Trim().Substring(0, 5) != "Error")
                //{
                //    ModalPopupExtender.Hide();
                //}

           
            objBl.Fill_Seach_DetailOrderBy("View_Area_Master", dtgParameter, drpSearchList.SelectedValue, txtSearchText.Text.ToString().ToUpper().Trim().Replace("'", "''"), ViewState["OrderBy"].ToString().Trim());
            objBl.Fill_Count_of_Grid(dtgParameter, drpPageCount);
            EnableLinks();
        }
    }

    public Boolean CheckForDuplicasy()
    {

        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["BPCS"].ToString());
        SqlDataAdapter da = new SqlDataAdapter();
        SqlCommand cmd = new SqlCommand();
        cmd.CommandText = "CheckRedudencyArea_Master";
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.Add("Area_Name", SqlDbType.VarChar);
        String Area_Name = txt_Area_Name.Text.TrimStart();
        Area_Name = Area_Name.TrimEnd();
        cmd.Parameters["Area_Name"].Value = Area_Name;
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
            hdnModeType.Value = "2";
            hdnParameterGroupId.Value = e.Item.Cells[2].Text.ToString();
            String DistrictName = e.Item.Cells[7].Text.ToString();
            String CityName = e.Item.Cells[5].Text.ToString();

            ListItem DistrictLI = drp_DistrictName.Items.FindByText(DistrictName);
            int DistrictIndex = drp_DistrictName.Items.IndexOf(DistrictLI);
            drp_DistrictName.SelectedIndex = DistrictIndex;
            drp_DistrictName_SelectedIndexChanged(source, e);

            ListItem CityLI = drp_CityList.Items.FindByText(CityName);
            int CityIndex = drp_CityList.Items.IndexOf(CityLI);
            drp_CityList.SelectedIndex = CityIndex;

            txt_Area_Name.Text = e.Item.Cells[3].Text.ToString();
            ModalPopupExtender.Show();
        }

        if (e.CommandName == "Delete")
        {
            String ParameterValue = "";
            String Area_ID = e.Item.Cells[2].Text.ToString();
            String ACity_The_ID = drp_CityList.SelectedValue.ToString();
            String ACity_The_Name = drp_CityList.SelectedItem.Text.ToString();
            String ADistrict_ID = drp_DistrictName.SelectedValue.ToString();
            String ADistrict_Name = drp_DistrictName.SelectedItem.Text.ToString();
            String Flag = "2";
            String Area_Name = "";
            ParameterValue = Area_ID + "|" + Area_Name + "|" + ACity_The_ID + "|" + ACity_The_Name + "|" + ADistrict_ID + "|" + ADistrict_Name + "|" + Flag;
            objdb.ByProcedure("Fill_Area_Master", ParameterValue);
            objBl.Fill_Seach_DetailOrderBy("View_Area_Master", dtgParameter, drpSearchList.SelectedValue, "", ViewState["OrderBy"].ToString().Trim());
                
        }
    }
    protected void dtgParameter_ItemDataBound(object sender, DataGridItemEventArgs e)
    {

    }
    protected void dtgParameter_PageIndexChanged(object source, DataGridPageChangedEventArgs e)
    {

    }
    protected void OnColSortSelected(object source, DataGridSortCommandEventArgs e)
    {

    }
    protected void drp_DistrictName_SelectedIndexChanged(object sender, EventArgs e)
    {
        String DistrictID = drp_DistrictName.SelectedValue.ToString();
        objBl.Fill_Seach_ListValues("View_CityMaster", drp_CityList, "City_The_ID,City_The_Name", "CDistrict_ID ", DistrictID, "City_The_ID", "-Select-");
    }
   
}
