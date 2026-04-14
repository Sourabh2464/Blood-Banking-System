<%@ Page Language="C#" MasterPageFile="~/MasterPage_Relocare.master" AutoEventWireup="true" CodeFile="frmHospital_Lab_BloodBankingRegistration.aspx.cs" Inherits="frmHospital_Lab_BloodBankingRegistration" Title="Hospital/Lab/Blood Bank Page" %>
<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
 <script language="javascript" type="text/javascript" src="Javascript/Common.js"></script>
 <script language="javascript" type="text/javascript" src="Javascript/ParameterGroup.js"></script>
 <script type="text/javascript" language="javascript">
       
        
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
               <table>
                   <tr>
                       <td colspan="2">
                           <asp:ScriptManager id="ScriptManager1" runat="server">
                           </asp:ScriptManager>&nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;
                           &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;
                           &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;
                           &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;
                           &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;
                           &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;
                           &nbsp; &nbsp;
                           <asp:ImageButton ID="btn_Save" runat="server" ImageUrl="~/Images/Save.jpg"
                               OnClick="btn_Save_Click" />
                           &nbsp; <asp:ImageButton ID="btn_Back" runat="server" ImageUrl="~/Images/Back.jpg"
                               OnClick="btn_Back_Click" CausesValidation="False" /></td>
                   </tr>
                   <tr>
                       <td colspan="2">
                           <asp:UpdatePanel id="UpdatePanel2" runat="server">
                               <contenttemplate>
<TABLE style="WIDTH: 100%" class="tdfordetail" border=0><TBODY><TR><TD style="BACKGROUND-IMAGE: none; WIDTH: 740px; HEIGHT: 17px; BACKGROUND-COLOR: #ccedff" class="tdfordetail" colSpan=12><asp:Label id="Label111A" runat="server" Width="171px" Height="14px" Font-Bold="True" __designer:wfdid="w373" Text="Hoptial/Lab/Blood Bank  Profile" CssClass=" labelDeatail"></asp:Label> </TD></TR><TR><TD style="WIDTH: 276px; HEIGHT: 30px" class="tdfordetail"><asp:Label id="lblustype" runat="server" Width="114px" Font-Bold="False" __designer:wfdid="w374" Text="Hopital  Type" CssClass="labelDeatail"></asp:Label></TD><TD style="WIDTH: 538px; HEIGHT: 30px" class="tdfordetail">&nbsp;</TD><TD style="WIDTH: 269px; HEIGHT: 30px" class="tdfordetail"><asp:DropDownList id="drp_Type" tabIndex=3 runat="server" Width="194px" __designer:wfdid="w375" CssClass="DrpDownDeatail" OnSelectedIndexChanged="drp_Type_SelectedIndexChanged" OnTextChanged="drp_Type_TextChanged"><asp:ListItem>- Select -</asp:ListItem>
<asp:ListItem>Goverment</asp:ListItem>
<asp:ListItem>Private</asp:ListItem>
<asp:ListItem>Semi Govt.</asp:ListItem>
</asp:DropDownList> </TD><TD style="WIDTH: 117px; HEIGHT: 30px" class="tdclass"><asp:Label id="lbluserrole" runat="server" Width="114px" Font-Bold="False" __designer:wfdid="w376" Text="Working Area" CssClass="labelDeatail"></asp:Label></TD><TD style="WIDTH: 858px; HEIGHT: 30px" class="tdclass"></TD><TD style="WIDTH: 240px; HEIGHT: 30px" class="tdclass" colSpan=4><asp:DropDownList id="drp_WorkingArea" tabIndex=4 runat="server" Width="186px" __designer:wfdid="w377" CssClass="DrpDownDeatail" OnSelectedIndexChanged="drp_WorkingArea_SelectedIndexChanged"><asp:ListItem>-Select-</asp:ListItem>
<asp:ListItem>Hospital</asp:ListItem>
<asp:ListItem>Lab</asp:ListItem>
<asp:ListItem>Blood Bank</asp:ListItem>
<asp:ListItem>Hospital/Lab</asp:ListItem>
<asp:ListItem>Hospital/Blood Bank</asp:ListItem>
<asp:ListItem>Blood Bank/ Lab</asp:ListItem>
<asp:ListItem>Hospital/Lab/Blood Bank</asp:ListItem>
</asp:DropDownList></TD></TR><TR><TD style="WIDTH: 276px; HEIGHT: 30px" class="tdfordetail"><asp:Label id="Label15" runat="server" Width="114px" Font-Bold="False" __designer:wfdid="w378" Text="Specialization Area" CssClass="labelDeatail"></asp:Label></TD><TD style="WIDTH: 538px; HEIGHT: 30px" class="tdfordetail"></TD><TD style="WIDTH: 269px; HEIGHT: 30px" class="tdfordetail"><asp:DropDownList id="drp_SpecializationArea" tabIndex=3 runat="server" Width="194px" __designer:wfdid="w379" CssClass="DrpDownDeatail" OnSelectedIndexChanged="drp_SpecializationArea_SelectedIndexChanged"><asp:ListItem>- Select -</asp:ListItem>
<asp:ListItem>Heart</asp:ListItem>
<asp:ListItem>Cancer</asp:ListItem>
</asp:DropDownList></TD><TD style="WIDTH: 117px; HEIGHT: 30px" class="tdclass"></TD><TD style="WIDTH: 858px; HEIGHT: 30px" class="tdclass"></TD><TD style="WIDTH: 240px; HEIGHT: 30px" class="tdclass" colSpan=4></TD></TR><TR><TD style="BACKGROUND-IMAGE: none; HEIGHT: 21px; BACKGROUND-COLOR: #ccedff" class="tdclass" colSpan=9><asp:Label id="Label11" runat="server" Width="173px" Height="14px" Font-Bold="True" __designer:wfdid="w380" Text="Hospital Information" CssClass="labelDeatail"></asp:Label>&nbsp;&nbsp;&nbsp;<asp:Label id="lblError" runat="server" Width="484px" Font-Size="Small" Font-Names="Microsoft Sans Serif" ForeColor="Red" __designer:wfdid="w4"></asp:Label></TD></TR><TR><TD style="WIDTH: 276px; HEIGHT: 15px" class="tdclass"><asp:Label id="Label33" runat="server" Width="134px" Font-Bold="False" __designer:wfdid="w381" Text="Hopital/Lab/Blood Banking Name" CssClass="labelDeatail"></asp:Label></TD><TD style="WIDTH: 538px; HEIGHT: 15px" class="tdclass"></TD><TD style="WIDTH: 269px; HEIGHT: 15px" class="tdclass"><asp:TextBox id="txt_Hospital_Lab_BloodBank_Name" tabIndex=12 runat="server" Width="182px" __designer:wfdid="w382" CssClass="TextBoxDeatail"></asp:TextBox></TD><TD style="WIDTH: 117px; HEIGHT: 15px" class="tdfordetail"><asp:Label id="Label16" runat="server" Width="134px" Font-Bold="False" __designer:wfdid="w383" Text="Hopital/Lab/Blood Banking Registration ID" CssClass="labelDeatail"></asp:Label></TD><TD style="WIDTH: 858px; HEIGHT: 15px" class="tdfordetail"></TD><TD style="WIDTH: 240px; HEIGHT: 15px" class="tdfordetail" colSpan=4><asp:TextBox id="txt_Hos_Lab_BloodBank_RegID" tabIndex=12 runat="server" Width="182px" __designer:wfdid="w384" CssClass="TextBoxDeatail"></asp:TextBox></TD></TR><TR><TD style="BACKGROUND-IMAGE: none; HEIGHT: 15px; BACKGROUND-COLOR: #ccedff" class="tdfordetail" colSpan=12><asp:Label id="Label4" runat="server" Width="173px" Height="14px" Font-Bold="True" __designer:wfdid="w385" Text="Fill Detail Of User" CssClass="labelDeatail"></asp:Label>&nbsp;</TD></TR><TR><TD style="WIDTH: 276px; HEIGHT: 30px" class="tdfordetail"><asp:Label id="Label5" runat="server" Width="114px" Font-Bold="False" __designer:wfdid="w386" Text="Owner  Name" CssClass="labelDeatail"></asp:Label></TD><TD style="WIDTH: 538px" class="tdfordetail" colSpan=1 rowSpan=2></TD><TD style="WIDTH: 269px" class="tdfordetail" colSpan=1 rowSpan=2><asp:TextBox id="txtOwnerName" tabIndex=12 runat="server" Width="227px" Height="42px" __designer:wfdid="w387" CssClass="TextBoxDeatail" TextMode="MultiLine"></asp:TextBox></TD><TD style="WIDTH: 117px; HEIGHT: 30px" class="tdclass" colSpan=1><asp:Label id="Label1" runat="server" Width="114px" Font-Bold="False" __designer:wfdid="w388" Text="Hos/Lab/Blood Bank Code" CssClass="labelDeatail"></asp:Label></TD><TD style="WIDTH: 858px; HEIGHT: 30px" class="tdclass" colSpan=1></TD><TD style="WIDTH: 186px; HEIGHT: 30px" class="tdfordetail"><asp:TextBox id="txt_InitailCode" tabIndex=12 runat="server" Width="182px" __designer:wfdid="w389" CssClass="TextBoxDeatail"></asp:TextBox></TD></TR><TR><TD style="WIDTH: 276px; HEIGHT: 20px" class="tdfordetail"></TD><TD style="WIDTH: 117px; HEIGHT: 20px" class="tdfordetail"><asp:Label id="Label24" runat="server" Width="114px" Font-Bold="False" __designer:wfdid="w390" Text="Phone No." CssClass="labelDeatail"></asp:Label></TD><TD style="WIDTH: 858px; HEIGHT: 20px" class="tdfordetail"></TD><TD style="WIDTH: 240px; HEIGHT: 20px" class="tdfordetail" colSpan=4><asp:TextBox id="txt_ContactNo" runat="server" Width="182px" __designer:wfdid="w391" CssClass="TextBoxDeatail"></asp:TextBox></TD></TR><TR><TD style="WIDTH: 276px; HEIGHT: 20px" class="tdfordetail"><asp:Label id="Label9" runat="server" Width="114px" Font-Bold="False" __designer:wfdid="w392" Text="District" CssClass="labelDeatail"></asp:Label></TD><TD style="WIDTH: 538px; HEIGHT: 20px" class="tdfordetail"></TD><TD style="WIDTH: 269px; HEIGHT: 20px" class="tdfordetail">&nbsp; &nbsp;&nbsp; &nbsp; <asp:HiddenField id="hdndistrict" runat="server" __designer:wfdid="w393"></asp:HiddenField> <asp:DropDownList id="drp_District" tabIndex=3 runat="server" Width="194px" __designer:wfdid="w394" CssClass="DrpDownDeatail" OnSelectedIndexChanged="drp_District_SelectedIndexChanged" OnTextChanged="drp_District_TextChanged" AutoPostBack="True"></asp:DropDownList></TD><TD style="WIDTH: 117px; HEIGHT: 20px" class="tdfordetail"><asp:Label id="Label25" runat="server" Width="114px" Font-Bold="False" __designer:wfdid="w395" Text="Mobile No." CssClass="labelDeatail"></asp:Label></TD><TD style="WIDTH: 858px; HEIGHT: 20px" class="tdfordetail"></TD><TD style="WIDTH: 240px; HEIGHT: 20px" class="tdfordetail" colSpan=4><asp:TextBox id="txt_MobNo" runat="server" Width="183px" __designer:wfdid="w396" CssClass="TextBoxDeatail"></asp:TextBox></TD></TR><TR><TD style="WIDTH: 276px; HEIGHT: 22px" class="tdfordetail"><asp:Label id="Label10" runat="server" Width="114px" Font-Bold="False" __designer:wfdid="w397" Text="City/The" CssClass="labelDeatail"></asp:Label></TD><TD style="WIDTH: 538px; HEIGHT: 22px"></TD><TD style="WIDTH: 269px; HEIGHT: 22px">&nbsp; <asp:DropDownList id="drp_City" tabIndex=3 runat="server" Width="194px" __designer:wfdid="w398" CssClass="DrpDownDeatail" OnSelectedIndexChanged="drp_City_SelectedIndexChanged" AutoPostBack="True"></asp:DropDownList></TD><TD style="WIDTH: 117px; HEIGHT: 22px" class="tdclass"><asp:Label id="Label26" runat="server" Width="114px" Font-Bold="False" __designer:wfdid="w399" Text="E-Mail Address" CssClass="labelDeatail"></asp:Label></TD><TD style="WIDTH: 858px; HEIGHT: 22px" class="tdclass"></TD><TD style="WIDTH: 240px; HEIGHT: 22px" class="tdclass" colSpan=4><asp:TextBox id="txt_EmailID" runat="server" Width="182px" __designer:wfdid="w400" CssClass="TextBoxDeatail"></asp:TextBox></TD></TR><TR><TD style="WIDTH: 276px; HEIGHT: 20px" class="tdfordetail"><asp:Label id="Label12" runat="server" Width="114px" Font-Bold="False" __designer:wfdid="w401" Text="Area" CssClass="labelDeatail"></asp:Label></TD><TD style="WIDTH: 538px; HEIGHT: 20px" class="tdfordetail"></TD><TD style="WIDTH: 269px; HEIGHT: 20px" class="tdfordetail">&nbsp; <asp:DropDownList id="drp_Area" tabIndex=3 runat="server" Width="194px" __designer:wfdid="w402" CssClass="DrpDownDeatail" OnSelectedIndexChanged="drp_Area_SelectedIndexChanged" AutoPostBack="True"></asp:DropDownList></TD><TD style="WIDTH: 117px; HEIGHT: 20px" class="tdfordetail"><asp:Label id="Label17" runat="server" Width="114px" Font-Bold="False" __designer:wfdid="w403" Text="URL(Web Site)" CssClass="labelDeatail"></asp:Label></TD><TD style="WIDTH: 858px; HEIGHT: 20px" class="tdfordetail"></TD><TD style="WIDTH: 240px; HEIGHT: 20px" class="tdfordetail" colSpan=4><asp:TextBox id="txt_WebSite" runat="server" Width="183px" __designer:wfdid="w404" CssClass="TextBoxDeatail"></asp:TextBox></TD></TR><TR><TD style="WIDTH: 276px; HEIGHT: 39px" class="tdfordetail"><asp:Label id="Label22" runat="server" Width="114px" Font-Bold="False" __designer:wfdid="w405" Text="Address Line 1" CssClass="labelDeatail"></asp:Label></TD><TD style="WIDTH: 538px; HEIGHT: 39px" class="tdfordetail"></TD><TD style="WIDTH: 269px; HEIGHT: 39px" class="tdfordetail"><asp:TextBox id="txt_Address1" runat="server" Width="231px" Height="52px" __designer:wfdid="w406" CssClass="TextBoxDeatail" TextMode="MultiLine"></asp:TextBox></TD><TD style="WIDTH: 117px; HEIGHT: 39px" class="tdclass"><asp:Label id="Label23" runat="server" Width="114px" Font-Bold="False" __designer:wfdid="w407" Text="Address Line 2" CssClass="labelDeatail"></asp:Label></TD><TD style="WIDTH: 858px; HEIGHT: 39px" class="tdclass"></TD><TD style="WIDTH: 240px; HEIGHT: 39px" class="tdfordetail" colSpan=4><asp:TextBox id="txt_Address2" runat="server" Width="231px" Height="52px" __designer:wfdid="w408" CssClass="TextBoxDeatail" TextMode="MultiLine"></asp:TextBox></TD></TR><TR><TD style="WIDTH: 276px; HEIGHT: 20px" class="tdfordetail"><asp:Label id="Label3" runat="server" Width="114px" Font-Bold="False" __designer:wfdid="w409" Text="Cotact Person" CssClass="labelDeatail"></asp:Label></TD><TD style="WIDTH: 538px; HEIGHT: 20px" class="tdfordetail"></TD><TD style="WIDTH: 269px; HEIGHT: 20px" class="tdfordetail">&nbsp;<asp:TextBox id="txt_CotactPerson" tabIndex=12 runat="server" Width="182px" __designer:wfdid="w410" CssClass="TextBoxDeatail"></asp:TextBox> </TD><TD style="WIDTH: 117px; HEIGHT: 20px" class="tdfordetail"></TD><TD style="WIDTH: 858px; HEIGHT: 20px" class="tdfordetail"></TD><TD style="WIDTH: 240px; HEIGHT: 20px" class="tdfordetail" colSpan=4></TD></TR><TR><TD style="WIDTH: 276px; HEIGHT: 39px" class="tdfordetail"><asp:Label id="Label27" runat="server" Width="114px" Font-Bold="False" __designer:wfdid="w411" Text="Status" CssClass="labelDeatail"></asp:Label></TD><TD style="WIDTH: 538px; HEIGHT: 39px" class="tdfordetail"></TD><TD style="WIDTH: 269px; HEIGHT: 39px" class="tdfordetail"><asp:RadioButtonList id="rb_Status" runat="server" Width="150px" __designer:wfdid="w412" CssClass="RadioButDeatail"><asp:ListItem Selected="True">Active</asp:ListItem>
<asp:ListItem>Inactive</asp:ListItem>
</asp:RadioButtonList></TD><TD style="WIDTH: 117px; HEIGHT: 39px" class="tdclass"></TD><TD style="WIDTH: 858px; HEIGHT: 39px" class="tdclass"></TD><TD style="WIDTH: 240px; HEIGHT: 39px" class="tdfordetail" colSpan=4>&nbsp;</TD></TR></TBODY></TABLE>
</contenttemplate>
                           </asp:UpdatePanel></td>
                   </tr>
               </table>
               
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
                        <td class="tdclass" style="height: 14px; background-color: #ccedff; width: 852px; background-image: none;" colspan="3">
                            <asp:Label ID="Label2" runat="server" Font-Bold="True" Height="20px" Text="Hospital /Lab/Blood Bank  Registration"
                                Width="287px" CssClass="labelDeatail"></asp:Label></td>
                    </tr>
                    <tr>
                        <td class="tdclass" style="height: 23px" align="center" colspan="3">
                            <table border="0" cellpadding="2" cellspacing="0" style="border-left-color: darkgray;
                                border-bottom-color: darkgray; width: 100%; border-top-color: darkgray; background-color: #ffffff;
                                border-right-color: darkgray">
                                <tr>
                                    <td align="left" style="width: 309px; height: 28px" valign="top">
                                        <asp:DropDownList ID="drpSearchList" runat="server" AutoPostBack="True" meta:resourcekey="drpSearchListResource1"
                                            Width="300px">
                                            <asp:ListItem Value="Hos_Lab_BloodBank_Name">Hos/Lab/Blood Bank Name</asp:ListItem>
                                            <asp:ListItem>Area</asp:ListItem>
                                            <asp:ListItem>City</asp:ListItem>
                                            <asp:ListItem>District</asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                    <td align="left" style="width: 483px; height: 28px" valign="top">
                                        <asp:TextBox ID="txtSearchText" runat="server" Font-Size="10pt" meta:resourcekey="txtSearchTextResource1"
                                            Width="486px"></asp:TextBox>
                                    </td>
                                    <td align="left" style="height: 28px" valign="top">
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
                            &nbsp;</td>
                    </tr>
                    <tr>
                        <td class="tdclass" colspan="3" style="height: 21px" align="left">
                            &nbsp; &nbsp; &nbsp; &nbsp;
                            <asp:Label ID="lblStatus" runat="server" CssClass="labelStatus" Font-Bold="True"></asp:Label>
                            <asp:UpdatePanel id="UpdatePanel1" runat="server">
                                <contenttemplate>
<asp:DataGrid id="dtgParameter" runat="server" CssClass="datagrid" meta:resourcekey="dtgppResource1" CellPadding="0" AutoGenerateColumns="False" AllowPaging="True" OnSortCommand="OnColSortSelected" AllowSorting="True" GridLines="None" ShowFooter="True" OnPageIndexChanged="dtgParameter_PageIndexChanged" OnItemDataBound="dtgParameter_ItemDataBound" OnItemCommand="dtgParameter_ItemCommand">
<FooterStyle CssClass="gridFooter"></FooterStyle>

<EditItemStyle CssClass="EditItemStyle"></EditItemStyle>

<SelectedItemStyle CssClass="SelectedItemStyle"></SelectedItemStyle>

<PagerStyle Mode="NumericPages" Wrap="False" Font-Italic="False" Font-Strikeout="False" Font-Underline="False" Font-Overline="False" Font-Bold="False" Visible="False"></PagerStyle>

<AlternatingItemStyle CssClass="AlternateItemStyle"></AlternatingItemStyle>

<ItemStyle CssClass="ItemStyle"></ItemStyle>

<HeaderStyle ForeColor="White" CssClass="gridHeader"></HeaderStyle>
<Columns>
<asp:TemplateColumn HeaderText="Edit"><ItemTemplate>
<asp:ImageButton accessKey="E" id="imgEditButton" runat="server" ImageUrl="~/Images/icon-pencil.gif" CausesValidation="False" meta:resourcekey="imgEditButtonResource1" CommandName="Select"></asp:ImageButton>&nbsp; 
</ItemTemplate>

<HeaderStyle Width="5%"></HeaderStyle>
</asp:TemplateColumn>
<asp:TemplateColumn HeaderText="Delete"><ItemTemplate>
<asp:ImageButton accessKey="D" id="imgDeleteButton" runat="server" ImageUrl="~/Images/icon-delete.gif" meta:resourcekey="imgDeleteResource1" CommandName="Delete" CausesValidation="False"></asp:ImageButton> 
</ItemTemplate>

<HeaderStyle Width="5%"></HeaderStyle>
</asp:TemplateColumn>
<asp:BoundColumn DataField="Hos_Lab_BloodBank_ID" HeaderText="Hospital ID" SortExpression="Hos_Lab_BloodBank_ID" Visible="False">
<HeaderStyle Width="10%"></HeaderStyle>
</asp:BoundColumn>
<asp:BoundColumn DataField="Hos_Lab_BloodBank_UniqueID" HeaderText="Code" SortExpression="Hos_Lab_BloodBank_UniqueID"></asp:BoundColumn>
<asp:BoundColumn DataField="Hos_Lab_BloodBank_Type" HeaderText="Type" SortExpression="Hos_Lab_BloodBank_Type"></asp:BoundColumn>
<asp:BoundColumn DataField="Hos_Lab_BloodBank_Working_Area" HeaderText="Working Area" SortExpression="Hos_Lab_BloodBank_Working_Area"></asp:BoundColumn>
<asp:BoundColumn DataField="Hos_Lab_BloodBank_Specilazation" HeaderText="Specilazation" SortExpression="Hos_Lab_BloodBank_Specilazation"></asp:BoundColumn>
<asp:BoundColumn DataField="Hos_Lab_BloodBank_Name" HeaderText="Hos/Lab/BloodBank Name" SortExpression="Hos_Lab_BloodBank_Name"></asp:BoundColumn>
<asp:BoundColumn DataField="Hos_Lab_BloodBank_Owner" HeaderText="Owner" SortExpression="Hos_Lab_BloodBank_Owner"></asp:BoundColumn>
<asp:BoundColumn DataField="Hos_Lab_BloodBank_Reg_No" HeaderText="Reg . No." SortExpression="Hos_Lab_BloodBank_Reg_No"></asp:BoundColumn>
<asp:BoundColumn DataField="Hos_Lab_BloodBank_Address1" HeaderText="Address1" SortExpression="Hos_Lab_BloodBank_Address1"></asp:BoundColumn>
<asp:BoundColumn DataField="Hos_Lab_BloodBank_Address2" HeaderText="Address2" SortExpression="Hos_Lab_BloodBank_Address2"></asp:BoundColumn>
<asp:BoundColumn DataField="Hos_Lab_BloodBank_State_ID" HeaderText="State_ID" SortExpression="Hos_Lab_BloodBank_State_ID" Visible="False"></asp:BoundColumn>
<asp:BoundColumn DataField="Hos_Lab_BloodBank_State" HeaderText="State" SortExpression="Hos_Lab_BloodBank_State"></asp:BoundColumn>
<asp:BoundColumn DataField="Hos_Lab_BloodBank_District_ID" HeaderText="District_ID" SortExpression="Hos_Lab_BloodBank_District_ID" Visible="False"></asp:BoundColumn>
<asp:BoundColumn DataField="Hos_Lab_BloodBank_District" HeaderText="District" SortExpression="Hos_Lab_BloodBank_District"></asp:BoundColumn>
<asp:BoundColumn DataField="Hos_Lab_BloodBank_City_ID" HeaderText="City_ID" SortExpression="Hos_Lab_BloodBank_City_ID" Visible="False"></asp:BoundColumn>
<asp:BoundColumn DataField="Hos_Lab_BloodBank_City" HeaderText="City" SortExpression="Hos_Lab_BloodBank_City"></asp:BoundColumn>
<asp:BoundColumn DataField="Hos_Lab_BloodBank_Area_ID" HeaderText="Area_ID" SortExpression="Hos_Lab_BloodBank_Area_ID" Visible="False"></asp:BoundColumn>
<asp:BoundColumn DataField="Hos_Lab_BloodBank_Area" HeaderText="Area" SortExpression="Hos_Lab_BloodBank_Area"></asp:BoundColumn>
<asp:BoundColumn DataField="Hos_Lab_BloodBank_ContactNo" HeaderText="Contact No" SortExpression="Hos_Lab_BloodBank_ContactNo"></asp:BoundColumn>
<asp:BoundColumn DataField="Hos_Lab_BloodBank_EmailID" HeaderText="Email ID" SortExpression="Hos_Lab_BloodBank_EmailID"></asp:BoundColumn>
<asp:BoundColumn DataField="Hos_Lab_BloodBank_WebSite" HeaderText="WebSite" SortExpression="Hos_Lab_BloodBank_WebSite"></asp:BoundColumn>
<asp:BoundColumn DataField="Hos_Lab_BloodBank_ContactPerson" HeaderText="Contact Person" SortExpression="Hos_Lab_BloodBank_ContactPerson"></asp:BoundColumn>
<asp:BoundColumn DataField="Hos_Lab_BloodBank_MobNo" HeaderText="Mobile No" SortExpression="Hos_Lab_BloodBank_MobNo"></asp:BoundColumn>
<asp:BoundColumn DataField="Hos_Lab_BloodBank_Status" HeaderText="Status" SortExpression="Hos_Lab_BloodBank_Status"></asp:BoundColumn>
</Columns>
</asp:DataGrid> <TABLE cellSpacing=0 cellPadding=0 width="100%" border=0><TBODY><TR><TD style="WIDTH: 100%; HEIGHT: 22px; TEXT-ALIGN: right"><STRONG>&nbsp;<SPAN style="FONT-SIZE: 10pt; FONT-FAMILY: Arial">Page :</SPAN> </STRONG><asp:DropDownList id="drpPageCount" runat="server" OnSelectedIndexChanged="drpPageCount_SelectedIndexChanged" AutoPostBack="True" ToolTip="Select page number to view sub parameter details"></asp:DropDownList>&nbsp; <asp:LinkButton id="lnkFirst" runat="server" Width="25px" Font-Size="9pt" Font-Names="Arial" ToolTip="Click to view first page" OnCommand="LinkCommand" CommandName="First">First</asp:LinkButton>&nbsp; <asp:LinkButton id="lnkPr" runat="server" Width="25px" Font-Size="9pt" Font-Names="Arial" ToolTip="Click to view previous page" OnCommand="LinkCommand" CommandName="Prev">Prev</asp:LinkButton>&nbsp; <asp:LinkButton id="lnkNxt" runat="server" Width="25px" Font-Size="9pt" Font-Names="Arial" ToolTip="Click to view next page" OnCommand="LinkCommand" CommandName="Next">Next</asp:LinkButton>&nbsp; <asp:LinkButton id="lnkLast" runat="server" Width="25px" Font-Size="9pt" Font-Names="Arial" ToolTip="Click to view last page" OnCommand="LinkCommand" CommandName="Last">Last</asp:LinkButton>&nbsp;</TD></TR></TBODY></TABLE><asp:HiddenField id="hdnModeType" runat="server"></asp:HiddenField><asp:HiddenField id="hdnParameterGroupId" runat="server"></asp:HiddenField><asp:HiddenField id="hdnsearch" runat="server"></asp:HiddenField><asp:HiddenField id="hdnSearchVal" runat="server"></asp:HiddenField> 
</contenttemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                    <tr>
                        <td align="left" class="tdclass" colspan="3" style="height: 39px">
                            &nbsp;
                        </td>
                    </tr>
                </table>
                </asp:View>         
    </asp:MultiView>
  </div> 
</asp:Content>

