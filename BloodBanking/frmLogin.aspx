<%@ Page Language="C#" AutoEventWireup="true" CodeFile="frmLogin.aspx.cs" Inherits="frmLogin" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.1//EN" "http://www.w3.org/TR/xhtml11/DTD/xhtml11.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">

    <title>Master Page</title>
    
    <link href="Css/Common.css" rel="stylesheet" type="text/css" />
    <link href="Css/Popup.css" rel="stylesheet" type="text/css" />
    <link href="Css/MainMenu.css" rel="stylesheet" type="text/css" />
    <script language="javascript" type="text/javascript" src="JavaScripts/Common.js"></script>
    <script language="javascript" type="text/javascript"  >
        window.history.forward(1);
    </script>     
        
</head>
<body topmargin="1" leftmargin="0" style="background-color: #ffffff"> 
    <form id="form1" runat="server">
        <div style="background-color:#ffffff; ">
            <table cellpadding="0" cellspacing="0" border="0" width="100%" style="background-color: #ffffff; height:100%" >
             <tr>
                 <td style="width:5%;text-align: right; background-color: #ecf2f8; height:525px" rowspan="3" valign="top">
                 </td>
                 <td style="width:90%; text-align: left;" valign="top">
                 <div style="width:100%; height:80px; vertical-align: middle;">
                     <br />
                    <table width="100%" cellpadding="0" cellspacing="0" border="0">
                    <tr>
                    <td style="width:70%; height: 28px;">
                        &nbsp;
                        </td>
                    <td style="width:30%; height: 28px;">
                    </td>
                    </tr>
                    </table>
                      </div> 
                  <table cellpadding="0px"; cellspacing="0px" width="100%" >
                            <tr>
                                <td colspan = "5" style="width:100%;" >
                                    <div style="vertical-align:top; text-align: center;" >
                                        <br />
                                        <br />
                                        &nbsp;<asp:Login ID="Login1" runat="server" BorderColor="#E6E2D8" BorderPadding="4"
                                            BorderStyle="Solid" BorderWidth="1px" Font-Names="Arial" Font-Size="Small" ForeColor="#333333"
                                            Height="22px" OnAuthenticate="Login1_Authenticate1" Width="229px">
                                            <TitleTextStyle BackColor="#5D7B9D" Font-Bold="True" Font-Size="0.9em" ForeColor="White" />
                                            <InstructionTextStyle Font-Italic="True" ForeColor="Black" />
                                            <TextBoxStyle Font-Size="0.8em" />
                                            <LoginButtonStyle BackColor="#FFFBFF" BorderColor="#CCCCCC" BorderStyle="Solid" BorderWidth="1px"
                                                Font-Names="Verdana" Font-Size="0.8em" ForeColor="#284775" />
                                            <LayoutTemplate>
                                                <table id="TABLE1" align="center" border="0" cellpadding="0" cellspacing="0" style="border-right: buttonface 1px solid;
                                                    border-top: buttonface 1px solid; border-left: buttonface 1px solid; width: 280px;
                                                    border-bottom: buttonface 1px solid; height: 142px">
                                                    <tr>
                                                        <td align="center" colspan="2" style="background: #006bb7; height: 1px">
                                                            <span style="color: #ffffff; background-color: buttonshadow"></span><span style="color: white">
                                                                <strong>Log In</strong></span></td>
                                                    </tr>
                                                    <tr>
                                                        <td align="right" style="width: 150px; height: 18px; background-color: #ecf2f8; text-align: left">
                                                            &nbsp;&nbsp;
                                                            <asp:Label ID="UserNameLabel" runat="server" AssociatedControlID="UserName" EnableTheming="True"
                                                                Font-Names="Arial" Font-Size="Small" Height="12px" Width="347px">User Name :</asp:Label></td>
                                                        <td align="left" style="width: 280px; height: 18px; background-color: #ecf2f8">
                                                            <asp:TextBox ID="UserName" runat="server" Font-Names="Arial" Font-Size="Smaller"
                                                                ToolTip="Enter user name" Width="133px"></asp:TextBox><asp:RequiredFieldValidator
                                                                    ID="UserNameRequired" runat="server" ControlToValidate="UserName" ErrorMessage="User Name is required."
                                                                    ToolTip="User Name is required." ValidationGroup="Login1" Width="1px">*</asp:RequiredFieldValidator></td>
                                                    </tr>
                                                    <tr>
                                                        <td align="right" style="width: 150px; height: 24px; background-color: #ecf2f8; text-align: left">
                                                            &nbsp;&nbsp;
                                                            <asp:Label ID="PasswordLabel" runat="server" AssociatedControlID="Password" Font-Names="Arial"
                                                                Font-Size="Small" Width="78px">Password    :</asp:Label></td>
                                                        <td align="left" style="width: 280px; height: 24px; background-color: #ecf2f8">
                                                            <asp:TextBox ID="Password" runat="server" Font-Names="Arial" Font-Size="Smaller"
                                                                TextMode="Password" ToolTip="Enter password" Width="133px"></asp:TextBox><asp:RequiredFieldValidator
                                                                    ID="PasswordRequired" runat="server" ControlToValidate="Password" ErrorMessage="Password is required."
                                                                    ToolTip="Password is required." ValidationGroup="Login1">*</asp:RequiredFieldValidator></td>
                                                    </tr>
                                                    <tr>
                                                        <td colspan="2" style="height: 24px; background-color: #ecf2f8">
                                                            <asp:CheckBox ID="RememberMe" runat="server" Font-Names="Arial" Font-Size="Small"
                                                                ForeColor="Black" Text="Remember me next time." Visible="False" />
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td align="center" colspan="2" style="color: red; height: 17px; background-color: #ecf2f8">
                                                            <asp:Literal ID="FailureText" runat="server" EnableViewState="False"></asp:Literal>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td align="right" colspan="2" style="height: 24px; background-color: #ecf2f8; text-align: right">
                                                            &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;<asp:Button ID="LoginButton"
                                                                runat="server" BorderWidth="1px" CommandName="Login" CssClass="tdHead" Text="Login"
                                                                ToolTip="Click to login" ValidationGroup="Login1" />
                                                            <asp:Button ID="btnReset" runat="server" BorderWidth="1px" CommandName="Reset" CssClass="tdHead"
                                                                OnClick="btnReset_Click" Text="Reset" ToolTip="Click to reset" ValidationGroup="Login1" />
                                                            &nbsp; &nbsp;</td>
                                                    </tr>
                                                </table>
                                                <asp:LinkButton ID="lnkForgotPassword" runat="server" Visible="False">Forgot Password</asp:LinkButton>
                                            </LayoutTemplate>
                                        </asp:Login>
                                        &nbsp;
                                        <br />
                                        <br />
                                      </div>
                                </td>
                            </tr>
                        </table>
                     <span style="font-size: 24pt; color: #3333ff; font-family: Arial"></span>
                 </td>
                 <td style=" background-color: #ecf2f8;  width:5%;" rowspan="3" valign="top">
                </td>
             </tr>
             <tr>
                    <td style="width: 90%; border-top:#a4a4a4 solid 1px;" valign="top">
                    <table width="100%" cellspacing="0" cellpadding="0">
      <tr>
        <td width="320" class="footer-text">Copyright ©Lohit Softech&nbsp; Pvt Ltd. All Rights Reserved</td>
        <td width="420">&nbsp;</td>
        <td width="200" class="footer-text">Terms and Conditions | Privacy Policy </td>
      </tr>
    </table>
                    </td>
                    <td rowspan="1" style="width: 5%;background-color: #ecf2f8">
                    </td>
                </tr>
            </table>
        </div>
    </form>
</body>
</html>
