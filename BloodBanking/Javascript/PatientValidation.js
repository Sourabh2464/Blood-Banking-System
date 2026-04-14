// JScript File
// JScript File

function PatientValidationOnOk()
{
      if(document.getElementById ("ctl00_ContentPlaceHolder1_drp_BloodGroup_Type").value=='')
        {
        document.getElementById ("ctl00_ContentPlaceHolder1_drp_BloodGroup_Type").focus();
        alert('Please Select The Blood Group Type.');
        return false;
 
        }
        
         
   
         if(document.getElementById ("ctl00_ContentPlaceHolder1_drp_BloodGroup_Name_List").value=='')
        {
        document.getElementById ("ctl00_ContentPlaceHolder1_drp_BloodGroup_Name_List").focus();
        alert('Please Enter The Blood Group Name.');
        return false;
 
        }
        
        if(document.getElementById ("ctl00_ContentPlaceHolder1_drp_Batch_ID").value=='')
        {
        document.getElementById ("ctl00_ContentPlaceHolder1_drp_Batch_ID").focus();
        alert('Please Select The Batch ID.');
        return false;
 
        }
        if(document.getElementById ("ctl00_ContentPlaceHolder1_txt_SalesEntryDate").value=='')
        {
        document.getElementById ("ctl00_ContentPlaceHolder1_txt_SalesEntryDate").focus();
        alert('Please Enter The Sales Entry Date.');
        return false;
 
        }
       
}



function PatientValidationOnSave()
{

 if(document.getElementById ("ctl00_ContentPlaceHolder1_txt_salesInvoiceDate").value=='')
        {
        document.getElementById ("ctl00_ContentPlaceHolder1_txt_salesInvoiceDate").focus();
        alert('Please Enter The Sales Invoice Date.');
        return false;
 
        }
}



function PatientInformationValidationOnSave()
{


 if(document.getElementById ("ctl00_ContentPlaceHolder1_txt_PatientName").value=='')
        {
        document.getElementById ("ctl00_ContentPlaceHolder1_txt_PatientName").focus();
        alert('Please Enter The Patient Name.');
        return false;
 
        }
        
         if(document.getElementById ("ctl00_ContentPlaceHolder1_txt_PatientAddress").value=='')
        {
        document.getElementById ("ctl00_ContentPlaceHolder1_txt_PatientAddress").focus();
        alert('Please Enter The Patient Address.');
        return false;
 
        }
        
        
         if(document.getElementById ("ctl00_ContentPlaceHolder1_txt_PatientAge").value=='')
        {
        document.getElementById ("ctl00_ContentPlaceHolder1_txt_PatientAge").focus();
        alert('Please Enter The Patient Age.');
        return false;
 
        }
        
         if(document.getElementById ("ctl00_ContentPlaceHolder1_txt_PatientHB").value=='')
        {
        document.getElementById ("ctl00_ContentPlaceHolder1_txt_PatientHB").focus();
        alert('Please Enter The Patient Hemoglobin.');
        return false;
 
        }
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
     
     
function check_float(e,field)
    {
     if (!(((e.keyCode>=48)&&(e.keyCode<=57))||(e.keyCode==46)))
     {
        alert("Only Digits Are Allowed!");
        e.keyCode=0;                   
     }     
     if (e.keyCode==46)
     {
        var patt1=new RegExp("\\.");        
        var ch =patt1.exec(field);       
        if(ch==".")
        {
            alert("More then one decimal point not allowed");
            e.keyCode=0;
        }                        
     }
    } 