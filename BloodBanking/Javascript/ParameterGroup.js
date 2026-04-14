// JScript File
function ValidateParameterGroup()
 {
 
      if(document.getElementById ("ctl00_ContentPlaceHolder1_txtParameterId").value=='')
       {
         alert('Enter the parameter group code.'); 
            return false;
        }
    if(document.getElementById ("ctl00_ContentPlaceHolder1_txtParameterName").value=='')
        {
        alert('Enter the parameter group name.');
        return false;
 
        }
        
 
// HideModalPopup() 
 //fnClickUpdate(sender, e);
 }
 
 function ValidateDropDownHospital_Lab_BloodBankingRegistration()
 {
     
     if(document.getElementById ("ctl00_ContentPlaceHolder1_drp_Type").value=='- Select -')
       {
         alert('Select Hospital Type.'); 
            return false;
        }
        
         if(document.getElementById ("ctl00_ContentPlaceHolder1_drp_WorkingArea").value=='-Select-')
       {
         alert('Select Working Area.'); 
            return false;
        }
        
     
     if(document.getElementById ("ctl00_ContentPlaceHolder1_drp_SpecializationArea").value=='- Select -')
       {
         alert('Select Specialization Area.'); 
            return false;
        }
     
      if(document.getElementById ("ctl00_ContentPlaceHolder1_txt_Hospital_Lab_BloodBank_Name").value=='')
       {
        document.getElementById ("ctl00_ContentPlaceHolder1_txt_Hospital_Lab_BloodBank_Name").focus();
         alert('Enter the blood bank name.'); 
            return false;
        }
         
         
    if(document.getElementById ("ctl00_ContentPlaceHolder1_txt_Hos_Lab_BloodBank_RegID").value=='')
       {
       document.getElementById ("ctl00_ContentPlaceHolder1_txt_Hos_Lab_BloodBank_RegID").focus();
         alert('Enter the blood bank registration ID.'); 
            return false;
        }    
           
           
             if(document.getElementById ("ctl00_ContentPlaceHolder1_txt_ContactNo").value=='')
       {
        document.getElementById ("ctl00_ContentPlaceHolder1_txt_ContactNo").focus();
         alert('Enter the Contact no.'); 
            return false;
        }
               
    
            
        if(document.getElementById ("ctl00_ContentPlaceHolder1_drp_District").value=='')
        {
          alert('Select district name.'); 
            return false;
        }    
        
         if(document.getElementById ("ctl00_ContentPlaceHolder1_drp_City").value=='')
        {
          alert('Select City name.'); 
            return false;
        }    
         
            if(document.getElementById ("ctl00_ContentPlaceHolder1_drp_Area").value=='')
        {
          alert('Select Area name.'); 
            return false;
        }    
          
          
          
           
             if(document.getElementById ("ctl00_ContentPlaceHolder1_txt_EmailID").value=='')
        {
          alert('Please Enter The Email Address.'); 
            return false;
        } 
         else
        {
            var str =document.getElementById ("ctl00_ContentPlaceHolder1_txt_EmailID").value;
            var flag=echeck(str);
            if(flag==false)
            {
                
                document.getElementById ("ctl00_ContentPlaceHolder1_txt_EmailID").focus();
                return false;
            }   
        }        
   
     
 }
 
 
 function echeck(str) {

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