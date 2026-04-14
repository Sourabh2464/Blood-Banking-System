<%@ Page Language="C#" MasterPageFile="~/MasterPage_Relocare.master" AutoEventWireup="true" CodeFile="Donor.aspx.cs" Inherits="Donor" Title="Untitled Page" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<script language="javascript" type="text/javascript" src="Javascript/Common.js"></script>
<script language="javascript" type="text/javascript" src="Javascript/DonorValidation.js"></script>

    <asp:MultiView ID="mltView" runat="server" ActiveViewIndex="1">
        <asp:View ID="vwDetail" runat="server">
            &nbsp;<table border="0" class="tdfordetail" style="width: 100%">
                <tr>
                    <td align="right" class="tdclass" colspan="9">
                        <asp:ScriptManager id="ScriptManager1" runat="server">
                        </asp:ScriptManager>
                        <asp:ImageButton   ID="btnsave" runat="server" AccessKey="A" ImageAlign="AbsMiddle" 
                                                                OnClick="btnsave_Click" ToolTip="Click to add new record" CausesValidation="False" ImageUrl="~/Images/button_submit.jpg" />
                        <asp:ImageButton   ID="btnback" runat="server" AccessKey="A" ImageAlign="AbsMiddle" 
                                                                OnClick="btnback_Click" ToolTip="Click to add new record" CausesValidation="False" ImageUrl="~/Images/Back.jpg" />                                                                
                      </td>
                </tr>
                <tr>
                    <td class="tdfordetail" colspan="11" style="background-image: none; width: 698px;
                        height: 17px; background-color: #ccedff">
                        <asp:Label ID="Label11A" runat="server" CssClass=" labelDeatail" Font-Bold="True"
                            Height="14px" Text="Blood Donation  Profile" Width="171px"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td class="tdfordetail" style="width: 137px; height: 30px">
                        <asp:Label ID="Label10" runat="server" CssClass="labelDeatail" Font-Bold="False"
                            Text="Reason" Width="45px"></asp:Label></td>
                    <td class="tdfordetail" style="width: 240px; height: 30px">
                        <asp:TextBox ID="txtreason" runat="server" CssClass="TextBoxDeatail" Width="219px" Height="21px"></asp:TextBox></td>
                    <td class="tdfordetail" style="width: 240px; height: 30px">
                    </td>
                    <td class="tdclass" style="width: 117px; height: 30px">
                        <asp:Label ID="lbluserrole" runat="server" CssClass="labelDeatail" Font-Bold="False"
                            Text="Donor Related Invoice Date" Width="132px"></asp:Label></td>
                    <td class="tdclass" colspan="4" style="width: 208px; height: 30px">
                        <asp:TextBox ID="txt_PurchaseInvoiceDate" runat="server" CssClass="TextBoxDeatail"
                            TabIndex="12" Width="107px"></asp:TextBox>
                        <asp:Image ID="Image11" runat="server" Height="19px" ImageUrl="~/Images/cal.gif"
                            Width="25px" />
                        <cc1:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="txt_PurchaseInvoiceDate">
                        </cc1:CalendarExtender>
                    </td>
                </tr>
                <tr>
                    <td class="tdfordetail" style="width: 137px; height: 30px; text-align: left">
                        &nbsp;</td>
                    <td class="tdfordetail" colspan="1" style="width: 240px; height: 30px">
                        </td>
                    <td class="tdfordetail" colspan="1" style="width: 240px; height: 30px">
                    </td>
                    <td class="tdclass" colspan="1" style="width: 117px; height: 30px">
                        </td>
                    <td class="tdfordetail" style="width: 186px; height: 30px">
                        <asp:LinkButton ID="lnkUpdateDonorDetails" runat="server" BorderColor="Blue" Enabled="False"
                            ForeColor="Blue" OnClick="lnkUpdateDonorDetails_Click" Width="152px" Font-Names="Microsoft Sans Serif" Font-Size="Small">Update Donor Details</asp:LinkButton></td>
                </tr>
                <tr>
                    <td class="tdfordetail" style="width: 137px; height: 20px">
                        </td>
                    <td class="tdfordetail" style="width: 240px; height: 20px">
                        </td>
                    <td class="tdfordetail" style="width: 240px; height: 20px">
                    </td>
                    <td class="tdfordetail" style="width: 117px; height: 20px">
                        </td>
                    <td class="tdfordetail" colspan="4" style="width: 208px; height: 20px">
                        <asp:LinkButton ID="lnkAdddonorDetails" runat="server" BorderColor="Blue" ForeColor="Blue"
                            OnClick="lnkAdddonorDetails_Click" Width="152px" Font-Names="Microsoft Sans Serif" Font-Size="Small">Add Donor Details</asp:LinkButton></td>
                </tr>
                <tr>
                    <td class="tdfordetail" style="width: 137px; height: 20px">
                        </td>
                    <td class="tdfordetail" style="width: 240px; height: 20px">
                        </td>
                    <td class="tdfordetail" style="width: 240px; height: 20px">
                    </td>
                    <td class="tdfordetail" style="width: 117px; height: 20px">
                        </td>
                    <td class="tdfordetail" colspan="4" style="width: 208px; height: 20px">
                        <asp:LinkButton ID="lnkAddBloodDetails" runat="server" BorderColor="Blue" ForeColor="Blue"
                            OnClick="lnkAddBloodDetails_Click" Width="152px" Font-Names="Microsoft Sans Serif" Font-Size="Small" Enabled="False">Add Blood  Details</asp:LinkButton></td>
                </tr>
            </table>
            <asp:Panel ID="pnlDetail" runat="server" CssClass="modalPopup" Height="160%" Style="display: none"
                Width="30%">
                <asp:Panel ID="pnlHead" runat="server" CssClass="modalPopupHeader" Width="325px">
                    <div>
                        <span>
                            <asp:Label ID="lblHeader" runat="server" CssClass="labelHead" Font-Bold="True" Text="Donated Blood Details From"></asp:Label></span>&nbsp;</div>
                </asp:Panel>
                <asp:UpdatePanel id="UpdatePanel2" runat="server">
                    <contenttemplate>
<TABLE style="WIDTH: 175px" class="tdfordetail" cellSpacing=0 cellPadding=1 border=0><TBODY><TR><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray" colSpan=2>&nbsp;<asp:Label id="lblStatus" runat="server" Font-Bold="True" CssClass="labelStatus" __designer:wfdid="w3"></asp:Label></TD></TR><TR><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; WIDTH: 121px; HEIGHT: 25px"><asp:Label id="Label12A" runat="server" Width="110px" Text="Blood Group Type" CssClass="labelDeatail" __designer:wfdid="w4"></asp:Label></TD><TD style="WIDTH: 50px; HEIGHT: 25px"><asp:DropDownList id="drp_BGroupe_Type" runat="server" Width="174px" CssClass="DrpDownDeatail" __designer:wfdid="w5" DataTextField="BGType" DataValueField="BGTypeID"><asp:ListItem>-Select-</asp:ListItem>
</asp:DropDownList></TD></TR><TR><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; WIDTH: 121px; HEIGHT: 25px"><asp:Label id="Label3A" runat="server" Width="99px" Text="Batch ID" CssClass="labelDeatail" __designer:wfdid="w6"></asp:Label></TD><TD style="WIDTH: 50px; HEIGHT: 25px"><asp:TextBox id="txt_Batch_ID" runat="server" Width="169px" CssClass="TextBoxDeatail" __designer:wfdid="w7" MaxLength="8"></asp:TextBox></TD></TR><TR><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; WIDTH: 121px; HEIGHT: 21px" colSpan=1 rowSpan=1><asp:Label id="Label13A" runat="server" Width="99px" Text="Segment No" CssClass="labelDeatail" __designer:wfdid="w8"></asp:Label></TD><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; HEIGHT: 21px" colSpan=2 rowSpan=1><asp:TextBox id="txtSegmentNo" runat="server" Width="169px" CssClass="TextBoxDeatail" __designer:wfdid="w9" MaxLength="8"></asp:TextBox></TD></TR><TR><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; WIDTH: 121px; HEIGHT: 21px" colSpan=1 rowSpan=4><asp:Label id="Label1" runat="server" Width="110px" Text="Blood Group Name" CssClass="labelDeatail" __designer:wfdid="w10"></asp:Label></TD><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; HEIGHT: 21px" colSpan=2 rowSpan=4><asp:DropDownList id="drp_BloodGroup_Name_List" runat="server" Width="174px" CssClass="DrpDownDeatail" __designer:wfdid="w11" DataTextField="Blood_Name" DataValueField="Blood_Name"><asp:ListItem>-Select-</asp:ListItem>
</asp:DropDownList></TD></TR><TR></TR><TR></TR><TR></TR><TR><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; WIDTH: 121px; HEIGHT: 21px" colSpan=1 rowSpan=1><asp:Label id="Label2A" runat="server" Width="99px" Text="Blood Group Qty" CssClass="labelDeatail" __designer:wfdid="w12"></asp:Label></TD><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; HEIGHT: 21px" colSpan=2 rowSpan=1><asp:TextBox id="txt_BloodGroupQty" runat="server" Width="168px" CssClass="TextBoxDeatail" __designer:wfdid="w13"></asp:TextBox></TD></TR><TR><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; WIDTH: 121px; HEIGHT: 21px" colSpan=1 rowSpan=1><asp:Label id="Label4A" runat="server" Width="99px" Text="Blood Group Unit" CssClass="labelDeatail" __designer:wfdid="w14"></asp:Label></TD><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; HEIGHT: 21px" colSpan=2 rowSpan=1><asp:DropDownList id="drp_BloodGroupQTYUnit" runat="server" Width="174px" CssClass="DrpDownDeatail" __designer:wfdid="w15"><asp:ListItem>ml</asp:ListItem>
</asp:DropDownList></TD></TR><TR><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; WIDTH: 121px; HEIGHT: 21px" colSpan=1 rowSpan=1><asp:Label id="Label9A" runat="server" Width="99px" Text="Packet Rate" CssClass="labelDeatail" __designer:wfdid="w16"></asp:Label></TD><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; HEIGHT: 21px" colSpan=2 rowSpan=1><asp:TextBox id="txt_BloodGroupRate" runat="server" Width="168px" CssClass="TextBoxDeatail" __designer:wfdid="w17"></asp:TextBox></TD></TR><TR><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; WIDTH: 121px; HEIGHT: 21px" colSpan=1 rowSpan=1><asp:Label id="Label7A" runat="server" Width="112px" Text="Blood Packing Date" CssClass="labelDeatail" __designer:wfdid="w18"></asp:Label></TD><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; HEIGHT: 21px" colSpan=2 rowSpan=1><asp:TextBox id="txt_BloodPakingDate" runat="server" Width="119px" CssClass="TextBoxDeatail" __designer:wfdid="w19"></asp:TextBox> <asp:Image id="Image1" runat="server" Width="25px" ImageUrl="~/Images/cal.gif" Height="19px" __designer:wfdid="w20"></asp:Image> <cc1:CalendarExtender id="CalendarExtender11" runat="server" TargetControlID="txt_BloodPakingDate" __designer:wfdid="w21"></cc1:CalendarExtender> <asp:CompareValidator id="CompareValidator1" runat="server" Font-Size="Small" Font-Names="Microsoft Sans Serif" __designer:wfdid="w22" Display="Dynamic" ControlToValidate="txt_BloodPakingDate" Operator="DataTypeCheck" Type="Date" ErrorMessage="Enter Date In Correct Format"></asp:CompareValidator></TD></TR><TR><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; WIDTH: 121px; HEIGHT: 21px" colSpan=1 rowSpan=1><asp:Label id="Label8A" runat="server" Width="99px" Text="Blood Expiry Date" CssClass="labelDeatail" __designer:wfdid="w23"></asp:Label></TD><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; HEIGHT: 21px" colSpan=2 rowSpan=1><asp:TextBox id="txt_BloodExpiryDate" runat="server" Width="119px" CssClass="TextBoxDeatail" __designer:wfdid="w24"></asp:TextBox> <asp:Image id="Image2" runat="server" Width="25px" ImageUrl="~/Images/cal.gif" Height="19px" __designer:wfdid="w25"></asp:Image> <cc1:CalendarExtender id="CalendarExtender2" runat="server" TargetControlID="txt_BloodExpiryDate" __designer:wfdid="w26"></cc1:CalendarExtender> <asp:CompareValidator id="CompareValidator2" runat="server" Font-Size="Small" Font-Names="Microsoft Sans Serif" __designer:wfdid="w27" Display="Dynamic" ControlToValidate="txt_BloodExpiryDate" Operator="DataTypeCheck" Type="Date" ErrorMessage="Enter Date In Correct Format"></asp:CompareValidator> <asp:CompareValidator id="CompareValidator3" runat="server" Width="218px" Font-Size="Small" Font-Names="Microsoft Sans Serif" __designer:wfdid="w28" Display="Dynamic" ControlToValidate="txt_BloodExpiryDate" Operator="GreaterThan" Type="Date" ErrorMessage="Expiry Date Must Be Greater Than Packing Date" ControlToCompare="txt_BloodPakingDate"></asp:CompareValidator> </TD></TR><TR><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; WIDTH: 121px; HEIGHT: 21px" colSpan=1 rowSpan=1></TD><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; HEIGHT: 21px" colSpan=2 rowSpan=1><asp:CheckBox id="chkApplyCharges" runat="server" Text="Apply Charges" CssClass="labelDeatail" __designer:wfdid="w29"></asp:CheckBox></TD></TR><TR><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; HEIGHT: 21px" colSpan=2 rowSpan=1></TD></TR></TBODY></TABLE>&nbsp; &nbsp; <asp:HiddenField id="hdnSuppId" runat="server" __designer:wfdid="w30" Value="0"></asp:HiddenField><asp:HiddenField id="hdnModeType" runat="server" __designer:wfdid="w31"></asp:HiddenField><asp:HiddenField id="hdnParameterGroupId" runat="server" __designer:wfdid="w32"></asp:HiddenField><asp:HiddenField id="hdnsearch" runat="server" __designer:wfdid="w33"></asp:HiddenField><asp:HiddenField id="hdnSearchVal" runat="server" __designer:wfdid="w34"></asp:HiddenField> 
</contenttemplate>
                    <triggers>
<asp:AsyncPostBackTrigger ControlID="btnaddnew" EventName="Click"></asp:AsyncPostBackTrigger>
<asp:AsyncPostBackTrigger ControlID="OkButton" EventName="Click"></asp:AsyncPostBackTrigger>
<asp:AsyncPostBackTrigger ControlID="btnsave" EventName="Click"></asp:AsyncPostBackTrigger>
</triggers>
                </asp:UpdatePanel>
                <table border="0" cellpadding="0" cellspacing="0" style="width: 42%">
                    <tr>
                        <td style="width: 297px; height: 40px; text-align: center">
                            <hr style="width: 282px; height: 1px" />
                            <asp:ImageButton   ID="OkButton" runat="server" AccessKey="A" ImageAlign="AbsMiddle" 
                                                                OnClick="OkButton_Click" ToolTip="Click to add new record" CausesValidation="False" ImageUrl="~/Images/Ok.jpg" />
                            <asp:ImageButton   ID="CancelButton" runat="server" AccessKey="A" ImageAlign="AbsMiddle" 
                                                                OnClick="CancelButton_Click" ToolTip="Click to add new record" CausesValidation="False" />
                            </td>
                    </tr>
                    <tr>
                        <td style="width: 297px; height: 40px; text-align: center">
                            <asp:Label ID="Label5" runat="server" CssClass="labelDeatail" Text="Packet Qty" Visible="False"
                                Width="99px"></asp:Label><asp:TextBox ID="txt_PacketQty" runat="server" CssClass="TextBoxDeatail"
                                    Visible="False" Width="168px">1</asp:TextBox><asp:Label ID="Label6A" runat="server"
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
            <cc1:ModalPopupExtender ID="ModalPopupExtender" runat="server" BackgroundCssClass="modalBackground"
                CancelControlID="CancelButton" DropShadow="true" OnCancelScript="HideModalPopup()"
                PopupControlID="pnlDetail" PopupDragHandleControlID="pnlHead" TargetControlID="pnlHead">
            </cc1:ModalPopupExtender>
            <asp:UpdatePanel id="UpdatePanel12" runat="server">
                <contenttemplate>
<asp:DataGrid id="dtgPurchaseDetails" runat="server" CssClass="datagrid" __designer:wfdid="w35" ShowFooter="True" OnSortCommand="OnColSortSelected" OnSelectedIndexChanged="dtgPurchaseDetails_SelectedIndexChanged" OnPageIndexChanged="dtgPurchaseDetails_PageIndexChanged" OnItemDataBound="dtgPurchaseDetails_ItemDataBound" OnItemCommand="dtgPurchaseDetails_ItemCommand" meta:resourcekey="dtgppResource1" GridLines="None" CellPadding="0" AutoGenerateColumns="False" AllowSorting="True" AllowPaging="True">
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
<asp:BoundColumn DataField="SR_No" HeaderText="SR No" SortExpression="SR_No" Visible="False"></asp:BoundColumn>
<asp:BoundColumn DataField="P_Batch_ID" HeaderText="Batch ID" SortExpression="P_Batch_ID" Visible="False"></asp:BoundColumn>
<asp:BoundColumn DataField="BGTypeID" HeaderText="BGTypeID" SortExpression="BGTypeID"></asp:BoundColumn>
<asp:BoundColumn DataField="BGType" HeaderText="BGType" SortExpression="BGType"></asp:BoundColumn>
<asp:BoundColumn DataField="P_SegmentNo" HeaderText="SegmentNo" SortExpression="P_SegmentNo"></asp:BoundColumn>
<asp:BoundColumn DataField="PBloodGroup_Name" HeaderText="BloodGroup Name" SortExpression="PBloodGroup_Name"></asp:BoundColumn>
<asp:BoundColumn DataField="PBloodGroup_Qty" HeaderText="BloodGroup Qty" SortExpression="PBloodGroup_Qty"></asp:BoundColumn>
<asp:BoundColumn DataField="PBloodGroup_Qty_Unit" HeaderText="BloodGroup Qty Unit" SortExpression="PBloodGroup_Qty_Unit"></asp:BoundColumn>
<asp:BoundColumn DataField="PBloodGroup_Packet_Qty" HeaderText="BloodGroup Packet Qty" SortExpression="PBloodGroup_Packet_Qty" Visible="False"></asp:BoundColumn>
<asp:BoundColumn DataField="PBloodGroup_Packet_Unit" HeaderText="BloodGroup Packet Unit" SortExpression="PBloodGroup_Packet_Unit" Visible="False"></asp:BoundColumn>
<asp:BoundColumn DataField="PBloodGroup_Rate" HeaderText="BloodGroup Rate" SortExpression="PBloodGroup_Rate"></asp:BoundColumn>
<asp:BoundColumn DataField="P_Packing_Date" HeaderText="Packing Date" SortExpression="P_Packing_Date"></asp:BoundColumn>
<asp:BoundColumn DataField="P_Expriy_Date" HeaderText="Expriy Date" SortExpression="P_Expriy_Date"></asp:BoundColumn>
<asp:BoundColumn DataField="P_Remarks" HeaderText="Remarks" SortExpression="P_Remarks"></asp:BoundColumn>
<asp:BoundColumn DataField="P_UserID" HeaderText="UserID" SortExpression="P_UserID" Visible="False"></asp:BoundColumn>
<asp:BoundColumn DataField="Charges_Type" HeaderText="Charges Type" SortExpression="Charges_Type"></asp:BoundColumn>
</Columns>
</asp:DataGrid> <asp:DataGrid id="dtgPurchaseDetailsEdit" runat="server" CssClass="datagrid" __designer:wfdid="w36" ShowFooter="True" OnSortCommand="OnColSortSelected" OnPageIndexChanged="dtgPurchaseDetails_PageIndexChanged" OnItemDataBound="dtgPurchaseDetailsEdit_ItemDataBound" OnItemCommand="dtgPurchaseDetailsEdit_ItemCommand" meta:resourcekey="dtgppResource1" GridLines="None" CellPadding="0" AutoGenerateColumns="False" AllowSorting="True" AllowPaging="True">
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
<asp:BoundColumn DataField="C_H_Purchase_ID" HeaderText="C_H_Purchase_ID" SortExpression="C_H_Purchase_ID" Visible="False"></asp:BoundColumn>
<asp:BoundColumn DataField="C_Supplier_ID" HeaderText="C_Supplier_ID" SortExpression="C_Supplier_ID" Visible="False"></asp:BoundColumn>
<asp:BoundColumn DataField="P_Batch_ID" HeaderText="Batch ID" SortExpression="P_Batch_ID" Visible="False"></asp:BoundColumn>
<asp:BoundColumn DataField="BGTypeID" HeaderText="BGTypeID" SortExpression="BGTypeID" Visible="False"></asp:BoundColumn>
<asp:BoundColumn DataField="BGType" HeaderText="BGType" SortExpression="BGType"></asp:BoundColumn>
<asp:BoundColumn DataField="P_SegmentNo" HeaderText="SegmentNo" SortExpression="P_SegmentNo"></asp:BoundColumn>
<asp:BoundColumn DataField="PBloodGroup_Name" HeaderText="BloodGroup Name" SortExpression="PBloodGroup_Name"></asp:BoundColumn>
<asp:BoundColumn DataField="PBloodGroup_Qty" HeaderText="BloodGroup Qty" SortExpression="PBloodGroup_Qty"></asp:BoundColumn>
<asp:BoundColumn DataField="PBloodGroup_Qty_Unit" HeaderText="BloodGroup Qty Unit" SortExpression="PBloodGroup_Qty_Unit"></asp:BoundColumn>
<asp:BoundColumn DataField="PBloodGroup_Packet_Qty" HeaderText="BloodGroup Packet Qty" SortExpression="PBloodGroup_Packet_Qty" Visible="False"></asp:BoundColumn>
<asp:BoundColumn DataField="PBloodGroup_Packet_Unit" HeaderText="BloodGroup Packet Unit" SortExpression="PBloodGroup_Packet_Unit" Visible="False"></asp:BoundColumn>
<asp:BoundColumn DataField="PBloodGroup_Rate" HeaderText="BloodGroup Rate" SortExpression="PBloodGroup_Rate"></asp:BoundColumn>
<asp:BoundColumn DataField="P_Packing_Date" HeaderText="Packing Date" SortExpression="P_Packing_Date"></asp:BoundColumn>
<asp:BoundColumn DataField="P_Expriy_Date" HeaderText="Expriy Date" SortExpression="P_Expriy_Date"></asp:BoundColumn>
<asp:BoundColumn DataField="P_Remarks" HeaderText="Remarks" SortExpression="P_Remarks"></asp:BoundColumn>
<asp:BoundColumn DataField="P_UserID" HeaderText="UserID" SortExpression="P_UserID" Visible="False"></asp:BoundColumn>
<asp:BoundColumn DataField="Charges_Type" HeaderText="Charges Type" SortExpression="Charges_Type"></asp:BoundColumn>
</Columns>
</asp:DataGrid> 
</contenttemplate>
            </asp:UpdatePanel>


        </asp:View>
       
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
                            Text="Blood Donation Form" Width="203px"></asp:Label></td>
                </tr>
                <tr>
                    <td align="center" class="tdclass" colspan="3" style="height: 23px; text-align: right">
                        &nbsp;<asp:ImageButton   ID="btnaddnew" runat="server" AccessKey="A" ImageAlign="AbsMiddle" 
                                                                OnClick="btnaddnew_Click" ToolTip="Click to add new record" CausesValidation="False" ImageUrl="~/Images/add_new.jpg" />
                     
                        <asp:DataGrid ID="dtgPurchaseMaster" runat="server" AllowPaging="True" AllowSorting="True"
                            AutoGenerateColumns="False" CellPadding="0" CssClass="datagrid" GridLines="None"
                            meta:resourcekey="dtgppResource1" OnInit="dtgPurchaseMaster_Init" OnItemCommand="dtgPurchaseMaster_ItemCommand"
                            OnItemDataBound="dtgPurchaseMaster_ItemDataBound" OnPageIndexChanged="dtgPurchaseMaster_PageIndexChanged"
                            OnSelectedIndexChanged="dtgPurchaseMaster_SelectedIndexChanged" OnSortCommand="dtgPurchaseMaster_SortCommand"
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
                                <asp:BoundColumn DataField="HPurchase_ID" HeaderText="HPurchase ID" SortExpression="HPurchase_ID"
                                    Visible="False"></asp:BoundColumn>
                                <asp:BoundColumn DataField="Supplier_ID" HeaderText="Supplier ID" SortExpression="Supplier_ID" Visible="False"></asp:BoundColumn>
                                <asp:BoundColumn DataField="Purchase_ID" HeaderText="Purchase ID" SortExpression="Purchase_ID"
                                    Visible="False"></asp:BoundColumn>
                                <asp:BoundColumn DataField="Supplier_Name" HeaderText="Donor  Name" SortExpression="Supplier_Name">
                                </asp:BoundColumn>
                                <asp:BoundColumn DataField="PHos_Lab_BloodBank_Name" HeaderText="PHos  Lab BloodBank Name"
                                    SortExpression="PHos_Lab_BloodBank_Name"></asp:BoundColumn>
                                <asp:BoundColumn DataField="Purchase_Date" HeaderText="Purchase Date" SortExpression="Purchase_Date">
                                </asp:BoundColumn>
                                <asp:BoundColumn DataField="TotalPrice" HeaderText="TotalPrice" SortExpression="TotalPrice">
                                </asp:BoundColumn>
                                <asp:BoundColumn DataField="Remarks" HeaderText="Remarks" SortExpression="Remarks"></asp:BoundColumn>
                                <asp:BoundColumn DataField="BillEntry_Date" HeaderText="BillEntry Date" SortExpression="BillEntry_Date">
                                </asp:BoundColumn>
                            </Columns>
                        </asp:DataGrid></td>
                </tr>
            </table>
        </asp:View>
        <asp:View ID="View1" runat="server">
            <table>
                <tbody>
                    <tr>
                        <td colspan="5" style="background-color: #ccedff">
                            <asp:Label ID="Label102" runat="server" CssClass="labelDeatail" Font-Bold="True"
                                Height="20px" Text="Donor Information Form" Width="203px"></asp:Label></td>
                    </tr>
                    <tr>
                        <td style="width: 100px">
                        </td>
                        <td style="width: 100px">
                        </td>
                        <td style="width: 133px">
                        </td>
                        <td style="text-align: right" colspan="2">
                        <asp:ImageButton   ID="btnSaveDonor" runat="server" AccessKey="A" ImageAlign="AbsMiddle" 
                                                                OnClick="btnSaveDonor_Click" ToolTip="Click to add new record" CausesValidation="False" ImageUrl="~/Images/button_submit.jpg" />
                        <asp:ImageButton   ID="btnBackDonor" runat="server" AccessKey="A" ImageAlign="AbsMiddle" 
                                                                OnClick="btnBackDonor_Click" ToolTip="Click to add new record" CausesValidation="False" ImageUrl="~/Images/Back.jpg" />
                                                                
                           </td>
                    </tr>
                    <tr>
                        <td style="width: 100px; height: 25px">
                            <asp:Label ID="Label103" runat="server" CssClass="labelDeatail" Font-Bold="False"
                                Text="Name" Width="114px"></asp:Label></td>
                        <td style="width: 100px; height: 25px">
                            <asp:TextBox ID="txt_DonorName" runat="server" CssClass="TextBoxDeatail" Width="183px"></asp:TextBox></td>
                        <td style="width: 133px; height: 25px">
                            <asp:Label ID="Label104" runat="server" CssClass="labelDeatail" Font-Bold="False"
                                Text="Address" Width="114px"></asp:Label></td>
                        <td style="height: 25px; text-align: right">
                            <asp:TextBox ID="txt_DonorAddress" runat="server" CssClass="TextBoxDeatail" Width="183px"></asp:TextBox></td>
                        <td style="width: 100px; height: 25px">
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 100px">
                            <asp:Label ID="Label105" runat="server" CssClass="labelDeatail" Font-Bold="False"
                                Text="MobNo" Width="114px"></asp:Label></td>
                        <td style="width: 100px">
                            <asp:TextBox ID="txt_MobNo" runat="server" CssClass="TextBoxDeatail" Width="183px"></asp:TextBox></td>
                        <td style="width: 133px">
                            <asp:Label ID="Label106" runat="server" CssClass="labelDeatail" Font-Bold="False"
                                Text="Email Address" Width="114px"></asp:Label></td>
                        <td style="text-align: right">
                            <asp:TextBox ID="txt_EmailAddress" runat="server" CssClass="TextBoxDeatail" Width="183px"></asp:TextBox></td>
                        <td style="width: 100px">
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 100px">
                            <asp:Label ID="Label107" runat="server" CssClass="labelDeatail" Font-Bold="False"
                                Text="DateofBirth" Width="114px"></asp:Label></td>
                        <td style="width: 100px">
                            <asp:TextBox ID="txt_DateofBirth" runat="server" CssClass="TextBoxDeatail" Width="119px"></asp:TextBox><asp:Image
                                ID="Image111" runat="server" Height="19px" ImageUrl="~/Images/cal.gif" Width="25px" /><cc1:CalendarExtender
                                    ID="CalendarExtenderDateOfBirth" runat="server" TargetControlID="txt_DateofBirth">
                                </cc1:CalendarExtender>
                        </td>
                        <td style="width: 133px">
                            <asp:Label ID="Label108" runat="server" CssClass="labelDeatail" Font-Bold="False"
                                Text="Sex" Width="114px"></asp:Label></td>
                        <td style="text-align: left">
                            <asp:DropDownList ID="drp_Sex" runat="server">
                                <asp:ListItem>Male</asp:ListItem>
                                <asp:ListItem>Female</asp:ListItem>
                            </asp:DropDownList></td>
                        <td style="width: 100px">
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 100px">
                            <asp:Label ID="Label77" runat="server" CssClass="labelDeatail" Font-Bold="False"
                                Text="Age" Width="114px"></asp:Label>
                        </td>
                        <td style="width: 100px">
                            <asp:TextBox ID="txt_Age" runat="server" CssClass="TextBoxDeatail" Width="183px"></asp:TextBox>
                        </td>
                        <td style="width: 133px">
                            &nbsp;<asp:CheckBox ID="chk_BloodFromCamp" runat="server" AutoPostBack="True" CssClass="labelDeatail"
                                OnCheckedChanged="chk_BloodFromCamp_CheckedChanged" Text="Blood From Camp" /></td>
                        <td style="width: 100px">
                            <asp:TextBox ID="txt_BloodFromCamp" runat="server" CssClass="TextBoxDeatail" Enabled="False"
                                Width="183px"></asp:TextBox></td>
                        <td style="width: 100px">
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 100px">
                            <asp:Label ID="Label2" runat="server" CssClass="labelDeatail" Font-Bold="False" Text="Weight"
                                Width="114px"></asp:Label></td>
                        <td style="width: 100px">
                            <asp:TextBox ID="txt_weight" runat="server" CssClass="TextBoxDeatail" Width="183px"></asp:TextBox></td>
                        <td style="width: 133px">
                            <asp:Label ID="Label3" runat="server" CssClass="labelDeatail" Font-Bold="False" Text="Height"
                                Width="114px"></asp:Label></td>
                        <td style="width: 100px">
                            <asp:TextBox ID="txt_Height" runat="server" CssClass="TextBoxDeatail" Width="183px"></asp:TextBox></td>
                        <td style="width: 100px">
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 100px">
                            <asp:Label ID="Label4" runat="server" CssClass="labelDeatail" Font-Bold="False" Text="Hemoglobin"
                                Width="114px"></asp:Label></td>
                        <td style="width: 100px">
                            <asp:TextBox ID="txt_Hemoglobin" runat="server" CssClass="TextBoxDeatail" Width="183px"></asp:TextBox></td>
                        <td style="width: 133px">
                            <asp:Label ID="Label6" runat="server" CssClass="labelDeatail" Font-Bold="False" Text="Blood Groupe RH"
                                Width="114px"></asp:Label></td>
                        <td style="width: 100px">
                            <asp:TextBox ID="txt_BloodGroupRH" runat="server" CssClass="TextBoxDeatail" Width="183px"></asp:TextBox></td>
                        <td style="width: 100px">
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4" style="text-align: left">
                            <asp:Label ID="Label7" runat="server" CssClass="labelDeatail" Font-Bold="False" Text="Have you eaten anything in the lasr 4 hours?"
                                Width="511px"></asp:Label>
                            <asp:CheckBox ID="ChkEaten4HRS" runat="server" Text="Yes" /></td>
                        <td colspan="1">
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4" style="text-align: left">
                            <asp:Label ID="Label8" runat="server" CssClass="labelDeatail" Font-Bold="False" Text="Have you slept well last night?"
                                Width="511px"></asp:Label>
                            <asp:CheckBox ID="ChkSleptWell" runat="server" Text="Yes" /></td>
                        <td style="width: 100px">
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4" style="text-align: left; height: 36px;">
                            <asp:Label ID="Label9" runat="server" CssClass="labelDeatail" Font-Bold="False" Text="Have you taken aspirin in last 3 days?"
                                Width="511px"></asp:Label>
                            <asp:CheckBox ID="chkAspirin_L3D" runat="server" Text="Yes" /></td>
                        <td style="width: 100px; height: 36px;">
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4" style="text-align: left">
                            <asp:Label ID="Label12" runat="server" CssClass="labelDeatail" Font-Bold="False"
                                Text="Are you taking any medicine at present?" Width="511px"></asp:Label>
                            <asp:CheckBox ID="chkMedicine_at_Paresent" runat="server" Text="Yes" /></td>
                        <td style="width: 100px">
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4" style="text-align: left">
                            <asp:Label ID="Label13" runat="server" CssClass="labelDeatail" Font-Bold="False"
                                Text="Have you donated blood in last three months?" Width="511px"></asp:Label>
                            <asp:CheckBox ID="chkDonatedBlood_L3M" runat="server" Text="Yes" /></td>
                        <td style="width: 100px">
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4" style="text-align: left">
                            <asp:Label ID="Label14" runat="server" CssClass="labelDeatail" Font-Bold="False"
                                Text="Did you have any discomfort during prior, blood donation?" Width="511px"></asp:Label>
                            <asp:CheckBox ID="chkDiscomfort_DuringPrior" runat="server" Text="Yes" /></td>
                        <td style="width: 100px; height: 22px">
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4" style="text-align: left">
                            <asp:Label ID="Label15" runat="server" CssClass="labelDeatail" Font-Bold="False"
                                Text="Have you ever had jaundice?" Width="511px"></asp:Label>
                            <asp:CheckBox ID="chkJaundice" runat="server" Text="Yes" /></td>
                        <td style="width: 100px">
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4" style="text-align: left">
                            <asp:Label ID="Label16" runat="server" CssClass="labelDeatail" Font-Bold="False"
                                Text="Has your blood ever tested positive for HBsAG?" Width="511px"></asp:Label>
                            <asp:CheckBox ID="chkPos_HBsAg" runat="server" Text="Yes" /></td>
                        <td style="width: 100px">
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4" style="text-align: left">
                            <asp:Label ID="Label17" runat="server" CssClass="labelDeatail" Font-Bold="False"
                                Text="Has any of your family members suffered from jaundice in last 1 year?"
                                Width="511px"></asp:Label>
                            <asp:CheckBox ID="chkJanndice_L1Y" runat="server" Text="Yes" /></td>
                        <td style="width: 100px">
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4" style="text-align: left">
                            <asp:Label ID="Label18" runat="server" CssClass="labelDeatail" Font-Bold="False"
                                Text="Have you had malaria or taken antimalarial drugs in last three months?"
                                Width="511px"></asp:Label>
                            <asp:CheckBox ID="chkMalaria_OR_AntiM_Drugs" runat="server" Text="Yes" /></td>
                        <td style="width: 100px">
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4" style="text-align: left">
                            <asp:Label ID="Label19" runat="server" CssClass="labelDeatail" Font-Bold="False"
                                Text="Have you any reason to belive you have been infected by the virus that causes AIDS?"
                                Width="511px"></asp:Label>
                            <asp:CheckBox ID="chkAIDS" runat="server" Text="Yes" /></td>
                        <td style="width: 100px">
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4">
                            <table style="width: 617px">
                                <tbody>
                                    <tr>
                                        <td colspan="4">
                                            <asp:Label ID="Label20" runat="server" CssClass="labelDeatail" Font-Bold="False"
                                                Text="In the last 6 months have you had" Width="463px"></asp:Label></td>
                                    </tr>
                                    <tr>
                                        <td style="width: 15px; height: 22px; text-align: right">
                                            <asp:Label ID="Label21" runat="server" CssClass="labelDeatail" Text="Night Sweats"
                                                Width="120px"></asp:Label></td>
                                        <td style="width: 100px">
                                            <asp:CheckBox ID="chkNightSweats_6Mon" runat="server" Text="Yes" /></td>
                                        <td style="width: 100px; text-align: right">
                                            <asp:Label ID="Label23" runat="server" CssClass="labelDeatail" Text="Diarrhoea" Width="111px"></asp:Label></td>
                                        <td style="width: 100px">
                                            <asp:CheckBox ID="chkDiarrhoea_6Mon" runat="server" Text="Yes" /></td>
                                    </tr>
                                    <tr>
                                        <td style="width: 15px; height: 22px; text-align: right">
                                            <asp:Label ID="Label24" runat="server" CssClass="labelDeatail" Text="Unexplained weight loss"
                                                Width="120px"></asp:Label></td>
                                        <td style="width: 100px; height: 23px">
                                            <asp:CheckBox ID="chkUnexplained_6Mon" runat="server" Text="Yes" /></td>
                                        <td style="width: 100px; text-align: right">
                                            <asp:Label ID="Label25" runat="server" CssClass="labelDeatail" Text="Swollen Gland"
                                                Width="111px"></asp:Label></td>
                                        <td style="width: 100px; height: 23px">
                                            &nbsp;<asp:CheckBox ID="chkSwollenGland_6Mon" runat="server" Text="Yes" /></td>
                                    </tr>
                                    <tr>
                                        <td style="width: 15px; height: 22px; text-align: right">
                                            <asp:Label ID="Label26" runat="server" CssClass="labelDeatail" Text="Persistent Fever"
                                                Width="120px"></asp:Label></td>
                                        <td style="width: 100px; height: 22px">
                                            <asp:CheckBox ID="chkPersistentFeaver_6Mon" runat="server" Text="Yes" /></td>
                                        <td style="width: 100px; height: 22px">
                                        </td>
                                        <td style="width: 100px; height: 22px">
                                        </td>
                                    </tr>
                                </tbody>
                            </table>
                        </td>
                        <td style="width: 100px">
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4">
                            <table style="width: 617px">
                                <tbody>
                                    <tr>
                                        <td colspan="4">
                                            <asp:Label ID="Label27" runat="server" CssClass="labelDeatail" Font-Bold="False"
                                                Text="Have you had any of the following?" Width="463px"></asp:Label></td>
                                    </tr>
                                    <tr>
                                        <td style="width: 207px">
                                            <asp:Label ID="Label28" runat="server" CssClass="labelDeatail" Text="Typhoid (12 Months)"
                                                Width="117px"></asp:Label></td>
                                        <td>
                                            <asp:CheckBox ID="chkTyphoid_12Mon" runat="server" Text="Yes" Width="40px" />
                                        </td>
                                        <td style="width: 197px">
                                            <asp:Label ID="Label29" runat="server" CssClass="labelDeatail" Text="Measles( 6 Months)"
                                                Width="110px"></asp:Label>
                                        </td>
                                        <td>
                                            <asp:CheckBox ID="chkMeasles_6Mon" runat="server" Text="Yes" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="width: 207px;">
                                            <asp:Label ID="Label30" runat="server" CssClass="labelDeatail" Text="Mumps (6 Months)"
                                                Width="148px"></asp:Label>
                                        </td>
                                        <td>
                                            <asp:CheckBox ID="chkMumps_6Mon" runat="server" Text="Yes" />
                                        </td>
                                        <td style="width: 197px;">
                                            <asp:Label ID="Label31" runat="server" CssClass="labelDeatail" Text="Chicken Pox(6 Months)"
                                                Width="134px"></asp:Label>
                                        </td>
                                        <td>
                                            <asp:CheckBox ID="chkChickentPox_6Mon" runat="server" Text="Yes" />
                                        </td>
                                    </tr>
                                </tbody>
                            </table>
                        </td>
                        <td style="width: 100px">
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4" style="height: 120px">
                            <table style="width: 617px">
                                <tbody>
                                    <tr>
                                        <td colspan="4">
                                            <asp:Label ID="Label32" runat="server" CssClass="labelDeatail" Font-Bold="False"
                                                Text="Have you been immunized or vaccinated in the last 15 days? if yes ? , for what ? When?"
                                                Width="478px"></asp:Label></td>
                                    </tr>
                                    <tr>
                                        <td style="width: 12px; height: 23px; text-align: right">
                                            <asp:Label ID="Label33" runat="server" CssClass="labelDeatail" Text="Cholera" Width="117px"></asp:Label></td>
                                        <td style="width: 100px">
                                            <asp:CheckBox ID="chkCholear_15D" runat="server" Text="Yes" Width="40px" />
                                        </td>
                                        <td style="width: 100px; height: 23px; text-align: right">
                                            <asp:Label ID="Label34" runat="server" CssClass="labelDeatail" Text="Typhoid" Width="110px"></asp:Label>
                                        </td>
                                        <td style="width: 100px">
                                            <asp:CheckBox ID="chkTyphoid_15D" runat="server" Text="Yes" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="width: 12px; height: 23px; text-align: right">
                                            <asp:Label ID="Label35" runat="server" CssClass="labelDeatail" Text="Diptheria" Width="117px"></asp:Label>
                                        </td>
                                        <td style="width: 100px; height: 23px">
                                            <asp:CheckBox ID="chkDiptheria_15D" runat="server" Text="Yes" />
                                        </td>
                                        <td style="width: 100px; height: 23px; text-align: right">
                                            <asp:Label ID="Label36" runat="server" CssClass="labelDeatail" Text="Plague" Width="110px"></asp:Label>
                                        </td>
                                        <td style="width: 100px; height: 23px">
                                            <asp:CheckBox ID="chkPlague_15D" runat="server" Text="Yes" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="width: 12px; height: 23px; text-align: right">
                                            <asp:Label ID="Label37" runat="server" CssClass="labelDeatail" Text="Tetanus" Width="117px"></asp:Label></td>
                                        <td style="width: 100px; height: 23px">
                                            <asp:CheckBox ID="chkTetanus_15D" runat="server" Text="Yes" /></td>
                                        <td style="width: 100px; height: 23px; text-align: right">
                                            <asp:Label ID="Label38" runat="server" CssClass="labelDeatail" Text="Gammaglobulin"
                                                Width="110px"></asp:Label></td>
                                        <td style="width: 100px; height: 23px">
                                            <asp:CheckBox ID="chkGammaglobulin_15D" runat="server" Text="Yes" /></td>
                                    </tr>
                                </tbody>
                            </table>
                        </td>
                        <td style="width: 100px; height: 120px">
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4" style="height: 120px">
                            <table style="width: 617px">
                                <tbody>
                                    <tr>
                                        <td colspan="4" style="height: 18px">
                                            <asp:Label ID="Label39" runat="server" CssClass="labelDeatail" Font-Bold="False"
                                                Text="Have you had any of the following in the last 6 months" Width="478px"></asp:Label></td>
                                    </tr>
                                    <tr>
                                        <td style="width: 12px; text-align: right">
                                            <asp:Label ID="Label40" runat="server" CssClass="labelDeatail" Text="Accident" Width="117px"></asp:Label></td>
                                        <td style="width: 100px">
                                            <asp:CheckBox ID="chkAccident_6Mon" runat="server" Text="Yes" Width="40px" />
                                        </td>
                                        <td style="text-align: left">
                                            <asp:Label ID="Label41" runat="server" CssClass="labelDeatail" Text="Operation" Width="110px"></asp:Label>
                                        </td>
                                        <td style="width: 100px">
                                            <asp:CheckBox ID="chkOperation_6Mon" runat="server" Text="Yes" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="width: 12px; text-align: right">
                                            <asp:Label ID="Label42" runat="server" CssClass="labelDeatail" Text="Dental procedure"
                                                Width="117px"></asp:Label>
                                        </td>
                                        <td style="width: 100px; height: 23px">
                                            <asp:CheckBox ID="chkDentalProc_6Mon" runat="server" Text="Yes" />
                                        </td>
                                        <td style="width: 100px; height: 23px">
                                            &nbsp;</td>
                                        <td style="width: 100px; height: 23px">
                                            &nbsp;</td>
                                    </tr>
                                    <tr>
                                        <td style="width: 12px; height: 23px">
                                        </td>
                                        <td style="width: 100px; height: 23px">
                                        </td>
                                        <td style="width: 100px; height: 23px">
                                        </td>
                                        <td style="width: 100px; height: 23px">
                                        </td>
                                    </tr>
                                </tbody>
                            </table>
                        </td>
                        <td style="width: 100px; height: 120px">
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4" style="height: 61px">
                            <table style="width: 617px">
                                <tbody>
                                    <tr>
                                        <td colspan="4" style="height: 18px">
                                            <asp:Label ID="Label43" runat="server" CssClass="labelDeatail" Font-Bold="False"
                                                Text="Have you recived Following in last 6 months" Width="478px"></asp:Label></td>
                                    </tr>
                                    <tr>
                                        <td style="width: 207px;">
                                            <asp:Label ID="Label44" runat="server" CssClass="labelDeatail" Text="Blood" Width="117px"></asp:Label></td>
                                        <td>
                                            <asp:CheckBox ID="chkBlood" runat="server" Text="Yes" Width="40px" />
                                        </td>
                                        <td style="width: 194px;">
                                            <asp:Label ID="Label45" runat="server" CssClass="labelDeatail" Text="Blood Component"
                                                Width="110px"></asp:Label>
                                        </td>
                                        <td>
                                            <asp:CheckBox ID="chkReceivedBlood_Com_6Mon" runat="server" Text="Yes" />
                                        </td>
                                    </tr>
                                </tbody>
                            </table>
                        </td>
                        <td style="width: 100px; height: 61px">
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4" style="height: 61px">
                            <table style="width: 617px">
                                <tbody>
                                    <tr>
                                        <td colspan="4" style="height: 18px">
                                            <asp:Label ID="Label46" runat="server" CssClass="labelDeatail" Font-Bold="False"
                                                Text="Have you had  Following in last 6 months" Width="478px"></asp:Label></td>
                                    </tr>
                                    <tr>
                                        <td style="width: 206px; text-align: left">
                                            <asp:Label ID="Label47" runat="server" CssClass="labelDeatail" Text="Tattoo" Width="83px"></asp:Label></td>
                                        <td style="text-align: left;">
                                            <asp:CheckBox ID="chkTattoo_6Mon" runat="server" Text="Yes" Width="40px" />
                                        </td>
                                        <td style="width: 195px; text-align: left">
                                            <asp:Label ID="Label48" runat="server" CssClass="labelDeatail" Text="Acupuncture"
                                                Width="70px"></asp:Label>
                                        </td>
                                        <td style="text-align: left;">
                                            <asp:CheckBox ID="chkAcupuncture_6Mon" runat="server" Text="Yes" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="width: 206px; text-align: left">
                                            <asp:Label ID="Label49" runat="server" CssClass="labelDeatail" Text="Ear piercing"
                                                Width="83px"></asp:Label></td>
                                        <td style="text-align: left;">
                                            <asp:CheckBox ID="chkEarPiercing_6Mon" runat="server" Text="Yes" Width="40px" /></td>
                                        <td style="width: 195px; text-align: left;">
                                        </td>
                                        <td style="text-align: left;">
                                        </td>
                                    </tr>
                                </tbody>
                            </table>
                        </td>
                        <td style="width: 100px; height: 61px">
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4" style="text-align: left">
                            <asp:Label ID="Label50" runat="server" CssClass="labelDeatail" Font-Bold="False"
                                Text="H/O Alcohol consumption in the 24 hours" Width="511px"></asp:Label>
                            <asp:CheckBox ID="chkHO_Alcohol_24H" runat="server" Text="Yes" /></td>
                        <td style="width: 100px; height: 18px">
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4" style="text-align: left">
                            <asp:Label ID="Label80" runat="server" CssClass="labelDeatail" Font-Bold="False"
                                Text="H/O of dog bite within a year ?" Width="511px"></asp:Label>
                            <asp:CheckBox ID="chkHO_DogBiteVac_1Y" runat="server" Text="Yes" /></td>
                        <td style="width: 100px; height: 18px">
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4" style="text-align: left">
                            <asp:Label ID="Label81" runat="server" CssClass="labelDeatail" Font-Bold="False"
                                Text="taking rabies vaccination within a year ?" Width="511px"></asp:Label>
                            <asp:CheckBox ID="chkHO_RabiesVaccination_1Y" runat="server" Text="Yes" /></td>
                        <td style="width: 100px; height: 18px">
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4" style="height: 17px">
                            <table style="width: 617px">
                                <tbody>
                                    <tr>
                                        <td colspan="4" style="height: 18px">
                                            <asp:Label ID="Label52" runat="server" CssClass="labelDeatail" Font-Bold="False"
                                                Text="Have you had any of the following ? if yes tick appropriate one:" Width="478px"></asp:Label></td>
                                    </tr>
                                    <tr>
                                        <td style="width: 12px; height: 22px; text-align: right">
                                            <asp:Label ID="Label53" runat="server" CssClass="labelDeatail" Text="Allergy" Width="117px"></asp:Label></td>
                                        <td style="width: 100px; height: 22px">
                                            <asp:CheckBox ID="chkAllergy" runat="server" Text="Yes" Width="40px" />
                                        </td>
                                        <td style="width: 100px; height: 22px; text-align: right">
                                            <asp:Label ID="Label54" runat="server" CssClass="labelDeatail" Text="Amoebiasis"
                                                Width="117px"></asp:Label>
                                        </td>
                                        <td style="width: 100px; height: 22px">
                                            <asp:CheckBox ID="chkAmoebaisis" runat="server" Text="Yes" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="width: 12px; text-align: right">
                                            <asp:Label ID="Label55" runat="server" CssClass="labelDeatail" Text="Cold Cough"
                                                Width="117px"></asp:Label></td>
                                        <td style="width: 100px">
                                            <asp:CheckBox ID="chkColdCough" runat="server" Text="Yes" />
                                        </td>
                                        <td style="width: 100px; text-align: right">
                                            <asp:Label ID="Label56" runat="server" CssClass="labelDeatail" Text="Lung Disease"
                                                Width="117px"></asp:Label></td>
                                        <td style="width: 100px">
                                            <asp:CheckBox ID="chkLungDisease" runat="server" Text="Yes" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="width: 12px; text-align: right">
                                            <asp:Label ID="Label57" runat="server" CssClass="labelDeatail" Text="Endocrine Disorders"
                                                Width="117px"></asp:Label></td>
                                        <td style="width: 100px">
                                            <asp:CheckBox ID="chkEndocrineDiscorders" runat="server" Text="Yes" />
                                        </td>
                                        <td style="width: 100px; text-align: right">
                                            <asp:Label ID="Label58" runat="server" CssClass="labelDeatail" Text="Epilepsy" Width="117px"></asp:Label></td>
                                        <td style="width: 100px">
                                            <asp:CheckBox ID="chkEplilepsy" runat="server" Text="Yes" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="width: 12px; text-align: right">
                                            <asp:Label ID="Label59" runat="server" CssClass="labelDeatail" Text="Influenza" Width="117px"></asp:Label></td>
                                        <td style="width: 100px">
                                            <asp:CheckBox ID="chkInfluenza" runat="server" Text="Yes" />
                                        </td>
                                        <td style="width: 100px; text-align: right">
                                            <asp:Label ID="Label60" runat="server" CssClass="labelDeatail" Text="Tuberculosis"
                                                Width="117px"></asp:Label></td>
                                        <td style="width: 100px">
                                            <asp:CheckBox ID="chkTuberculosis" runat="server" Text="Yes" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="width: 12px; text-align: right">
                                            <asp:Label ID="Label61" runat="server" CssClass="labelDeatail" Text="Kidney Disease"
                                                Width="117px"></asp:Label></td>
                                        <td style="width: 100px">
                                            <asp:CheckBox ID="chkKidneyDisease" runat="server" Text="Yes" />
                                        </td>
                                        <td style="width: 100px; text-align: right">
                                            <asp:Label ID="Label64" runat="server" CssClass="labelDeatail" Text="Polycythemia vera"
                                                Width="117px"></asp:Label></td>
                                        <td style="width: 100px">
                                            <asp:CheckBox ID="chkPolycythemiaVera" runat="server" Text="Yes" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="width: 12px; text-align: right">
                                            <asp:Label ID="Label62" runat="server" CssClass="labelDeatail" Text="Fever" Width="117px"></asp:Label></td>
                                        <td style="width: 100px">
                                            <asp:CheckBox ID="chkFever" runat="server" Text="Yes" />
                                        </td>
                                        <td style="width: 100px; text-align: right">
                                            <asp:Label ID="Label63" runat="server" CssClass="labelDeatail" Text="Gonorrhoea"
                                                Width="117px"></asp:Label></td>
                                        <td style="width: 100px">
                                            <asp:CheckBox ID="chkGonorrhoea" runat="server" Text="Yes" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="width: 12px; text-align: right">
                                            <asp:Label ID="Label65" runat="server" CssClass="labelDeatail" Text="Heart Disease"
                                                Width="117px"></asp:Label></td>
                                        <td style="width: 100px; height: 22px">
                                            <asp:CheckBox ID="chkHeartDisease" runat="server" Text="Yes" />
                                        </td>
                                        <td style="width: 100px; text-align: right">
                                            <asp:Label ID="Label67" runat="server" CssClass="labelDeatail" Text="Bleeding  Tendency"
                                                Width="117px"></asp:Label></td>
                                        <td style="width: 100px; height: 22px">
                                            <asp:CheckBox ID="chkBleedingTendency" runat="server" Text="Yes" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="width: 12px; text-align: right">
                                            <asp:Label ID="Label66" runat="server" CssClass="labelDeatail" Text="Asthma" Width="117px"></asp:Label></td>
                                        <td style="width: 100px">
                                            <asp:CheckBox ID="chkAsthma" runat="server" Text="Yes" />
                                        </td>
                                        <td style="width: 100px; text-align: right">
                                            <asp:Label ID="Label68" runat="server" CssClass="labelDeatail" Text="Leprosy" Width="117px"></asp:Label></td>
                                        <td style="width: 100px">
                                            <asp:CheckBox ID="chkLeprosy" runat="server" Text="Yes" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="width: 12px; text-align: right">
                                            <asp:Label ID="Label69" runat="server" CssClass="labelDeatail" Text="Schizophrenia"
                                                Width="117px"></asp:Label></td>
                                        <td style="width: 100px">
                                            <asp:CheckBox ID="chkSchizophrenia" runat="server" Text="Yes" />
                                        </td>
                                        <td style="width: 100px; text-align: right">
                                            <asp:Label ID="Label71" runat="server" CssClass="labelDeatail" Text="Fainting Attack"
                                                Width="117px"></asp:Label></td>
                                        <td style="width: 100px">
                                            <asp:CheckBox ID="chkFaintingAttack" runat="server" Text="Yes" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="width: 12px; text-align: right">
                                            <asp:Label ID="Label70" runat="server" CssClass="labelDeatail" Text="Diabetes" Width="117px"></asp:Label></td>
                                        <td style="width: 100px">
                                            <asp:CheckBox ID="chkDiabetes" runat="server" Text="Yes" />
                                        </td>
                                        <td style="width: 100px; text-align: right">
                                            <asp:Label ID="Label72" runat="server" CssClass="labelDeatail" Text="Syphilis" Width="117px"></asp:Label></td>
                                        <td style="width: 100px">
                                            <asp:CheckBox ID="chkSyphilis" runat="server" Text="Yes" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="width: 12px; text-align: right">
                                            <asp:Label ID="Label73" runat="server" CssClass="labelDeatail" Text="Leaver Diseases"
                                                Width="117px"></asp:Label></td>
                                        <td style="width: 100px">
                                            <asp:CheckBox ID="chkLiverDiseases" runat="server" Text="Yes" />
                                        </td>
                                        <td style="width: 100px; text-align: right">
                                            <asp:Label ID="Label75" runat="server" CssClass="labelDeatail" Text="Gout" Width="117px"></asp:Label></td>
                                        <td style="width: 100px">
                                            <asp:CheckBox ID="chkGout" runat="server" Text="Yes" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="width: 12px; text-align: right">
                                            <asp:Label ID="Label74" runat="server" CssClass="labelDeatail" Text="Cancer" Width="117px"></asp:Label></td>
                                        <td style="width: 100px; height: 22px">
                                            <asp:CheckBox ID="chkCancer" runat="server" Text="Yes" />
                                        </td>
                                        <td style="width: 100px; text-align: right">
                                            <asp:Label ID="Label76" runat="server" CssClass="labelDeatail" Text="High B.P." Width="117px"></asp:Label></td>
                                        <td style="width: 100px; height: 22px">
                                            <asp:CheckBox ID="chkHighBP" runat="server" Text="Yes" /></td>
                                    </tr>
                                    <tr>
                                        <td style="width: 12px; text-align: right">
                                            <asp:Label ID="Label78" runat="server" CssClass="labelDeatail" Text="Unexplained Wt loss"
                                                Width="117px"></asp:Label></td>
                                        <td style="width: 100px">
                                            <asp:CheckBox ID="chkUnexplainedWtLoss" runat="server" Text="Yes" /></td>
                                        <td style="width: 100px; text-align: right">
                                            <asp:Label ID="Label51" runat="server" CssClass="labelDeatail" Text="Skin Diseases"
                                                Width="117px"></asp:Label></td>
                                        <td style="width: 100px">
                                            <asp:CheckBox ID="chkSkinDiseases" runat="server" Text="Yes" /></td>
                                    </tr>
                                </tbody>
                            </table>
                        </td>
                        <td style="width: 100px; height: 17px">
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4" style="height: 18px">
                            <table style="width: 617px">
                                <tbody>
                                    <tr>
                                        <td colspan="4" style="height: 18px">
                                            <asp:Label ID="Label79" runat="server" CssClass="labelDeatail" Font-Bold="False"
                                                Text="In case of Women " Width="478px"></asp:Label></td>
                                    </tr>
                                    <tr>
                                        <td style="width: 12px">
                                            <asp:Label ID="Label82" runat="server" CssClass="labelDeatail" Text="Are you pregnant?"
                                                Width="117px"></asp:Label></td>
                                        <td style="width: 100px">
                                            <asp:CheckBox ID="chkW_Pregnant" runat="server" Text="Yes" Width="40px" />
                                        </td>
                                        <td style="width: 100px">
                                            &nbsp;</td>
                                        <td style="width: 100px">
                                            &nbsp;</td>
                                    </tr>
                                    <tr>
                                        <td style="width: 12px">
                                            <asp:Label ID="Label83" runat="server" CssClass="labelDeatail" Text="Have you have a child less than 1 year of age ?"
                                                Width="273px"></asp:Label></td>
                                        <td style="width: 100px">
                                            <asp:CheckBox ID="chkW_ChildLess_L6months" runat="server" Text="Yes" /></td>
                                        <td style="width: 100px">
                                        </td>
                                        <td style="width: 100px">
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="width: 12px">
                                            <asp:Label ID="Label84" runat="server" CssClass="labelDeatail" Text="Have you have abortion in last 6 Months ?"
                                                Width="273px"></asp:Label></td>
                                        <td style="width: 100px">
                                            <asp:CheckBox ID="chkW_Abortion_6Mon" runat="server" Text="Yes" /></td>
                                        <td style="width: 100px">
                                        </td>
                                        <td style="width: 100px">
                                        </td>
                                    </tr>
                                </tbody>
                            </table>
                        </td>
                        <td style="width: 100px; height: 18px">
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4" style="text-align: left">
                            &nbsp;<asp:Label ID="Label85" runat="server" CssClass="labelDeatail" Font-Bold="False"
                                Text="Have you read and understood all the information presented to you and have answered all the quetiones ?"
                                Width="511px"></asp:Label>
                            <asp:CheckBox ID="chkFDA_REQ" runat="server" Text="Yes" /></td>
                        <td style="width: 100px; height: 18px">
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4" style="height: 18px">
                            <table style="width: 617px">
                                <tbody>
                                    <tr>
                                        <td colspan="5" style="height: 18px">
                                            <asp:Label ID="Label86" runat="server" CssClass="labelDeatail" Font-Bold="False"
                                                Text="For Blood bank use only." Width="478px"></asp:Label></td>
                                        <td colspan="1" style="height: 18px">
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="5" style="height: 18px">
                                            <asp:Label ID="Label90" runat="server" CssClass="labelDeatail" Font-Bold="False"
                                                Text="Site for venipuncture" Width="478px"></asp:Label></td>
                                        <td colspan="1" style="height: 18px">
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="width: 142px;">
                                            <asp:Label ID="Label87" runat="server" CssClass="labelDeatail" Text="Median cubital vein"
                                                Width="117px"></asp:Label></td>
                                        <td>
                                            <asp:CheckBox ID="chkS_MedianCubital_Vein" runat="server" Text="Yes" Width="40px" />
                                        </td>
                                        <td>
                                        </td>
                                        <td style="width: 119px;">
                                            <asp:Label ID="Label91" runat="server" CssClass="labelDeatail" Text="Lateral cubital vein"
                                                Width="100px"></asp:Label></td>
                                        <td>
                                            &nbsp;<asp:CheckBox ID="chkS_Lateral_Vain" runat="server" Text="Yes" Width="40px" /></td>
                                        <td>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="width: 142px;">
                                            <asp:Label ID="Label88" runat="server" CssClass="labelDeatail" Text="Middle cubital vein"
                                                Width="117px"></asp:Label></td>
                                        <td>
                                            <asp:CheckBox ID="chkMiddle_Cubital_Vein" runat="server" Text="Yes" /></td>
                                        <td>
                                        </td>
                                        <td style="width: 119px;">
                                            <asp:Label ID="Label92" runat="server" CssClass="labelDeatail" Text="Voluntary Donor"
                                                Width="100px"></asp:Label></td>
                                        <td>
                                            <asp:CheckBox ID="chkVoluntary_Donor" runat="server" Text="Yes" /></td>
                                        <td>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="width: 142px;">
                                            <asp:Label ID="Label89" runat="server" CssClass="labelDeatail" Text="Regular Voluntary Donor"
                                                Width="117px"></asp:Label></td>
                                        <td>
                                            <asp:CheckBox ID="chkRegular_Vol_Donor" runat="server" Text="Yes" /></td>
                                        <td>
                                        </td>
                                        <td style="width: 119px;">
                                            <asp:Label ID="Label93" runat="server" CssClass="labelDeatail" Text="Replacement Donor"
                                                Width="100px"></asp:Label></td>
                                        <td>
                                            <asp:CheckBox ID="chkReplacement_Donor" runat="server" Text="Yes" /></td>
                                        <td>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="width: 142px;">
                                            <asp:Label ID="Label94" runat="server" CssClass="labelDeatail" Text="Blood Pressure"
                                                Width="117px"></asp:Label></td>
                                        <td>
                                            <asp:TextBox ID="txt_BloodPressure"
                                                runat="server" Width="93px"></asp:TextBox></td>
                                        <td>
                                        </td>
                                        <td style="width: 119px;">
                                            <asp:Label ID="Label95" runat="server" CssClass="labelDeatail" Text="Pedal Oedema"
                                                Width="100px"></asp:Label></td>
                                        <td>
                                            &nbsp;<asp:TextBox ID="txt_PedalOedema" runat="server" Width="70px"></asp:TextBox></td>
                                        <td>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="width: 142px;">
                                            <asp:Label ID="Label96" runat="server" CssClass="labelDeatail" Text="Pulse Rate"
                                                Width="117px"></asp:Label></td>
                                        <td>
                                            <asp:TextBox ID="txt_PulseRate"
                                                runat="server" Width="93px"></asp:TextBox></td>
                                        <td>
                                        </td>
                                        <td style="width: 119px;">
                                            &nbsp;<asp:Label ID="Label99" runat="server" CssClass="labelDeatail" Text="Clubbing" Width="100px"></asp:Label></td>
                                        <td>
                                            &nbsp;<asp:TextBox ID="txt_Clubbing" runat="server" Width="70px"></asp:TextBox></td>
                                        <td>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="width: 142px;">
                                            <asp:Label ID="Label97" runat="server" CssClass="labelDeatail" Text="Temperature"
                                                Width="117px"></asp:Label></td>
                                        <td>
                                            <asp:TextBox ID="txt_Temperature"
                                                runat="server" Width="93px"></asp:TextBox></td>
                                        <td>
                                        </td>
                                        <td style="width: 119px;">
                                            <asp:Label ID="Label100" runat="server" CssClass="labelDeatail" Text="Lymphadenopathy"
                                                Width="100px"></asp:Label></td>
                                        <td>
                                            &nbsp;<asp:TextBox ID="txt_Lymphadenopathy" runat="server" Width="70px"></asp:TextBox></td>
                                        <td>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="width: 142px;">
                                            <asp:Label ID="Label98" runat="server" CssClass="labelDeatail" Text="Venipuncture Site"
                                                Width="117px"></asp:Label></td>
                                        <td>
                                            <asp:TextBox ID="txt_Venipuncture_Site" runat="server" Width="93px"></asp:TextBox></td>
                                        <td>
                                        </td>
                                        <td style="width: 119px;">
                                            <asp:Label ID="Label101" runat="server" CssClass="labelDeatail" Text="Volume" Width="100px"></asp:Label></td>
                                        <td style="text-align: left;">
                                            &nbsp;<asp:TextBox ID="txt_Volume" runat="server" Width="70px"></asp:TextBox></td>
                                        <td style="text-align: right">
                                        </td>
                                    </tr>
                                </tbody>
                            </table>
                        </td>
                        <td style="width: 100px; height: 18px">
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4" style="height: 18px; text-align: right;">
                            &nbsp;
                            </td>
                        <td style="width: 100px; height: 18px">
                        </td>
                    </tr>
                </tbody>
            </table>
        </asp:View>
    </asp:MultiView>
</asp:Content>

