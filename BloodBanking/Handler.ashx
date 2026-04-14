<%@ WebHandler Language="C#" Class="Handler" %>
using System;
using System.Web;
using System.Configuration;
using System.Data.SqlClient;
public class Handler : IHttpHandler
{    
    public void ProcessRequest (HttpContext context)
    {

        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["BPCS"].ToString());
       // con.ConnectionString = ConfiguratinManager.ConnectionStrings["ConnectionString"].ConnectionString;

        // Create SQL Command 
        Byte[] DOCC;
        SqlCommand cmd = new SqlCommand();
        cmd.CommandText = "SELECT AGENT_PIC FROM AGENT_MASTER where AGENT_ID =@ID";
        cmd.CommandType = System.Data.CommandType.Text;
        cmd.Connection = con;

        SqlParameter ImageID = new SqlParameter("@ID", System.Data.SqlDbType.VarChar);
        ImageID.Value = context.Request.QueryString["AGENT_ID"];
        cmd.Parameters.Add(ImageID);
        con.Open();
        int intImg = Convert.ToInt32(context.Request.QueryString["AGENT_PIC"]);
        SqlDataReader dReader = cmd.ExecuteReader();
        dReader.Read();       
        context.Response.BinaryWrite((byte[])dReader["AGENT_PIC"]);  
        //rafik
        DOCC =(byte[])dReader["AGENT_PIC"];
        context.Response.BinaryWrite(DOCC);
        System.IO.MemoryStream mstream = new System.IO.MemoryStream(DOCC, 0, DOCC.Length);
        System.Drawing.Image dbImage = System.Drawing.Image.FromStream(new System.IO.MemoryStream(DOCC));
        System.Drawing.Image thumbnailImage = dbImage.GetThumbnailImage(50,50, null, new System.IntPtr());
        thumbnailImage.Save(mstream, dbImage.RawFormat);
        Byte[] thumbnailByteArray = new Byte[mstream.Length];
        mstream.Position = 0;
        mstream.Read(thumbnailByteArray, 0, Convert.ToInt32(mstream.Length));
        context.Response.Clear();
        context.Response.ContentType = "image/jpg";
        context.Response.BinaryWrite(thumbnailByteArray);     
        //
        dReader.Close();
        con.Close(); 
    
    }
 
    public bool IsReusable {
        get {
            return false;
        }
    }

}