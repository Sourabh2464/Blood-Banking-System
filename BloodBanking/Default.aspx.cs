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

public partial class _Default : System.Web.UI.Page
{
    
    
    Boolean itemFound;
    Database objdb;
    //DataSet dssearch;
   
    MainClass objBl = new MainClass();
    public static int ModeType;
    protected void Page_Load(object sender, EventArgs e)
    {
         Manager.DbType = "mssql";
            objdb = Manager.CreateDatabase(ConfigurationManager.ConnectionStrings["BPCS"].ToString());
            if (!Page.IsPostBack)
            {
                ViewState["OrderBy"] = "";
                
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
                    drp_BloodGroupType .DataSource = (objdb.ByText("SELECT Distinct BloodBank_Stock_Master.BGTypeID, BloodBank_Stock_Master.BGTypeName FROM  Hos_Lab_BloodBank_Regitration INNER JOIN   BloodBank_Stock_Master ON Hos_Lab_BloodBank_Regitration.Hos_Lab_BloodBank_ID = BloodBank_Stock_Master.B_Hos_Lab_BloodBank_ID Where   (BloodBank_Stock_Master.Status = 'Pending') ").Tables[0]);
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
    protected void dtgParameter_ItemCommand(object source, DataGridCommandEventArgs e)
    {

    }
    protected void dtgParameter_PageIndexChanged(object source, DataGridPageChangedEventArgs e)
    {

    }
    protected void OnColSortSelected(object source, DataGridSortCommandEventArgs e)
    {

    }
    protected void dtgParameter_ItemDataBound(object sender, DataGridItemEventArgs e)
    {

    }
    protected void drpPageCount_SelectedIndexChanged(object sender, EventArgs e)
    {

    }
    protected void LinkCommand(object sender, CommandEventArgs e)
    {

    }
    protected void drp_District_SelectedIndexChanged(object sender, EventArgs e)
    {
        //try
        //{
        //    //if (drp_District.SelectedItem.Text != "-Select-")
        //    //{
        //        drp_City.DataSource = (objdb.ByText("SELECT  Distinct  Hos_Lab_BloodBank_City_ID, Hos_Lab_BloodBank_City FROM  Hos_Lab_BloodBank_Regitration WHERE   Hos_Lab_BloodBank_District_ID='" + drp_District.SelectedValue.ToString() + "' and  Hos_Lab_BloodBank_District='" + drp_District.SelectedItem.Text + "'").Tables[0]);
        //        drp_City .DataValueField = "Hos_Lab_BloodBank_City_ID";
        //        drp_City.DataTextField = "Hos_Lab_BloodBank_City";
        //        drp_City.DataBind();
        //        drp_City .Items.Insert(0, new ListItem("-Select-", ""));
        //    //}
        //}
        //catch
        //{ }
    }
    protected void drp_City_SelectedIndexChanged(object sender, EventArgs e)
    {
        //try
        //{
        //    //if (drp_District.SelectedItem.Text != "-Select-")
        //    //{
        //    drp_Area.DataSource = (objdb.ByText("SELECT  Distinct   Hos_Lab_BloodBank_Area_ID, Hos_Lab_BloodBank_Area FROM    Hos_Lab_BloodBank_Regitration Where Hos_Lab_BloodBank_City_ID='" + drp_City.SelectedValue.ToString() + "' and Hos_Lab_BloodBank_City_ID='" + drp_City.SelectedValue .ToString () + "' AND  Hos_Lab_BloodBank_District_ID='" + drp_District.SelectedValue.ToString() + "'").Tables[0]);
        //    drp_Area.DataValueField = "Hos_Lab_BloodBank_Area_ID";
        //    drp_Area.DataTextField = "Hos_Lab_BloodBank_Area";
        //    drp_Area.DataBind();
        //    drp_Area.Items.Insert(0, new ListItem("-Select-", ""));
        //    //}
        //}
        //catch
        //{ }
    }
    protected void drp_Area_SelectedIndexChanged(object sender, EventArgs e)
    {
        //try
        //{
        //    //if (drp_District.SelectedItem.Text != "-Select-")
        //    //{
        //    drp_BloodGroup.DataSource = (objdb.ByText("SELECT Distinct  BloodBank_Stock_Master.BloodGroup_Name FROM  Hos_Lab_BloodBank_Regitration INNER JOIN   BloodBank_Stock_Master ON Hos_Lab_BloodBank_Regitration.Hos_Lab_BloodBank_ID = BloodBank_Stock_Master.B_Hos_Lab_BloodBank_ID Where Hos_Lab_BloodBank_Regitration.Hos_Lab_BloodBank_District_ID='" + drp_District.SelectedValue.ToString() + "' and Hos_Lab_BloodBank_Regitration.Hos_Lab_BloodBank_City_ID ='" + drp_City.SelectedValue.ToString() + "'and Hos_Lab_BloodBank_Regitration.Hos_Lab_BloodBank_Area_ID='" + drp_Area.SelectedValue.ToString() + "' and Hos_Lab_BloodBank_Regitration.Hos_Lab_BloodBank_ID='" + drp_Hospital.SelectedValue.ToString() + "' And (BloodBank_Stock_Master.Status = 'Pending') ").Tables[0]);
        //    drp_BloodGroup.DataValueField = "BloodGroup_Name";
        //    drp_BloodGroup.DataTextField = "BloodGroup_Name";
        //    drp_BloodGroup.DataBind();
        //    drp_BloodGroup.Items.Insert(0, new ListItem("-Select-", ""));
        //    //}
        //}
        //catch
        //{ }
        //try
        //{
        //    //if (drp_District.SelectedItem.Text != "-Select-")
        //    //{
        //    drp_Hospital .DataSource = (objdb.ByText("SELECT  Distinct   Hos_Lab_BloodBank_ID, Hos_Lab_BloodBank_Name   FROM    Hos_Lab_BloodBank_Regitration where Hos_Lab_BloodBank_Area_ID='"+drp_Area .SelectedValue .ToString ()+"' and  Hos_Lab_BloodBank_Area='"+ drp_Area .SelectedItem .Text +"' and Hos_Lab_BloodBank_City='" + drp_City.SelectedItem .Text  + "' AND  Hos_Lab_BloodBank_District_ID='" + drp_District.SelectedValue.ToString() + "'").Tables[0]);
        //    drp_Hospital.DataValueField = "Hos_Lab_BloodBank_ID";
        //    drp_Hospital.DataTextField = "Hos_Lab_BloodBank_Name";
        //    drp_Hospital.DataBind();
        //    drp_Hospital.Items.Insert(0, new ListItem("-Select-", ""));
        //    //}
        //}
        //catch
        //{ }
    }
    protected void drp_Hospital_SelectedIndexChanged(object sender, EventArgs e)
    {
        //try
        //{
        //    //if (drp_District.SelectedItem.Text != "-Select-")
        //    //{
        //    drp_BloodGroup.DataSource = (objdb.ByText("SELECT Distinct  BloodBank_Stock_Master.BloodGroup_Name FROM  Hos_Lab_BloodBank_Regitration INNER JOIN   BloodBank_Stock_Master ON Hos_Lab_BloodBank_Regitration.Hos_Lab_BloodBank_ID = BloodBank_Stock_Master.B_Hos_Lab_BloodBank_ID Where Hos_Lab_BloodBank_Regitration.Hos_Lab_BloodBank_District_ID='" + drp_District.SelectedValue.ToString() + "' and Hos_Lab_BloodBank_Regitration.Hos_Lab_BloodBank_City_ID ='" + drp_City.SelectedValue.ToString() + "'and Hos_Lab_BloodBank_Regitration.Hos_Lab_BloodBank_Area_ID='" + drp_Area.SelectedValue.ToString() + "' and Hos_Lab_BloodBank_Regitration.Hos_Lab_BloodBank_ID='" + drp_Hospital.SelectedValue.ToString() + "' And (BloodBank_Stock_Master.Status = 'Pending') ").Tables[0]);
        //    drp_BloodGroup.DataValueField = "BloodGroup_Name";
        //    drp_BloodGroup.DataTextField = "BloodGroup_Name";
        //    drp_BloodGroup.DataBind();
        //    drp_BloodGroup.Items.Insert(0, new ListItem("-Select-", ""));
        //    //}
        //}
        //catch
        //{ }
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
                dtgParameter.DataSource = (objdb.ByText("SELECT * from View_MasterSearch where "+strSelFormula +""  ).Tables[0]);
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
                strSelFormula = "Hos_Lab_BloodBank_City_ID= ('" + drp_City .SelectedValue + "')";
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


        if (drp_Area .SelectedItem.Text != "-Select-")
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
                strSelFormula = "BloodGroup_Name= ('" + drp_BloodGroup.SelectedItem .Text  + "')";
                dtgParameter.DataSource = (objdb.ByText("SELECT * from View_MasterSearch where " + strSelFormula + "").Tables[0]);
                dtgParameter.DataBind();
            }
            else
            {
                strSelFormula = strSelFormula + " and BloodGroup_Name = ('" + drp_BloodGroup.SelectedItem .Text  + "')";
                dtgParameter.DataSource = (objdb.ByText("SELECT * from View_MasterSearch where " + strSelFormula + "").Tables[0]);
                dtgParameter.DataBind();
            }
        }

        if (drp_Hospital .SelectedItem.Text != "-Select-")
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

        if (drp_BloodGroupType .SelectedItem.Text != "-Select-")
        {
            if (strSelFormula == "")
            {
                strSelFormula = "BGTypeName= ('" + drp_BloodGroupType.SelectedItem .Text  + "')";
                dtgParameter.DataSource = (objdb.ByText("SELECT * from View_MasterSearch where " + strSelFormula + "").Tables[0]);
                dtgParameter.DataBind();
            }
            else
            {
                strSelFormula = strSelFormula + " and BGTypeName = ('" + drp_BloodGroupType.SelectedItem .Text  + "')";
                dtgParameter.DataSource = (objdb.ByText("SELECT * from View_MasterSearch where " + strSelFormula + "").Tables[0]);
                dtgParameter.DataBind();
            }
        }



    }
    protected void drp_BloodGroup_SelectedIndexChanged(object sender, EventArgs e)
    {
       
    }
    protected void btnLogin_Click(object sender, ImageClickEventArgs e)
    {
        
        String TypePass = objdb.BySingleValue("SELECT  User_Password FROM  Hos_Lab_BloodBank_User_Master where Hos_Lab_BloodBank_UserID='"+txt_UserName .Text +"'");
        if (TypePass == txt_Pass.Text.ToString())
        {
            String Hos_User_Type_ID = "";
            String Hos_User_Type_Name = "";
            String Hos_User_Role_ID = "";
            String RoleName = "";
            String Hospital_ID = "";
            String Hospital_Name = "";
          DataSet  ds=objdb.ByText("SELECT  Hos_User_Type_ID,   Hos_User_Type_Name, Hos_User_Role_ID, Hos_User_Role_Name, U_Hos_Lab_BloodBank_ID, U_Hos_Lab_BloodBank_Name FROM  Hos_Lab_BloodBank_User_Master where    Hos_Lab_BloodBank_UserID='"+txt_UserName .Text +"'");
           
            int kk=0;
            for (kk = 0; kk < ds.Tables[0].Rows .Count ; kk++)
            {
                Hos_User_Type_ID = ds.Tables[0].Rows[kk][0].ToString();
                Hos_User_Type_Name = ds.Tables[0].Rows[kk][1].ToString();
                Hos_User_Role_ID = ds.Tables[0].Rows[kk][2].ToString();
                RoleName = ds.Tables[0].Rows[kk][3].ToString();
                Hospital_ID = ds.Tables[0].Rows[kk][4].ToString();
                Hospital_Name = ds.Tables[0].Rows[kk][5].ToString();
            
            }
            Session["UserName"] = txt_UserName.Text;
            Session["Hos_User_Type_ID"] = Hos_User_Type_ID;
            Session["Hos_User_Type_Name"] = Hos_User_Type_Name;
            Session["Hos_User_Role_ID"] = Hos_User_Role_ID;
            Session ["RoleName"]=RoleName ;
            Session["Hospital_ID"] = Hospital_ID;
            Session["Hospital_Name"] = Hospital_Name;

                
                Response.Redirect("Default2.aspx");
        }
        else
        {
            lbLogin.Text = "Invaild Login/Password";
            lbLogin.ForeColor = System.Drawing.Color.Red;

        }
    }
    protected void txt_UserName_TextChanged(object sender, EventArgs e)
    {
       lbLogin.Text = "";

    }
    protected void txt_Pass_TextChanged(object sender, EventArgs e)
    {
        lbLogin.Text = "";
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
}
