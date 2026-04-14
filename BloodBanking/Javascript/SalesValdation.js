// JScript File

function SalesValidationOnOk()
{
     if(document.getElementById ("ctl00_ContentPlaceHolder1_drp_BloodGroup_Type").value=='')
        {
        document.getElementById ("ctl00_ContentPlaceHolder1_drp_BloodGroup_Type").focus();
        alert('Please Select The Blood Group Name.');
        return false;
 
        }
        
        
        if(document.getElementById ("ctl00_ContentPlaceHolder1_drp_BloodGroup_Name_List").value=='')
        {
        document.getElementById ("ctl00_ContentPlaceHolder1_drp_BloodGroup_Name_List").focus();
        alert('Please Select The Blood Group Name.');
        return false;
 
        }
        
         if(document.getElementById ("ctl00_ContentPlaceHolder1_drp_Batch_ID").value=='')
        {
        document.getElementById ("ctl00_ContentPlaceHolder1_drp_Batch_ID").focus();
        alert('Please Select The Batch ID.');
        return false;
 
        }
        
        
       
         if(document.getElementById ("ctl00_ContentPlaceHolder1_txt_SalesEntryDate").value=='')
        {
        document.getElementById ("ctl00_ContentPlaceHolder1_txt_SalesEntryDate").focus();
        alert('Please Select Sales Entry Date.');
        return false;
 
        }
        
        
        
}



function SalesValidationOnSave()
{


     if(document.getElementById ("ctl00_ContentPlaceHolder1_txt_salesInvoiceDate").value=='')
        {
        document.getElementById ("ctl00_ContentPlaceHolder1_txt_salesInvoiceDate").focus();
        alert('Please Select Sales Invioce Date.');
        return false;
 
        }
        
        if(document.getElementById ("ctl00_ContentPlaceHolder1_drp_CustomerName").value=='')
        {
        document.getElementById ("ctl00_ContentPlaceHolder1_drp_CustomerName").focus();
        alert('Please Select Customer Name.');
        return false;
 
        }
}