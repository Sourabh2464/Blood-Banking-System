// JScript File
function AreaValidationOnOk()
{
     
       if(document.getElementById ("ctl00_ContentPlaceHolder1_drp_DistrictName").value=='')
        {
        document.getElementById ("ctl00_ContentPlaceHolder1_drp_DistrictName").focus();
        alert('Please Select The District Name.');
        return false;
 
        }
        
          if(document.getElementById ("ctl00_ContentPlaceHolder1_drp_CityList").value=='')
        {
        document.getElementById ("ctl00_ContentPlaceHolder1_drp_CityList").focus();
        alert('Please Select The City Name.');
        return false;
 
        }
        
          if(document.getElementById ("ctl00_ContentPlaceHolder1_txt_Area_Name").value=='')
        {
        document.getElementById ("ctl00_ContentPlaceHolder1_txt_Area_Name").focus();
        alert('Please Enter The Area Name.');
        return false;
 
        }
        
}

function AreaValidationOnSearch()
{
    if(document.getElementById ("ctl00_ContentPlaceHolder1_drpSearchList").value=='')
        {
        document.getElementById ("ctl00_ContentPlaceHolder1_drpSearchList").focus();
        alert('Please Select What You Want To Search Area Name Or City Name.');
        return false;
 
        }
    
    if(document.getElementById ("ctl00_ContentPlaceHolder1_txtSearchText").value=='')
        {
        document.getElementById ("ctl00_ContentPlaceHolder1_txtSearchText").focus();
        alert('Please Enter The Search Text.');
        return false;
 
        }
    
}
