// JScript File
function DistrictValidationOnOk()
{
     
       if(document.getElementById ("ctl00_ContentPlaceHolder1_txt_District_Name").value=='')
        {
        document.getElementById ("ctl00_ContentPlaceHolder1_txt_District_Name").focus();
        alert('Please Enter The District Name.');
        return false;
 
        }
}

