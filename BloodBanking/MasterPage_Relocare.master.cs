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

public partial class MasterPage_Relocare : System.Web.UI.MasterPage
{
    String UserName;
    protected void Page_Load(object sender, EventArgs e)
    {
        UserName = Session["UserName"].ToString();
        Label1.Text  = UserName.ToUpper();
    }
    protected void LinkButton1_Click(object sender, EventArgs e)
    {

    }
    protected void lnkLogOut_Click(object sender, EventArgs e)
    {
        Response.Redirect("Default.aspx");
        Session.Abandon();
        Session.Clear();
    }
}
