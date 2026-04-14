<%@ Page Language="C#" MasterPageFile="~/MasterPage_Relocare.master" AutoEventWireup="true" CodeFile="TestResults.aspx.cs" Inherits="TestResults" Title="Untitled Page" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<script language="javascript" type="text/javascript" src="Javascript/TestResultsValidation.js" ></script>
    <table style="width: 680px; height: 92px">
        <tr>
            <td style="width: 100px">
            </td>
            <td style="width: 100px">
                <asp:ScriptManager id="ScriptManager1" runat="server">
                </asp:ScriptManager>
            </td>
            <td style="width: 100px">
            </td>
        </tr>
        <tr>
            <td colspan="3" rowspan="2" style="vertical-align: top">
                <asp:Panel ID="pnlDetails" runat="server" CssClass="modalPopup" Height="230px"
                    Width="323px">
                    <asp:Panel ID="pnlDetailsHead" runat="server" CssClass="modalPopup" Height="19px"
                        Style="background-color: #ccccff" Width="497px">
                        <asp:Label ID="lblDetailsHeader" runat="server" Text="Resons for Accept/Discard" CssClass="labelDeatail"></asp:Label>
                    </asp:Panel>
                    <asp:UpdatePanel ID="SelectContactUpdatePanel" runat="server" UpdateMode="Conditional">
                        <contenttemplate>
<TABLE style="WIDTH: 100%"><TBODY><TR><TD style="HEIGHT: 52px">&nbsp; <TABLE style="WIDTH: 100%" __designer:dtid="562949953421323"><TBODY><TR __designer:dtid="562949953421324"><TD style="WIDTH: 46px; HEIGHT: 21px" __designer:dtid="562949953421325"><asp:Label id="lblNameToSearch" runat="server" Text="Resons" Font-Size="Small" Font-Names="Microsoft Sans Serif" __designer:dtid="562949953421326" __designer:wfdid="w80"></asp:Label></TD><TD style="WIDTH: 160px; HEIGHT: 21px" __designer:dtid="562949953421327"><asp:TextBox id="txtReasons" runat="server" Width="424px" Height="98px" __designer:dtid="562949953421328" __designer:wfdid="w81" TextMode="MultiLine"></asp:TextBox></TD></TR><TR __designer:dtid="562949953421331"><TD style="HEIGHT: 21px; TEXT-ALIGN: center" colSpan=2><asp:Button id="btnSubmit" onclick="btnSubmit_Click" runat="server" Text="Accept" __designer:dtid="562949953421330" __designer:wfdid="w82"></asp:Button> <asp:Button id="btnCancel" onclick="btnCancel_Click" runat="server" Text="Cancel" __designer:dtid="562949953421330" __designer:wfdid="w83"></asp:Button></TD></TR></TBODY></TABLE></TD></TR></TBODY></TABLE>
</contenttemplate>
                        <triggers>
<asp:AsyncPostBackTrigger ControlID="dtgPurchaseMaster" EventName="ItemDataBound"></asp:AsyncPostBackTrigger>
<asp:AsyncPostBackTrigger ControlID="dtgPurchaseMaster" EventName="ItemCommand"></asp:AsyncPostBackTrigger>
<asp:AsyncPostBackTrigger ControlID="dtgPurchaseMaster" EventName="EditCommand"></asp:AsyncPostBackTrigger>
</triggers>
                    </asp:UpdatePanel>
                    <cc1:modalpopupextender id="ModalPopupExtender2" runat="server" backgroundcssclass="modalBackground"
                        onokscript="btnOk_Click" popupcontrolid="pnlDetails" popupdraghandlecontrolid="pnlDetailsHead"
                        targetcontrolid="pnlDetailsHead">
       
       </cc1:modalpopupextender>
                </asp:Panel>
                <asp:UpdatePanel id="UpdatePanel1" runat="server">
                    <contenttemplate>
<asp:DataGrid id="dtgPurchaseMaster" runat="server" CssClass="datagrid" ShowFooter="True" OnSortCommand="dtgPurchaseMaster_SortCommand" OnSelectedIndexChanged="dtgPurchaseMaster_SelectedIndexChanged" OnPageIndexChanged="dtgPurchaseMaster_PageIndexChanged" OnItemDataBound="dtgPurchaseMaster_ItemDataBound" OnItemCommand="dtgPurchaseMaster_ItemCommand" OnInit="dtgPurchaseMaster_Init" meta:resourcekey="dtgppResource1" CellPadding="0" AutoGenerateColumns="False" AllowSorting="True" AllowPaging="True">
<FooterStyle CssClass="gridFooter"></FooterStyle>

<EditItemStyle CssClass="EditItemStyle"></EditItemStyle>

<SelectedItemStyle CssClass="SelectedItemStyle"></SelectedItemStyle>

<PagerStyle Mode="NumericPages" Wrap="False" Font-Italic="False" Font-Strikeout="False" Font-Underline="False" Font-Overline="False" Font-Bold="False" Visible="False"></PagerStyle>

<AlternatingItemStyle CssClass="AlternateItemStyle"></AlternatingItemStyle>

<ItemStyle CssClass="ItemStyle"></ItemStyle>

<HeaderStyle ForeColor="White" CssClass="gridHeader"></HeaderStyle>
<Columns>
<asp:TemplateColumn HeaderText="Accept"><ItemTemplate>
                               <asp:Button ID="btnAccept" runat="server" Text="Accept"  CommandName="Accept"/>
                            
</ItemTemplate>

<HeaderStyle Width="5%"></HeaderStyle>
</asp:TemplateColumn>
<asp:TemplateColumn HeaderText="Discard"><ItemTemplate>
                               <asp:Button ID="btnDiscard" runat="server" Text="Discard"  CommandName="Discard"/>
                            
</ItemTemplate>

<HeaderStyle Width="5%"></HeaderStyle>
</asp:TemplateColumn>
<asp:BoundColumn DataField="SrNo" HeaderText="SrNo" SortExpression="SrNo" Visible="False" ItemStyle-HorizontalAlign="Center"></asp:BoundColumn>
<asp:BoundColumn DataField="C_H_Purchase_ID" HeaderText="C_H_Purchase_ID" SortExpression="C_H_Purchase_ID" Visible="False" ItemStyle-HorizontalAlign="Center"></asp:BoundColumn>
<asp:BoundColumn DataField="C_Supplier_ID" HeaderText="C_Supplier_ID" SortExpression="C_Supplier_ID" Visible="False"></asp:BoundColumn>
<asp:BoundColumn DataField="BGTypeID" HeaderText="BGTypeID" SortExpression="BGTypeID" Visible="False"></asp:BoundColumn>
<asp:BoundColumn DataField="BGType" HeaderText="BGType" SortExpression="BGType" ItemStyle-HorizontalAlign="Center"></asp:BoundColumn>
<asp:BoundColumn DataField="P_Batch_ID" HeaderText="Batch ID" SortExpression="P_Batch_ID" ItemStyle-HorizontalAlign="Center"></asp:BoundColumn>
<asp:BoundColumn DataField="P_SegmentNo" HeaderText="SegmentNo" SortExpression="P_SegmentNo" ItemStyle-HorizontalAlign="Center"></asp:BoundColumn>
<asp:BoundColumn DataField="PBloodGroup_Name" HeaderText="BloodGroupName" SortExpression="PBloodGroup_Name" ItemStyle-HorizontalAlign="Center"></asp:BoundColumn>
<asp:BoundColumn DataField="PBloodGroup_Qty" HeaderText="BloodGroupQty" SortExpression="PBloodGroup_Qty" ItemStyle-HorizontalAlign="Center"></asp:BoundColumn>
<asp:BoundColumn DataField="PBloodGroup_Qty_Unit" HeaderText="PBloodGroup_Qty_Unit" SortExpression="PBloodGroup_Qty_Unit" Visible="False"></asp:BoundColumn>
<asp:BoundColumn DataField="PBloodGroup_Packet_Qty" HeaderText="PBloodGroup_Packet_Qty" SortExpression="PBloodGroup_Packet_Qty" Visible="False"></asp:BoundColumn>
<asp:BoundColumn DataField="PBloodGroup_Packet_Unit" HeaderText="PBloodGroup_Packet_Unit" SortExpression="PBloodGroup_Packet_Unit" Visible="False"></asp:BoundColumn>
<asp:BoundColumn DataField="PBloodGroup_Rate" HeaderText="BloodGroup Rate" SortExpression="PBloodGroup_Rate" ItemStyle-HorizontalAlign="Center"></asp:BoundColumn>
<asp:BoundColumn DataField="P_Packing_Date" HeaderText="Packing Date" SortExpression="P_Packing_Date" ItemStyle-HorizontalAlign="Center"></asp:BoundColumn>
<asp:BoundColumn DataField="P_Expriy_Date" HeaderText="Expriy Date" SortExpression="P_Expriy_Date" ItemStyle-HorizontalAlign="Center"></asp:BoundColumn>
<asp:BoundColumn DataField="P_Remarks" HeaderText="Remarks" SortExpression="P_Remarks" ItemStyle-HorizontalAlign="Center"></asp:BoundColumn>
<asp:BoundColumn DataField="Charges_Type" HeaderText="Charges Type" SortExpression="Charges_Type" ItemStyle-HorizontalAlign="Center"></asp:BoundColumn>
<asp:BoundColumn DataField="Supplier_Accept_Status" HeaderText="Supplier_Accept_Status" SortExpression="Supplier_Accept_Status" Visible="False"></asp:BoundColumn>
<asp:BoundColumn DataField="P_UserID" HeaderText="UserID" SortExpression="P_UserID" ItemStyle-HorizontalAlign="Center"></asp:BoundColumn>
<asp:BoundColumn DataField="Supplier_Name" HeaderText="Supplier_Name" SortExpression="Supplier_Name" Visible="False"></asp:BoundColumn>
<asp:BoundColumn DataField="P_Hos_Lab_BloodBank_ID" HeaderText="P_Hos_Lab_BloodBank_ID" SortExpression="P_Hos_Lab_BloodBank_ID" Visible="False"></asp:BoundColumn>
<asp:BoundColumn DataField="PHos_Lab_BloodBank_Name" HeaderText="PHos_Lab_BloodBank_Name" SortExpression="PHos_Lab_BloodBank_Name" Visible="False"></asp:BoundColumn>
</Columns>
</asp:DataGrid> 
</contenttemplate>
                </asp:UpdatePanel></td>
        </tr>
        <tr>
        </tr>
    </table>
</asp:Content>

