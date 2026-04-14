<%@ Page Language="C#" MasterPageFile="~/MasterPage_Relocare.master" AutoEventWireup="true" CodeFile="frmArea.aspx.cs" Inherits="frmArea" Title="Area Page" %>

<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<script language="javascript" type="text/javascript" src="Javascript/Common.js"></script>
<script language="javascript" type="text/javascript" src="Javascript/ParameterGroup.js" ></script>
<script language="javascript" type="text/javascript" src="Javascript/AreaMasterValidation.js" ></script>
    <asp:ScriptManager id="ScriptManager1" runat="server">
    </asp:ScriptManager>

         <div style="vertical-align:top; width:100%">    
        <table style="width: 100%; height: 100%" cellpadding="0" cellspacing="0">
        <tr>
        <td colspan="3" style="height:1px">

        </td>
        </tr>
            <tr>

                <td align="left" valign="top" style="width:100%; text-align: left; height: 921px;">
                            <table border="0" cellpadding="0" cellspacing="0" style="width: 100%; height: 100%" class="tdfordetail">
                                <tr>
                                    <td align="left" style="width:757px; color:#000000; background-color:#ccedff; height: 20px; background-image: none;" valign="top">
                                        <span style="font-family: Arial"><span style="font-size: 10pt"><strong style="background-color: #ccedff">&nbsp;<asp:Label ID="Label4" runat="server" CssClass=" labelDeatail" Font-Bold="True"
                                                Height="14px" Text="Area Master" Width="80px"></asp:Label></strong></span></span></td>
                                </tr>
                                <tr>
                                    <td align="left" valign="top" style="height: 19px">
                                        </td>
                                </tr>
                                <tr>
                                    <td align="left" valign="top">
                                        <table border="0" cellpadding="2" cellspacing="0" style="width: 100%; border-left-color: darkgray; border-bottom-color: darkgray; border-top-color: darkgray; border-right-color: darkgray; background-color: #ffffff;">
                                            <tr>
                                                <td align="left" colspan="2" style="height: 24px" valign="top">
                                                    &nbsp;&nbsp;<asp:DropDownList ID="drpSearchList" runat="server" Width="164px" meta:resourcekey="drpSearchListResource1" AutoPostBack="True">
                                                        <asp:ListItem>-Select-</asp:ListItem>
                                                        <asp:ListItem Value="Area_Name">Area Name</asp:ListItem>
                                                <asp:ListItem Value="ACity_The_Name">City Name</asp:ListItem>
                                                    </asp:DropDownList></td>
                                                <td align="left" style="width: 354px; height: 24px" valign="top">
                                                    <asp:TextBox ID="txtSearchText" runat="server" Font-Size="10pt" Width="192px" meta:resourcekey="txtSearchTextResource1"></asp:TextBox></td>
                                                <td align="left" valign="top">
                                                    <%--<asp:Button ID="cmdSearch" runat="server" Text="Search"  meta:resourcekey="cmdSearchResource1" AccessKey="S" OnClick="cmdSearch_Click" />
                                                    &nbsp;&nbsp;<asp:Button ID="cmdClearSearch" runat="server" AccessKey="C" meta:resourcekey="cmdSearchResource"
                                                        OnClick="cmdClearSearch_Click" Text="Clear Search" />
                                                    <asp:Button ID="cmdAddNew" runat="server" Text="Add New" meta:resourcekey="cmdAddNewResource1" AccessKey="A" TabIndex="1" OnClick="cmdAddNew_Click"/>--%>
                                                    <asp:ImageButton ID="cmdSearch" runat="server" AccessKey="S" ImageAlign="AbsMiddle"
                                                        ImageUrl="~/Images/btn-search.gif" OnClick="cmdSearch_Click" ToolTip="Click to search" CausesValidation="False" />&nbsp;<asp:ImageButton
                                                            ID="cmdClearSearch" runat="server" AccessKey="C" ImageAlign="AbsMiddle" ImageUrl="~/Images/btn-clear-search.gif"
                                                            OnClick="cmdClearSearch_Click" ToolTip="Click to clear search" CausesValidation="False" />&nbsp;<asp:ImageButton
                                                                ID="cmdAddNew" runat="server" AccessKey="A" ImageAlign="AbsMiddle" ImageUrl="~/Images/add_new.jpg"
                                                                OnClick="cmdAddNew_Click" ToolTip="Click to add new record" CausesValidation="False" /></td>
                                            </tr>
                                        </table>
                                        </td>
                                </tr>
                                <tr>
                                    <td align="left" valign="top">
                                </tr>
                                <tr>
                                    <td align="left" style="width: 757px; height: 267px;" valign="top" id="TD1" runat="server">
                                            <asp:Panel ID="pnlDetail" runat="server" CssClass="modalPopup" Width="30%" style="display: none" Height="160%">
                                                <asp:Panel CssClass="modalPopupHeader" ID="pnlHead" runat="server" Width="298px">
                                                    <div><span style="font-size: 10pt; font-family: Geneva, Arial, san-serif">&nbsp;<asp:Label id="lblHeader" runat="server" Font-Bold="True" CssClass="labelHead" Text="Parameter Details"></asp:Label></span></div></asp:Panel>
                                            <asp:UpdatePanel ID="UpdatePanel2" runat="server"><ContentTemplate>
<TABLE style="WIDTH: 175px" class="tdfordetail" cellSpacing=0 cellPadding=1 border=0><TBODY><TR><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; WIDTH: 59px" colSpan=1></TD><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray" colSpan=2>&nbsp;<asp:Label id="lblStatus" runat="server" Font-Bold="True" CssClass="labelStatus"></asp:Label></TD></TR><TR><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; WIDTH: 59px; HEIGHT: 25px"></TD><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; WIDTH: 22px; HEIGHT: 25px"><asp:Label id="Label3" runat="server" Width="99px" Text="District Name" CssClass="labelDeatail"></asp:Label></TD><TD style="WIDTH: 50px; HEIGHT: 25px"><asp:DropDownList id="drp_DistrictName" runat="server" Width="175px" CssClass="DrpDownDeatail" AutoPostBack="True" DataTextField="District_Name" DataValueField="District_ID" OnSelectedIndexChanged="drp_DistrictName_SelectedIndexChanged"><asp:ListItem>-Select-</asp:ListItem>
</asp:DropDownList></TD></TR><TR><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; WIDTH: 59px; HEIGHT: 21px" colSpan=1 rowSpan=4></TD><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; HEIGHT: 21px" colSpan=1 rowSpan=4><asp:Label id="Label1" runat="server" Width="99px" Text="City/The  Name" CssClass="labelDeatail"></asp:Label></TD><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; WIDTH: 179px; HEIGHT: 21px" colSpan=2 rowSpan=4><asp:DropDownList id="drp_CityList" runat="server" Width="175px" CssClass="DrpDownDeatail" DataTextField="City_The_Name" DataValueField="City_The_ID" __designer:wfdid="w7"><asp:ListItem>-Select-</asp:ListItem>
</asp:DropDownList></TD></TR><TR></TR><TR></TR><TR></TR><TR><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; WIDTH: 59px; HEIGHT: 21px" colSpan=1 rowSpan=1>&nbsp;</TD><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; HEIGHT: 21px" colSpan=1 rowSpan=1><asp:Label id="Label2" runat="server" Width="99px" Text="Area Name" CssClass="labelDeatail" __designer:wfdid="w5"></asp:Label></TD><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; WIDTH: 179px; HEIGHT: 21px" colSpan=2 rowSpan=1><asp:TextBox id="txt_Area_Name" runat="server" Width="169px" CssClass="TextBoxDeatail" __designer:wfdid="w6" MaxLength="8"></asp:TextBox></TD></TR><TR><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; WIDTH: 59px; HEIGHT: 21px" colSpan=1 rowSpan=1></TD><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; HEIGHT: 21px" colSpan=2 rowSpan=1></TD></TR></TBODY></TABLE>&nbsp;&nbsp;&nbsp; <asp:HiddenField id="hdnModeType" runat="server" __designer:wfdid="w2"></asp:HiddenField><asp:HiddenField id="hdnParameterGroupId" runat="server" __designer:wfdid="w3"></asp:HiddenField><asp:HiddenField id="hdnsearch" runat="server" __designer:wfdid="w4"></asp:HiddenField><asp:HiddenField id="hdnSearchVal" runat="server" __designer:wfdid="w5"></asp:HiddenField> <asp:Label id="lblError" runat="server" Width="287px" Font-Size="Small" Font-Names="Microsoft Sans Serif" ForeColor="Red" __designer:wfdid="w1"></asp:Label> 
</ContentTemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="cmdAddNew" EventName="Click"></asp:AsyncPostBackTrigger>
</Triggers>
</asp:UpdatePanel> 
                                            <table style="width: 42%" border="0" cellpadding="0" cellspacing="0">
                                            <tr >
                                                <td style="width: 297px; height: 40px; text-align: center" >
                                                    <hr style="width: 282px; height: 1px;" />
                                                    &nbsp;<asp:Button ID="OkButton" runat="server" AccessKey="O" CommandName="ClickOK" OnClick="OkButton_Click"
                                                        Text="OK" Width="61px" />
                                                    <asp:Button ID="CancelButton" runat="server" AccessKey="N" Text="Cancel" OnClick="CancelButton_Click" CausesValidation="False" /></td>
                                                </tr>
                                            </table>
                                        <p>
                                            &nbsp;</p>
                                            </asp:Panel>
                                        <ajaxToolkit:ModalPopupExtender ID="ModalPopupExtender" runat="server" BackgroundCssClass="modalBackground"
                                            CancelControlID="CancelButton" DropShadow="true" OnCancelScript="HideModalPopup()"
                                            PopupControlID="pnlDetail" PopupDragHandleControlID="pnlHead" TargetControlID="pnlHead">
                                        </ajaxToolkit:ModalPopupExtender>
                                    </td>
                                </tr>
                                <tr>
                                    <td align="left" style="width:100%; background-color: #ccedff;" valign="top">
                                        <strong>
                                            <asp:Label ID="Label111A" runat="server" CssClass=" labelDeatail" Font-Bold="True"
                                                Height="14px" Text="Area List" Width="62px"></asp:Label></strong></td>
                                </tr>
                                <tr>
                                    <td align="left" style="height: 19px; width:100%;" valign="top">
                                            <asp:UpdatePanel ID="UpdatePanel1" runat="server"><ContentTemplate>
<asp:DataGrid id="dtgParameter" runat="server" CssClass="datagrid" meta:resourcekey="dtgppResource1" OnItemCommand="dtgParameter_ItemCommand" OnItemDataBound="dtgParameter_ItemDataBound" OnPageIndexChanged="dtgParameter_PageIndexChanged" ShowFooter="True" GridLines="None" CellPadding="0" AllowSorting="True" AllowPaging="True" AutoGenerateColumns="False" OnSortCommand="OnColSortSelected">
<FooterStyle CssClass="gridFooter"></FooterStyle>

<EditItemStyle CssClass="EditItemStyle"></EditItemStyle>

<SelectedItemStyle CssClass="SelectedItemStyle"></SelectedItemStyle>

<PagerStyle Mode="NumericPages" Wrap="False" Font-Italic="False" Font-Strikeout="False" Font-Underline="False" Font-Overline="False" Font-Bold="False" Visible="False"></PagerStyle>

<AlternatingItemStyle CssClass="AlternateItemStyle"></AlternatingItemStyle>

<ItemStyle CssClass="ItemStyle"></ItemStyle>

<HeaderStyle ForeColor="White" CssClass="gridHeader"></HeaderStyle>
<Columns>
<asp:TemplateColumn HeaderText="Edit"><ItemTemplate>
<asp:ImageButton accessKey="E" id="imgEditButton" runat="server" meta:resourcekey="imgEditButtonResource1" ImageUrl="~/Images/icon-pencil.gif" CommandName="Select" CausesValidation="False" __designer:wfdid="w8"></asp:ImageButton>&nbsp; 
</ItemTemplate>

<HeaderStyle Width="5%"></HeaderStyle>
</asp:TemplateColumn>
<asp:TemplateColumn HeaderText="Delete"><ItemTemplate>
<asp:ImageButton accessKey="D" id="imgDeleteButton" runat="server" ImageUrl="~/Images/icon-delete.gif" meta:resourcekey="imgDeleteResource1" CommandName="Delete" CausesValidation="False"></asp:ImageButton> 
</ItemTemplate>

<HeaderStyle Width="5%"></HeaderStyle>
</asp:TemplateColumn>
<asp:BoundColumn DataField="Area_ID" HeaderText="Area  ID" SortExpression="Area_ID" Visible="False">
<HeaderStyle Width="10%"></HeaderStyle>
</asp:BoundColumn>
<asp:BoundColumn DataField="Area_Name" HeaderText="Area   Name" SortExpression="Area_Name">
<HeaderStyle Width="10%"></HeaderStyle>
</asp:BoundColumn>
<asp:BoundColumn DataField="ACity_The_ID" HeaderText="City  ID" SortExpression="ACity_The_ID" Visible="False"></asp:BoundColumn>
<asp:BoundColumn DataField="ACity_The_Name" HeaderText="City Name" SortExpression="ACity_The_Name"></asp:BoundColumn>
<asp:BoundColumn DataField="ADistrict_ID" HeaderText="District ID" SortExpression="ADistrict_ID" Visible="False"></asp:BoundColumn>
<asp:BoundColumn DataField="ADistrict_Name" HeaderText="District Name" SortExpression="ADistrict_Name"></asp:BoundColumn>
</Columns>
</asp:DataGrid> <TABLE cellSpacing=0 cellPadding=0 width="100%" border=0><TBODY><TR><TD style="WIDTH: 100%; HEIGHT: 22px; TEXT-ALIGN: right"><STRONG>&nbsp;<SPAN style="FONT-SIZE: 10pt; FONT-FAMILY: Arial">Page :</SPAN> </STRONG><asp:DropDownList id="drpPageCount" runat="server" AutoPostBack="True" ToolTip="Select page number to view sub parameter details" OnSelectedIndexChanged="drpPageCount_SelectedIndexChanged"></asp:DropDownList>&nbsp; <asp:LinkButton id="lnkFirst" runat="server" Width="25px" Font-Size="9pt" Font-Names="Arial" ToolTip="Click to view first page" CommandName="First" OnCommand="LinkCommand">First</asp:LinkButton>&nbsp; <asp:LinkButton id="lnkPr" runat="server" Width="25px" Font-Size="9pt" Font-Names="Arial" ToolTip="Click to view previous page" CommandName="Prev" OnCommand="LinkCommand">Prev</asp:LinkButton>&nbsp; <asp:LinkButton id="lnkNxt" runat="server" Width="25px" Font-Size="9pt" Font-Names="Arial" ToolTip="Click to view next page" CommandName="Next" OnCommand="LinkCommand">Next</asp:LinkButton>&nbsp; <asp:LinkButton id="lnkLast" runat="server" Width="25px" Font-Size="9pt" Font-Names="Arial" ToolTip="Click to view last page" CommandName="Last" OnCommand="LinkCommand">Last</asp:LinkButton>&nbsp;</TD></TR></TBODY></TABLE>
</ContentTemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="cmdSearch" EventName="Click"></asp:AsyncPostBackTrigger>
<asp:AsyncPostBackTrigger ControlID="OkButton" EventName="Click"></asp:AsyncPostBackTrigger>
<asp:AsyncPostBackTrigger ControlID="cmdClearSearch" EventName="Click"></asp:AsyncPostBackTrigger>
</Triggers>
</asp:UpdatePanel>&nbsp;</td>
                                        
                                </tr>
                            </table>
                    &nbsp;</td>
            </tr>
        </table>    
    </div>
</asp:Content>

