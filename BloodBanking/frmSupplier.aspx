<%@ Page Language="C#" MasterPageFile="~/MasterPage_Relocare.master" AutoEventWireup="true" CodeFile="frmSupplier.aspx.cs" Inherits="frmSupplier" Title="Supplier Page" %>
<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
 <%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

<script language="javascript" type="text/javascript" src="Javascript/Common.js"></script>
<script language="javascript" type="text/javascript" src="Javascript/ParameterGroup.js" ></script>
<script language="javascript" type="text/javascript" src="Javascript/SupplierValidation.js" ></script>
    <asp:ScriptManager id="ScriptManager1" runat="server">
    </asp:ScriptManager>

         <div style="vertical-align:top; width:100%">    
        <table style="width: 100%; height: 100%" cellpadding="0" cellspacing="0">
        <tr>
        <td colspan="3" style="height:1px">

        </td>
        </tr>
            <tr>

                <td align="left" valign="top" style="width:100%; text-align: left;">
                            <table border="0" cellpadding="0" cellspacing="0" style="width: 100%; height: 100%" class="tdfordetail">
                                <tr>
                                    <td align="left" style="width:755px; color:#000000; background-color:#ccedff; height: 20px; background-image: none;" valign="top">
                                        <span style="font-family: Arial"><span style="font-size: 10pt"><strong>
                                            <asp:Label ID="Label44" runat="server" CssClass=" labelDeatail" Font-Bold="True" Height="14px"
                                                Text=" Supplier   Master" Width="138px"></asp:Label></strong></span></span></td>
                                </tr>
                                <tr>
                                    <td align="left" valign="top" style="height: 19px; width: 755px;">
                                        </td>
                                </tr>
                                <tr>
                                    <td align="left" valign="top" style="width: 755px">
                                        <table border="0" cellpadding="2" cellspacing="0" style="width: 100%; border-left-color: darkgray; border-bottom-color: darkgray; border-top-color: darkgray; border-right-color: darkgray; background-color: #ffffff;">
                                            <tr>
                                                <td align="left" style="width: 248px; height: 24px" valign="top">
                                                    &nbsp;<asp:DropDownList ID="drpSearchList" runat="server" Width="164px" meta:resourcekey="drpSearchListResource1" AutoPostBack="True">
                                                        <asp:ListItem Value="Supplier_Name">Supplier Name</asp:ListItem>
                                                    </asp:DropDownList></td>
                                                <td align="left" style="width: 354px; height: 24px" valign="top">
                                                    <asp:TextBox ID="txtSearchText" runat="server" Font-Size="10pt" Width="293px" meta:resourcekey="txtSearchTextResource1"></asp:TextBox></td>
                                                <td align="left" valign="top">
                                                    <%--<asp:Button ID="cmdSearch" runat="server" Text="Search"  meta:resourcekey="cmdSearchResource1" AccessKey="S" OnClick="cmdSearch_Click" />
                                                    &nbsp;&nbsp;<asp:Button ID="cmdClearSearch" runat="server" AccessKey="C" meta:resourcekey="cmdSearchResource"
                                                        OnClick="cmdClearSearch_Click" Text="Clear Search" />
                                                    <asp:Button ID="cmdAddNew" runat="server" Text="Add New" meta:resourcekey="cmdAddNewResource1" AccessKey="A" TabIndex="1" OnClick="cmdAddNew_Click"/>--%>
                                                    <asp:ImageButton ID="cmdSearch" runat="server" AccessKey="S" ImageAlign="AbsMiddle"
                                                        ImageUrl="~/Images/btn-search.gif" OnClick="cmdSearch_Click" ToolTip="Click to search" />&nbsp;<asp:ImageButton
                                                            ID="cmdClearSearch" runat="server" AccessKey="C" ImageAlign="AbsMiddle" ImageUrl="~/Images/btn-clear-search.gif"
                                                            OnClick="cmdClearSearch_Click" ToolTip="Click to clear search" />&nbsp;<asp:ImageButton
                                                                ID="cmdAddNew" runat="server" AccessKey="A" ImageAlign="AbsMiddle" ImageUrl="~/Images/add_new.jpg"
                                                                OnClick="cmdAddNew_Click" ToolTip="Click to add new record" /></td>
                                            </tr>
                                        </table>
                                        </td>
                                </tr>
                                <tr>
                                    <td align="left" valign="top" style="width: 755px">
                                </tr>
                                <tr>
                                    <td align="left" style="width: 755px; height: 267px;" valign="top" id="TD1" runat="server">
                                            <asp:Panel ID="pnlDetail" runat="server" CssClass="modalPopup" Width="30%" style="display: none" Height="160%">
                                                <asp:Panel CssClass="modalPopupHeader" ID="pnlHead" runat="server" Width="298px">
                                                    <div><span style="font-size: 10pt; font-family: Geneva, Arial, san-serif">&nbsp;<asp:Label id="lblHeader" runat="server" Font-Bold="True" CssClass="labelHead" Text="Parameter Details"></asp:Label></span></div></asp:Panel>
                                            <asp:UpdatePanel ID="UpdatePanel2" runat="server"><ContentTemplate>
<TABLE style="WIDTH: 175px" class="tdfordetail" cellSpacing=0 cellPadding=1 border=0><TBODY><TR><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray" colSpan=2>&nbsp;<asp:Label id="lblStatus" runat="server" Font-Bold="True" CssClass="labelStatus"></asp:Label></TD></TR><TR><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; WIDTH: 107px; HEIGHT: 32px"><asp:Label id="Label3" runat="server" Width="99px" Text="Supplier Name" CssClass="labelDeatail"></asp:Label></TD><TD style="WIDTH: 50px; HEIGHT: 32px"><asp:TextBox id="txt_SupplierName" runat="server" Width="169px" Height="35px" CssClass="TextBoxDeatail" TextMode="MultiLine" MaxLength="8"></asp:TextBox></TD></TR><TR><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; WIDTH: 107px; HEIGHT: 21px" colSpan=1 rowSpan=4><asp:Label id="Label1" runat="server" Width="99px" Text="Supplier Address" CssClass="labelDeatail"></asp:Label></TD><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; HEIGHT: 21px" colSpan=2 rowSpan=4><asp:TextBox id="txt_SupplierAddress" runat="server" Width="168px" CssClass="TextBoxDeatail" TextMode="MultiLine"></asp:TextBox></TD></TR><TR></TR><TR></TR><TR></TR><TR><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; WIDTH: 107px; HEIGHT: 21px" colSpan=1 rowSpan=1><asp:Label id="Label2" runat="server" Width="99px" Text="Contact No." CssClass="labelDeatail"></asp:Label></TD><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; HEIGHT: 21px" colSpan=2 rowSpan=1><asp:TextBox id="txt_ContactNo" runat="server" Width="168px" CssClass="TextBoxDeatail"></asp:TextBox></TD></TR><TR><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; WIDTH: 107px; HEIGHT: 21px" colSpan=1 rowSpan=1><asp:Label id="Label6" runat="server" Width="99px" Text="Email ID" CssClass="labelDeatail" __designer:wfdid="w88"></asp:Label></TD><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; HEIGHT: 21px" colSpan=2 rowSpan=1><asp:TextBox id="txt_EmailID" runat="server" Width="168px" CssClass="TextBoxDeatail" __designer:wfdid="w89"></asp:TextBox></TD></TR><TR><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; WIDTH: 107px; HEIGHT: 21px" colSpan=1 rowSpan=1><asp:Label id="Label4" runat="server" Width="99px" Text="Remark" CssClass="labelDeatail"></asp:Label></TD><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; HEIGHT: 21px" colSpan=2 rowSpan=1><asp:TextBox id="txt_Remark" runat="server" Width="168px" CssClass="TextBoxDeatail" TextMode="MultiLine"></asp:TextBox></TD></TR><TR><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; HEIGHT: 21px" colSpan=2 rowSpan=1></TD></TR></TBODY></TABLE>&nbsp;&nbsp;&nbsp; <asp:HiddenField id="hdnSuppId" runat="server" __designer:wfdid="w1" Value="0"></asp:HiddenField> <asp:HiddenField id="hdnModeType" runat="server" __designer:wfdid="w2"></asp:HiddenField> <asp:HiddenField id="hdnParameterGroupId" runat="server" __designer:wfdid="w3"></asp:HiddenField><asp:HiddenField id="hdnsearch" runat="server" __designer:wfdid="w4"></asp:HiddenField><asp:HiddenField id="hdnSearchVal" runat="server" __designer:wfdid="w5"></asp:HiddenField> <asp:Label id="lblError" runat="server" Width="276px" Font-Size="Small" Font-Names="Microsoft Sans Serif" ForeColor="Red" __designer:wfdid="w1"></asp:Label> 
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
                                <tr>
                                    <td align="left" style="width:755px; background-image: none; background-color: #ccedff;" valign="top">
                                        <asp:Label ID="Label5" runat="server" CssClass=" labelDeatail" Font-Bold="True" Height="14px"
                                            Text=" Supplier  List" Width="138px"></asp:Label></td>
                                </tr>
                                <tr>
                                    <td align="left" style="height: 19px; width:755px;" valign="top">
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
<asp:ImageButton accessKey="E" id="imgEditButton" runat="server" ImageUrl="~/Images/icon-pencil.gif" meta:resourcekey="imgEditButtonResource1" CommandName="Select" __designer:wfdid="w87" CausesValidation="False"></asp:ImageButton>&nbsp; 
</ItemTemplate>

<HeaderStyle Width="5%"></HeaderStyle>
</asp:TemplateColumn>
<asp:TemplateColumn HeaderText="Delete"><ItemTemplate>
<asp:ImageButton accessKey="D" id="imgDeleteButton" runat="server" ImageUrl="~/Images/icon-delete.gif" meta:resourcekey="imgDeleteResource1" CommandName="Delete" CausesValidation="False"></asp:ImageButton> 
</ItemTemplate>

<HeaderStyle Width="5%"></HeaderStyle>
</asp:TemplateColumn>
<asp:BoundColumn DataField="Supplier_ID" HeaderText="Supplier ID" SortExpression="Supplier_ID" Visible="False"></asp:BoundColumn>
<asp:BoundColumn DataField="Supplier_Name" HeaderText="Supplier Name" SortExpression="Supplier_Name"></asp:BoundColumn>
<asp:BoundColumn DataField="Supplier_Address" HeaderText="Supplier Address" SortExpression="Supplier_Address"></asp:BoundColumn>
<asp:BoundColumn DataField="MobNo" HeaderText="Mobile No" SortExpression="MobNo"></asp:BoundColumn>
<asp:BoundColumn DataField="S_Email_ID" HeaderText="Email ID" SortExpression="S_Email_ID"></asp:BoundColumn>
<asp:BoundColumn DataField="S_Remark" HeaderText="Remark" SortExpression="S_Remark"></asp:BoundColumn>
</Columns>
</asp:DataGrid> <TABLE cellSpacing=0 cellPadding=0 width="100%" border=0><TBODY><TR><TD style="WIDTH: 100%; HEIGHT: 22px; TEXT-ALIGN: right"><STRONG>&nbsp;<SPAN style="FONT-SIZE: 10pt; FONT-FAMILY: Arial">Page :</SPAN> </STRONG><asp:DropDownList id="drpPageCount" runat="server" AutoPostBack="True" ToolTip="Select page number to view sub parameter details" OnTextChanged="drpPageCount_TextChanged" OnSelectedIndexChanged="drpPageCount_SelectedIndexChanged"></asp:DropDownList>&nbsp; <asp:LinkButton id="lnkFirst" runat="server" Width="25px" Font-Size="9pt" Font-Names="Arial" ToolTip="Click to view first page" CommandName="First" OnCommand="LinkCommand">First</asp:LinkButton>&nbsp; <asp:LinkButton id="lnkPr" runat="server" Width="25px" Font-Size="9pt" Font-Names="Arial" ToolTip="Click to view previous page" CommandName="Prev" OnCommand="LinkCommand">Prev</asp:LinkButton>&nbsp; <asp:LinkButton id="lnkNxt" runat="server" Width="25px" Font-Size="9pt" Font-Names="Arial" ToolTip="Click to view next page" CommandName="Next" OnCommand="LinkCommand">Next</asp:LinkButton>&nbsp; <asp:LinkButton id="lnkLast" runat="server" Width="25px" Font-Size="9pt" Font-Names="Arial" ToolTip="Click to view last page" CommandName="Last" OnCommand="LinkCommand">Last</asp:LinkButton>&nbsp;</TD></TR></TBODY></TABLE>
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

