// JScript File
function CityValidationOnOk()
{
     
       if(document.getElementById ("ctl00_ContentPlaceHolder1_drp_DistrictName").value=='')
        {
        document.getElementById ("ctl00_ContentPlaceHolder1_drp_DistrictName").focus();
        alert('Please Select The District Name.');
        return false;
 
        }
}


