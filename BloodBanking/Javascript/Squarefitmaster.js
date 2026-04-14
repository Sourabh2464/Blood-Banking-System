// JScript File

function ValidationSquareFit()
 { 
      if(document.getElementById ("ctl00_ContentPlaceHolder1_txt_name").value=='')
       {
         alert('Enter the name.'); 
         document.getElementById("ctl00_ContentPlaceHolder1_txt_name").focus();
            return false;
        }
    if(document.getElementById ("ctl00_ContentPlaceHolder1_txt_from").value=='')
        {
        alert('Enter the from.');
        document.getElementById("ctl00_ContentPlaceHolder1_txt_from").focus();
        return false; 
        }
     if(document.getElementById ("ctl00_ContentPlaceHolder1_txt_to").value=='')
        {
        alert('Enter the t0.');
        document.getElementById("ctl00_ContentPlaceHolder1_txt_to").focus();
        return false; 
        }
 }

