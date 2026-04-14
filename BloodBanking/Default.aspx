<%@ Page Language="C#" MasterPageFile="~/Home_MasterPage.master" AutoEventWireup="true" CodeFile="Default.aspx.cs" Inherits="_Default" Title="Untitled Page" %>
<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    &nbsp;
    <asp:ScriptManager id="ScriptManager1" runat="server">
    </asp:ScriptManager>
    
    <asp:Panel ID="Panel2" runat="server" Height="448px" Width="990px">
        
        <table>
            <tr align="center">
                <td style="width: 103px; height: 125px" valign="top">
                    <asp:Panel ID="Panel1" runat="server" Height="115px" Width="210px" Direction="LeftToRight" HorizontalAlign="Left">
                        <table style="height: 88px">
                            <tr>
                                <td style="width: 74px; height: 25px" valign="top" align ="left" >
                                    <asp:Label ID="Label6" runat="server" CssClass="labelDeatail" Font-Bold="False" Font-Names="Garamond"
                                        Font-Size="11pt" ForeColor="Black" Text="Login ID" Width="58px"></asp:Label>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txt_UserName"
                                        ErrorMessage="*" Width="1px" SetFocusOnError="True"></asp:RequiredFieldValidator></td>
                                <td style="width: 123px; height: 25px">
                                    <asp:TextBox ID="txt_UserName" runat="server" CausesValidation="True" OnTextChanged="txt_UserName_TextChanged"
                                        Width="118px"></asp:TextBox>
                                    </td>
                            </tr>
                            <tr>
                                <td style="width: 74px; height: 14px" valign="top" align ="left">
                                    <asp:Label ID="Label7" runat="server" CssClass="labelDeatail" Font-Bold="False" Font-Names="Garamond"
                                        Font-Size="11pt" ForeColor="Black" Text="Password" Width="58px"></asp:Label>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txt_Pass"
                                        ErrorMessage="*" Width="1px" SetFocusOnError="True"></asp:RequiredFieldValidator></td>
                                <td style="width: 123px; height: 14px" valign="top">
                                    <asp:TextBox ID="txt_Pass" runat="server" CausesValidation="True" OnTextChanged="txt_Pass_TextChanged"
                                        TextMode="Password" Width="115px"></asp:TextBox>
                                    </td>
                            </tr>
                            <tr>
                                <td style="width: 74px; height: 16px">
                                </td>
                                <td align="right" style="width: 123px; height: 16px">
                                    <asp:ImageButton ID="btnLogin" runat="server" ImageUrl="~/Images/Button_Login.jpg"
                                        OnClick="btnLogin_Click" /></td>
                            </tr>
                            <tr>
                                <td align="right" colspan="2" style="height: 10px">
                                    <asp:Label ID="lbLogin" runat="server" CssClass="labelDeatail" Font-Bold="False"
                                        Font-Names="Garamond" Font-Size="11pt" ForeColor="Black" Width="186px"></asp:Label></td>
                            </tr>
                        </table>
                    </asp:Panel>
                </td>
                <td style="width: 753px; height: 125px" valign="top">
                    <asp:Panel ID="Panel3" runat="server" Height="115px" HorizontalAlign="Center" Width="730px">
    
    <asp:UpdatePanel id="UpdatePanel1" runat="server"> 
        <contenttemplate>
<TABLE style="HEIGHT: 98px"><TBODY><TR><TD style="WIDTH: 41px" colSpan=1></TD><TD colSpan=6><asp:Label id="Label8" runat="server" Width="121px" Text="Blood Availiability" ForeColor="Red" Font-Size="11pt" Font-Names="Garamond" Font-Bold="True" __designer:wfdid="w17"></asp:Label></TD></TR><TR><TD style="WIDTH: 41px; HEIGHT: 24px"><asp:Label id="Label3" runat="server" Width="69px" Text="District " ForeColor="Black" Font-Size="11pt" Font-Names="Garamond" Font-Bold="False" CssClass="labelDeatail" __designer:wfdid="w18"></asp:Label></TD><TD style="HEIGHT: 24px"><asp:DropDownList id="drp_District" runat="server" Width="142px" __designer:wfdid="w19" AutoPostBack="True" OnSelectedIndexChanged="drp_District_SelectedIndexChanged"></asp:DropDownList></TD><TD style="WIDTH: 48px; HEIGHT: 24px"><asp:Label id="Label1" runat="server" Width="36px" Text="City" ForeColor="Black" Font-Size="11pt" Font-Names="Garamond" Font-Bold="False" CssClass="labelDeatail" __designer:wfdid="w20"></asp:Label></TD><TD style="HEIGHT: 24px"><asp:DropDownList id="drp_City" runat="server" Width="135px" __designer:wfdid="w21" AutoPostBack="True" OnSelectedIndexChanged="drp_City_SelectedIndexChanged"></asp:DropDownList></TD><TD style="WIDTH: 48px; HEIGHT: 24px"><asp:Label id="Label2" runat="server" Width="45px" Text="Area" ForeColor="Black" Font-Size="11pt" Font-Names="Garamond" Font-Bold="False" CssClass="labelDeatail" __designer:wfdid="w22"></asp:Label></TD><TD style="HEIGHT: 24px"><asp:DropDownList id="drp_Area" runat="server" Width="133px" __designer:wfdid="w23" AutoPostBack="True" OnSelectedIndexChanged="drp_Area_SelectedIndexChanged"></asp:DropDownList></TD></TR><TR><TD style="WIDTH: 41px; HEIGHT: 24px"><asp:Label id="Label4" runat="server" Width="88px" Text="Blood Group" ForeColor="Black" Font-Size="11pt" Font-Names="Garamond" Font-Bold="False" CssClass="labelDeatail" __designer:wfdid="w24"></asp:Label></TD><TD style="WIDTH: 151px; HEIGHT: 24px"><asp:DropDownList id="drp_BloodGroup" runat="server" Width="137px" __designer:wfdid="w25" AutoPostBack="True" OnSelectedIndexChanged="drp_BloodGroup_SelectedIndexChanged"></asp:DropDownList></TD><TD style="WIDTH: 48px; HEIGHT: 24px"><asp:Label id="Label9" runat="server" Width="131px" Text="Blood Group Type" ForeColor="Black" Font-Size="11pt" Font-Names="Garamond" Font-Bold="False" CssClass="labelDeatail" __designer:wfdid="w26"></asp:Label></TD><TD style="WIDTH: 134px; HEIGHT: 24px"><asp:DropDownList id="drp_BloodGroupType" runat="server" Width="137px" __designer:wfdid="w27" AutoPostBack="True"></asp:DropDownList></TD><TD style="WIDTH: 48px; HEIGHT: 24px"><asp:Label id="Label5" runat="server" Width="64px" Text="Hospital" ForeColor="Black" Font-Size="11pt" Font-Names="Garamond" Font-Bold="False" CssClass="labelDeatail" __designer:wfdid="w28"></asp:Label></TD><TD style="WIDTH: 62px; HEIGHT: 24px"><asp:DropDownList id="drp_Hospital" runat="server" Width="135px" __designer:wfdid="w29" AutoPostBack="True" OnSelectedIndexChanged="drp_Hospital_SelectedIndexChanged"></asp:DropDownList></TD></TR><TR><TD style="WIDTH: 41px; HEIGHT: 24px"><asp:ImageButton id="btnSearch" onclick="btnSearch_Click" runat="server" CausesValidation="False" ImageUrl="~/Images/btn-search.gif" __designer:wfdid="w30"></asp:ImageButton></TD><TD align=left><asp:ImageButton id="btn_ClearSearch" onclick="btn_ClearSearch_Click" runat="server" CausesValidation="False" ImageUrl="~/Images/btn-clear-search.gif" __designer:wfdid="w31"></asp:ImageButton></TD><TD style="WIDTH: 48px; HEIGHT: 24px"></TD><TD style="WIDTH: 134px; HEIGHT: 24px"></TD><TD style="WIDTH: 48px; HEIGHT: 24px"></TD><TD style="WIDTH: 62px; HEIGHT: 24px"></TD></TR></TBODY></TABLE>&nbsp; 
</contenttemplate>
        <triggers>
<asp:AsyncPostBackTrigger ControlID="drp_District" EventName="SelectedIndexChanged"></asp:AsyncPostBackTrigger>
<asp:AsyncPostBackTrigger ControlID="drp_City" EventName="SelectedIndexChanged"></asp:AsyncPostBackTrigger>
<asp:AsyncPostBackTrigger ControlID="drp_Area" EventName="SelectedIndexChanged"></asp:AsyncPostBackTrigger>
<asp:AsyncPostBackTrigger ControlID="drp_Hospital" EventName="SelectedIndexChanged"></asp:AsyncPostBackTrigger>
<asp:AsyncPostBackTrigger ControlID="btnSearch" EventName="Click"></asp:AsyncPostBackTrigger>
</triggers>
   </asp:UpdatePanel> &nbsp;
                    </asp:Panel>
                        <asp:UpdatePanel id="UpdatePanel2" runat="server">
                            <contenttemplate>
<asp:DataGrid id="dtgParameter" runat="server" Width="227px" BorderColor="White" __designer:wfdid="w1" OnSortCommand="OnColSortSelected" AutoGenerateColumns="False" AllowPaging="True" AllowSorting="True" CellPadding="3" GridLines="None" ShowFooter="True" OnPageIndexChanged="dtgParameter_PageIndexChanged" OnItemDataBound="dtgParameter_ItemDataBound" OnItemCommand="dtgParameter_ItemCommand" meta:resourcekey="dtgppResource1" CellSpacing="1" BackColor="White" BorderWidth="2px" BorderStyle="Ridge">
<FooterStyle BackColor="#C6C3C6" ForeColor="Black" CssClass="gridFooter"></FooterStyle>

<EditItemStyle CssClass="EditItemStyle"></EditItemStyle>

<SelectedItemStyle BackColor="SkyBlue" ForeColor="White" Font-Italic="False" Font-Strikeout="False" Font-Underline="False" Font-Overline="False" Font-Bold="True"></SelectedItemStyle>

<PagerStyle BackColor="#C6C3C6" ForeColor="Black" Wrap="False" HorizontalAlign="Right" Visible="False"></PagerStyle>

<AlternatingItemStyle CssClass="AlternateItemStyle"></AlternatingItemStyle>

<ItemStyle BackColor="#DEDFDE" ForeColor="Black" CssClass="ItemStyle"></ItemStyle>

<HeaderStyle BackColor="#A9DFF7" ForeColor="Black" CssClass="gridHeader" Font-Italic="False" Font-Names="Garamond" Font-Strikeout="False" Font-Underline="False" Font-Overline="False" Font-Bold="False"></HeaderStyle>
<Columns>
<asp:ButtonColumn HeaderText="SMS" SortExpression="SMS" CommandName="Select" Visible="False" Text="SMS"></asp:ButtonColumn>
<asp:BoundColumn DataField="Hos_Lab_BloodBank_ID" HeaderText="Hospital ID" SortExpression="Hos_Lab_BloodBank_ID" Visible="False"></asp:BoundColumn>
<asp:BoundColumn DataField="Hos_Lab_BloodBank_Name" HeaderText="Hos./Lab/Blood Bank Name" SortExpression="Hos_Lab_BloodBank_Name"></asp:BoundColumn>
<asp:BoundColumn DataField="Hos_Lab_BloodBank_ContactNo" HeaderText="Contact No." SortExpression="Hos_Lab_BloodBank_ContactNo"></asp:BoundColumn>
<asp:BoundColumn DataField="Hos_Lab_BloodBank_Address1" HeaderText="Address 1" SortExpression="Hos_Lab_BloodBank_Address1"></asp:BoundColumn>
<asp:BoundColumn DataField="Hos_Lab_BloodBank_Address2" HeaderText="Address 2" SortExpression="Hos_Lab_BloodBank_Address2"></asp:BoundColumn>
<asp:BoundColumn DataField="Hos_Lab_BloodBank_District_ID" HeaderText="District_ID" SortExpression="Hos_Lab_BloodBank_District_ID" Visible="False"></asp:BoundColumn>
<asp:BoundColumn DataField="Hos_Lab_BloodBank_District" HeaderText="District" SortExpression="Hos_Lab_BloodBank_District"></asp:BoundColumn>
<asp:BoundColumn DataField="Hos_Lab_BloodBank_City_ID" HeaderText="City_ID" SortExpression="Hos_Lab_BloodBank_City_ID" Visible="False"></asp:BoundColumn>
<asp:BoundColumn DataField="Hos_Lab_BloodBank_City" HeaderText="City" SortExpression="Hos_Lab_BloodBank_City"></asp:BoundColumn>
<asp:BoundColumn DataField="Hos_Lab_BloodBank_Area_ID" HeaderText="Area_ID" SortExpression="Hos_Lab_BloodBank_Area_ID" Visible="False"></asp:BoundColumn>
<asp:BoundColumn DataField="Hos_Lab_BloodBank_Area" HeaderText="Area" SortExpression="Hos_Lab_BloodBank_Area"></asp:BoundColumn>
<asp:BoundColumn DataField="BGTypeID" HeaderText="BGTypeID" SortExpression="BGTypeID" Visible="False"></asp:BoundColumn>
<asp:BoundColumn DataField="BGTypeName" HeaderText="BGTypeName" SortExpression="BGTypeName"></asp:BoundColumn>
<asp:BoundColumn DataField="BloodGroup_Name" HeaderText="Blood Group Name" SortExpression="BloodGroup_Name"></asp:BoundColumn>
<asp:BoundColumn DataField="QTY" HeaderText="Blood Group Qty" SortExpression="QTY"></asp:BoundColumn>
<asp:BoundColumn DataField="BloodGroup_Unit" HeaderText="Blood Group Unit" SortExpression="BloodGroup_Unit" Visible="False"></asp:BoundColumn>
<asp:BoundColumn DataField="Status" HeaderText="Status" SortExpression="Status" Visible="False"></asp:BoundColumn>
</Columns>
</asp:DataGrid> <TABLE cellSpacing=0 cellPadding=0 width="100%" border=0><TBODY><TR><TD style="WIDTH: 100%; HEIGHT: 22px; TEXT-ALIGN: right"><STRONG>&nbsp;<SPAN style="FONT-SIZE: 10pt; FONT-FAMILY: Arial">Page :</SPAN> </STRONG><asp:DropDownList id="drpPageCount" runat="server" __designer:wfdid="w2" AutoPostBack="True" OnSelectedIndexChanged="drpPageCount_SelectedIndexChanged" ToolTip="Select page number to view sub parameter details"></asp:DropDownList>&nbsp; <asp:LinkButton id="lnkFirst" runat="server" Width="25px" Font-Names="Arial" Font-Size="9pt" __designer:wfdid="w3" ToolTip="Click to view first page" OnCommand="LinkCommand" CommandName="First">First</asp:LinkButton>&nbsp; <asp:LinkButton id="lnkPr" runat="server" Width="25px" Font-Names="Arial" Font-Size="9pt" __designer:wfdid="w4" ToolTip="Click to view previous page" OnCommand="LinkCommand" CommandName="Prev">Prev</asp:LinkButton>&nbsp; <asp:LinkButton id="lnkNxt" runat="server" Width="25px" Font-Names="Arial" Font-Size="9pt" __designer:wfdid="w5" ToolTip="Click to view next page" OnCommand="LinkCommand" CommandName="Next">Next</asp:LinkButton>&nbsp; <asp:LinkButton id="lnkLast" runat="server" Width="25px" Font-Names="Arial" Font-Size="9pt" __designer:wfdid="w6" ToolTip="Click to view last page" OnCommand="LinkCommand" CommandName="Last">Last</asp:LinkButton>&nbsp;</TD></TR></TBODY></TABLE>
</contenttemplate>
                            <triggers>
<asp:AsyncPostBackTrigger ControlID="btnSearch" EventName="Click"></asp:AsyncPostBackTrigger>
</triggers>
                        </asp:UpdatePanel>&nbsp;&nbsp;
                </td>
            </tr>
        </table>
    </asp:Panel>
   
    <cc1:RoundedCornersExtender ID="RoundedCornersExtender1" runat="server" TargetControlID="Panel1" Radius="5" BorderColor="AliceBlue" >
    </cc1:RoundedCornersExtender>
    <cc1:RoundedCornersExtender ID="RoundedCornersExtender3" runat="server" TargetControlID="Panel3"  Radius ="5" BorderColor ="AliceBlue" >
    </cc1:RoundedCornersExtender>
    <cc1:RoundedCornersExtender ID="RoundedCornersExtender2" runat="server" TargetControlID="Panel2" Radius ="5" BorderColor ="AliceBlue">
    </cc1:RoundedCornersExtender>
</asp:Content>

