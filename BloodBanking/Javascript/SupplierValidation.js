// JScript File

function SupplierValidationOnOk()
{
     
       if(document.getElementById ("ctl00_ContentPlaceHolder1_txt_SupplierName").value=='')
        {
        document.getElementById ("ctl00_ContentPlaceHolder1_txt_SupplierName").focus();
        alert('Please Select The Supplier Name.');
        return false;
 
        }
}



