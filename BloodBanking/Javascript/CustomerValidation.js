// JScript File
function CustomerValidationOnOk()
{
     
       if(document.getElementById ("ctl00_ContentPlaceHolder1_txt_CustomerName").value=='')
        {
        document.getElementById ("ctl00_ContentPlaceHolder1_txt_CustomerName").focus();
        alert('Please Enter The Customer Name.');
        return false;
 
        }
}

