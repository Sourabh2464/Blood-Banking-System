<%@ Page Language="C#" MasterPageFile="~/Home_MasterPage.master" AutoEventWireup="true" CodeFile="Complaint.aspx.cs" Inherits="Complaint" Title="Untitled Page" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<script language="javascript" type="text/javascript" src="Javascript/ComplaintValidation.js" ></script>

    <asp:ScriptManager ID="SCM1" runat="server">
    </asp:ScriptManager>

    <table style="width: 931px; height: 164px">
        <tr>
            <td colspan="2" style="text-align: center">
                <asp:Panel ID="Panel1" runat="server" Height="300px" Width="600px" BorderColor="Transparent">
                    <table style="font-size: small; font-family: 'Microsoft Sans Serif'; height: 106px">
                        <tr>
                            <td style="width: 100px; text-align: left;">
                                <asp:Label ID="Label1" runat="server" Text="Name"></asp:Label></td>
                            <td style="width: 100px">
                                <asp:TextBox ID="txtName" runat="server" Width="235px"></asp:TextBox></td>
                        </tr>
                        <tr>
                            <td style="width: 100px; text-align: left;">
                                <asp:Label ID="Label2" runat="server" Text="Contact  No"></asp:Label></td>
                            <td style="width: 100px">
                                <asp:TextBox ID="txtContactNo" runat="server" Width="235px"></asp:TextBox></td>
                        </tr>
                        <tr>
                            <td style="width: 100px; text-align: left;">
                                <asp:Label ID="Label3" runat="server" Text="Address"></asp:Label></td>
                            <td style="width: 100px">
                                <asp:TextBox ID="txtAddress" runat="server" Height="42px" TextMode="MultiLine" Width="407px"></asp:TextBox></td>
                        </tr>
                        <tr>
                            <td style="width: 100px; text-align: left;">
                                <asp:Label ID="Label4" runat="server" Text="Email Address"></asp:Label></td>
                            <td style="width: 100px; height: 19px">
                                <asp:TextBox ID="txtEmailAddress" runat="server" Width="235px"></asp:TextBox></td>
                        </tr>
                        <tr>
                            <td style="width: 100px; text-align: left;">
                                <asp:Label ID="Label5" runat="server" Text="Complaint Text"></asp:Label></td>
                            <td style="width: 100px"  align ="left" >
                                <asp:TextBox ID="txtComplaint" runat="server" TextMode="MultiLine" Height="112px" Width="409px"></asp:TextBox></td>
                        </tr>
                        <tr>
                            <td style="width: 100px; text-align: left;">
                            </td>
                            <td style="width: 100px; text-align: center;" align ="left" >
                                <asp:Button ID="btnRegisterComplaint" runat="server" OnClick="btnRegisterComplaint_Click" Text="Submit" /></td>
                        </tr>
                        <tr>
                            <td style="width: 100px; height: 18px; text-align: left">
                            </td>
                            <td style="width: 100px; height: 18px">
                                <asp:Label ID="lblComplaint" runat="server" Text="Your Complaint is successfully registered" Visible="False" Width="409px"></asp:Label></td>
                        </tr>
                    </table>
                </asp:Panel>
                &nbsp;
                <cc1:DropShadowExtender ID="DropShadowExtender1" 
                                         Width="0"
                                        runat="server" 
                                        TargetControlID="Panel1"  
                                        Opacity=".8"  
                                        Radius="20" 
                                        Rounded="true"  
                                        TrackPosition="true" >
                </cc1:DropShadowExtender>
            </td>
        </tr>
        <tr>
        </tr>
    </table>
    
</asp:Content>

