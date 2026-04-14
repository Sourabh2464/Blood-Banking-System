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
using System.Data.SqlClient;
using System.Net;
using System.Net.Mail;
using System.Net.Mime;
using System.IO;

public partial class Complaint : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

        if (!IsPostBack)
        {
            lblComplaint.Visible = false;
            btnRegisterComplaint.Attributes["OnClick"] = "JavaScript:return ValidateComplaint();";
        }
    }
    
    protected void btnRegisterComplaint_Click(object sender, EventArgs e)
    {
        MailMessage Mail = new MailMessage();
        Mail.IsBodyHtml = false;

        Mail.DeliveryNotificationOptions = DeliveryNotificationOptions.OnSuccess;

        Mail.Subject = "Complaint From  " + txtName.Text.ToString();

        Mail.Body = txtComplaint.Text.ToString();
        Mail.From = new MailAddress("infolohit@gmail.com");

        Mail.To.Add("r.prasad@lohitsoftech.com");

            SmtpClient smtp = new SmtpClient("smtp.gmail.com");

            NetworkCredential basic = new NetworkCredential("infolohit@gmail.com", "xyzinfo123");

            smtp.Credentials = basic;
            smtp.EnableSsl = true;
            smtp.Send(Mail);
            
            lblComplaint.Visible = true;


    }
}
