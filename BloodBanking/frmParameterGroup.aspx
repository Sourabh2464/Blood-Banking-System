<%@ Page Language="C#" MasterPageFile="~/MasterPage_Relocare.master" AutoEventWireup="true" CodeFile="frmParameterGroup.aspx.cs" Inherits="frmParameterGroup" Title="Untitled Page" %>
<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">          
<script language="javascript" type="text/javascript" src="Javascript/Common.js"></script>
<script language="javascript" type="text/javascript" src="Javascript/ParameterGroup.js" ></script>

            <asp:UpdateProgress  ID="UpdateProgress1" runat="server" DisplayAfter="0">
        <ProgressTemplate>
<DIV id="progressBackgroundFilter" class="progressBackgroundFilter"></DIV><DIV style="LEFT: 53%; TOP: 30%" id="processMessage" class="processMessage">Loading...<IMG alt="Loading" src="file://C:\Images\ajax-loader.gif" /></DIV>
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
                                    <td align="left" style="width:757px; color:#000000; background-color:#d8e4f8; height: 19px;" valign="top">
                                        <span style="font-family: Arial"><span style="font-size: 10pt"><strong>&nbsp;Parameter
                                            Group Master</strong></span></span></td>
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
                                                    <asp:DropDownList ID="drpSearchList" runat="server" Width="164px" meta:resourcekey="drpSearchListResource1" ToolTip="Select Any column value for serch">
                                                        <asp:ListItem Value="GroupCode">Parameter Group Code</asp:ListItem>
                                                        <asp:ListItem Value="PRAMETER_GROUP_NAME">Parameter Group Name</asp:ListItem>
                                                    </asp:DropDownList>
                                                </td>
                                                <td align="left" style="width: 339px; height: 24px" valign="top">
                                                    <asp:TextBox ID="txtSearchText" runat="server" Font-Size="10pt" Width="334px" meta:resourcekey="txtSearchTextResource1" ToolTip="Please Pun any value For serch"></asp:TextBox>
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
                                    <td align="left" valign="top" style="height: 14px">
                                </tr>
                                <tr>
                                    <td align="left" style="width: 757px" valign="top">
                                        <asp:Panel ID="pnlDetail" runat="server" CssClass="modalPopup" Height="160px" Style="display: none" 
                                            Width="300px">
                                            <asp:Panel ID="pnlHead" runat="server" CssClass="modalPopupHeader" Width="296px">
                                                <div>
                                                    <span style="font-size: 10pt; font-family: Geneva, Arial, san-serif">&nbsp;<asp:Label
                                                        ID="lblHeader" runat="server" CssClass="labelHead" Font-Bold="True" Text="Parameter Details"></asp:Label></span></div>
                                            </asp:Panel>
                                             <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                                            <ContentTemplate>
<TABLE style="WIDTH: 175px" class="tdfordetail" cellSpacing=0 cellPadding=1 border=0><TBODY><TR><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; HEIGHT: 20px" colSpan=2>&nbsp;<asp:Label id="lblStatus" runat="server" Font-Bold="True" CssClass="labelStatus"></asp:Label></TD></TR><TR><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; WIDTH: 22px; HEIGHT: 25px">&nbsp;<asp:Label id="Label1" runat="server" Width="112px" CssClass="labelDeatail" Text="Parameter ID"></asp:Label></TD><TD style="WIDTH: 49px; HEIGHT: 25px"><asp:TextBox id="txtParameterId" runat="server" Width="165px" CssClass="TextBoxDeatail" MaxLength="8"></asp:TextBox></TD></TR><TR><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; WIDTH: 22px; HEIGHT: 25px">&nbsp;<asp:Label id="Label7" runat="server" Width="112px" CssClass="labelDeatail" Text="Parameter Name" __designer:wfdid="w1"></asp:Label></TD><TD style="WIDTH: 49px; HEIGHT: 25px"><asp:TextBox id="txtParameterName" runat="server" Width="165px" CssClass="TextBoxDeatail" MaxLength="100"></asp:TextBox></TD></TR></TBODY></TABLE><asp:HiddenField id="hdnModeType" runat="server"></asp:HiddenField><asp:HiddenField id="hdnParameterGroupId" runat="server"></asp:HiddenField> <asp:HiddenField id="hdnsearch" runat="server"></asp:HiddenField> <asp:HiddenField id="hdnSearchVal" runat="server"></asp:HiddenField> 
</ContentTemplate> 
                                                 <Triggers>
                                                     <asp:AsyncPostBackTrigger ControlID="cmdAddNew" EventName="Click" />
                                                 </Triggers>
                                            </asp:UpdatePanel> 
                                            <table cellpadding="0" cellspacing="0" border="0" style="width: 98%">
                                            <tr>
                                            <td style="height: 40px; text-align: center" >
                                                <hr />
                                                <asp:Button ID="OkButton" runat="server" OnClick="OkButton_Click" Text="OK" Width="61px" AccessKey="O" /><asp:Button
                                                    ID="CancelButton" runat="server" Text="Cancel" AccessKey="N" /></td>
                                            </tr>
                                            </table>
                                            <p>
                                                &nbsp;</p>
                                        </asp:Panel>
                                        <ajaxToolkit:ModalPopupExtender ID="ModalPopupExtender" runat="server" BackgroundCssClass="modalBackground" 
                                            CancelControlID="CancelButton" OnCancelScript="HideModalPopup()" DropShadow="true"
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
                                        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                            <ContentTemplate>
<asp:DataGrid id="dtgParameter" runat="server" meta:resourcekey="dtgppResource1" CssClass="datagrid" OnSortCommand="OnColSortSelected" AutoGenerateColumns="False" AllowPaging="True" AllowSorting="True" CellPadding="0" GridLines="None" ShowFooter="True" OnPageIndexChanged="dtgParameter_PageIndexChanged" OnItemDataBound="dtgParameter_ItemDataBound" OnItemCommand="dtgParameter_ItemCommand">
<FooterStyle CssClass="gridFooter"></FooterStyle>

<EditItemStyle CssClass="EditItemStyle"></EditItemStyle>

<SelectedItemStyle CssClass="SelectedItemStyle"></SelectedItemStyle>

<PagerStyle Mode="NumericPages" Wrap="False" Font-Italic="False" Font-Strikeout="False" Font-Underline="False" Font-Overline="False" Font-Bold="False" Visible="False"></PagerStyle>

<AlternatingItemStyle CssClass="AlternateItemStyle"></AlternatingItemStyle>

<ItemStyle CssClass="ItemStyle"></ItemStyle>

<HeaderStyle ForeColor="White" CssClass="gridHeader"></HeaderStyle>
<Columns>
<asp:TemplateColumn HeaderText="Edit"><ItemTemplate>
<asp:ImageButton accessKey="E" id="imgEditButton" runat="server" ImageUrl="~/Images/icon-pencil.gif" meta:resourcekey="imgEditButtonResource1" CommandName="Select" __designer:wfdid="w1" CausesValidation="False"></asp:ImageButton>&nbsp; 
</ItemTemplate>

<HeaderStyle Width="5%"></HeaderStyle>
</asp:TemplateColumn>
<asp:TemplateColumn HeaderText="Delete"><ItemTemplate>
<asp:ImageButton accessKey="D" id="imgDeleteButton" runat="server" ImageUrl="~/Images/icon-delete.gif" meta:resourcekey="imgDeleteResource1" CommandName="Delete" CausesValidation="False" __designer:wfdid="w2"></asp:ImageButton> 
</ItemTemplate>

<HeaderStyle Width="5%"></HeaderStyle>
</asp:TemplateColumn>
<asp:BoundColumn DataField="PARAMETER_GROUP_ID" HeaderText="Para Group Id" SortExpression="PARAMETER_GROUP_ID" Visible="False">
<HeaderStyle Width="0%"></HeaderStyle>
</asp:BoundColumn>
<asp:BoundColumn DataField="GroupCode" HeaderText="Parameter Group Code" SortExpression="GroupCode">
<HeaderStyle Width="10%"></HeaderStyle>
</asp:BoundColumn>
<asp:BoundColumn DataField="PRAMETER_GROUP_NAME" HeaderText="Parameter Group Name" SortExpression="PRAMETER_GROUP_NAME">
<HeaderStyle Width="10%"></HeaderStyle>
</asp:BoundColumn>
</Columns>
</asp:DataGrid> <TABLE cellSpacing=0 cellPadding=0 width="100%" border=0><TBODY><TR><TD style="WIDTH: 100%; HEIGHT: 22px; TEXT-ALIGN: right"><STRONG>&nbsp;<SPAN style="FONT-SIZE: 10pt; FONT-FAMILY: Arial">Page :</SPAN> </STRONG><asp:DropDownList id="drpPageCount" runat="server" ToolTip="Select page number to view sub parameter details" AutoPostBack="True" OnSelectedIndexChanged="drpPageCount_SelectedIndexChanged"></asp:DropDownList>&nbsp;<asp:LinkButton id="lnkFirst" runat="server" Width="25px" Font-Size="9pt" Font-Names="Arial" ToolTip="Click to view first page" OnCommand="LinkCommand" CommandName="First">First</asp:LinkButton> <asp:LinkButton id="lnkPr" runat="server" Width="25px" Font-Size="9pt" Font-Names="Arial" ToolTip="Click to view previous page" OnCommand="LinkCommand" CommandName="Prev">Prev</asp:LinkButton> <asp:LinkButton id="lnkNxt" runat="server" Width="25px" Font-Size="9pt" Font-Names="Arial" ToolTip="Click to view next page" OnCommand="LinkCommand" CommandName="Next">Next</asp:LinkButton>&nbsp; <asp:LinkButton id="lnkLast" runat="server" Width="25px" Font-Size="9pt" Font-Names="Arial" ToolTip="Click to view last page" OnCommand="LinkCommand" CommandName="Last">Last</asp:LinkButton>&nbsp;&nbsp;</TD></TR></TBODY></TABLE>
</ContentTemplate>
                                            <Triggers>
                                                <asp:AsyncPostBackTrigger ControlID="cmdSearch" EventName="Click" />
                                                <asp:AsyncPostBackTrigger ControlID="OkButton" EventName="Click" />
                                                <asp:AsyncPostBackTrigger ControlID="cmdClearSearch" EventName="Click" />
                                            </Triggers>
                                        </asp:UpdatePanel>
                                    </td>
                                        
                                </tr>
                            </table>
                    &nbsp;</td>
            </tr>
        </table>
    
    </div>


</asp:Content>

