<%@ Page Language="C#" MasterPageFile="~/MasterPage_Relocare.master" AutoEventWireup="true" CodeFile="frmSquareFeetMaster.aspx.cs" Inherits="frmSquareFeetMaster" Title="Untitled Page" %>
<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
  <script language="javascript" type="text/javascript" src="Javascript/Common.js"></script>
<script language="javascript" type="text/javascript" src="Javascript/Squarefitmaster.js" ></script>

            <asp:UpdateProgress  ID="UpdateProgress1" runat="server" DisplayAfter="0">
        <ProgressTemplate>
<DIV id="progressBackgroundFilter" class="progressBackgroundFilter"></DIV><DIV style="LEFT: 45%; TOP: 97%" id="processMessage" class="processMessage">Loading...<IMG alt="Loading" src="Images/ajax-loader.gif" /></DIV>
</ProgressTemplate>
        </asp:UpdateProgress>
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
                                    <td align="left" style="width:757px; color:#000000; background-color:#d8e4f8; height: 20px;" valign="top">
                                        <span style="font-family: Arial"><span style="font-size: 10pt"><strong>&nbsp;<span
                                            style="font-size: 12pt; font-family: Times New Roman">Square Fit
                                            Master</span> </strong>
                                        </span></span></td>
                                </tr>
                                <tr>
                                    <td align="left" valign="top" style="height: 19px">
                                        </td>
                                </tr>
                                <tr>
                                    <td align="left" valign="top">
                                        <table border="0" cellpadding="2" cellspacing="0" style="width: 100%; border-left-color: darkgray; border-bottom-color: darkgray; border-top-color: darkgray; border-right-color: darkgray; background-color: #ffffff;">
                                            <tr>
                                                <td align="left" style="width: 162px; height: 24px" valign="top">
                                                    <asp:DropDownList ID="drpSearchList" runat="server" Width="164px" meta:resourcekey="drpSearchListResource1" AutoPostBack="True">
                                                        <asp:ListItem Value="SQT_FT_NAME">Sqr Fit Name</asp:ListItem>
                                                        <asp:ListItem Value="SQT_FROM">Sqr Fit FRom</asp:ListItem>
                                                        <asp:ListItem Value="SQT_TO">Sqr Fit To</asp:ListItem>
                                                        <asp:ListItem Value="STATUS">Status</asp:ListItem>
                                                    </asp:DropDownList>
                                                </td>
                                                <td align="left" style="width: 354px; height: 24px" valign="top">
                                                    <asp:TextBox ID="txtSearchText" runat="server" Font-Size="10pt" Width="338px" meta:resourcekey="txtSearchTextResource1"></asp:TextBox>
                                                </td>
                                                <td align="left" valign="top">
                                                    <%--<asp:Button ID="cmdSearch" runat="server" Text="Search"  meta:resourcekey="cmdSearchResource1" AccessKey="S" OnClick="cmdSearch_Click" />
                                                    &nbsp;&nbsp;<asp:Button ID="cmdClearSearch" runat="server" AccessKey="C" meta:resourcekey="cmdSearchResource"
                                                        OnClick="cmdClearSearch_Click" Text="Clear Search" />
                                                    <asp:Button ID="cmdAddNew" runat="server" Text="Add New" meta:resourcekey="cmdAddNewResource1" AccessKey="A" TabIndex="1" OnClick="cmdAddNew_Click"/>--%>
                                                    
                                                    <asp:ImageButton ID="cmdSearch" runat="server" AccessKey="S" ImageAlign="AbsMiddle"
                                                ImageUrl="~/Images/btn-search.gif" OnClick="cmdSearch_Click" ToolTip="Click to search" />
                                             
                                            <asp:ImageButton
                                                    ID="cmdClearSearch" runat="server" AccessKey="C" ImageAlign="AbsMiddle" ImageUrl="~/Images/btn-clear-search.gif"
                                                    OnClick="cmdClearSearch_Click" ToolTip="Click to clear search" />
                                 
                                                <asp:ImageButton
                                                        ID="cmdAddNew" runat="server" AccessKey="A" ImageAlign="AbsMiddle" ImageUrl="~/Images/add_new.jpg"
                                                        OnClick="cmdAddNew_Click" ToolTip="Click to add new record" />

                                                    
                                                    </td>
                                            </tr>
                                        </table>
                                        </td>
                                </tr>
                                <tr>
                                    <td align="left" valign="top">
                                </tr>
                                <tr>
                                    <td align="left" style="width: 757px" valign="top" id="TD1" runat="server">
                                            <asp:Panel ID="pnlDetail" runat="server" CssClass="modalPopup" Width="300px" style="display: none" Height="160px">
                                                <asp:Panel CssClass="modalPopupHeader" ID="pnlHead" runat="server" Width="308px">
                                                    <div><span style="font-size: 10pt; font-family: Geneva, Arial, san-serif">&nbsp;<asp:Label id="lblHeader" runat="server" Font-Bold="True" CssClass="labelHead" Text="Square Fit Details"></asp:Label></span></div></asp:Panel>
                                            <asp:UpdatePanel ID="UpdatePanel2" runat="server"><ContentTemplate>
<TABLE style="WIDTH: 175px" class="tdfordetail" cellSpacing=0 cellPadding=1 border=0><TBODY><TR><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray" colSpan=2>&nbsp;<asp:Label id="lblStatus" runat="server" Font-Bold="True" CssClass="labelStatus"></asp:Label></TD></TR><TR><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; WIDTH: 22px; HEIGHT: 21px"><asp:Label id="lbl_name" runat="server" Width="127px" CssClass="labelDeatail" Text="Name" __designer:wfdid="w98"></asp:Label></TD><TD style="WIDTH: 49px; HEIGHT: 21px"><asp:TextBox id="txt_name" runat="server" Width="165px" CssClass="TextBoxDeatail" MaxLength="8"></asp:TextBox></TD></TR><TR><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; WIDTH: 22px; HEIGHT: 25px"><asp:Label id="lbl_from" runat="server" Width="127px" CssClass="labelDeatail" Text="From" __designer:wfdid="w100"></asp:Label></TD><TD style="WIDTH: 49px; HEIGHT: 25px"><asp:TextBox id="txt_from" runat="server" Width="165px" CssClass="TextBoxDeatail" __designer:wfdid="w5" MaxLength="8"></asp:TextBox></TD></TR><TR><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; WIDTH: 22px; HEIGHT: 21px"><asp:Label id="lbl_to" runat="server" CssClass="labelDeatail" Text="To" __designer:wfdid="w102"></asp:Label></TD><TD style="WIDTH: 49px; HEIGHT: 21px"><asp:TextBox id="txt_to" runat="server" Width="165px" CssClass="TextBoxDeatail" MaxLength="100"></asp:TextBox></TD></TR><TR><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; WIDTH: 22px; HEIGHT: 20px"><asp:Label id="lbl_status" runat="server" CssClass="labelDeatail" Text="Status" __designer:wfdid="w104"></asp:Label></TD><TD style="WIDTH: 49px; HEIGHT: 20px"><asp:RadioButton id="RdActive" runat="server" Text="Active" __designer:wfdid="w6" GroupName="groupStatus" Checked="True"></asp:RadioButton>&nbsp;<asp:RadioButton id="RdInactive" runat="server" Width="73px" Text="InActive" __designer:wfdid="w7" GroupName="groupStatus"></asp:RadioButton></TD></TR></TBODY></TABLE><asp:HiddenField id="hdnModeType" runat="server"></asp:HiddenField><asp:HiddenField id="hdnParameterGroupId" runat="server"></asp:HiddenField> <asp:HiddenField id="hdnsearch" runat="server"></asp:HiddenField> <asp:HiddenField id="hdnSearchVal" runat="server"></asp:HiddenField> <asp:HiddenField id="hdnid" runat="server" __designer:wfdid="w8"></asp:HiddenField>
</ContentTemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="cmdAddNew" EventName="Click"></asp:AsyncPostBackTrigger>
</Triggers>
</asp:UpdatePanel> 
                                            <table style="width: 98%" border="0" cellpadding="0" cellspacing="0">
                                            <tr >
                                                <td style="width: 297px; height: 40px; text-align: center" >
                                                    <hr style="width: 308px" />
                                                    <asp:Button ID="OkButton" runat="server" AccessKey="O" OnClick="OkButton_Click" Text="OK"
                                                        Width="61px" /><asp:Button ID="CancelButton" runat="server" AccessKey="N" Text="Cancel" /></td>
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
                                    <td align="left" style="width:100%" valign="top">
                                    </td>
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
<asp:ImageButton accessKey="E" id="imgEditButton" runat="server" ImageUrl="~/Images/icon-pencil.gif" meta:resourcekey="imgEditButtonResource1" CommandName="Select" CausesValidation="False"></asp:ImageButton>&nbsp; 
</ItemTemplate>

<HeaderStyle Width="5%"></HeaderStyle>
</asp:TemplateColumn>
<asp:TemplateColumn HeaderText="Delete"><ItemTemplate>
<asp:ImageButton accessKey="D" id="imgDeleteButton" runat="server" ImageUrl="~/Images/icon-delete.gif" meta:resourcekey="imgDeleteResource1" CommandName="Delete" CausesValidation="False"></asp:ImageButton> 
</ItemTemplate>

<HeaderStyle Width="5%"></HeaderStyle>
</asp:TemplateColumn>
<asp:BoundColumn DataField="SQT_FT_ID" HeaderText="Sqr Fit Id" SortExpression="SQT_FT_ID" Visible="False"></asp:BoundColumn>
<asp:BoundColumn DataField="SQT_FT_NAME" HeaderText="Sqr Fit Name" SortExpression="SQT_FT_NAME"></asp:BoundColumn>
<asp:BoundColumn DataField="SQT_FROM" HeaderText="Sqr Fit From" SortExpression="SQT_FROM"></asp:BoundColumn>
<asp:BoundColumn DataField="SQT_TO" HeaderText="Sqr Fit To" SortExpression="SQT_TO"></asp:BoundColumn>
<asp:BoundColumn DataField="STATUS" HeaderText="Status" SortExpression="STATUS"></asp:BoundColumn>
</Columns>
</asp:DataGrid> <TABLE cellSpacing=0 cellPadding=0 width="100%" border=0><TBODY><TR><TD style="WIDTH: 100%; HEIGHT: 22px; TEXT-ALIGN: right"><STRONG>&nbsp;<SPAN style="FONT-SIZE: 10pt; FONT-FAMILY: Arial">Page :</SPAN> </STRONG><asp:DropDownList id="drpPageCount" runat="server" AutoPostBack="True" ToolTip="Select page number to view sub parameter details" OnSelectedIndexChanged="drpPageCount_SelectedIndexChanged"></asp:DropDownList>&nbsp; <asp:LinkButton id="lnkFirst" runat="server" Width="25px" Font-Size="9pt" Font-Names="Arial" ToolTip="Click to view first page" CommandName="First" OnCommand="LinkCommand">First</asp:LinkButton>&nbsp; <asp:LinkButton id="lnkPr" runat="server" Width="25px" Font-Size="9pt" Font-Names="Arial" ToolTip="Click to view previous page" CommandName="Prev" OnCommand="LinkCommand">Prev</asp:LinkButton>&nbsp; <asp:LinkButton id="lnkNxt" runat="server" Width="25px" Font-Size="9pt" Font-Names="Arial" ToolTip="Click to view next page" CommandName="Next" OnCommand="LinkCommand">Next</asp:LinkButton>&nbsp; <asp:LinkButton id="lnkLast" runat="server" Width="25px" Font-Size="9pt" Font-Names="Arial" ToolTip="Click to view last page" CommandName="Last" OnCommand="LinkCommand">Last</asp:LinkButton>&nbsp;</TD></TR></TBODY></TABLE>
</ContentTemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="cmdSearch" EventName="Click"></asp:AsyncPostBackTrigger>
<asp:AsyncPostBackTrigger ControlID="OkButton" EventName="Click"></asp:AsyncPostBackTrigger>
<asp:AsyncPostBackTrigger ControlID="cmdClearSearch" EventName="Click"></asp:AsyncPostBackTrigger>
</Triggers>
</asp:UpdatePanel></td>                                      
                         </tr>
                        </table>
                    </td>
            </tr>
        </table>
    
    </div>
</asp:Content>

