// JScript File

function UserValidationOnOk()
{


     

 


    if(document.getElementById ("ctl00_ContentPlaceHolder1_drp_UserType").value=='')
        {
        document.getElementById ("ctl00_ContentPlaceHolder1_drp_UserType").focus();
        alert('Please Select User Type.');
        return false;
 
        }
        
        if(document.getElementById ("ctl00_ContentPlaceHolder1_drp_UserRole").value=='')
        {
        document.getElementById ("ctl00_ContentPlaceHolder1_drp_UserRole").focus();
        alert('Please Select User Role.');
        return false;
 
        }
        
         if(document.getElementById ("ctl00_ContentPlaceHolder1_drp_Hos_Lab_BloodbankName").value=='')
        {
        document.getElementById ("ctl00_ContentPlaceHolder1_drp_Hos_Lab_BloodbankName").focus();
        alert('Please Select Blood Bank Name.');
        return false;
 
        }
        
         if(document.getElementById ("ctl00_ContentPlaceHolder1_txt_UserFirstName").value=='')
        {
        document.getElementById ("ctl00_ContentPlaceHolder1_txt_UserFirstName").focus();
        alert('Please Enter The First Name.');
        return false;
 
        }
        
         if(document.getElementById ("ctl00_ContentPlaceHolder1_txt_UserID").value=='')
        {
        document.getElementById ("ctl00_ContentPlaceHolder1_txt_UserID").focus();
        alert('Please Enter The User ID.');
        return false;
 
        }
        
         if(document.getElementById ("ctl00_ContentPlaceHolder1_txt_Password").value=='')
        {
        document.getElementById ("ctl00_ContentPlaceHolder1_txt_Password").focus();
        alert('Please Enter Password.');
        return false;
 
        }
        
        if(document.getElementById ("ctl00_ContentPlaceHolder1_txt_Confirm").value=='')
        {
        document.getElementById ("ctl00_ContentPlaceHolder1_txt_Confirm").focus();
        alert('Please Enter Confirm Password.');
        return false;
 
        }
        else
        {
           var Pass1=document.getElementById ("ctl00_ContentPlaceHolder1_txt_Password").value;
           var Pass2=document.getElementById ("ctl00_ContentPlaceHolder1_txt_Confirm").value;
           if(Pass1==Pass2)
           {
            
           }
           else
           {
                alert('Password and Confirm Password Does Not Match');
                return false;
           }
            
        }
        
         if(document.getElementById ("ctl00_ContentPlaceHolder1_txt_PhoneNo").value=='')
        {
        document.getElementById ("ctl00_ContentPlaceHolder1_txt_PhoneNo").focus();
        alert('Please Enter The Phone No.');
        return false;
 
        }
        
         if(document.getElementById ("ctl00_ContentPlaceHolder1_txt_EmailingID").value=='')
        {
          alert('Please Enter The Email Address.'); 
            return false;
        } 
         else
        {
            var str =document.getElementById ("ctl00_ContentPlaceHolder1_txt_EmailingID").value;
            var flag=echeck(str);
            if(flag==false)
            {                
                document.getElementById ("ctl00_ContentPlaceHolder1_txt_EmailingID").focus();
                return false;
            }   
        }        
         
        
}

function echeck(str)
 {
        alert('Reached');
		var at="@"
		var dot="."
		var lat=str.indexOf(at)
		var lstr=str.length
		var ldot=str.indexOf(dot)
		if (str.indexOf(at)==-1){
		   alert("Invalid E-mail ID")
		   return false
		}

		if (str.indexOf(at)==-1 || str.indexOf(at)==0 || str.indexOf(at)==lstr){
		   alert("Invalid E-mail Address")
		   return false
		}

		if (str.indexOf(dot)==-1 || str.indexOf(dot)==0 || str.indexOf(dot)==lstr){
		    alert("Invalid E-mail Address")
		    return false
		}

		 if (str.indexOf(at,(lat+1))!=-1){
		    alert("Invalid E-mail Address")
		    return false
		 }

		 if (str.substring(lat-1,lat)==dot || str.substring(lat+1,lat+2)==dot){
		    alert("Invalid E-mail Address")
		    return false
		 }

		 if (str.indexOf(dot,(lat+2))==-1){
		    alert("Invalid E-mail Address")
		    return false
		 }
		
		 if (str.indexOf(" ")!=-1){
		    alert("Invalid E-mail Address")
		    return false
		 }

 		 return true					
	}