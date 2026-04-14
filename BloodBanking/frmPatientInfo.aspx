<%@ Page Language="C#" MasterPageFile="~/MasterPage_Relocare.master" AutoEventWireup="true" CodeFile="frmPatientInfo.aspx.cs" Inherits="frmPatientInfo" Title="Untitled Page" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<script language="javascript" type="text/javascript" src="Javascript/Common.js"></script>
<script language="javascript" type="text/javascript" src="Javascript/PatientValidation.js" ></script>
    <asp:MultiView ID="mltView" runat="server" ActiveViewIndex="1">
        <asp:View ID="vwDetail" runat="server">
                        <asp:ScriptManager id="ScriptManager1" runat="server">
                        </asp:ScriptManager>
            <table border="0" class="tdfordetail" style="width: 100%">
                <tr>
                    <td align="right" class="tdclass" colspan="8">
                    <asp:ImageButton   ID="btnsave" runat="server" AccessKey="A" ImageAlign="AbsMiddle" 
                                                                OnClick="btnsave_Click" ToolTip="Click to add new record" CausesValidation="False" ImageUrl="~/Images/button_submit.jpg" />
                    <asp:ImageButton   ID="btnback" runat="server" AccessKey="A" ImageAlign="AbsMiddle" 
                                                                OnClick="btnback_Click" ToolTip="Click to add new record" CausesValidation="False" ImageUrl="~/Images/Back.jpg" />
                                                                                                                                
                    </td>
                </tr>
                <tr>
                    <td class="tdfordetail" colspan="10" style="background-image: none;
                        height: 11px; background-color: #ccedff">
                        <asp:Label ID="Label3" runat="server" CssClass=" labelDeatail" Font-Bold="True" Height="14px"
                            Text="Sales Invoice  Profile" Width="171px"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td class="tdfordetail" style="text-align: right;">
                        <asp:Label ID="Label17" runat="server" CssClass="labelDeatail" Font-Bold="False"
                            Text="Sales Invoice No" Width="129px"></asp:Label></td>
                    <td class="tdfordetail">
                        <asp:TextBox ID="txt_SalesInvoiceNo" runat="server" Enabled="False"></asp:TextBox></td>
                    <td class="tdclass" style="text-align: right;">
                        <asp:Label ID="Label16" runat="server" CssClass="labelDeatail" Font-Bold="False"
                            Text="Sales Invoice Date" Width="114px"></asp:Label></td>
                    <td class="tdclass" colspan="4">
                        &nbsp;&nbsp;
                        <asp:TextBox ID="txt_salesInvoiceDate" runat="server" CssClass="TextBoxDeatail" TabIndex="12"
                            Width="107px"></asp:TextBox><asp:Image ID="Image11" runat="server" Height="19px" ImageUrl="~/Images/cal.gif"
                            Width="25px" /><cc1:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="txt_salesInvoiceDate">
                        </cc1:CalendarExtender>
                    </td>
                </tr>
                <tr>
                    <td class="tdfordetail" style="height: 21px; text-align: right;">
                        <asp:Label ID="Label10" runat="server" CssClass="labelDeatail" Font-Bold="False"
                            Text="Sales Invoice Amount" Width="129px"></asp:Label></td>
                    <td class="tdfordetail" style="height: 21px">
                        <asp:TextBox ID="txt_TotalInvoiceAmount" runat="server"></asp:TextBox></td>
                    <td class="tdfordetail" style="height: 21px; text-align: right;">
                        <asp:LinkButton ID="btn_L_AddPatientDetails" runat="server" BorderColor="Blue" Font-Size="Small"
                            ForeColor="Blue" OnClick="btn_L_AddPatientDetails_Click" Width="114px">Add Patient Details</asp:LinkButton></td>
                    <td class="tdfordetail" colspan="4" style="height: 21px">
                        &nbsp;&nbsp;
                        <asp:LinkButton ID="btn_PatientUpdate" runat="server" BorderColor="Blue" Font-Size="Small"
                            ForeColor="Blue" OnClick="btn_PatientUpdate_Click" Width="114px" Enabled="False">Update Patient </asp:LinkButton><br />
                    </td>
                </tr>
                <tr>
                    <td class="tdfordetail" style="text-align: right;">
                        </td>
                    <td class="tdfordetail">
                        </td>
                    <td class="tdfordetail" style="text-align: right;">
                        <asp:LinkButton ID="LinkButton1" runat="server" BorderColor="Blue" Font-Size="Small"
                            ForeColor="Blue" OnClick="LinkButton1_Click" Width="114px" style="text-align: left" Enabled="False">Add Details</asp:LinkButton></td>
                    <td class="tdfordetail" colspan="4">
                        <asp:Label ID="lbPatientMsg" runat="server" Visible="False"></asp:Label></td>
                </tr>
            </table>
            <asp:Panel ID="pnlDetail" runat="server" CssClass="modalPopup" Height="160%" Style="display: none"
                Width="30%">
                <asp:Panel ID="pnlHead" runat="server" CssClass="modalPopupHeader" Height="20px"
                    Width="351px">
                    <div>
                        <span>
                            <asp:Label ID="lblHeader" runat="server" CssClass="labelHead" Font-Bold="True" Text="Sales Item Details"></asp:Label></span>&nbsp;</div>
                </asp:Panel>
                <asp:UpdatePanel id="UpdatePanel2" runat="server">
                    <contenttemplate>
<TABLE style="WIDTH: 175px" class="tdfordetail" cellSpacing=0 cellPadding=1 border=0><TBODY><TR><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray" colSpan=2>&nbsp;<asp:Label id="lblStatus" runat="server" Font-Bold="True" CssClass="labelStatus" __designer:wfdid="w158"></asp:Label></TD></TR><TR><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; WIDTH: 97px; HEIGHT: 25px"><asp:Label id="Label1322" runat="server" Width="124px" Text="Blood Group Type" CssClass="labelDeatail" __designer:wfdid="w159"></asp:Label></TD><TD style="WIDTH: 50px; HEIGHT: 25px"><asp:DropDownList id="drp_BloodGroup_Type" runat="server" Width="174px" CssClass="DrpDownDeatail" __designer:wfdid="w160" AutoPostBack="True" OnSelectedIndexChanged="drp_BloodGroup_Type_SelectedIndexChanged" DataValueField="BGTypeID" DataTextField="BGType"><asp:ListItem>-Select-</asp:ListItem>
</asp:DropDownList></TD></TR><TR><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; WIDTH: 97px; HEIGHT: 25px"><asp:Label id="LabelA1" runat="server" Width="124px" Text="Blood Group Name" CssClass="labelDeatail" __designer:wfdid="w161"></asp:Label></TD><TD style="WIDTH: 50px; HEIGHT: 25px"><asp:DropDownList id="drp_BloodGroup_Name_List" runat="server" Width="174px" CssClass="DrpDownDeatail" __designer:wfdid="w162" AutoPostBack="True" OnSelectedIndexChanged="drp_BloodGroup_Name_List_SelectedIndexChanged" DataValueField="Blood_Name" DataTextField="Blood_Name" AppendDataBoundItems="True"><asp:ListItem>-Select-</asp:ListItem>
</asp:DropDownList></TD></TR><TR><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; WIDTH: 97px; HEIGHT: 21px" colSpan=1 rowSpan=4><asp:Label id="Label333" runat="server" Width="99px" Text="Batch ID" CssClass="labelDeatail" __designer:wfdid="w163"></asp:Label></TD><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; HEIGHT: 21px" colSpan=2 rowSpan=4><asp:DropDownList id="drp_Batch_ID" runat="server" Width="174px" CssClass="DrpDownDeatail" __designer:wfdid="w164" AutoPostBack="True" OnSelectedIndexChanged="drp_Batch_ID_SelectedIndexChanged" DataValueField="Stock_ID" DataTextField="Batch_ID"><asp:ListItem>-Select-</asp:ListItem>
</asp:DropDownList></TD></TR><TR></TR><TR></TR><TR></TR><TR><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; WIDTH: 97px; HEIGHT: 21px" colSpan=1 rowSpan=1><asp:Label id="Label15" runat="server" Width="99px" Text="Segement No" CssClass="labelDeatail" __designer:wfdid="w165"></asp:Label></TD><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; HEIGHT: 21px" colSpan=2 rowSpan=1><asp:TextBox id="txt_SegmentNo" runat="server" Width="168px" CssClass="TextBoxDeatail" Enabled="False" __designer:wfdid="w166"></asp:TextBox></TD></TR><TR><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; WIDTH: 97px; HEIGHT: 21px" colSpan=1 rowSpan=1><asp:Label id="LabelAQ2" runat="server" Width="99px" Text="Blood Group Qty" CssClass="labelDeatail" __designer:wfdid="w167"></asp:Label></TD><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; HEIGHT: 21px" colSpan=2 rowSpan=1><asp:TextBox id="txt_BloodGroupQty" runat="server" Width="168px" CssClass="TextBoxDeatail" Enabled="False" __designer:wfdid="w168"></asp:TextBox></TD></TR><TR><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; WIDTH: 97px; HEIGHT: 21px" colSpan=1 rowSpan=1><asp:Label id="Label4" runat="server" Width="99px" Text="Blood Group Unit" CssClass="labelDeatail" __designer:wfdid="w169"></asp:Label></TD><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; HEIGHT: 21px" colSpan=2 rowSpan=1><asp:DropDownList id="drp_BloodGroupQTYUnit" runat="server" Width="174px" CssClass="DrpDownDeatail" Enabled="False" __designer:wfdid="w170"><asp:ListItem>ml</asp:ListItem>
</asp:DropDownList></TD></TR><TR><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; WIDTH: 97px; HEIGHT: 21px" colSpan=1 rowSpan=1><asp:Label id="LabelQ9" runat="server" Width="99px" Text="Packet Rate" CssClass="labelDeatail" __designer:wfdid="w173"></asp:Label></TD><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; HEIGHT: 21px" colSpan=2 rowSpan=1><asp:TextBox id="txt_BloodGroupRate" runat="server" Width="168px" CssClass="TextBoxDeatail" Enabled="False" __designer:wfdid="w174"></asp:TextBox></TD></TR><TR><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; WIDTH: 97px; HEIGHT: 21px" colSpan=1 rowSpan=1><asp:Label id="LabelQ7" runat="server" Width="99px" Text="Blood Packing Date" CssClass="labelDeatail" __designer:wfdid="w177"></asp:Label></TD><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; HEIGHT: 21px" colSpan=2 rowSpan=1><asp:TextBox id="txt_BloodPakingDate" runat="server" Width="119px" CssClass="TextBoxDeatail" CausesValidation="True" Enabled="False" __designer:wfdid="w178" ValidationGroup="DateValidation"></asp:TextBox> <asp:Image id="Image1" runat="server" Width="25px" ImageUrl="~/Images/cal.gif" Height="19px" __designer:wfdid="w179"></asp:Image> <cc1:CalendarExtender id="CalendarExtender11" runat="server" TargetControlID="txt_BloodPakingDate" __designer:wfdid="w180"></cc1:CalendarExtender> </TD></TR><TR><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; WIDTH: 97px; HEIGHT: 21px" colSpan=1 rowSpan=1><asp:Label id="LabelQ8" runat="server" Width="99px" Text="Blood Expiry Date" CssClass="labelDeatail" __designer:wfdid="w181"></asp:Label></TD><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; HEIGHT: 21px" colSpan=2 rowSpan=1><asp:TextBox id="txt_BloodExpiryDate" runat="server" Width="119px" CssClass="TextBoxDeatail" CausesValidation="True" Enabled="False" __designer:wfdid="w182" ValidationGroup="DateValidation"></asp:TextBox> <asp:Image id="Image2" runat="server" Width="25px" ImageUrl="~/Images/cal.gif" Height="19px" __designer:wfdid="w183"></asp:Image> <cc1:CalendarExtender id="CalendarExtender2" runat="server" TargetControlID="txt_BloodExpiryDate" __designer:wfdid="w184"></cc1:CalendarExtender>&nbsp; </TD></TR><TR><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; WIDTH: 97px; HEIGHT: 21px" colSpan=1 rowSpan=1><asp:Label id="LabelQ12" runat="server" Width="99px" Text="Sales Entry Date" CssClass="labelDeatail" __designer:wfdid="w185"></asp:Label></TD><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; HEIGHT: 21px" colSpan=2 rowSpan=1><asp:TextBox id="txt_SalesEntryDate" runat="server" Width="119px" CssClass="TextBoxDeatail" __designer:wfdid="w186"></asp:TextBox><asp:Image id="Image3" runat="server" Width="25px" ImageUrl="~/Images/cal.gif" Height="19px" __designer:wfdid="w187"></asp:Image><cc1:CalendarExtender id="CalendarExtender3" runat="server" TargetControlID="txt_SalesEntryDate" __designer:wfdid="w188"></cc1:CalendarExtender> </TD></TR><TR><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; WIDTH: 97px; HEIGHT: 21px" colSpan=1 rowSpan=1></TD><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; HEIGHT: 21px" colSpan=2 rowSpan=1><asp:CheckBox id="chkApplyCharges" runat="server" Text="Apply Charges" CssClass="labelDeatail" __designer:wfdid="w189" OnCheckedChanged="chkApplyCharges_CheckedChanged"></asp:CheckBox></TD></TR><TR><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; HEIGHT: 21px" colSpan=2 rowSpan=1></TD></TR></TBODY></TABLE>&nbsp; &nbsp; <asp:HiddenField id="hdnSuppId" runat="server" __designer:wfdid="w190" Value="0"></asp:HiddenField><asp:HiddenField id="hdnModeType" runat="server" __designer:wfdid="w191"></asp:HiddenField><asp:HiddenField id="hdnParameterGroupId" runat="server" __designer:wfdid="w192"></asp:HiddenField><asp:HiddenField id="hdnsearch" runat="server" __designer:wfdid="w193"></asp:HiddenField><asp:HiddenField id="hdnSearchVal" runat="server" __designer:wfdid="w194"></asp:HiddenField> 
</contenttemplate>
                </asp:UpdatePanel>
                <table border="0" cellpadding="0" cellspacing="0" style="width: 42%">
                    <tr>
                        <td style="width: 328px; height: 40px; text-align: center">
                            <hr style="width: 282px; height: 1px" />
                            
                            <asp:ImageButton   ID="OkButton" runat="server" AccessKey="A" ImageAlign="AbsMiddle" 
                                                                OnClick="OkButton_Click" ToolTip="Click to add new record" CausesValidation="False" ImageUrl="~/Images/Ok.jpg" />
                            <asp:Button ID="CancelButton" runat="server" AccessKey="N" OnClick="CancelButton_Click"
                                Text="Cancel" /></td>
                    </tr>
                    <tr>
                        <td style="width: 328px; height: 40px; text-align: center">
                            <asp:Label ID="Label5" runat="server" CssClass="labelDeatail" Text="Packet Qty" Visible="False"
                                Width="99px"></asp:Label><asp:TextBox ID="txt_PacketQty" runat="server" CssClass="TextBoxDeatail"
                                    Visible="False" Width="168px"></asp:TextBox><asp:Label ID="LabelQ6" runat="server"
                                        CssClass="labelDeatail" Text="Packet Unit" Visible="False" Width="99px"></asp:Label><asp:DropDownList
                                            ID="drp_PacketUnit" runat="server" CssClass="DrpDownDeatail" Visible="False"
                                            Width="174px">
                                            <asp:ListItem>No.</asp:ListItem>
                                            <asp:ListItem>Nos.</asp:ListItem>
                                        </asp:DropDownList></td>
                    </tr>
                </table>
                <p>
                    &nbsp;</p>
            </asp:Panel>
            &nbsp; &nbsp;&nbsp;
            <cc1:ModalPopupExtender ID="ModalPopupExtender" runat="server" BackgroundCssClass="modalBackground"
                CacheDynamicResults="True" CancelControlID="CancelButton" DropShadow="true" OnCancelScript="HideModalPopup()"
                PopupControlID="pnlDetail" PopupDragHandleControlID="pnlHead" TargetControlID="pnlHead">
            </cc1:ModalPopupExtender>
            &nbsp;
            <asp:UpdatePanel id="UpdatePanel12" runat="server">
                <contenttemplate>
<asp:DataGrid id="dtgSalesDetails" runat="server" CssClass="datagrid" __designer:wfdid="w199" meta:resourcekey="dtgppResource1" OnSortCommand="OnColSortSelected" AllowSorting="True" GridLines="None" ShowFooter="True" OnPageIndexChanged="dtgSalesDetails_PageIndexChanged" OnItemDataBound="dtgSalesDetails_ItemDataBound" OnItemCommand="dtgSalesDetails_ItemCommand" AllowPaging="True" AutoGenerateColumns="False" CellPadding="0">
<FooterStyle CssClass="gridFooter"></FooterStyle>

<EditItemStyle CssClass="EditItemStyle"></EditItemStyle>

<SelectedItemStyle CssClass="SelectedItemStyle"></SelectedItemStyle>

<PagerStyle Mode="NumericPages" Wrap="False" Font-Italic="False" Font-Strikeout="False" Font-Underline="False" Font-Overline="False" Font-Bold="False" Visible="False"></PagerStyle>

<AlternatingItemStyle CssClass="AlternateItemStyle"></AlternatingItemStyle>

<ItemStyle CssClass="ItemStyle"></ItemStyle>

<HeaderStyle ForeColor="White" CssClass="gridHeader"></HeaderStyle>
<Columns>
<asp:TemplateColumn HeaderText="Edit"><ItemTemplate>
                               <asp:ImageButton ID="imgEditButton" runat="server" AccessKey="E" CausesValidation="False"
                                   CommandName="Select" ImageUrl="~/Images/icon-pencil.gif" meta:resourcekey="imgEditButtonResource1" />&nbsp;
                           
</ItemTemplate>

<HeaderStyle Width="5%"></HeaderStyle>
</asp:TemplateColumn>
<asp:TemplateColumn HeaderText="Delete"><ItemTemplate>
                               <asp:ImageButton ID="imgDeleteButton" runat="server" AccessKey="D" CausesValidation="False"
                                   CommandName="Delete" ImageUrl="~/Images/icon-delete.gif" meta:resourcekey="imgDeleteResource1" />
                           
</ItemTemplate>

<HeaderStyle Width="5%"></HeaderStyle>
</asp:TemplateColumn>
<asp:BoundColumn DataField="SrNo" HeaderText="SR No" SortExpression="SrNo" Visible="False"></asp:BoundColumn>
<asp:BoundColumn DataField="BGTypeID" HeaderText="BGTypeID" SortExpression="BGTypeID" Visible="False"></asp:BoundColumn>
<asp:BoundColumn DataField="BGTypeName" HeaderText="BGTypeName" SortExpression="BGTypeName"></asp:BoundColumn>
<asp:BoundColumn DataField="C_Batch_ID" HeaderText="Batch ID" SortExpression="C_Batch_ID"></asp:BoundColumn>
<asp:BoundColumn DataField="C_SegmentNo" HeaderText="SegmentNo" SortExpression="C_SegmentNo"></asp:BoundColumn>
<asp:BoundColumn DataField="CBloodGroup_Name" HeaderText="BloodGroup Name" SortExpression="CBloodGroup_Name"></asp:BoundColumn>
<asp:BoundColumn DataField="CBloodGroup_Qty" HeaderText="BloodGroup Qty" SortExpression="CBloodGroup_Qty"></asp:BoundColumn>
<asp:BoundColumn DataField="CBloodGroup_Qty_Unit" HeaderText="BloodGroup Qty Unit" SortExpression="CBloodGroup_Qty_Unit"></asp:BoundColumn>
<asp:BoundColumn DataField="CBloodGroup_Packet_Qty" HeaderText="BloodGroup Packet Qty" SortExpression="CBloodGroup_Packet_Qty"></asp:BoundColumn>
<asp:BoundColumn DataField="CBloodGroup_Packet_Unit" HeaderText="BloodGroup Packet Unit" SortExpression="CBloodGroup_Packet_Unit"></asp:BoundColumn>
<asp:BoundColumn DataField="CBloodGroup_Rate" HeaderText="BloodGroup Rate" SortExpression="CBloodGroup_Rate"></asp:BoundColumn>
<asp:BoundColumn DataField="C_Packing_Date" HeaderText="Packing Date" SortExpression="C_Packing_Date"></asp:BoundColumn>
<asp:BoundColumn DataField="C_Expriy_Date" HeaderText="Expriy Date" SortExpression="C_Expriy_Date"></asp:BoundColumn>
<asp:BoundColumn DataField="C_Sales_Entry_Date" HeaderText="Sales Entry Date" SortExpression="C_Sales_Entry_Date"></asp:BoundColumn>
<asp:BoundColumn DataField="C_Remarks" HeaderText="Remarks" SortExpression="C_Remarks"></asp:BoundColumn>
<asp:BoundColumn DataField="C_UserID" HeaderText="UserID" SortExpression="C_UserID" Visible="False"></asp:BoundColumn>
</Columns>
</asp:DataGrid> <asp:DataGrid id="dtgSalesDetailsEdit" runat="server" CssClass="datagrid" __designer:wfdid="w200" meta:resourcekey="dtgppResource1" OnSortCommand="OnColSortSelected" AllowSorting="True" GridLines="None" ShowFooter="True" OnPageIndexChanged="dtgPurchaseDetailsEdit_PageIndexChanged" OnItemDataBound="dtgPurchaseDetailsEdit_ItemDataBound" OnItemCommand="dtgSalesDetailsEdit_ItemCommand" AllowPaging="True" AutoGenerateColumns="False" CellPadding="0">
<FooterStyle CssClass="gridFooter"></FooterStyle>

<EditItemStyle CssClass="EditItemStyle"></EditItemStyle>

<SelectedItemStyle CssClass="SelectedItemStyle"></SelectedItemStyle>

<PagerStyle Mode="NumericPages" Wrap="False" Font-Italic="False" Font-Strikeout="False" Font-Underline="False" Font-Overline="False" Font-Bold="False" Visible="False"></PagerStyle>

<AlternatingItemStyle CssClass="AlternateItemStyle"></AlternatingItemStyle>

<ItemStyle CssClass="ItemStyle"></ItemStyle>

<HeaderStyle ForeColor="White" CssClass="gridHeader"></HeaderStyle>
<Columns>
<asp:TemplateColumn HeaderText="Edit"><ItemTemplate>
                               <asp:ImageButton ID="imgEditButton" runat="server" AccessKey="E" CausesValidation="False"
                                   CommandName="Select" ImageUrl="~/Images/icon-pencil.gif" meta:resourcekey="imgEditButtonResource1" />&nbsp;
                           
</ItemTemplate>

<HeaderStyle Width="5%"></HeaderStyle>
</asp:TemplateColumn>
<asp:TemplateColumn HeaderText="Delete"><ItemTemplate>
                               <asp:ImageButton ID="imgDeleteButton" runat="server" AccessKey="D" CausesValidation="False"
                                   CommandName="Delete" ImageUrl="~/Images/icon-delete.gif" meta:resourcekey="imgDeleteResource1" />
                           
</ItemTemplate>

<HeaderStyle Width="5%"></HeaderStyle>
</asp:TemplateColumn>
<asp:BoundColumn DataField="SrNo" HeaderText="SrNo" SortExpression="SrNo" Visible="False"></asp:BoundColumn>
<asp:BoundColumn DataField="H_Sales_ID" HeaderText="H_Sales_ID" SortExpression="H_Sales_ID" Visible="False"></asp:BoundColumn>
<asp:BoundColumn DataField="C_Cust_ID" HeaderText="C_Cust_ID" SortExpression="C_Cust_ID" Visible="False"></asp:BoundColumn>
<asp:BoundColumn DataField="C_Batch_ID" HeaderText="C_Batch_ID" SortExpression="C_Batch_ID" Visible="False"></asp:BoundColumn>
<asp:BoundColumn DataField="CBloodGroup_Name" HeaderText="BloodGroup Name" SortExpression="CBloodGroup_Name"></asp:BoundColumn>
<asp:BoundColumn DataField="CBloodGroup_Qty" HeaderText="BloodGroup Qty" SortExpression="CBloodGroup_Qty"></asp:BoundColumn>
<asp:BoundColumn DataField="CBloodGroup_Qty_Unit" HeaderText="BloodGroup Qty Unit" SortExpression="CBloodGroup_Qty_Unit"></asp:BoundColumn>
<asp:BoundColumn DataField="CBloodGroup_Packet_Qty" HeaderText="BloodGroup Packet Qty" SortExpression="CBloodGroup_Packet_Qty" Visible="False"></asp:BoundColumn>
<asp:BoundColumn DataField="CBloodGroup_Packet_Unit" HeaderText="BloodGroup Packet  Unit" SortExpression="CBloodGroup_Packet_Unit" Visible="False"></asp:BoundColumn>
<asp:BoundColumn DataField="CBloodGroup_Rate" HeaderText="BloodGroup Rate" SortExpression="CBloodGroup_Rate"></asp:BoundColumn>
<asp:BoundColumn DataField="C_Packing_Date" HeaderText="Packing Date" SortExpression="C_Packing_Date"></asp:BoundColumn>
<asp:BoundColumn DataField="C_Expriy_Date" HeaderText="Expriy Date" SortExpression="C_Expriy_Date"></asp:BoundColumn>
<asp:BoundColumn DataField="C_Sales_Entry_Date" HeaderText="Sales Entry Date" SortExpression="C_Sales_Entry_Date"></asp:BoundColumn>
<asp:BoundColumn DataField="C_Remarks" HeaderText="Remarks" SortExpression="C_Remarks"></asp:BoundColumn>
<asp:BoundColumn DataField="C_UserID" HeaderText="UserID" SortExpression="C_UserID" Visible="False"></asp:BoundColumn>
<asp:BoundColumn DataField="Stock_ID" HeaderText="Stock_ID" SortExpression="Stock_ID" Visible="False"></asp:BoundColumn>
</Columns>
</asp:DataGrid> 
</contenttemplate>
            </asp:UpdatePanel>
        </asp:View>
        &nbsp;
        <asp:View ID="vwMaster" runat="server">

            <script language="javascript" src="javascript/item.js" type="text/javascript"></script>

            <script language="javascript" src="javascript/Supplier.js" type="text/javascript"></script>

            <script language="javascript" type="text/javascript">
        function ConfirmOnDelete(item)
        {
          if (confirm("The following Record will be Deleted: " + item + " Continue?")==true)
            return true;
          else
            return false;
        }
        
        function ConfirmOnEdit(item)
        {
          if (confirm("The following Record will be Edited: " + item + " Continue?")==true)
            return true;
          else
            return false;
        }
        
      
	
            </script>

            <table style="width: 100%">
                <tr>
                    <td class="tdclass" colspan="3" style="background-image: none; width: 852px; height: 17px;
                        background-color: #ccedff">
                        <asp:Label ID="Label22" runat="server" CssClass="labelDeatail" Font-Bold="True" Height="20px"
                            Text="Patient  Registration Form" Width="203px"></asp:Label></td>
                </tr>
                <tr>
                    <td align="center" class="tdclass" colspan="3" style="height: 23px; text-align: right">
                        <asp:ImageButton   ID="btnaddnew" runat="server" AccessKey="A" ImageAlign="AbsMiddle" 
                                                                OnClick="btnaddnew_Click" ToolTip="Click to add new record" CausesValidation="False" ImageUrl="~/Images/add_new.jpg" />
                      
                        <asp:DataGrid ID="dtgSalesMaster" runat="server" AllowPaging="True" AllowSorting="True"
                            AutoGenerateColumns="False" CellPadding="0" CssClass="datagrid" GridLines="None"
                            meta:resourcekey="dtgppResource1" OnInit="dtgSalesMaster_Init" OnItemCommand="dtgSalesMaster_ItemCommand"
                            OnItemDataBound="dtgSalesMaster_ItemDataBound" OnPageIndexChanged="dtgSalesMaster_PageIndexChanged"
                            OnSelectedIndexChanged="dtgSalesMaster_SelectedIndexChanged" OnSortCommand="dtgPurchaseMaster_SortCommand"
                            ShowFooter="True">
                            <FooterStyle CssClass="gridFooter" />
                            <EditItemStyle CssClass="EditItemStyle" />
                            <SelectedItemStyle CssClass="SelectedItemStyle" />
                            <PagerStyle Font-Bold="False" Font-Italic="False" Font-Overline="False" Font-Strikeout="False"
                                Font-Underline="False" Mode="NumericPages" Visible="False" Wrap="False" />
                            <AlternatingItemStyle CssClass="AlternateItemStyle" />
                            <ItemStyle CssClass="ItemStyle" />
                            <HeaderStyle CssClass="gridHeader" ForeColor="White" />
                            <Columns>
                                <asp:TemplateColumn HeaderText="Edit">
                                    <ItemTemplate>
                                        <asp:ImageButton ID="imgEditButton" runat="server" AccessKey="E" CausesValidation="False"
                                            CommandName="Select" ImageUrl="~/Images/icon-pencil.gif" meta:resourcekey="imgEditButtonResource1" />&nbsp;
                                    </ItemTemplate>
                                    <HeaderStyle Width="5%" />
                                </asp:TemplateColumn>
                                <asp:TemplateColumn HeaderText="Delete">
                                    <ItemTemplate>
                                        <asp:ImageButton ID="imgDeleteButton" runat="server" AccessKey="D" CausesValidation="False"
                                            CommandName="Delete" ImageUrl="~/Images/icon-delete.gif" meta:resourcekey="imgDeleteResource1" />
                                    </ItemTemplate>
                                    <HeaderStyle Width="5%" />
                                </asp:TemplateColumn>
                                <asp:BoundColumn DataField="Sales_ID" HeaderText="Sales_ID" SortExpression="Sales_ID" Visible="False">
                                </asp:BoundColumn>
                                <asp:BoundColumn DataField="H_Sales_ID" HeaderText="H_Sales_ID" SortExpression="H_Sales_ID" Visible="False">
                                </asp:BoundColumn>
                                <asp:BoundColumn DataField="Customer_ID" HeaderText="Customer_ID" SortExpression="Customer_ID" Visible="False">
                                </asp:BoundColumn>
                                <asp:BoundColumn DataField="Customer_Name" HeaderText="Patient Name" SortExpression="Customer_Name">
                                </asp:BoundColumn>
                                <asp:BoundColumn DataField="C_Hos_Lab_BloodBank_ID" HeaderText="Hos/Lab/BloodBank_ID"
                                    SortExpression="C_Hos_Lab_BloodBank_ID" Visible="False"></asp:BoundColumn>
                                <asp:BoundColumn DataField="C_Hos_Lab_BloodBank_Name" HeaderText="BloodBank Name"
                                    SortExpression="C_Hos_Lab_BloodBank_Name"></asp:BoundColumn>
                                <asp:BoundColumn DataField="Sales_Date" HeaderText="Sales Date" SortExpression="Sales_Date">
                                </asp:BoundColumn>
                                <asp:BoundColumn DataField="Total_SalesPrice" HeaderText="Total Price" SortExpression="Total_SalesPrice">
                                </asp:BoundColumn>
                                <asp:BoundColumn DataField="Remarks" HeaderText="Remarks" SortExpression="Remarks"></asp:BoundColumn>
                                <asp:BoundColumn DataField="Sales_EntryDate" HeaderText="Sales Entry Date" SortExpression="Sales_EntryDate">
                                </asp:BoundColumn>
                                <asp:BoundColumn DataField="Customer_Type" HeaderText="Customer Type" SortExpression="Customer_Type">
                                </asp:BoundColumn>
                                <asp:BoundColumn DataField="User_Name" HeaderText="User Name" SortExpression="User_Name">
                                </asp:BoundColumn>
                            </Columns>
                        </asp:DataGrid></td>
                </tr>
            </table>
        </asp:View>
        <asp:View ID="vwvPatientDetails" runat="server">
            <table border="0" class="tdfordetail" style="width: 100%">
                <tr>
                    <td align="right" class="tdclass" colspan="8" style="height: 49px">
                    <asp:ImageButton   ID="btnSavePatientDetails" runat="server" AccessKey="A" ImageAlign="AbsMiddle" 
                                                                OnClick="btnSavePatientDetails_Click" ToolTip="Click to add new record" CausesValidation="False" ImageUrl="~/Images/button_submit.jpg" />
                                                                
                       <asp:ImageButton   ID="btnBackToHeader" runat="server" AccessKey="A" ImageAlign="AbsMiddle" 
                                                                OnClick="btnBackToHeader_Click" ToolTip="Click to add new record" CausesValidation="False" ImageUrl="~/Images/Back.jpg" />
                      
                    </td>
                </tr>
                <tr>
                    <td class="tdfordetail" colspan="10" style="background-image: none; width: 698px;
                        height: 17px; background-color: #ccedff">
                        <asp:Label ID="Label111A" runat="server" CssClass=" labelDeatail" Font-Bold="True"
                            Height="14px" Text="Patient Persnol Information" Width="171px"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td class="tdfordetail" style="width: 137px; height: 26px">
                        &nbsp;<asp:Label ID="Label13" runat="server" CssClass="labelDeatail" Text="Patient's Name"
                            Width="98px"></asp:Label></td>
                    <td class="tdfordetail" style="width: 240px; height: 26px">
                        <asp:TextBox ID="txt_PatientName" runat="server" CssClass="TextBoxDeatail" Height="37px"
                            TextMode="MultiLine"></asp:TextBox></td>
                    <td class="tdclass" style="width: 125px; height: 26px">
                        <asp:Label ID="Label1" runat="server" CssClass="labelDeatail" Text="Address" Width="96px"></asp:Label></td>
                    <td class="tdclass" colspan="4" style="width: 208px; height: 26px">
                        <asp:TextBox ID="txt_PatientAddress" runat="server" CssClass="TextBoxDeatail" Height="37px"
                            TextMode="MultiLine"></asp:TextBox></td>
                </tr>
                <tr>
                    <td class="tdfordetail" style="width: 137px">
                        <asp:Label ID="Label2" runat="server" CssClass="labelDeatail" Text="Sex" Width="99px"></asp:Label></td>
                    <td class="tdfordetail" colspan="1" style="width: 240px; height: 20px">
                        <asp:DropDownList ID="drp_Sex" runat="server" Width="171px">
                            <asp:ListItem>Male</asp:ListItem>
                            <asp:ListItem>Female</asp:ListItem>
                        </asp:DropDownList></td>
                    <td class="tdclass" colspan="1" style="width: 125px; height: 20px">
                        <asp:Label ID="LabeAl5" runat="server" CssClass="labelDeatail" Text="Hemglobin" Width="99px"></asp:Label></td>
                    <td class="tdfordetail" style="width: 186px; height: 20px">
                        <asp:TextBox ID="txt_PatientHB" runat="server" CssClass="TextBoxDeatail" Width="168px"></asp:TextBox></td>
                </tr>
                <tr>
                    <td class="tdfordetail" style="width: 137px; height: 20px">
                        <asp:Label ID="LabelA4" runat="server" CssClass="labelDeatail" Text="Age" Width="99px"></asp:Label></td>
                    <td class="tdfordetail" style="width: 240px; height: 20px">
                        <asp:TextBox ID="txt_PatientAge" runat="server" CssClass="TextBoxDeatail" MaxLength="3"
                            Width="168px"></asp:TextBox></td>
                    <td class="tdfordetail" style="width: 125px; height: 20px">
                        <asp:Label ID="Label9" runat="server" CssClass="labelDeatail" Text="Ward No." Width="99px"></asp:Label></td>
                    <td class="tdfordetail" colspan="4" style="width: 208px; height: 20px">
                        <asp:TextBox ID="txt_PatientWardNo" runat="server" CssClass="TextBoxDeatail" Width="168px"></asp:TextBox></td>
                </tr>
                <tr>
                    <td class="tdfordetail" style="width: 137px; height: 20px">
                        <asp:Label ID="Label7" runat="server" CssClass="labelDeatail" Text="Indoor Reg. No."
                            Width="99px"></asp:Label></td>
                    <td class="tdfordetail" style="width: 240px; height: 20px">
                        <asp:TextBox ID="txt_PatientIndoorRegNo" runat="server" CssClass="TextBoxDeatail"
                            Width="168px"></asp:TextBox></td>
                    <td class="tdfordetail" style="width: 125px; height: 20px">
                        <asp:Label ID="Label6" runat="server" CssClass="labelDeatail" Text="Bed No." Width="99px"></asp:Label></td>
                    <td class="tdfordetail" colspan="4" style="width: 208px; height: 20px">
                        <asp:TextBox ID="txt_PatientBedNo" runat="server" CssClass="TextBoxDeatail" Width="168px"></asp:TextBox></td>
                </tr>
                <tr>
                    <td class="tdfordetail" style="width: 137px; height: 20px">
                        <asp:Label ID="Label12" runat="server" CssClass="labelDeatail" Text="Diagonosis"
                            Width="64px"></asp:Label></td>
                    <td class="tdfordetail" style="width: 240px; height: 20px">
                        <asp:TextBox ID="txt_PatientDiagonosis" runat="server" CssClass="TextBoxDeatail"
                            Width="168px"></asp:TextBox></td>
                    <td class="tdfordetail" style="width: 125px; height: 20px">
                        <asp:Label ID="Label8" runat="server" CssClass="labelDeatail" Text="Doctor's Name"
                            Width="99px"></asp:Label></td>
                    <td class="tdfordetail" colspan="4" style="width: 208px; height: 20px">
                        <asp:TextBox ID="txt_PatientDoctorsName" runat="server" CssClass="TextBoxDeatail"
                            Width="168px"></asp:TextBox></td>
                </tr>
                <tr>
                    <td class="tdfordetail" style="width: 137px; height: 20px">
                        <asp:Label ID="Label14" runat="server" CssClass="labelDeatail" Text="Mobile No."
                            Width="99px"></asp:Label></td>
                    <td class="tdfordetail" style="width: 240px; height: 20px">
                        <asp:TextBox ID="txt_PatientMobNo" runat="server" CssClass="TextBoxDeatail" Width="168px"></asp:TextBox></td>
                    <td class="tdfordetail" style="width: 125px; height: 20px">
                        <asp:Label ID="Label11" runat="server" CssClass="labelDeatail" Text="Remark" Width="64px"></asp:Label></td>
                    <td class="tdfordetail" colspan="4" style="width: 208px; height: 20px">
                        <asp:TextBox ID="txt_PatientRemark" runat="server" CssClass="TextBoxDeatail" TextMode="MultiLine"
                            Width="168px"></asp:TextBox></td>
                </tr>
            </table>
        </asp:View>
    </asp:MultiView>
</asp:Content>

