// JScript File

function BloodGroupMasterValidationOnOk()
{
     
       if(document.getElementById ("ctl00_ContentPlaceHolder1_txt_BloodGroup_Name").value=='')
        {
        document.getElementById ("ctl00_ContentPlaceHolder1_txt_BloodGroup_Name").focus();
        alert('Please Enter The Blood Group Name.');
        return false;
 
        }
}
