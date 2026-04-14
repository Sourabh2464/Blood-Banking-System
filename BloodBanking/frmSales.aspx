<%@ Page Language="C#" MasterPageFile="~/MasterPage_Relocare.master" AutoEventWireup="true" CodeFile="frmSales.aspx.cs" Inherits="frmSales" Title="Untitled Page"  enableEventValidation="false"%>
<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<script language="javascript" type="text/javascript" src="Javascript/Common.js"></script>
<script language="javascript" type="text/javascript" src="Javascript/Common.js"></script>
<script language="javascript" type="text/javascript" src="Javascript/SalesValdation.js"></script>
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
               <asp:ScriptManager id="ScriptManager1" runat="server">
               </asp:ScriptManager>
          <table style="width:100%" border ="0" class="tdfordetail">
                   <tr>
                       <td class="tdclass" >
                           <asp:UpdatePanel id="UpdatePanel3" runat="server">
                               <contenttemplate>
<TABLE style="WIDTH: 100%" class="tdfordetail" border=0><TBODY><TR><TD style="HEIGHT: 49px" class="tdclass" align=right colSpan=8><asp:ImageButton accessKey="A" id="btnsave" onclick="btnsave_Click" runat="server" ImageUrl="~/Images/Save.jpg" CausesValidation="False" ImageAlign="AbsMiddle" ToolTip="Click to save the record" Enabled="False"></asp:ImageButton> <asp:ImageButton accessKey="A" id="btnback" onclick="btnback_Click" runat="server" ImageUrl="~/Images/Back.jpg" CausesValidation="False" ImageAlign="AbsMiddle" ToolTip="Click to go to previous page"></asp:ImageButton> </TD></TR><TR><TD style="BACKGROUND-IMAGE: none; WIDTH: 698px; HEIGHT: 17px; BACKGROUND-COLOR: #ccedff" class="tdfordetail" colSpan=10><asp:Label id="Label111A" runat="server" Width="171px" Height="14px" Text="Sales Invoice  Profile" Font-Bold="True" CssClass=" labelDeatail"></asp:Label> </TD></TR><TR><TD style="WIDTH: 137px; HEIGHT: 30px" class="tdfordetail"><asp:Label id="lblustype" runat="server" Width="114px" Text="Sales Invoice No." Font-Bold="False" CssClass="labelDeatail"></asp:Label></TD><TD style="WIDTH: 240px; HEIGHT: 30px" class="tdfordetail"><asp:TextBox id="txt_SalesInvoiceNo" tabIndex=12 runat="server" Width="182px" CssClass="TextBoxDeatail"></asp:TextBox></TD><TD style="WIDTH: 125px; HEIGHT: 30px" class="tdclass"><asp:Label id="lbluserrole" runat="server" Width="114px" Text="Sales Invoice Date" Font-Bold="False" CssClass="labelDeatail"></asp:Label></TD><TD style="WIDTH: 208px; HEIGHT: 30px" class="tdclass" colSpan=4><asp:TextBox id="txt_salesInvoiceDate" tabIndex=12 runat="server" Width="107px" CssClass="TextBoxDeatail"></asp:TextBox> <asp:Image id="Image11" runat="server" Width="25px" ImageUrl="~/Images/cal.gif" Height="19px"></asp:Image> <cc1:CalendarExtender id="CalendarExtender1" runat="server" TargetControlID="txt_salesInvoiceDate">
                           </cc1:CalendarExtender> </TD></TR><TR><TD style="WIDTH: 137px" class="tdfordetail"><asp:Label id="Label16" runat="server" Width="114px" Text="Customer" Font-Bold="False" CssClass="labelDeatail"></asp:Label></TD><TD style="WIDTH: 240px; HEIGHT: 20px" class="tdfordetail" colSpan=1><asp:DropDownList id="drp_CustomerName" runat="server" Width="191px" CssClass="DrpDownDeatail" OnSelectedIndexChanged="drp_CustomerName_SelectedIndexChanged" DataValueField="Customer_ID" DataTextField="Customer_Name"><asp:ListItem>-Select-</asp:ListItem>
</asp:DropDownList><BR /><asp:TextBox id="txt_MasterPatientName" runat="server" Width="183px" CssClass="TextBoxDeatail"></asp:TextBox></TD><TD style="WIDTH: 125px; HEIGHT: 20px" class="tdclass" colSpan=1>&nbsp; </TD><TD style="WIDTH: 186px; HEIGHT: 20px" class="tdfordetail"></TD></TR><TR><TD style="WIDTH: 137px; HEIGHT: 20px" class="tdfordetail"><asp:Label id="Label77" runat="server" Width="114px" Text="Total Price" Font-Bold="False" CssClass="labelDeatail"></asp:Label></TD><TD style="WIDTH: 240px; HEIGHT: 20px" class="tdfordetail"><asp:TextBox id="txt_TotalInvoiceAmount" runat="server" Width="183px" CssClass="TextBoxDeatail"></asp:TextBox></TD><TD style="WIDTH: 125px; HEIGHT: 20px" class="tdfordetail"><asp:LinkButton id="LinkButton1" onclick="LinkButton1_Click" runat="server" Width="98px" Font-Size="Small" ForeColor="Blue" BorderColor="Blue">Add Details</asp:LinkButton></TD><TD style="WIDTH: 208px; HEIGHT: 20px" class="tdfordetail" colSpan=4></TD></TR><TR><TD style="WIDTH: 137px; HEIGHT: 20px" class="tdfordetail"><asp:Label id="Label10" runat="server" Width="114px" Text="Reason" Font-Bold="False" CssClass="labelDeatail"></asp:Label></TD><TD style="WIDTH: 240px; HEIGHT: 20px" class="tdfordetail"><asp:TextBox id="txt_Reason" runat="server" Width="183px" CssClass="TextBoxDeatail"></asp:TextBox></TD><TD style="WIDTH: 125px; HEIGHT: 20px" class="tdfordetail"></TD><TD style="WIDTH: 208px; HEIGHT: 20px" class="tdfordetail" colSpan=4></TD></TR></TBODY></TABLE><asp:HiddenField id="hdnPatientID" runat="server"></asp:HiddenField> <asp:HiddenField id="hdnPatientName" runat="server"></asp:HiddenField> 
</contenttemplate>
                           </asp:UpdatePanel>
                       </td> 
                       </tr>
                       </table>
               
               <asp:Panel ID="pnlDetail" runat="server" CssClass="modalPopup" Height="160%" Style="display: none"
                   Width="30%">
                   <asp:Panel ID="pnlHead" runat="server" CssClass="modalPopupHeader" Width="351px" Height="20px">
                       <div>
                           <span>
                               <asp:Label ID="lblHeader" runat="server" CssClass="labelHead" Font-Bold="True" Text="Sales Item Details"></asp:Label></span>&nbsp;</div>
                   </asp:Panel>
                   <asp:UpdatePanel id="UpdatePanel2" runat="server">
                       <contenttemplate>
<TABLE style="WIDTH: 175px" class="tdfordetail" cellSpacing=0 cellPadding=1 border=0><TBODY><TR><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray" colSpan=2>&nbsp;<asp:Label id="lblStatus11" runat="server" Font-Bold="True" CssClass="labelStatus" __designer:wfdid="w13"></asp:Label></TD></TR><TR><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; WIDTH: 97px; HEIGHT: 25px"><asp:Label id="Label1322" runat="server" Width="124px" Text="Blood Group Type" CssClass="labelDeatail" __designer:wfdid="w14"></asp:Label></TD><TD style="WIDTH: 50px; HEIGHT: 25px"><asp:DropDownList id="drp_BloodGroup_Type" runat="server" Width="174px" CssClass="DrpDownDeatail" DataTextField="BGType" DataValueField="BGTypeID" OnSelectedIndexChanged="drp_BloodGroup_Type_SelectedIndexChanged" __designer:wfdid="w15" AutoPostBack="True"><asp:ListItem>-Select-</asp:ListItem>
</asp:DropDownList></TD></TR><TR><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; WIDTH: 97px; HEIGHT: 25px"><asp:Label id="LabelA1" runat="server" Width="124px" Text="Blood Group Name" CssClass="labelDeatail" __designer:wfdid="w16"></asp:Label></TD><TD style="WIDTH: 50px; HEIGHT: 25px"><asp:DropDownList id="drp_BloodGroup_Name_List" runat="server" Width="174px" CssClass="DrpDownDeatail" DataTextField="Blood_Name" DataValueField="Blood_Name" OnSelectedIndexChanged="drp_BloodGroup_Name_List_SelectedIndexChanged" __designer:wfdid="w17" AutoPostBack="True" AppendDataBoundItems="True"><asp:ListItem>-Select-</asp:ListItem>
</asp:DropDownList></TD></TR><TR><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; WIDTH: 97px; HEIGHT: 21px" colSpan=1 rowSpan=4><asp:Label id="Label333" runat="server" Width="99px" Text="Batch ID" CssClass="labelDeatail" __designer:wfdid="w18"></asp:Label></TD><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; HEIGHT: 21px" colSpan=2 rowSpan=4><asp:DropDownList id="drp_Batch_ID" runat="server" Width="174px" CssClass="DrpDownDeatail" DataTextField="Batch_ID" DataValueField="Stock_ID" OnSelectedIndexChanged="drp_Batch_ID_SelectedIndexChanged" __designer:wfdid="w19" AutoPostBack="True"><asp:ListItem>-Select-</asp:ListItem>
</asp:DropDownList></TD></TR><TR></TR><TR></TR><TR></TR><TR><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; WIDTH: 97px; HEIGHT: 21px" colSpan=1 rowSpan=1><asp:Label id="Label15" runat="server" Width="99px" Text="Segement No" CssClass="labelDeatail" __designer:wfdid="w20"></asp:Label></TD><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; HEIGHT: 21px" colSpan=2 rowSpan=1><asp:TextBox id="txt_SegmentNo" runat="server" Width="168px" CssClass="TextBoxDeatail" Enabled="False" __designer:wfdid="w21"></asp:TextBox></TD></TR><TR><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; WIDTH: 97px; HEIGHT: 21px" colSpan=1 rowSpan=1><asp:Label id="LabelAQ2" runat="server" Width="99px" Text="Blood Group Qty" CssClass="labelDeatail" __designer:wfdid="w22"></asp:Label></TD><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; HEIGHT: 21px" colSpan=2 rowSpan=1><asp:TextBox id="txt_BloodGroupQty" runat="server" Width="168px" CssClass="TextBoxDeatail" Enabled="False" __designer:wfdid="w23"></asp:TextBox></TD></TR><TR><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; WIDTH: 97px; HEIGHT: 21px" colSpan=1 rowSpan=1><asp:Label id="Label4" runat="server" Width="99px" Text="Blood Group Unit" CssClass="labelDeatail" __designer:wfdid="w24"></asp:Label></TD><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; HEIGHT: 21px" colSpan=2 rowSpan=1><asp:DropDownList id="drp_BloodGroupQTYUnit" runat="server" Width="174px" CssClass="DrpDownDeatail" Enabled="False" __designer:wfdid="w25"><asp:ListItem>ml</asp:ListItem>
</asp:DropDownList></TD></TR><TR><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; WIDTH: 97px; HEIGHT: 21px" colSpan=1 rowSpan=1><asp:Label id="LabelQ9" runat="server" Width="99px" Text="Packet Rate" CssClass="labelDeatail" __designer:wfdid="w26"></asp:Label></TD><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; HEIGHT: 21px" colSpan=2 rowSpan=1><asp:TextBox id="txt_BloodGroupRate" runat="server" Width="168px" CssClass="TextBoxDeatail" Enabled="False" __designer:wfdid="w27"></asp:TextBox></TD></TR><TR><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; WIDTH: 97px; HEIGHT: 21px" colSpan=1 rowSpan=1><asp:Label id="LabelQ7" runat="server" Width="95px" Text="Blood Packing Date" CssClass="labelDeatail" __designer:wfdid="w28"></asp:Label></TD><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; HEIGHT: 21px" colSpan=2 rowSpan=1><asp:TextBox id="txt_BloodPakingDate" runat="server" Width="119px" CssClass="TextBoxDeatail" CausesValidation="True" Enabled="False" __designer:wfdid="w29" ValidationGroup="DateValidation"></asp:TextBox> <asp:Image id="Image1" runat="server" Width="25px" ImageUrl="~/Images/cal.gif" Height="19px" __designer:wfdid="w30"></asp:Image> <cc1:CalendarExtender id="CalendarExtender11" runat="server" TargetControlID="txt_BloodPakingDate" __designer:wfdid="w31"></cc1:CalendarExtender> </TD></TR><TR><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; WIDTH: 97px; HEIGHT: 21px" colSpan=1 rowSpan=1><asp:Label id="LabelQ8" runat="server" Width="99px" Text="Blood Expiry Date" CssClass="labelDeatail" __designer:wfdid="w32"></asp:Label></TD><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; HEIGHT: 21px" colSpan=2 rowSpan=1><asp:TextBox id="txt_BloodExpiryDate" runat="server" Width="119px" CssClass="TextBoxDeatail" CausesValidation="True" Enabled="False" __designer:wfdid="w33" ValidationGroup="DateValidation"></asp:TextBox> <asp:Image id="Image2" runat="server" Width="25px" ImageUrl="~/Images/cal.gif" Height="19px" __designer:wfdid="w34"></asp:Image> <cc1:CalendarExtender id="CalendarExtender2" runat="server" TargetControlID="txt_BloodExpiryDate" __designer:wfdid="w35"></cc1:CalendarExtender>&nbsp; </TD></TR><TR><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; WIDTH: 97px; HEIGHT: 21px" colSpan=1 rowSpan=1><asp:Label id="LabelQ12" runat="server" Width="99px" Text="Sales Entry Date" CssClass="labelDeatail" __designer:wfdid="w36"></asp:Label></TD><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; HEIGHT: 21px" colSpan=2 rowSpan=1><asp:TextBox id="txt_SalesEntryDate" runat="server" Width="119px" CssClass="TextBoxDeatail" __designer:wfdid="w37"></asp:TextBox><asp:Image id="Image3" runat="server" Width="25px" ImageUrl="~/Images/cal.gif" Height="19px" __designer:wfdid="w38"></asp:Image><cc1:CalendarExtender id="CalendarExtender3" runat="server" TargetControlID="txt_SalesEntryDate" __designer:wfdid="w39"></cc1:CalendarExtender> </TD></TR><TR><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; WIDTH: 97px; HEIGHT: 21px" colSpan=1 rowSpan=1></TD><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; HEIGHT: 21px" colSpan=2 rowSpan=1><asp:CheckBox id="chkApplyCharges" runat="server" Text="Apply Charges" CssClass="labelDeatail" __designer:wfdid="w40" OnCheckedChanged="chkApplyCharges_CheckedChanged"></asp:CheckBox></TD></TR><TR><TD style="BORDER-BOTTOM-WIDTH: thin; BORDER-BOTTOM-COLOR: darkgray; HEIGHT: 21px" colSpan=2 rowSpan=1></TD></TR></TBODY></TABLE>&nbsp;&nbsp;&nbsp; <asp:HiddenField id="hdnSuppId" runat="server" __designer:wfdid="w41" Value="0"></asp:HiddenField><asp:HiddenField id="hdnModeType" runat="server" __designer:wfdid="w42"></asp:HiddenField><asp:HiddenField id="hdnParameterGroupId" runat="server" __designer:wfdid="w43"></asp:HiddenField><asp:HiddenField id="hdnsearch" runat="server" __designer:wfdid="w44"></asp:HiddenField><asp:HiddenField id="hdnSearchVal" runat="server" __designer:wfdid="w45"></asp:HiddenField> 
</contenttemplate>
                       <triggers>
<asp:AsyncPostBackTrigger ControlID="btnaddnew" EventName="Click"></asp:AsyncPostBackTrigger>
<asp:AsyncPostBackTrigger ControlID="OkButton" EventName="Click"></asp:AsyncPostBackTrigger>
<asp:AsyncPostBackTrigger ControlID="txt_TotalInvoiceAmount" EventName="TextChanged"></asp:AsyncPostBackTrigger>
<asp:AsyncPostBackTrigger ControlID="CancelButton" EventName="Click"></asp:AsyncPostBackTrigger>
<asp:AsyncPostBackTrigger ControlID="LinkButton1" EventName="Click"></asp:AsyncPostBackTrigger>
<asp:AsyncPostBackTrigger ControlID="btnback" EventName="Click"></asp:AsyncPostBackTrigger>
</triggers>
                   </asp:UpdatePanel>
                   <table border="0" cellpadding="0" cellspacing="0" style="width: 55%">
                       <tr>
                           <td style="width: 355px; height: 40px; text-align: center">
                               <hr style="width: 282px; height: 1px" />
                               <asp:ImageButton   ID="OkButton" runat="server" AccessKey="A" ImageAlign="AbsMiddle" 
                                                                OnClick="OkButton_Click" ToolTip="Click to add new blood sales record" CausesValidation="False" ImageUrl="~/Images/Ok.jpg" />
                               <asp:Button ID="CancelButton" runat="server" AccessKey="N" OnClick="CancelButton_Click"
                                   Text="Cancel" /></td>
                       </tr>
                       <tr>
                           <td style="width: 355px; height: 40px; text-align: center">
                               <asp:Label ID="LabelQ6" runat="server" CssClass="labelDeatail" Text="Packet Unit"
                                   Visible="False" Width="99px"></asp:Label><asp:DropDownList ID="drp_PacketUnit" runat="server"
                                       CssClass="DrpDownDeatail" Visible="False" Width="174px">
                                       <asp:ListItem>No.</asp:ListItem>
                                       <asp:ListItem>Nos.</asp:ListItem>
                                   </asp:DropDownList><asp:Label ID="Label5" runat="server" CssClass="labelDeatail"
                                       Text="Packet Qty" Visible="False" Width="99px"></asp:Label><asp:TextBox ID="txt_PacketQty"
                                           runat="server" CssClass="TextBoxDeatail" Visible="False" Width="168px">1</asp:TextBox></td>
                       </tr>
                   </table>
                   <p>
                       &nbsp;</p>
               </asp:Panel>
               <asp:UpdatePanel id="UpdatePanel1" runat="server">
               </asp:UpdatePanel>
               &nbsp;
               <cc1:modalpopupextender id="ModalPopupExtender" runat="server" backgroundcssclass="modalBackground"
                   cancelcontrolid="CancelButton" dropshadow="true" oncancelscript="HideModalPopup()"
                   popupcontrolid="pnlDetail" popupdraghandlecontrolid="pnlHead" targetcontrolid="pnlHead" CacheDynamicResults="True">
                                        </cc1:modalpopupextender>
               &nbsp;
        <asp:UpdatePanel id="UpdatePanel12" runat="server">
                       <contenttemplate>
<asp:DataGrid id="dtgSalesDetails" runat="server" CssClass="datagrid" meta:resourcekey="dtgppResource1" OnSortCommand="OnColSortSelected" AllowSorting="True" GridLines="None" ShowFooter="True" OnPageIndexChanged="dtgSalesDetails_PageIndexChanged" OnItemDataBound="dtgSalesDetails_ItemDataBound" OnItemCommand="dtgSalesDetails_ItemCommand" AllowPaging="True" AutoGenerateColumns="False" CellPadding="0">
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
</asp:DataGrid> <asp:DataGrid id="dtgSalesDetailsEdit" runat="server" CssClass="datagrid" meta:resourcekey="dtgppResource1" OnSortCommand="OnColSortSelected" AllowSorting="True" GridLines="None" ShowFooter="True" OnPageIndexChanged="dtgPurchaseDetailsEdit_PageIndexChanged" OnItemDataBound="dtgPurchaseDetailsEdit_ItemDataBound" OnItemCommand="dtgSalesDetailsEdit_ItemCommand" AllowPaging="True" AutoGenerateColumns="False" CellPadding="0">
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
<asp:BoundColumn DataField="CBloodGroup_Packet_Qty" HeaderText="BloodGroup Packet Qty" SortExpression="CBloodGroup_Packet_Qty"></asp:BoundColumn>
<asp:BoundColumn DataField="CBloodGroup_Packet_Unit" HeaderText="BloodGroup Packet  Unit" SortExpression="CBloodGroup_Packet_Unit"></asp:BoundColumn>
<asp:BoundColumn DataField="CBloodGroup_Rate" HeaderText="BloodGroup Rate" SortExpression="CBloodGroup_Rate"></asp:BoundColumn>
<asp:BoundColumn DataField="C_Packing_Date" HeaderText="Packing Date" SortExpression="C_Packing_Date"></asp:BoundColumn>
<asp:BoundColumn DataField="C_Expriy_Date" HeaderText="Expriy Date" SortExpression="C_Expriy_Date"></asp:BoundColumn>
<asp:BoundColumn DataField="C_Sales_Entry_Date" HeaderText="Sales Entry Date" SortExpression="C_Sales_Entry_Date"></asp:BoundColumn>
<asp:BoundColumn DataField="C_Remarks" HeaderText="Remarks" SortExpression="C_Remarks"></asp:BoundColumn>
<asp:BoundColumn DataField="C_UserID" HeaderText="UserID" SortExpression="C_UserID" Visible="False"></asp:BoundColumn>
<asp:BoundColumn DataField="Stock_ID" HeaderText="Stock_ID" SortExpression="Stock_ID" Visible="False"></asp:BoundColumn>
</Columns>
</asp:DataGrid> 
</ContentTemplate>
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
                            <asp:Label ID="Label22" runat="server" Font-Bold="True" Height="20px" Text="Blood Sales Form"
                                Width="203px" CssClass="labelDeatail"></asp:Label></td>
                    </tr>
                    <tr>
                        <td class="tdclass" style="height: 22px; text-align: right;" align="center" colspan="3">
                            <asp:ImageButton   ID="btnaddnew" runat="server" AccessKey="A" ImageAlign="AbsMiddle" ImageUrl="~/Images/add_new.jpg"
                                                                OnClick="btnaddnew_Click" ToolTip="Click to add new record" CausesValidation="False" />
                            
                            <asp:DataGrid ID="dtgSalesMaster" runat="server" AllowPaging="True" AllowSorting="True"
                                AutoGenerateColumns="False" CellPadding="0" CssClass="datagrid" GridLines="None"
                                meta:resourcekey="dtgppResource1" OnItemCommand="dtgSalesMaster_ItemCommand"
                                OnItemDataBound="dtgSalesMaster_ItemDataBound" OnPageIndexChanged="dtgSalesMaster_PageIndexChanged"
                                OnSortCommand="dtgPurchaseMaster_SortCommand" ShowFooter="True" OnInit="dtgSalesMaster_Init" OnSelectedIndexChanged="dtgSalesMaster_SelectedIndexChanged">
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
                                    <asp:BoundColumn DataField="Sales_ID" HeaderText="Sales_ID" SortExpression="Sales_ID" Visible="False"></asp:BoundColumn>
                                    <asp:BoundColumn DataField="H_Sales_ID" HeaderText="HSalesID" SortExpression="H_Sales_ID" Visible="False"></asp:BoundColumn>
                                    <asp:BoundColumn DataField="Customer_ID" HeaderText="Customer_ID" SortExpression="Customer_ID" Visible="False"></asp:BoundColumn>
                                    <asp:BoundColumn DataField="Customer_Name" HeaderText="Customer Name" SortExpression="Customer_Name"></asp:BoundColumn>
                                    <asp:BoundColumn DataField="C_Hos_Lab_BloodBank_ID" HeaderText="C_Hos_Lab_BloodBank_ID" SortExpression="C_Hos_Lab_BloodBank_ID" Visible="False">
                                    </asp:BoundColumn>
                                    <asp:BoundColumn DataField="C_Hos_Lab_BloodBank_Name" HeaderText="BloodBank Name" SortExpression="C_Hos_Lab_BloodBank_Name">
                                    </asp:BoundColumn>
                                    <asp:BoundColumn DataField="Sales_Date" HeaderText="Sales Date" SortExpression="Sales_Date"></asp:BoundColumn>
                                    <asp:BoundColumn DataField="Total_SalesPrice" HeaderText="Total Price" SortExpression="Total_SalesPrice"></asp:BoundColumn>
                                    <asp:BoundColumn DataField="Remarks" HeaderText="Remarks" SortExpression="Remarks"></asp:BoundColumn>
                                    <asp:BoundColumn DataField="Sales_EntryDate" HeaderText="Sales Entry Date" SortExpression="Sales_EntryDate"></asp:BoundColumn>
                                    <asp:BoundColumn DataField="Customer_Type" HeaderText="Customer Type" SortExpression="Customer_Type">
                                    </asp:BoundColumn>
                                    <asp:BoundColumn DataField="User_Name" HeaderText="User Name" SortExpression="User_Name">
                                    </asp:BoundColumn>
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

