// JScript File
// JScript File

function DonorValidationOnOk()
{
       if(document.getElementById ("ctl00_ContentPlaceHolder1_drp_BGroupe_Type").value=='')
        {
        document.getElementById ("ctl00_ContentPlaceHolder1_drp_BGroupe_Type").focus();
        alert('Please Select The Blood Group Type.');
        return false;
 
        }
   
         if(document.getElementById ("ctl00_ContentPlaceHolder1_txt_Batch_ID").value=='')
        {
        document.getElementById ("ctl00_ContentPlaceHolder1_txt_Batch_ID").focus();
        alert('Please Enter The Batch ID.');
        return false;
 
        }
        
        if(document.getElementById ("ctl00_ContentPlaceHolder1_txtSegmentNo").value=='')
        {
        document.getElementById ("ctl00_ContentPlaceHolder1_txtSegmentNo").focus();
        alert('Please Enter The Segment No.');
        return false;
 
        }
        
         if(document.getElementById ("ctl00_ContentPlaceHolder1_drp_BloodGroup_Name_List").value=='')
        {
        
            document.getElementById ("ctl00_ContentPlaceHolder1_drp_BloodGroup_Name_List").focus();
            alert('Please Select Blood Group Name.');
            return false;
 
        }
        
         if(document.getElementById ("ctl00_ContentPlaceHolder1_txt_BloodGroupQty").value=='')
        {
            document.getElementById ("ctl00_ContentPlaceHolder1_txt_BloodGroupQty").focus();
            alert('Enter The Blood Group Quantity.');
            return false;
 
        }
         
       
        
        
        
        if(document.getElementById ("ctl00_ContentPlaceHolder1_txt_BloodGroupRate").value=='')
        {
            document.getElementById ("ctl00_ContentPlaceHolder1_txt_BloodGroupRate").focus();
            alert('Enter The Blood Group Rate.');
            return false;
 
        }
        
        if(document.getElementById ("ctl00_ContentPlaceHolder1_txt_BloodPakingDate").value=='')
        {
            document.getElementById ("ctl00_ContentPlaceHolder1_txt_BloodPakingDate").focus();
            alert('Enter The Blood Packing Date.');
            return false;
 
        }
        
        if(document.getElementById ("ctl00_ContentPlaceHolder1_txt_BloodExpiryDate").value=='')
        {
            document.getElementById ("ctl00_ContentPlaceHolder1_txt_BloodExpiryDate").focus();
            alert('Enter The Blood Expiry Date.');
            return false;
 
        }
        
        
        
}



function DonorValidationOnSave()
{

 if(document.getElementById ("ctl00_ContentPlaceHolder1_txt_PurchaseInvoiceDate").value=='')
        {
        document.getElementById ("ctl00_ContentPlaceHolder1_txt_PurchaseInvoiceDate").focus();
        alert('Please Enter The Purchase Invoice Date.');
        return false;
 
        }
}



function DonorInformationValidationOnSave()
{

 if(document.getElementById ("ctl00_ContentPlaceHolder1_txt_DonorName").value=='')
        {
        document.getElementById ("ctl00_ContentPlaceHolder1_txt_DonorName").focus();
        alert('Please Enter The Donor Name.');
        return false;
 
        }
        
         if(document.getElementById ("ctl00_ContentPlaceHolder1_txt_DonorAddress").value=='')
        {
        document.getElementById ("ctl00_ContentPlaceHolder1_txt_DonorAddress").focus();
        alert('Please Enter The Donor Address.');
        return false;
 
        }
        
         if(document.getElementById ("ctl00_ContentPlaceHolder1_txt_DateofBirth").value=='')
        {
        document.getElementById ("ctl00_ContentPlaceHolder1_txt_DateofBirth").focus();
        alert('Please Enter The Date Of Birth.');
        return false;
 
        }
        
        
           if(document.getElementById ("ctl00_ContentPlaceHolder1_txt_Age").value=='')
        {
        document.getElementById ("ctl00_ContentPlaceHolder1_txt_Age").focus();
        alert('Please Enter The Your Age.');
        return false;
 
        }
        
        
      
    
        
        
        if(parseInt(document.getElementById ("ctl00_ContentPlaceHolder1_txt_Age").value,10) <18)
        {
        document.getElementById ("ctl00_ContentPlaceHolder1_txt_Age").focus();
        alert('Age Must Be Greater Than 18 Years.');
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