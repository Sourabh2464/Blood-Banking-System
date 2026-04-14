// JScript File
function TestValidationOnOk()
{
     
       if(document.getElementById ("ctl00_ContentPlaceHolder1_txtReasons").value=='')
        {
        document.getElementById ("ctl00_ContentPlaceHolder1_txtReasons").focus();
        alert('Please Enter The Reason.');
        return false;
 
        }
        
       
        
}


