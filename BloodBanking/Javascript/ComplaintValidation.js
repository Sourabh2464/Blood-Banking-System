// JScript File

function ValidateComplaint()
{
    if(document.getElementById ("ctl00_ContentPlaceHolder1_txtName").value=='')
        {
        document.getElementById ("ctl00_ContentPlaceHolder1_txtName").focus();
        alert('Please Enter The Name.');
        return false;
 
        }
        if(document.getElementById ("ctl00_ContentPlaceHolder1_txtContactNo").value=='')
        {
        document.getElementById ("ctl00_ContentPlaceHolder1_txtContactNo").focus();
        alert('Please Enter The Contact No.');
        return false;
 
        }
        if(document.getElementById ("ctl00_ContentPlaceHolder1_txtAddress").value=='')
        {
        document.getElementById ("ctl00_ContentPlaceHolder1_txtAddress").focus();
        alert('Please Enter The Address.');
        return false;
 
        }
        if(document.getElementById ("ctl00_ContentPlaceHolder1_txtComplaint").value=='')
        {
        document.getElementById ("ctl00_ContentPlaceHolder1_txtComplaint").focus();
        alert('Please Enter The Complaint Text.');
        return false;
 
        }
        
        
}

