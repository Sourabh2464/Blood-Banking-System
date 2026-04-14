<%@ Page Language="C#" MasterPageFile="~/MasterPage_Relocare.master" AutoEventWireup="true" CodeFile="frmPurchaseOrderofHos.aspx.cs" Inherits="frmPurchaseOrderofHos" Title="Untitled Page" %>
<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<script language="javascript" type="text/javascript" src="Javascript/Common.js"></script>
<script language="javascript" type="text/javascript" src="Javascript/PurchaseValidation.js"></script>
<script type="text/javascript" language="javascript">

       
    function CalculateRate()
    {
//        var Qty,Rate,Total;        
//        Qty=document.getElementById("ctl00_ContentPlaceHolder1_txtinputqty").value;
//        Rate=document.getElementById("ctl00_ContentPlaceHolder1_txtrate").value;
//        Total=Number(Qty)* Number(Rate);
//        document.getElementById("ctl00_ContentPlaceHolder1_txtamount").value=Total;
       
    }        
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
 
 <div>
    <asp:MultiView ID="mltView" runat="server">
    
           <asp:View ID="vwDetail" runat="server">
               <table style="width:100%" border ="0" class="tdfordetail">
                   <tr>
                       <td class="tdclass" align="right" colspan="8">
                           <asp:ScriptManager id="ScriptManager1" runat="server">
                           </asp:ScriptManager>
                           <asp:ImageButton   ID="btnsave" runat="server" AccessKey="A" ImageAlign="AbsMiddle" 
                                                                OnClick="btnsave_Click" ToolTip="Click to add new record" ImageUrl="~/Images/Save.jpg" />
                           <asp:ImageButton   ID="btnback" runat="server" AccessKey="A" ImageAlign="AbsMiddle" 
                                                                OnClick="btnback_Click" ToolTip="Click to add new record" CausesValidation="False" ImageUrl="~/Images/Back.jpg" />
                           
                           </td>
                   </tr>
                   <tr>
                       <td class="tdfordetail" colspan="10" style="width: 698px; height: 17px; background-color: #ccedff; background-image: none;">
                           <asp:Label ID="Label11A" runat="server" Font-Bold="True" Height="14px" Text="Purchase Invoice  Profile"
                               Width="171px" CssClass=" labelDeatail"></asp:Label>
                       </td>
                   </tr>
                   <tr>
                       <td class="tdfordetail" style="height: 30px; width: 137px; text-align: left;">
                           <asp:Label ID="lblustype" runat="server" Font-Bold="False" Text="Purchase Invoice No." Width="118px" CssClass="labelDeatail"></asp:Label></td>
                       <td class="tdfordetail" style="width: 240px; height: 30px">
                           <asp:TextBox ID="txt_PurchaseInvoiceNo" runat="server" CssClass="TextBoxDeatail"
                               TabIndex="12" Width="182px" Enabled="False"></asp:TextBox></td>
                       <td class="tdclass" style="height: 30px; width: 117px;">
                           <asp:Label ID="lbluserrole" runat="server" Font-Bold="False" Text="Purchase Invoice Date" Width="132px" CssClass="labelDeatail"></asp:Label></td>
                       <td class="tdclass" style="width: 208px; height: 30px" colspan="4">
                           <asp:TextBox ID="txt_PurchaseInvoiceDate" runat="server" CssClass="TextBoxDeatail"
                               TabIndex="12" Width="107px"></asp:TextBox>
                           <asp:Image ID="Image11" runat="server" Height="19px" ImageUrl="~/Images/cal.gif" Width="25px" />
                           <cc1:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="txt_PurchaseInvoiceDate">
                           </cc1:CalendarExtender>
                       </td>
                   </tr>
                   <tr>
                       <td class="tdfordetail" style="width: 137px; height: 30px; text-align: left;">
                           <asp:Label ID="Label14" runat="server" CssClass="labelDeatail" Font-Bold="False"
                               Text="Supplier" Width="118px"></asp:Label>&nbsp;</td>
                       <td class="tdfordetail" colspan="1" style="width: 240px; height: 30px">
                           <asp:DropDownList ID="drp_SupplierName" runat="server" CssClass="DrpDownDeatail"
                               Width="191px">
                               <asp:ListItem>- Select -</asp:ListItem>
                           </asp:DropDownList></td>
                       <td class="tdclass" colspan="1" style="height: 30px; width: 117px;">
                           </td>
                       <td class="tdfordetail" style="height: 30px; width: 186px;">
                           </td>
                   </tr>
                   <tr>
                       <td class="tdfordetail" style="height: 30px; width: 137px; text-align: left;">
                           <asp:Label ID="Label77" runat="server" Font-Bold="False" Text="Total Price" Width="118px" CssClass="labelDeatail"></asp:Label></td>
                       <td class="tdfordetail" style="width: 240px; height: 20px">
                           <asp:TextBox ID="txt_TotalInvoiceAmount" runat="server" Width="183px" CssClass="TextBoxDeatail"></asp:TextBox></td>
                       <td class="tdfordetail" style="height: 20px; width: 117px;">
                           <asp:LinkButton ID="LinkButton1" runat="server" BorderColor="Blue" ForeColor="Blue"
                               Width="98px" OnClick="LinkButton1_Click" Font-Size="Small">Add Details</asp:LinkButton></td>
                       <td class="tdfordetail" style="width: 208px; height: 20px" colspan="4">
                           </td>
                   </tr>
                   <tr>
                       <td class="tdfordetail" style="width: 137px; height: 30px; text-align: left;">
                           <asp:Label ID="Label10" runat="server" CssClass="labelDeatail" Font-Bold="False"
                               Text="Reason" Width="118px"></asp:Label></td>
                       <td class="tdfordetail" style="width: 240px; height: 20px">
                           <asp:TextBox ID="txtReason" runat="server" CssClass="TextBoxDeatail" Width="183px"></asp:TextBox></td>
                       <td class="tdfordetail" style="width: 117px; height: 20px">
                       </td>
                       <td class="tdfordetail" colspan="4" style="width: 208px; height: 20px">
                       </td>
                   </tr>
               </table>
               
               <asp:Panel ID="pnlDetail" runat="server" CssClass="modalPopup" Height="160%" Style="display: none"
                   Width="30%">
                   <asp:Panel ID="pnlHead" runat="server" CssClass="modalPopupHeader" Width="325px">
                       <div>
                           <span>
                               <asp:Label ID="lblHeader" runat="server" CssClass="labelHead" Font-Bold="True" Text="Purchase Item Details"></asp:Label></span>&nbsp;</div>
                   </asp:Panel>
                   <asp:UpdatePanel id="UpdatePanel2" runat="server">
                       <contenttemplate>
<TABLE style="WIDTH: 175px" class="tdfordetail" cellSpacing=0 cellPadding=1 border=0><TBODY><TR><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray" colSpan=2>&nbsp;<asp:Label id="lblStatus" runat="server" Font-Bold="True" CssClass="labelStatus" __designer:wfdid="w29"></asp:Label></TD></TR><TR><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; WIDTH: 121px; HEIGHT: 25px"><asp:Label id="Label12" runat="server" Width="110px" Text="Blood Group Type" CssClass="labelDeatail" __designer:wfdid="w32"></asp:Label></TD><TD style="WIDTH: 50px; HEIGHT: 25px"><asp:DropDownList id="drp_BGroupe_Type" runat="server" Width="174px" CssClass="DrpDownDeatail" __designer:wfdid="w5" DataTextField="BGType" DataValueField="BGTypeID"><asp:ListItem>-Select-</asp:ListItem>
</asp:DropDownList></TD></TR><TR><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; WIDTH: 121px; HEIGHT: 25px"><asp:Label id="Label3" runat="server" Width="99px" Text="Batch ID" CssClass="labelDeatail" __designer:wfdid="w30"></asp:Label></TD><TD style="WIDTH: 50px; HEIGHT: 25px"><asp:TextBox id="txt_Batch_ID" runat="server" Width="169px" CssClass="TextBoxDeatail" __designer:wfdid="w31" MaxLength="8"></asp:TextBox></TD></TR><TR><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; WIDTH: 121px; HEIGHT: 21px" colSpan=1 rowSpan=1><asp:Label id="Label13" runat="server" Width="99px" Text="Segment No" CssClass="labelDeatail" __designer:wfdid="w30"></asp:Label></TD><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; HEIGHT: 21px" colSpan=2 rowSpan=1><asp:TextBox id="txtSegmentNo" runat="server" Width="169px" CssClass="TextBoxDeatail" __designer:wfdid="w7" MaxLength="8"></asp:TextBox></TD></TR><TR><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; WIDTH: 121px; HEIGHT: 21px" colSpan=1 rowSpan=4><asp:Label id="Label1" runat="server" Width="110px" Text="Blood Group Name" CssClass="labelDeatail" __designer:wfdid="w32"></asp:Label></TD><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; HEIGHT: 21px" colSpan=2 rowSpan=4><asp:DropDownList id="drp_BloodGroup_Name_List" runat="server" Width="174px" CssClass="DrpDownDeatail" __designer:wfdid="w33" DataTextField="Blood_Name" DataValueField="Blood_Name"><asp:ListItem>-Select-</asp:ListItem>
</asp:DropDownList></TD></TR><TR></TR><TR></TR><TR></TR><TR><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; WIDTH: 121px; HEIGHT: 21px" colSpan=1 rowSpan=1><asp:Label id="Label2" runat="server" Width="99px" Text="Blood Group Qty" CssClass="labelDeatail" __designer:wfdid="w34"></asp:Label></TD><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; HEIGHT: 21px" colSpan=2 rowSpan=1><asp:TextBox id="txt_BloodGroupQty" runat="server" Width="168px" CssClass="TextBoxDeatail" __designer:wfdid="w35"></asp:TextBox></TD></TR><TR><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; WIDTH: 121px; HEIGHT: 21px" colSpan=1 rowSpan=1><asp:Label id="Label4" runat="server" Width="99px" Text="Blood Group Unit" CssClass="labelDeatail" __designer:wfdid="w36"></asp:Label></TD><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; HEIGHT: 21px" colSpan=2 rowSpan=1><asp:DropDownList id="drp_BloodGroupQTYUnit" runat="server" Width="174px" CssClass="DrpDownDeatail" __designer:wfdid="w37"><asp:ListItem>ml</asp:ListItem>
</asp:DropDownList></TD></TR><TR><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; WIDTH: 121px; HEIGHT: 21px" colSpan=1 rowSpan=1><asp:Label id="Label9" runat="server" Width="99px" Text="Packet Rate" CssClass="labelDeatail" __designer:wfdid="w40"></asp:Label></TD><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; HEIGHT: 21px" colSpan=2 rowSpan=1><asp:TextBox id="txt_BloodGroupRate" runat="server" Width="168px" CssClass="TextBoxDeatail" __designer:wfdid="w41"></asp:TextBox></TD></TR><TR><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; WIDTH: 121px; HEIGHT: 21px" colSpan=1 rowSpan=1><asp:Label id="Label7" runat="server" Width="112px" Text="Blood Packing Date" CssClass="labelDeatail" __designer:wfdid="w44"></asp:Label></TD><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; HEIGHT: 21px" colSpan=2 rowSpan=1><asp:TextBox id="txt_BloodPakingDate" runat="server" Width="119px" CssClass="TextBoxDeatail" __designer:wfdid="w45"></asp:TextBox> <asp:Image id="Image1" runat="server" Width="25px" ImageUrl="~/Images/cal.gif" Height="19px" __designer:wfdid="w46"></asp:Image> <cc1:CalendarExtender id="CalendarExtender11" runat="server" TargetControlID="txt_BloodPakingDate" __designer:wfdid="w47"></cc1:CalendarExtender> <asp:CompareValidator id="CompareValidator1" runat="server" Font-Size="Small" Font-Names="Microsoft Sans Serif" __designer:wfdid="w5" Display="Dynamic" ControlToValidate="txt_BloodPakingDate" Operator="DataTypeCheck" Type="Date" ErrorMessage="Enter Date In Correct Format"></asp:CompareValidator></TD></TR><TR><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; WIDTH: 121px; HEIGHT: 21px" colSpan=1 rowSpan=1><asp:Label id="Label8" runat="server" Width="99px" Text="Blood Expiry Date" CssClass="labelDeatail" __designer:wfdid="w48"></asp:Label></TD><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; HEIGHT: 21px" colSpan=2 rowSpan=1><asp:TextBox id="txt_BloodExpiryDate" runat="server" Width="119px" CssClass="TextBoxDeatail" __designer:wfdid="w49"></asp:TextBox> <asp:Image id="Image2" runat="server" Width="25px" ImageUrl="~/Images/cal.gif" Height="19px" __designer:wfdid="w50"></asp:Image> <cc1:CalendarExtender id="CalendarExtender2" runat="server" TargetControlID="txt_BloodExpiryDate" __designer:wfdid="w51"></cc1:CalendarExtender> <asp:CompareValidator id="CompareValidator2" runat="server" Font-Size="Small" Font-Names="Microsoft Sans Serif" __designer:wfdid="w7" Display="Dynamic" ControlToValidate="txt_BloodExpiryDate" Operator="DataTypeCheck" Type="Date" ErrorMessage="Enter Date In Correct Format"></asp:CompareValidator> <asp:CompareValidator id="CompareValidator3" runat="server" Width="218px" Font-Size="Small" Font-Names="Microsoft Sans Serif" __designer:wfdid="w8" Display="Dynamic" ControlToValidate="txt_BloodExpiryDate" Operator="GreaterThan" Type="Date" ErrorMessage="Expiry Date Must Be Greater Than Packing Date" ControlToCompare="txt_BloodPakingDate"></asp:CompareValidator> </TD></TR><TR><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; WIDTH: 121px; HEIGHT: 21px" colSpan=1 rowSpan=1></TD><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; HEIGHT: 21px" colSpan=2 rowSpan=1><asp:CheckBox id="chkApplyCharges" runat="server" Text="Apply Charges" CssClass="labelDeatail" __designer:wfdid="w11"></asp:CheckBox></TD></TR><TR><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; HEIGHT: 21px" colSpan=2 rowSpan=1></TD></TR></TBODY></TABLE>&nbsp;&nbsp;&nbsp; <asp:HiddenField id="hdnSuppId" runat="server" __designer:wfdid="w52" Value="0"></asp:HiddenField><asp:HiddenField id="hdnModeType" runat="server" __designer:wfdid="w53"></asp:HiddenField><asp:HiddenField id="hdnParameterGroupId" runat="server" __designer:wfdid="w54"></asp:HiddenField><asp:HiddenField id="hdnsearch" runat="server" __designer:wfdid="w55"></asp:HiddenField><asp:HiddenField id="hdnSearchVal" runat="server" __designer:wfdid="w56"></asp:HiddenField> 
</contenttemplate>
                       <triggers>
<asp:AsyncPostBackTrigger ControlID="btnaddnew" EventName="Click"></asp:AsyncPostBackTrigger>
<asp:AsyncPostBackTrigger ControlID="OkButton" EventName="Click"></asp:AsyncPostBackTrigger>
<asp:AsyncPostBackTrigger ControlID="txt_TotalInvoiceAmount" EventName="TextChanged"></asp:AsyncPostBackTrigger>
</triggers>
                   </asp:UpdatePanel>
                   <table border="0" cellpadding="0" cellspacing="0" style="width: 42%">
                       <tr>
                           <td style="width: 297px; height: 40px; text-align: center">
                               <hr style="width: 282px; height: 1px" />
                               <asp:ImageButton   ID="OkButton" runat="server" AccessKey="A" ImageAlign="AbsMiddle" 
                                                                OnClick="OkButton_Click" ToolTip="Click to add new Blood Purchase record" ImageUrl="~/Images/Ok.jpg" />
                              
                               <asp:Button ID="CancelButton" runat="server" AccessKey="N" OnClick="CancelButton_Click"
                                   Text="Cancel" /></td>
                       </tr>
                       <tr>
                           <td style="width: 297px; height: 40px; text-align: center">
                               <asp:Label ID="Label5" runat="server" CssClass="labelDeatail" Text="Packet Qty" Visible="False"
                                   Width="99px"></asp:Label><asp:TextBox ID="txt_PacketQty" runat="server" CssClass="TextBoxDeatail"
                                       Visible="False" Width="168px">1</asp:TextBox><asp:Label ID="Label6" runat="server"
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
               <cc1:modalpopupextender id="ModalPopupExtender" runat="server" backgroundcssclass="modalBackground"
                   cancelcontrolid="CancelButton" dropshadow="true" oncancelscript="HideModalPopup()"
                   popupcontrolid="pnlDetail" popupdraghandlecontrolid="pnlHead" targetcontrolid="pnlHead">
                                        </cc1:modalpopupextender>
            
        <asp:UpdatePanel id="UpdatePanel12" runat="server">
                       <contenttemplate>
<asp:DataGrid id="dtgPurchaseDetails" runat="server" CssClass="datagrid" __designer:wfdid="w13" OnSelectedIndexChanged="dtgPurchaseDetails_SelectedIndexChanged" meta:resourcekey="dtgppResource1" OnSortCommand="OnColSortSelected" AllowSorting="True" GridLines="None" ShowFooter="True" OnPageIndexChanged="dtgPurchaseDetails_PageIndexChanged" OnItemDataBound="dtgPurchaseDetails_ItemDataBound" OnItemCommand="dtgPurchaseDetails_ItemCommand" AllowPaging="True" AutoGenerateColumns="False" CellPadding="0">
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
</asp:DataGrid> <asp:DataGrid id="dtgPurchaseDetailsEdit" runat="server" CssClass="datagrid" __designer:wfdid="w13" meta:resourcekey="dtgppResource1" OnSortCommand="OnColSortSelected" AllowSorting="True" GridLines="None" ShowFooter="True" OnPageIndexChanged="dtgPurchaseDetails_PageIndexChanged" OnItemDataBound="dtgPurchaseDetails_ItemDataBound" OnItemCommand="dtgPurchaseDetailsEdit_ItemCommand" AllowPaging="True" AutoGenerateColumns="False" CellPadding="0">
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
</ContentTemplate>
            <triggers>
<asp:AsyncPostBackTrigger ControlID="dtgPurchaseDetails" EventName="ItemCommand"></asp:AsyncPostBackTrigger>
</triggers>
                                        </asp:UpdatePanel>
        </asp:View>  &nbsp;
            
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
                        <td class="tdclass" style="height: 17px; background-color: #ccedff; width: 852px; background-image: none;" colspan="3">
                            <asp:Label ID="Label22" runat="server" Font-Bold="True" Height="20px" Text="Blood Purchase Form"
                                Width="203px" CssClass="labelDeatail"></asp:Label></td>
                    </tr>
                    <tr>
                        <td class="tdclass" style="height: 23px; text-align: right;" align="center" colspan="3">
                            &nbsp;<br />
                            <br />
                            <asp:ImageButton   ID="btnaddnew" runat="server" AccessKey="A" ImageAlign="AbsMiddle" ImageUrl="~/Images/add_new.jpg"
                                                                OnClick="btnaddnew_Click" ToolTip="Click to add new record" CausesValidation="False" />
                           
                            <asp:DataGrid ID="dtgPurchaseMaster" runat="server" AllowPaging="True" AllowSorting="True"
                                AutoGenerateColumns="False" CellPadding="0" CssClass="datagrid" GridLines="None"
                                meta:resourcekey="dtgppResource1" OnItemCommand="dtgPurchaseMaster_ItemCommand"
                                OnItemDataBound="dtgPurchaseMaster_ItemDataBound" OnPageIndexChanged="dtgPurchaseMaster_PageIndexChanged"
                                OnSortCommand="dtgPurchaseMaster_SortCommand" ShowFooter="True" OnInit="dtgPurchaseMaster_Init" OnSelectedIndexChanged="dtgPurchaseMaster_SelectedIndexChanged">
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
                                    <asp:BoundColumn DataField="HPurchase_ID" HeaderText="HPurchase ID" SortExpression="HPurchase_ID" Visible="False"></asp:BoundColumn>
                                    <asp:BoundColumn DataField="Supplier_ID" HeaderText="Supplier ID" SortExpression="Supplier_ID" Visible="False"></asp:BoundColumn>
                                    <asp:BoundColumn DataField="Purchase_ID" HeaderText="Purchase ID" SortExpression="Purchase_ID" Visible="False"></asp:BoundColumn>
                                    <asp:BoundColumn DataField="Supplier_Name" HeaderText="Supplier Name" SortExpression="Supplier_Name"></asp:BoundColumn>
                                    <asp:BoundColumn DataField="PHos_Lab_BloodBank_Name" HeaderText="Hos/Lab/BloodBank Name" SortExpression="PHos_Lab_BloodBank_Name">
                                    </asp:BoundColumn>
                                    <asp:BoundColumn DataField="Purchase_Date" HeaderText="Purchase Date" SortExpression="Purchase_Date"></asp:BoundColumn>
                                    <asp:BoundColumn DataField="TotalPrice" HeaderText="TotalPrice" SortExpression="TotalPrice"></asp:BoundColumn>
                                    <asp:BoundColumn DataField="Remarks" HeaderText="Remarks" SortExpression="Remarks"></asp:BoundColumn>
                                    <asp:BoundColumn DataField="BillEntry_Date" HeaderText="BillEntry Date" SortExpression="BillEntry_Date"></asp:BoundColumn>
                                </Columns>
                            </asp:DataGrid></td>
                    </tr>
                    <tr>
                        <td class="tdclass" colspan="3" style="height: 21px" align="left">
                            &nbsp; &nbsp;
                            &nbsp;&nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td align="left" class="tdclass" colspan="3" style="height: 21px">
                            &nbsp;
                                    &nbsp; &nbsp;&nbsp;
                        </td>
                    </tr>
                </table>
                </asp:View>         
    </asp:MultiView>
  </div> 
</asp:Content>

