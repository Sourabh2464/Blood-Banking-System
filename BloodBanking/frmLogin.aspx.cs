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

public partial class frmLogin : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }
    protected void btnReset_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/frmLogin.aspx");
    }
    protected void Login1_Authenticate1(object sender, AuthenticateEventArgs e)
    {
        if ((Login1.UserName == "Admin") && (Login1.UserName == "Admin"))
        {
            Session["UserName"] = Login1.UserName;
            Response.Redirect("~/frmParameterGroup.aspx");
        }
        else
        {
            Response.Redirect("~/frmLogin.aspx");
        }
    }

   
    
    protected void btn_Login_Click(object sender, EventArgs e)
    {

    }
}
