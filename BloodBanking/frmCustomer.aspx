<%@ Page Language="C#" MasterPageFile="~/MasterPage_Relocare.master" AutoEventWireup="true" CodeFile="frmCustomer.aspx.cs" Inherits="frmCustomer" Title="Customer Page" %>
<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
 <%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<script language="javascript" type="text/javascript" src="Javascript/Common.js"></script>
<script language="javascript" type="text/javascript" src="Javascript/ParameterGroup.js" ></script>
<script language="javascript" type="text/javascript" src="Javascript/CustomerValidation.js" ></script>
    <asp:ScriptManager id="ScriptManager1" runat="server">
    </asp:ScriptManager>

         <div style="vertical-align:top; width:100%">    
        <table style="width: 100%; height: 100%" cellpadding="0" cellspacing="0">
        <tr>
        <td colspan="3" style="height:1px">

        </td>
        </tr>
            <tr>

                <td align="left" valign="top" style="width:100%; text-align: left; height: 962px;">
                            <table border="0" cellpadding="0" cellspacing="0" style="width: 100%; height: 100%" class="tdfordetail">
                                <tr>
                                    <td align="left" style="width:744px; color:#000000; background-color:#ccedff; height: 20px; background-image: none;" valign="top">
                                        <span style="font-family: Arial"><span style="font-size: 10pt"><strong>
                                            <asp:Label ID="Label4" runat="server" CssClass=" labelDeatail" Font-Bold="True" Height="14px"
                                                Text=" Customer   Master" Width="138px"></asp:Label></strong></span></span></td>
                                </tr>
                                <tr>
                                    <td align="left" valign="top" style="height: 19px; width: 744px;">
                                        </td>
                                </tr>
                                <tr>
                                    <td align="left" valign="top" style="width: 744px">
                                        <table border="0" cellpadding="2" cellspacing="0" style="width: 100%; border-left-color: darkgray; border-bottom-color: darkgray; border-top-color: darkgray; border-right-color: darkgray; background-color: #ffffff;">
                                            <tr>
                                                <td align="left" style="width: 248px; height: 24px" valign="top">
                                                    &nbsp;<asp:DropDownList ID="drpSearchList" runat="server" Width="164px" meta:resourcekey="drpSearchListResource1" AutoPostBack="True">
                                                        <asp:ListItem Value="Customer_Name">Customer Name</asp:ListItem>
                                                    </asp:DropDownList></td>
                                                <td align="left" style="width: 354px; height: 24px" valign="top">
                                                    <asp:TextBox ID="txtSearchText" runat="server" Font-Size="10pt" Width="293px" meta:resourcekey="txtSearchTextResource1"></asp:TextBox></td>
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
                                    <td align="left" valign="top" style="width: 744px; height: 19px;">
                                </tr>
                                <tr>
                                    <td align="left" style="width:744px; background-image: none; height: 19px; background-color: #ccedff;" valign="top">
                                        <strong>
                                            <asp:Label ID="Label5" runat="server" CssClass=" labelDeatail" Font-Bold="True" Height="14px"
                                                Text="Customer List" Width="138px"></asp:Label></strong></td>
                                </tr>
                                <tr>
                                    <td align="left" style="height: 19px; width:744px;" valign="top">
                                            <asp:UpdatePanel ID="UpdatePanel1" runat="server"><ContentTemplate>
<asp:DataGrid id="dtgParameter" runat="server" CssClass="datagrid" meta:resourcekey="dtgppResource1" OnSortCommand="OnColSortSelected" AutoGenerateColumns="False" AllowPaging="True" AllowSorting="True" CellPadding="0" GridLines="None" ShowFooter="True" OnPageIndexChanged="dtgParameter_PageIndexChanged" OnItemDataBound="dtgParameter_ItemDataBound" OnItemCommand="dtgParameter_ItemCommand">
<FooterStyle CssClass="gridFooter"></FooterStyle>

<EditItemStyle CssClass="EditItemStyle"></EditItemStyle>

<SelectedItemStyle CssClass="SelectedItemStyle"></SelectedItemStyle>

<PagerStyle Mode="NumericPages" Wrap="False" Font-Italic="False" Font-Strikeout="False" Font-Underline="False" Font-Overline="False" Font-Bold="False" Visible="False"></PagerStyle>

<AlternatingItemStyle CssClass="AlternateItemStyle"></AlternatingItemStyle>

<ItemStyle CssClass="ItemStyle"></ItemStyle>

<HeaderStyle ForeColor="White" CssClass="gridHeader"></HeaderStyle>
<Columns>
<asp:TemplateColumn HeaderText="Edit"><ItemTemplate>
<asp:ImageButton accessKey="E" id="imgEditButton" runat="server" meta:resourcekey="imgEditButtonResource1" ImageUrl="~/Images/icon-pencil.gif" CommandName="Select" CausesValidation="False"></asp:ImageButton>&nbsp; 
</ItemTemplate>

<HeaderStyle Width="5%"></HeaderStyle>
</asp:TemplateColumn>
<asp:TemplateColumn HeaderText="Delete"><ItemTemplate>
<asp:ImageButton accessKey="D" id="imgDeleteButton" runat="server" ImageUrl="~/Images/icon-delete.gif" meta:resourcekey="imgDeleteResource1" CommandName="Delete" CausesValidation="False"></asp:ImageButton> 
</ItemTemplate>

<HeaderStyle Width="5%"></HeaderStyle>
</asp:TemplateColumn>
<asp:BoundColumn DataField="Customer_ID" HeaderText="Customer ID" SortExpression="Customer_ID" Visible="False"></asp:BoundColumn>
<asp:BoundColumn DataField="Customer_Name" HeaderText="CustomerName" SortExpression="Customer_ID"></asp:BoundColumn>
<asp:BoundColumn DataField="Customer_Address" HeaderText="Customer Address" SortExpression="Customer_Address"></asp:BoundColumn>
<asp:BoundColumn DataField="Customer_Mobile" HeaderText="Customer Mobile" SortExpression="Customer_Mobile"></asp:BoundColumn>
<asp:BoundColumn DataField="Remarks" HeaderText="Remarks" SortExpression="Remarks"></asp:BoundColumn>
</Columns>
</asp:DataGrid> <TABLE cellSpacing=0 cellPadding=0 width="100%" border=0><TBODY><TR><TD style="WIDTH: 100%; HEIGHT: 22px; TEXT-ALIGN: right"><STRONG>&nbsp;<SPAN style="FONT-SIZE: 10pt; FONT-FAMILY: Arial">Page :</SPAN> </STRONG><asp:DropDownList id="drpPageCount" runat="server" AutoPostBack="True" ToolTip="Select page number to view sub parameter details" OnSelectedIndexChanged="drpPageCount_SelectedIndexChanged"></asp:DropDownList>&nbsp; <asp:LinkButton id="lnkFirst" runat="server" Width="25px" Font-Size="9pt" Font-Names="Arial" ToolTip="Click to view first page" CommandName="First" OnCommand="LinkCommand">First</asp:LinkButton>&nbsp; <asp:LinkButton id="lnkPr" runat="server" Width="25px" Font-Size="9pt" Font-Names="Arial" ToolTip="Click to view previous page" CommandName="Prev" OnCommand="LinkCommand">Prev</asp:LinkButton>&nbsp; <asp:LinkButton id="lnkNxt" runat="server" Width="25px" Font-Size="9pt" Font-Names="Arial" ToolTip="Click to view next page" CommandName="Next" OnCommand="LinkCommand">Next</asp:LinkButton>&nbsp; <asp:LinkButton id="lnkLast" runat="server" Width="25px" Font-Size="9pt" Font-Names="Arial" ToolTip="Click to view last page" CommandName="Last" OnCommand="LinkCommand">Last</asp:LinkButton>&nbsp;</TD></TR></TBODY></TABLE>
</ContentTemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="cmdSearch" EventName="Click"></asp:AsyncPostBackTrigger>
<asp:AsyncPostBackTrigger ControlID="OkButton" EventName="Click"></asp:AsyncPostBackTrigger>
<asp:AsyncPostBackTrigger ControlID="cmdClearSearch" EventName="Click"></asp:AsyncPostBackTrigger>
</Triggers>
</asp:UpdatePanel>&nbsp;<table border="0" cellpadding="0" cellspacing="0" style="width: 100%; height: 100%" class="tdfordetail">
    <tr>
                                    <td align="left" style="width: 744px; height: 267px;" valign="top" id="TD1" runat="server">
                                        &nbsp;<asp:Panel ID="pnlDetail" runat="server" CssClass="modalPopup" Width="30%" style="display: none" Height="160%">
                                                <asp:Panel CssClass="modalPopupHeader" ID="pnlHead" runat="server" Width="298px">
                                                    <div><span style="font-size: 10pt; font-family: Geneva, Arial, san-serif">&nbsp;<asp:Label id="lblHeader" runat="server" Font-Bold="True" CssClass="labelHead" Text="Parameter Details"></asp:Label></span></div></asp:Panel>
                                            <asp:UpdatePanel ID="UpdatePanel2" runat="server"><ContentTemplate>
<TABLE style="WIDTH: 175px" class="tdfordetail" cellSpacing=0 cellPadding=1 border=0><TBODY><TR><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray" colSpan=1></TD><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray" colSpan=2>&nbsp;<asp:Label id="lblStatus" runat="server" Font-Bold="True" CssClass="labelStatus" __designer:wfdid="w70"></asp:Label></TD></TR><TR><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; WIDTH: 107px; HEIGHT: 32px">&nbsp;</TD><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; WIDTH: 107px; HEIGHT: 32px"><asp:Label id="Label3" runat="server" Width="99px" Text="Customer Name" CssClass="labelDeatail" __designer:wfdid="w71"></asp:Label></TD><TD style="WIDTH: 50px; HEIGHT: 32px"><asp:TextBox id="txt_CustomerName" runat="server" Width="169px" Height="35px" CssClass="TextBoxDeatail" MaxLength="8" TextMode="MultiLine" __designer:wfdid="w72"></asp:TextBox></TD></TR><TR><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; WIDTH: 107px; HEIGHT: 21px" colSpan=1 rowSpan=4></TD><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; WIDTH: 107px; HEIGHT: 21px" colSpan=1 rowSpan=4><asp:Label id="Label1" runat="server" Width="99px" Text="Customer Address" CssClass="labelDeatail" __designer:wfdid="w73"></asp:Label></TD><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; WIDTH: 179px; HEIGHT: 21px" colSpan=2 rowSpan=4><asp:TextBox id="txt_CustomerAddress" runat="server" Width="168px" CssClass="TextBoxDeatail" TextMode="MultiLine" __designer:wfdid="w74"></asp:TextBox></TD></TR><TR></TR><TR></TR><TR></TR><TR><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; WIDTH: 107px; HEIGHT: 21px" colSpan=1 rowSpan=1></TD><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; WIDTH: 107px; HEIGHT: 21px" colSpan=1 rowSpan=1><asp:Label id="Label2" runat="server" Width="99px" Text="Contact No." CssClass="labelDeatail" __designer:wfdid="w75"></asp:Label></TD><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; WIDTH: 179px; HEIGHT: 21px" colSpan=2 rowSpan=1><asp:TextBox id="txt_ContactNo" runat="server" Width="168px" CssClass="TextBoxDeatail" __designer:wfdid="w76" AutoCompleteType="Disabled"></asp:TextBox></TD></TR><TR><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; WIDTH: 107px; HEIGHT: 21px" colSpan=1 rowSpan=1></TD><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; WIDTH: 107px; HEIGHT: 21px" colSpan=1 rowSpan=1><asp:Label id="Label44" runat="server" Width="99px" Text="Remark" CssClass="labelDeatail" __designer:wfdid="w77"></asp:Label></TD><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; WIDTH: 179px; HEIGHT: 21px" colSpan=2 rowSpan=1><asp:TextBox id="txt_Remark" runat="server" Width="168px" CssClass="TextBoxDeatail" TextMode="MultiLine" __designer:wfdid="w78"></asp:TextBox></TD></TR><TR><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; HEIGHT: 21px" colSpan=1 rowSpan=1></TD><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; HEIGHT: 21px" colSpan=2 rowSpan=1></TD></TR></TBODY></TABLE>&nbsp;&nbsp;&nbsp; <asp:HiddenField id="hdnSuppId" runat="server" __designer:wfdid="w79" Value="0"></asp:HiddenField><asp:HiddenField id="hdnModeType" runat="server" __designer:wfdid="w80"></asp:HiddenField><asp:HiddenField id="hdnParameterGroupId" runat="server" __designer:wfdid="w81"></asp:HiddenField><asp:HiddenField id="hdnsearch" runat="server" __designer:wfdid="w82"></asp:HiddenField><asp:HiddenField id="hdnSearchVal" runat="server" __designer:wfdid="w83"></asp:HiddenField> <asp:Label id="lblError" runat="server" Width="287px" Font-Size="Small" Font-Names="Microsoft Sans Serif" ForeColor="Red" __designer:wfdid="w84"></asp:Label> 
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
                                                    <asp:Button ID="CancelButton" runat="server" AccessKey="N" Text="Cancel" OnClick="CancelButton_Click" /></td>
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
</table>
                                    </td>
                                        
                                </tr>
                            </table>
                    &nbsp;</td>
            </tr>
        </table>    
    </div>

</asp:Content>

