<%@ Page Language="C#" MasterPageFile="~/MasterPage_Relocare.master" AutoEventWireup="true" CodeFile="FrmUser_Registration.aspx.cs" Inherits="FrmUser_Registration" Title="Untitled Page" %>
<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

<script language="javascript" type="text/javascript" src="Javascript/UserValidation.js" ></script>

<script language="javascript" type="text/javascript" src="Javascript/Common.js">function TABLE1_onclick() {

}

</script>
<%--<script language="javascript" type="text/javascript" src="Javascript/ParameterGroup.js" ></script>--%>
    <asp:ScriptManager id="ScriptManager1" runat="server">
    </asp:ScriptManager>

         <div style="vertical-align:top; width:100%">    
        <table style="width: 100%; height: 100%" cellpadding="0" cellspacing="0">
        <tr>
        <td colspan="3" style="height:1px">

        </td>
        </tr>
            <tr>

                <td align="left" valign="top" style="width:100%; text-align: left; height: 705px;">
                            <table border="0" cellpadding="0" cellspacing="0" style="width: 100%; height: 100%" class="tdfordetail">
                                <tr>
                                    <td align="left" style="width:757px; color:#000000; background-color:#ccedff; height: 20px; background-image: none;" valign="top">
                                        <span style="font-family: Arial"><span style="font-size: 10pt"><strong>
                                            <asp:Label ID="Label44" runat="server" CssClass=" labelDeatail" Font-Bold="True"
                                                Height="14px" Text=" User Registration" Width="138px"></asp:Label></strong></span></span></td>
                                </tr>
                                <tr>
                                    <td align="left" valign="top" style="height: 19px">
                                        </td>
                                </tr>
                                <tr>
                                    <td align="left" valign="top" style="height: 51px">
                                        <table border="0" cellpadding="2" cellspacing="0" style="width: 100%; border-left-color: darkgray; border-bottom-color: darkgray; border-top-color: darkgray; border-right-color: darkgray; background-color: #ffffff;">
                                            <tr>
                                                <td align="left" style="width: 162px; height: 28px" valign="top">
                                                    <asp:DropDownList ID="drpSearchList" runat="server" Width="164px" meta:resourcekey="drpSearchListResource1" AutoPostBack="True" OnSelectedIndexChanged="drpSearchList_SelectedIndexChanged">
                                                        <asp:ListItem Value="Hos_Lab_BloodBank_UserID">User ID</asp:ListItem>
                                                        <asp:ListItem Value="U_Hos_Lab_BloodBank_Name">Hos./Lab/Blood Bank/Administrative User</asp:ListItem>
                                                        <asp:ListItem Value="Hos_Lab_BloodBank_FUserName">First  Name of User</asp:ListItem>
                                                    </asp:DropDownList>
                                                </td>
                                                <td align="left" style="width: 354px; height: 28px" valign="top">
                                                    <asp:TextBox ID="txtSearchText" runat="server" Font-Size="10pt" Width="338px" meta:resourcekey="txtSearchTextResource1"></asp:TextBox>
                                                </td>
                                                <td align="left" valign="top" style="height: 28px">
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
                                    <td align="left" style="width: 757px; height: 19px;" valign="top" id="TD1" runat="server">
                                        <asp:Panel ID="pnlDetail" runat="server" CssClass="modalPopup" Height="50%" Style="display: none"
                                            Width="70%">
                                            <asp:Panel ID="pnlHead" runat="server" CssClass="modalPopupHeader" Width="400px">
                                                <div>
                                                    <span style="font-size: 10pt; font-family: Geneva, Arial, san-serif">&nbsp;<asp:Label
                                                        ID="lblHeader" runat="server" CssClass="labelHead" Font-Bold="True" Text="Parameter Details"
                                                        Width="800%"></asp:Label></span></div>
                                            </asp:Panel>
                                            <asp:UpdatePanel id="UpdatePanel2" runat="server">
                                                <contenttemplate>
<TABLE style="WIDTH: 175px" class="tdfordetail" cellSpacing=0 cellPadding=1 border=0><TBODY><TR><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray" colSpan=2>&nbsp;<asp:Label id="lblStatus" runat="server" Font-Bold="True" CssClass="labelStatus" __designer:wfdid="w33"></asp:Label></TD></TR><TR><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; HEIGHT: 16px" colSpan=4><asp:Label id="Label4" runat="server" Width="99px" Text="User Profile" CssClass="labelDeatail" __designer:wfdid="w34"></asp:Label></TD></TR><TR><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; WIDTH: 134px; HEIGHT: 16px"><asp:Label id="Label2" runat="server" Width="99px" Text="User Type" CssClass="labelDeatail" __designer:wfdid="w35"></asp:Label></TD><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; WIDTH: 20px; HEIGHT: 16px"><asp:DropDownList id="drp_UserType" runat="server" Width="175px" CssClass="DrpDownDeatail" OnSelectedIndexChanged="drp_UserType_SelectedIndexChanged" AutoPostBack="True" __designer:wfdid="w36"></asp:DropDownList></TD><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; WIDTH: 25px; HEIGHT: 16px"><asp:Label id="Label3" runat="server" Width="116px" Height="18px" Text="User Role" CssClass="labelDeatail" __designer:wfdid="w37"></asp:Label></TD><TD style="WIDTH: 50px; HEIGHT: 16px"><asp:DropDownList id="drp_UserRole" runat="server" Width="175px" CssClass="DrpDownDeatail" OnSelectedIndexChanged="drp_UserRole_SelectedIndexChanged" AutoPostBack="True" __designer:wfdid="w38"></asp:DropDownList></TD></TR><TR><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; WIDTH: 134px; HEIGHT: 14px"><asp:Label id="Label5" runat="server" Width="121px" Text="Hosptial/Lab/Blood Bank Name" CssClass="labelDeatail" __designer:wfdid="w39"></asp:Label></TD><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; WIDTH: 20px; HEIGHT: 14px"><asp:DropDownList id="drp_Hos_Lab_BloodbankName" runat="server" Width="175px" CssClass="DrpDownDeatail" OnSelectedIndexChanged="drp_Hos_Lab_BloodbankName_SelectedIndexChanged" __designer:wfdid="w40"></asp:DropDownList></TD><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; WIDTH: 25px; HEIGHT: 14px"></TD><TD style="WIDTH: 50px; HEIGHT: 14px"></TD></TR><TR><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; HEIGHT: 16px" colSpan=4><asp:Label id="Label6" runat="server" Width="99px" Text="All Details of User" CssClass="labelDeatail" __designer:wfdid="w41"></asp:Label></TD></TR><TR><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; WIDTH: 134px; HEIGHT: 16px"><asp:Label id="Label7" runat="server" Width="99px" Text="User First  Name" CssClass="labelDeatail" __designer:wfdid="w42"></asp:Label></TD><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; WIDTH: 20px; HEIGHT: 16px"><asp:TextBox id="txt_UserFirstName" runat="server" Width="169px" CssClass="TextBoxDeatail" __designer:wfdid="w43" MaxLength="100"></asp:TextBox></TD><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; WIDTH: 25px; HEIGHT: 16px"><asp:Label id="Label8" runat="server" Width="110px" Text="User Middle  Name" CssClass="labelDeatail" __designer:wfdid="w44"></asp:Label></TD><TD style="WIDTH: 50px; HEIGHT: 16px"><asp:TextBox id="txt_UserMiddleName" runat="server" Width="169px" CssClass="TextBoxDeatail" __designer:wfdid="w45" MaxLength="100"></asp:TextBox></TD></TR><TR><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; WIDTH: 134px; HEIGHT: 16px"><asp:Label id="Label1" runat="server" Width="99px" Text="User Last  Name" CssClass="labelDeatail" __designer:wfdid="w46"></asp:Label></TD><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; WIDTH: 20px; HEIGHT: 16px"><asp:TextBox id="txt_User_Last_Name" runat="server" Width="169px" CssClass="TextBoxDeatail" __designer:wfdid="w47" MaxLength="100"></asp:TextBox></TD><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; WIDTH: 25px; HEIGHT: 16px"><asp:Label id="Label9" runat="server" Width="99px" Text="Addess" CssClass="labelDeatail" __designer:wfdid="w48"></asp:Label></TD><TD style="WIDTH: 50px; HEIGHT: 16px"><asp:TextBox id="txt_UserAddress" runat="server" Width="169px" CssClass="TextBoxDeatail" __designer:wfdid="w49" MaxLength="100" TextMode="MultiLine"></asp:TextBox></TD></TR><TR><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; WIDTH: 134px; HEIGHT: 16px"><asp:Label id="Label10" runat="server" Width="99px" Text="User ID" CssClass="labelDeatail" __designer:wfdid="w50"></asp:Label></TD><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; WIDTH: 20px; HEIGHT: 16px"><asp:TextBox id="txt_UserID" runat="server" Width="169px" CssClass="TextBoxDeatail" __designer:wfdid="w51" MaxLength="100"></asp:TextBox></TD><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; WIDTH: 25px; HEIGHT: 16px"><asp:Label id="Label15" runat="server" Width="99px" Text="Phone No." CssClass="labelDeatail" __designer:wfdid="w52"></asp:Label></TD><TD style="WIDTH: 50px; HEIGHT: 16px"><asp:TextBox id="txt_PhoneNo" runat="server" Width="169px" CssClass="TextBoxDeatail" __designer:wfdid="w53" MaxLength="100"></asp:TextBox></TD></TR><TR><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; WIDTH: 134px; HEIGHT: 16px"><asp:Label id="Label11" runat="server" Width="99px" Text="Password" CssClass="labelDeatail" __designer:wfdid="w54"></asp:Label></TD><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; WIDTH: 20px; HEIGHT: 16px"><asp:TextBox id="txt_Password" runat="server" Width="169px" CssClass="TextBoxDeatail" __designer:wfdid="w55" MaxLength="100" TextMode="Password"></asp:TextBox></TD><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; WIDTH: 25px; HEIGHT: 16px"><asp:Label id="Label14" runat="server" Width="99px" Text="Mobile No." CssClass="labelDeatail" __designer:wfdid="w56"></asp:Label></TD><TD style="WIDTH: 50px; HEIGHT: 16px"><asp:TextBox id="txt_MobileNo" runat="server" Width="169px" CssClass="TextBoxDeatail" __designer:wfdid="w57" MaxLength="100"></asp:TextBox></TD></TR><TR><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; WIDTH: 134px; HEIGHT: 16px"><asp:Label id="Label12" runat="server" Width="126px" Text="Confirm Password" CssClass="labelDeatail" __designer:wfdid="w58"></asp:Label></TD><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; WIDTH: 20px; HEIGHT: 16px"><asp:TextBox id="txt_Confirm" runat="server" Width="169px" CssClass="TextBoxDeatail" __designer:wfdid="w59" MaxLength="100" TextMode="Password"></asp:TextBox></TD><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; WIDTH: 25px; HEIGHT: 16px"><asp:Label id="Label13" runat="server" Width="99px" Text="E-Mail ID" CssClass="labelDeatail" __designer:wfdid="w60"></asp:Label></TD><TD style="WIDTH: 50px; HEIGHT: 16px"><asp:TextBox id="txt_EmailingID" runat="server" Width="169px" CssClass="TextBoxDeatail" __designer:wfdid="w61" MaxLength="100"></asp:TextBox></TD></TR><TR><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; WIDTH: 134px; HEIGHT: 16px"><asp:Label id="Label16" runat="server" Width="126px" Text="Status" CssClass="labelDeatail" __designer:wfdid="w62"></asp:Label></TD><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; WIDTH: 20px; HEIGHT: 16px"><asp:RadioButtonList id="rb_Status" runat="server" Width="150px" CssClass="RadioButDeatail" __designer:wfdid="w63">
                               <asp:ListItem>Active</asp:ListItem>
                               <asp:ListItem>Inactive</asp:ListItem>
                           </asp:RadioButtonList></TD><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; WIDTH: 25px; HEIGHT: 16px"><asp:Label id="Label17" runat="server" Width="126px" Text="Remark" CssClass="labelDeatail" __designer:wfdid="w64"></asp:Label></TD><TD style="WIDTH: 50px; HEIGHT: 16px"><asp:TextBox id="txt_Note" runat="server" Width="169px" CssClass="TextBoxDeatail" __designer:wfdid="w65" MaxLength="100" TextMode="MultiLine"></asp:TextBox></TD></TR><TR></TR><TR></TR><TR></TR></TBODY></TABLE>&nbsp; &nbsp; <asp:HiddenField id="hdnModeType" runat="server" __designer:wfdid="w66"></asp:HiddenField><asp:HiddenField id="hdnParameterGroupId" runat="server" __designer:wfdid="w67"></asp:HiddenField><asp:HiddenField id="hdnsearch" runat="server" __designer:wfdid="w68"></asp:HiddenField><asp:HiddenField id="hdnSearchVal" runat="server" __designer:wfdid="w69"></asp:HiddenField> <asp:HiddenField id="hdnNewPass" runat="server" __designer:wfdid="w70"></asp:HiddenField> <asp:Label id="lblError" runat="server" Width="461px" Font-Size="Small" Font-Names="Microsoft Sans Serif" ForeColor="Red" __designer:wfdid="w1"></asp:Label> 
</contenttemplate>
                                                <triggers>
<asp:AsyncPostBackTrigger ControlID="cmdAddNew" EventName="Click"></asp:AsyncPostBackTrigger>
</triggers>
                                            </asp:UpdatePanel>
                                            <table border="0" cellpadding="0" cellspacing="0" style="width: 42%">
                                                <tr>
                                                    <td style="width: 297px; height: 40px; text-align: left">
                                                        &nbsp;<asp:Button ID="OkButton" runat="server" AccessKey="O" CommandName="ClickOK"
                                                            OnClick="OkButton_Click" Text="OK" Width="61px" />
                                                        <asp:Button ID="CancelButton" runat="server" AccessKey="N" OnClick="CancelButton_Click"
                                                            Text="Cancel" /></td>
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
                                    <td align="left" style="width:100%; background-image: none; background-color: #ccedff;" valign="top">
                                        <asp:Label ID="Label18" runat="server" CssClass=" labelDeatail" Font-Bold="True"
                                            Height="14px" Text=" User List" Width="138px"></asp:Label></td>
                                </tr>
                                <tr>
                                    <td align="left" style="height: 19px; width:100%;" valign="top">
                                            <asp:UpdatePanel ID="UpdatePanel1" runat="server"><ContentTemplate>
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
<asp:ImageButton accessKey="E" id="imgEditButton" runat="server" meta:resourcekey="imgEditButtonResource1" ImageUrl="~/Images/icon-pencil.gif" CommandName="Select" CausesValidation="False"></asp:ImageButton>&nbsp; 
</ItemTemplate>

<HeaderStyle Width="5%"></HeaderStyle>
</asp:TemplateColumn>
<asp:TemplateColumn HeaderText="Delete"><ItemTemplate>
<asp:ImageButton accessKey="D" id="imgDeleteButton" runat="server" ImageUrl="~/Images/icon-delete.gif" meta:resourcekey="imgDeleteResource1" CommandName="Delete" CausesValidation="False"></asp:ImageButton> 
</ItemTemplate>

<HeaderStyle Width="5%"></HeaderStyle>
</asp:TemplateColumn>
<asp:BoundColumn DataField="Hos_Lab_BloodBank_UserID" HeaderText="User ID" SortExpression="Hos_Lab_BloodBank_UserID">
<HeaderStyle Width="10%"></HeaderStyle>
</asp:BoundColumn>
<asp:BoundColumn DataField="Hos_User_Type_ID" HeaderText="Type id" SortExpression="Hos_User_Type_ID">
<HeaderStyle Width="10%"></HeaderStyle>
</asp:BoundColumn>
<asp:BoundColumn DataField="Hos_User_Type_Name" HeaderText="Type" SortExpression="Hos_User_Type_Name"></asp:BoundColumn>
<asp:BoundColumn DataField="Hos_User_Role_ID" HeaderText="Role_ID" SortExpression="Hos_User_Role_ID"></asp:BoundColumn>
<asp:BoundColumn DataField="Hos_User_Role_Name" HeaderText="Role " SortExpression="Hos_User_Role_Name"></asp:BoundColumn>
<asp:BoundColumn DataField="User_Password" HeaderText="User Password" SortExpression="User_Password"></asp:BoundColumn>
<asp:BoundColumn DataField="U_Hos_Lab_BloodBank_ID" HeaderText="U_Hos_Lab_BloodBank_ID" SortExpression="U_Hos_Lab_BloodBank_ID"></asp:BoundColumn>
<asp:BoundColumn DataField="U_Hos_Lab_BloodBank_Name" HeaderText="Hos/Lab/Blood Bank Name" SortExpression="U_Hos_Lab_BloodBank_Name"></asp:BoundColumn>
<asp:BoundColumn DataField="Hos_Lab_BloodBank_UserType" HeaderText="Hos_Lab_BloodBank_UserType" SortExpression="Hos_Lab_BloodBank_UserType"></asp:BoundColumn>
<asp:BoundColumn DataField="Hos_Lab_BloodBank_FUserName" HeaderText="First Name" SortExpression="Hos_Lab_BloodBank_FUserName"></asp:BoundColumn>
<asp:BoundColumn DataField="Hos_Lab_BloodBank_MUserName" HeaderText="Middle Name" SortExpression="Hos_Lab_BloodBank_MUserName"></asp:BoundColumn>
<asp:BoundColumn DataField="Hos_Lab_BloodBank_LUserName" HeaderText="Last Name" SortExpression="Hos_Lab_BloodBank_LUserName"></asp:BoundColumn>
<asp:BoundColumn DataField="Hos_Lab_BloodBank_UserAddress" HeaderText="User Address" SortExpression="Hos_Lab_BloodBank_UserAddress"></asp:BoundColumn>
<asp:BoundColumn DataField="User_PhoneNo" HeaderText="Phone No." SortExpression="User_PhoneNo"></asp:BoundColumn>
<asp:BoundColumn DataField="User_MobNo" HeaderText="Mobile No." SortExpression="User_MobNo"></asp:BoundColumn>
<asp:BoundColumn DataField="User_MailID" HeaderText="Email - ID" SortExpression="User_MailID"></asp:BoundColumn>
<asp:BoundColumn DataField="User_Status" HeaderText="User Status" SortExpression="User_Status"></asp:BoundColumn>
<asp:BoundColumn DataField="Remaks" HeaderText="Remaks" SortExpression="Remaks"></asp:BoundColumn>
</Columns>
</asp:DataGrid> <TABLE cellSpacing=0 cellPadding=0 width="100%" border=0><TBODY><TR><TD style="WIDTH: 100%; HEIGHT: 22px; TEXT-ALIGN: right"><STRONG>&nbsp;<SPAN style="FONT-SIZE: 10pt; FONT-FAMILY: Arial">Page :</SPAN> </STRONG><asp:DropDownList id="drpPageCount" runat="server" OnSelectedIndexChanged="drpPageCount_SelectedIndexChanged" AutoPostBack="True" ToolTip="Select page number to view sub parameter details"></asp:DropDownList>&nbsp; <asp:LinkButton id="lnkFirst" runat="server" Width="25px" Font-Size="9pt" Font-Names="Arial" ToolTip="Click to view first page" CommandName="First" OnCommand="LinkCommand">First</asp:LinkButton>&nbsp; <asp:LinkButton id="lnkPr" runat="server" Width="25px" Font-Size="9pt" Font-Names="Arial" ToolTip="Click to view previous page" CommandName="Prev" OnCommand="LinkCommand">Prev</asp:LinkButton>&nbsp; <asp:LinkButton id="lnkNxt" runat="server" Width="25px" Font-Size="9pt" Font-Names="Arial" ToolTip="Click to view next page" CommandName="Next" OnCommand="LinkCommand">Next</asp:LinkButton>&nbsp; <asp:LinkButton id="lnkLast" runat="server" Width="25px" Font-Size="9pt" Font-Names="Arial" ToolTip="Click to view last page" CommandName="Last" OnCommand="LinkCommand">Last</asp:LinkButton>&nbsp;</TD></TR></TBODY></TABLE>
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

