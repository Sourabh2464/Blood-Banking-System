// JScript File

function validateAgentok()
 { 
      if(document.getElementById ("ctl00_ContentPlaceHolder1_txt_Agent_Name").value=='')
       {
         alert('Enter the Agent name.'); 
         document.getElementById("ctl00_ContentPlaceHolder1_txt_Agent_Name").focus();
         return false;
        } 
       
      if(document.getElementById("ctl00_ContentPlaceHolder1_FU1").value=="" )
       {        
        alert('Please add a file.');
        document.getElementById("ctl00_ContentPlaceHolder1_FU1").focus();
        return false;          
        }     
      if(document.getElementById ("ctl00_ContentPlaceHolder1_Txt_Email_Id").value=='')
        {
        alert('Enter Agent E-mail.');
        document.getElementById("ctl00_ContentPlaceHolder1_Txt_Email_Id").focus();
        return false;
 
        }
       if(document.getElementById ("ctl00_ContentPlaceHolder1_Txt_Contect_Name").value=='')
        {
        alert('Enter contact number.');
        document.getElementById("ctl00_ContentPlaceHolder1_Txt_Contect_Name").focus();
        return false; 
       }
        if(document.getElementById ("ctl00_ContentPlaceHolder1_Txt_Office_Address").value=='')
        {
        alert('Enter Agent Official address.');
        document.getElementById("ctl00_ContentPlaceHolder1_Txt_Office_Address").focus();
        return false; 
        }
 }
 function LockKey(e)
  {
    event.returnValue = false;   
  }	
 
 function varifyIntiger(controlname,getNumber)//Function use to validate textbox so that user can input only intiger value.
     {
     if (event.keyCode > 47 && event.keyCode < 58)
     {         
	    return true;
	 }
	 else
	 {
	    alert("Please enter numeric value.");
		event.returnValue = false;
	 } 
     }
     
 var digits = "0123456789";

var phoneNumberDelimiters = "()- ";

var validWorldPhoneChars = phoneNumberDelimiters + "+";

var minDigitsInIPhoneNumber = 10;

function isInteger(s)
{   var i;
    for (i = 0; i < s.length; i++)
    {   
       
        var c = s.charAt(i);
        if (((c < "0") || (c > "9"))) return false;
    }
    
    return true;
}

function stripCharsInBag(s, bag)
{   var i;
    var returnString = "";
   
    for (i = 0; i < s.length; i++)
    {   
     
        var c = s.charAt(i);
        if (bag.indexOf(c) == -1) returnString += c;
    }
    return returnString;
}

function checkInternationalPhone(strPhone){
s=stripCharsInBag(strPhone,validWorldPhoneChars);
return (isInteger(s) && s.length >= minDigitsInIPhoneNumber);
}

function ValidatePhoneNo(Phone)
{
	
	//var Phone=document.getElementById (obj)
	if ((Phone.value==null)||(Phone.value=="")){
		alert("Enter your phone number")
		
		return false
	}
	if (checkInternationalPhone(Phone.value)==false){
		alert(" Enter a valid phone number in format of(022-12345678)")
		Phone.value=""
        Phone.focus();
		return false
	}
	return true
 }
       