<%@ Page Language="C#" MasterPageFile="~/MasterPage_Relocare.master" AutoEventWireup="true" CodeFile="Default2.aspx.cs" Inherits="Default2" Title="Home Page" %>
<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <asp:ScriptManager id="ScriptManager1" runat="server">
    </asp:ScriptManager>
    
    <asp:Panel ID="Panel2" runat="server" Height="456px" Width="900px">
        
        <table class="tdfordetail">
            <tr align="center">
                <td style="width: 308px; height: 125px" valign="top" class="tdfordetail">
                    <br />
                    <table class="tdfordetail">
                        <tr align="left">
                            <td style="width: 100px">
                                <asp:Label ID="lbDist" runat="server" CssClass="labelDeatail" Font-Bold="True" Text="SMS "
                                    Width="29px"></asp:Label></td>
                        </tr>
                        <tr align="left">
                            <td style="width: 100px; height: 18px">
                                <asp:LinkButton ID="btn_Addcontact" runat="server" Font-Size="Smaller" OnClick="btn_Addcontact_Click"
                                    Width="127px">Add Contact/Enquiry</asp:LinkButton></td>
                        </tr>
                        <tr align="left">
                            <td style="width: 100px">
                                <asp:Label ID="lbDist1" runat="server" CssClass="labelDeatail" Text="Contact Name"
                                    Width="86px"></asp:Label></td>
                        </tr>
                        <tr align="left">
                            <td style="width: 100px">
                                <asp:TextBox ID="txt_ContactName" runat="server" CssClass="TextBoxDeatail" MaxLength="8"
                                    Width="169px"></asp:TextBox></td>
                        </tr>
                        <tr align="left">
                            <td style="width: 100px; height: 21px">
                                <asp:Label ID="lbmob" runat="server" CssClass="labelDeatail" Text="Mobile No.(+91)"
                                    Width="131px"></asp:Label></td>
                        </tr>
                        <tr align="left">
                            <td style="width: 100px; height: 21px">
                                <asp:TextBox ID="txt_MobNo" runat="server" CausesValidation="True" Columns="10" CssClass="TextBoxDeatail"
                                    MaxLength="10" Width="169px"></asp:TextBox></td>
                        </tr>
                        <tr align="right">
                            <td style="height: 22px">
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txt_MobNo"
                                    ErrorMessage=" Input Mobile No."></asp:RequiredFieldValidator>
                                <asp:ImageButton ID="btn_SendSMS" runat="server" ImageUrl="~/Images/btn_Send_sms.jpg"
                                    OnClick="btn_SendSMS_Click" /></td>
                        </tr>
                    </table>
                    &nbsp;</td>
                <td style="width: 753px; height: 125px" valign="top" class="tdfordetail">
                    <asp:Panel ID="Panel3" runat="server" Height="120px" HorizontalAlign="Left" Width="650px">
    
    <asp:UpdatePanel id="UpdatePanel1" runat="server"> 
        <contenttemplate>
<TABLE style="HEIGHT: 98px" class="tdfordetail"><TBODY><TR><TD style="WIDTH: 46px" class="tdfordetail" colSpan=1></TD><TD class="tdfordetail" colSpan=6>&nbsp;<asp:Label id="Label8" runat="server" Width="121px" Text="Blood Availiability" Font-Bold="True" Font-Size="11pt" Font-Names="Garamond" ForeColor="Red" __designer:wfdid="w676"></asp:Label></TD></TR><TR><TD style="WIDTH: 46px; HEIGHT: 24px" class="tdfordetail"><asp:Label id="lbabc" runat="server" Width="29px" Text="District " CssClass="labelDeatail" __designer:wfdid="w677"></asp:Label></TD><TD style="WIDTH: 151px; HEIGHT: 24px" class="tdfordetail"><asp:DropDownList id="drp_District" runat="server" Width="112px" __designer:wfdid="w678" AutoPostBack="True"></asp:DropDownList></TD><TD style="WIDTH: 48px; HEIGHT: 24px" class="tdfordetail"><asp:Label id="Label1" runat="server" Width="99px" Text="City" CssClass="labelDeatail" __designer:wfdid="w679"></asp:Label></TD><TD style="WIDTH: 119px; HEIGHT: 24px"><asp:DropDownList id="drp_City" runat="server" Width="112px" __designer:wfdid="w680" AutoPostBack="True"></asp:DropDownList></TD><TD style="WIDTH: 48px; HEIGHT: 24px"><asp:Label id="Label2" runat="server" Width="47px" Text="Area" CssClass="labelDeatail" __designer:wfdid="w681"></asp:Label></TD><TD style="HEIGHT: 24px"><asp:DropDownList id="drp_Area" runat="server" Width="112px" __designer:wfdid="w682" AutoPostBack="True"></asp:DropDownList></TD></TR><TR><TD style="WIDTH: 46px; HEIGHT: 24px" class="tdfordetail"><asp:Label id="Label3" runat="server" Width="70px" Text="Blood Group" CssClass="labelDeatail" __designer:wfdid="w683"></asp:Label></TD><TD style="WIDTH: 151px; HEIGHT: 24px" class="tdfordetail"><asp:DropDownList id="drp_BloodGroup" runat="server" Width="112px" __designer:wfdid="w684" AutoPostBack="True"></asp:DropDownList></TD><TD style="WIDTH: 48px; HEIGHT: 24px"><asp:Label id="LabelA4" runat="server" Width="99px" Text="Blood Group Type" CssClass="labelDeatail" __designer:wfdid="w685"></asp:Label></TD><TD style="WIDTH: 119px; HEIGHT: 24px"><asp:DropDownList id="drp_BloodGroupType" runat="server" Width="112px" __designer:wfdid="w686" AutoPostBack="True"></asp:DropDownList></TD><TD style="WIDTH: 48px; HEIGHT: 24px"><asp:Label id="LabelA5" runat="server" Width="44px" Text="Hosptital" CssClass="labelDeatail" __designer:wfdid="w687"></asp:Label></TD><TD style="WIDTH: 62px; HEIGHT: 24px"><asp:DropDownList id="drp_Hospital" runat="server" Width="112px" __designer:wfdid="w688" AutoPostBack="True"></asp:DropDownList></TD></TR><TR><TD style="WIDTH: 46px; HEIGHT: 24px" class="tdfordetail"><asp:ImageButton id="btnSearch" onclick="btnSearch_Click" runat="server" ImageUrl="~/Images/btn-search.gif" __designer:wfdid="w689" CausesValidation="False"></asp:ImageButton></TD><TD style="WIDTH: 151px; HEIGHT: 24px" class="tdfordetail"><asp:ImageButton id="btn_ClearSearch" onclick="btn_ClearSearch_Click" runat="server" ImageUrl="~/Images/btn-clear-search.gif" __designer:wfdid="w690" CausesValidation="False"></asp:ImageButton></TD><TD style="HEIGHT: 24px" colSpan=4></TD></TR></TBODY></TABLE>&nbsp;&nbsp; 
</contenttemplate>
        <triggers>
<asp:AsyncPostBackTrigger ControlID="drp_District" EventName="SelectedIndexChanged"></asp:AsyncPostBackTrigger>
<asp:AsyncPostBackTrigger ControlID="drp_City" EventName="SelectedIndexChanged"></asp:AsyncPostBackTrigger>
<asp:AsyncPostBackTrigger ControlID="drp_Area" EventName="SelectedIndexChanged"></asp:AsyncPostBackTrigger>
<asp:AsyncPostBackTrigger ControlID="drp_Hospital" EventName="SelectedIndexChanged"></asp:AsyncPostBackTrigger>
<asp:AsyncPostBackTrigger ControlID="btnSearch" EventName="Click"></asp:AsyncPostBackTrigger>
</triggers>
   </asp:UpdatePanel> 
                    </asp:Panel>
                    &nbsp;
                   
                </td>
            </tr>
            <tr align="center">
                <td class="tdfordetail" style="width: 308px; height: 125px" valign="top">
                    &nbsp;<asp:Label ID="lbSMSCOM" runat="server" CssClass="labelDeatail" Text="Message Composer "
                                    Width="136px"></asp:Label>
                                <asp:UpdatePanel id="UpdatePanel3" runat="server">
                                    <contenttemplate>
<asp:TextBox id="txt_SmsComposer" runat="server" Width="169px" Height="66px" CssClass="TextBoxDeatail" MaxLength="8" ReadOnly="True" TextMode="MultiLine" __designer:wfdid="w711"></asp:TextBox> 
</contenttemplate>
                                </asp:UpdatePanel></td>
                <td class="tdfordetail" style="width: 753px; height: 125px" valign="top">
                    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                        <ContentTemplate>
<asp:DataGrid id="dtgParameter" runat="server" Width="231px" BorderColor="White" OnSortCommand="OnColSortSelected" AutoGenerateColumns="False" AllowPaging="True" AllowSorting="True" CellPadding="3" GridLines="None" ShowFooter="True" OnPageIndexChanged="dtgParameter_PageIndexChanged" OnItemDataBound="dtgParameter_ItemDataBound" OnItemCommand="dtgParameter_ItemCommand" meta:resourcekey="dtgppResource1" CellSpacing="1" BackColor="White" BorderWidth="2px" BorderStyle="Ridge">
<FooterStyle BackColor="#C6C3C6" ForeColor="Black" CssClass="gridFooter"></FooterStyle>

<EditItemStyle CssClass="EditItemStyle"></EditItemStyle>

<SelectedItemStyle BackColor="SkyBlue" ForeColor="White" Font-Italic="False" Font-Strikeout="False" Font-Underline="False" Font-Overline="False" Font-Bold="True"></SelectedItemStyle>

<PagerStyle BackColor="#C6C3C6" ForeColor="Black" Wrap="False" HorizontalAlign="Right" Visible="False"></PagerStyle>

<AlternatingItemStyle CssClass="AlternateItemStyle"></AlternatingItemStyle>

<ItemStyle BackColor="#DEDFDE" ForeColor="Black" CssClass="ItemStyle"></ItemStyle>

<HeaderStyle BackColor="#A9DFF7" ForeColor="Black" CssClass="gridHeader" Font-Italic="False" Font-Names="Garamond" Font-Strikeout="False" Font-Underline="False" Font-Overline="False" Font-Bold="False"></HeaderStyle>
<Columns>
<asp:TemplateColumn HeaderText="Add to SMS"><ItemTemplate>
     <asp:CheckBox id="ADDTOSMS" runat="server" AutoPostBack="True" OnCheckedChanged="AddToSMS_CheckedChanged" ></asp:CheckBox>
</ItemTemplate>
</asp:TemplateColumn>
<asp:ButtonColumn HeaderText="SMS" SortExpression="SMS" Visible="False" Text="SMS"></asp:ButtonColumn>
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
</asp:DataGrid> <TABLE style="WIDTH: 99%" class="tdfordetail" cellSpacing=0 cellPadding=0 border=0><TR><TD style="WIDTH: 115%; HEIGHT: 22px; TEXT-ALIGN: right" class="tdfordetail"><STRONG>&nbsp;<SPAN style="FONT-SIZE: 10pt; FONT-FAMILY: Arial">Page :</SPAN> </STRONG><asp:DropDownList id="drpPageCount" runat="server" AutoPostBack="True" OnSelectedIndexChanged="drpPageCount_SelectedIndexChanged" ToolTip="Select page number to view sub parameter details"></asp:DropDownList>&nbsp; <asp:LinkButton id="lnkFirst" runat="server" Width="25px" Font-Size="9pt" Font-Names="Arial" ToolTip="Click to view first page" OnCommand="LinkCommand" CommandName="First">First</asp:LinkButton>&nbsp; <asp:LinkButton id="lnkPr" runat="server" Width="25px" Font-Size="9pt" Font-Names="Arial" ToolTip="Click to view previous page" OnCommand="LinkCommand" CommandName="Prev">Prev</asp:LinkButton>&nbsp; <asp:LinkButton id="lnkNxt" runat="server" Width="25px" Font-Size="9pt" Font-Names="Arial" ToolTip="Click to view next page" OnCommand="LinkCommand" CommandName="Next">Next</asp:LinkButton>&nbsp; <asp:LinkButton id="lnkLast" runat="server" Width="25px" Font-Size="9pt" Font-Names="Arial" ToolTip="Click to view last page" OnCommand="LinkCommand" CommandName="Last">Last</asp:LinkButton>&nbsp;</TD></TR></TABLE><asp:DropDownList id="SelectedItemsForSMS" runat="server" Visible="False"></asp:DropDownList> 
</contenttemplate>
                        <Triggers>
<asp:AsyncPostBackTrigger ControlID="btnSearch" EventName="Click"></asp:AsyncPostBackTrigger>
<asp:AsyncPostBackTrigger ControlID="txt_SmsComposer" EventName="TextChanged"></asp:AsyncPostBackTrigger>
</triggers>
                    </asp:UpdatePanel>
                    &nbsp;</td>
            </tr>
        </table>
    </asp:Panel>
    &nbsp; &nbsp;&nbsp; &nbsp;
    <asp:Panel ID="pnlDetail" runat="server" CssClass="modalPopup" Height="160%" Style="display: none"
        Width="30%">
        <asp:Panel ID="pnlHead" runat="server" CssClass="modalPopupHeader" Height="20px"
            Width="351px">
            <div>
                <span>
                    <asp:Label ID="lblHeader" runat="server" CssClass="labelHead" Font-Bold="True" Text="Parameter Details" Width="310px"></asp:Label></span>&nbsp;</div>
        </asp:Panel>
        <asp:UpdatePanel id="UpdatePanel4" runat="server">
            <contenttemplate>
<TABLE style="WIDTH: 175px" class="tdfordetail" cellSpacing=0 cellPadding=1 border=0><TBODY><TR><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray" colSpan=2>&nbsp;<asp:Label id="lblStatus11" runat="server" Font-Bold="True" CssClass="labelStatus"></asp:Label></TD></TR><TR><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; WIDTH: 97px; HEIGHT: 25px"><asp:Label id="Label1322" runat="server" Width="124px" CssClass="labelDeatail" Text="Contact Person"></asp:Label></TD><TD style="WIDTH: 50px; HEIGHT: 25px"><asp:TextBox id="txt_ContactPerson" runat="server" Width="169px" __designer:dtid="6192449487634450" CssClass="TextBoxDeatail" MaxLength="8" __designer:wfdid="w270"></asp:TextBox></TD></TR><TR><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; WIDTH: 97px; HEIGHT: 25px"><asp:Label id="LabelA1" runat="server" Width="124px" CssClass="labelDeatail" Text="Mobile No."></asp:Label></TD><TD style="WIDTH: 50px; HEIGHT: 25px"><asp:TextBox id="txt_ContactNo" runat="server" Width="169px" __designer:dtid="6192449487634450" CssClass="TextBoxDeatail" MaxLength="8" __designer:wfdid="w273"></asp:TextBox></TD></TR><TR><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; WIDTH: 97px; HEIGHT: 30px" colSpan=1 rowSpan=4><asp:Label id="Label333" runat="server" Width="99px" CssClass="labelDeatail" Text="Address"></asp:Label></TD><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; HEIGHT: 30px" colSpan=2 rowSpan=4><asp:TextBox id="txt_Address" runat="server" Width="169px" Height="31px" __designer:dtid="6192449487634450" CssClass="TextBoxDeatail" MaxLength="8" TextMode="MultiLine" __designer:wfdid="w274"></asp:TextBox></TD></TR><TR></TR><TR></TR><TR></TR><TR><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; WIDTH: 97px; HEIGHT: 21px" colSpan=1 rowSpan=1><asp:Label id="Label15" runat="server" Width="99px" CssClass="labelDeatail" Text="Email ID"></asp:Label></TD><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; HEIGHT: 21px" colSpan=2 rowSpan=1><asp:TextBox id="txt_Email" runat="server" Width="168px" CssClass="TextBoxDeatail"></asp:TextBox></TD></TR><TR><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; WIDTH: 97px; HEIGHT: 21px" colSpan=1 rowSpan=1><asp:Label id="Label4" runat="server" Width="99px" CssClass="labelDeatail" Text="Type" __designer:wfdid="w271"></asp:Label></TD><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; HEIGHT: 21px" colSpan=2 rowSpan=1><asp:DropDownList id="drp_Type" runat="server" Width="174px" CssClass="DrpDownDeatail" AutoPostBack="True"><asp:ListItem>-Select-</asp:ListItem>
<asp:ListItem>For Contact</asp:ListItem>
<asp:ListItem>For Enquiry</asp:ListItem>
</asp:DropDownList></TD></TR><TR><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; WIDTH: 97px; HEIGHT: 21px" colSpan=1 rowSpan=1><asp:Label id="Label5" runat="server" Width="99px" CssClass="labelDeatail" Text="Note" __designer:wfdid="w272"></asp:Label></TD><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; HEIGHT: 21px" colSpan=2 rowSpan=1><asp:TextBox id="txt_Note" runat="server" Width="169px" Height="37px" __designer:dtid="6192449487634450" CssClass="TextBoxDeatail" MaxLength="8" TextMode="MultiLine" __designer:wfdid="w275"></asp:TextBox></TD></TR><TR><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; HEIGHT: 21px" colSpan=2 rowSpan=1></TD></TR></TBODY></TABLE>&nbsp; &nbsp; <asp:HiddenField id="hdnSuppId" runat="server" Value="0"></asp:HiddenField><asp:HiddenField id="hdnModeType" runat="server"></asp:HiddenField><asp:HiddenField id="hdnParameterGroupId" runat="server"></asp:HiddenField><asp:HiddenField id="hdnsearch" runat="server"></asp:HiddenField><asp:HiddenField id="hdnSearchVal" runat="server"></asp:HiddenField> 
</contenttemplate>
        </asp:UpdatePanel>
        <table border="0" cellpadding="0" cellspacing="0" style="width: 42%">
            <tr>
                <td style="width: 328px; height: 40px; text-align: center">
                    <hr style="width: 309px; height: 1px" />
                    &nbsp;<asp:Button ID="OkButton" runat="server" AccessKey="O" CommandName="ClickOK"
                        OnClick="OkButton_Click" Text="OK" Width="61px" />
                    <asp:Button ID="CancelButton" runat="server" AccessKey="N" OnClick="CancelButton_Click"
                        Text="Cancel" /></td>
            </tr>
        </table>
        <p>
            &nbsp;</p>
    </asp:Panel>
    <cc1:ModalPopupExtender ID="ModalPopupExtender" runat="server" BackgroundCssClass="modalBackground"
        CacheDynamicResults="True" CancelControlID="CancelButton" DropShadow="true" OnCancelScript="HideModalPopup()"
        PopupControlID="pnlDetail" PopupDragHandleControlID="pnlHead" TargetControlID="pnlHead">
    </cc1:ModalPopupExtender>
   
  
    <cc1:RoundedCornersExtender ID="RoundedCornersExtender3" runat="server" TargetControlID="Panel3"  Radius ="5" BorderColor ="AliceBlue" >
    </cc1:RoundedCornersExtender>
    <cc1:RoundedCornersExtender ID="RoundedCornersExtender2" runat="server" TargetControlID="Panel2" Radius ="5" BorderColor ="AliceBlue">
    </cc1:RoundedCornersExtender>
</asp:Content>

