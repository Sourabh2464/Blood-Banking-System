
var dtCh= "/";
var minYear=1900;
var maxYear=2100;

function pageLoad(sender, args)
{
    if(!args.get_isPartialLoad())
    {
        $addHandler(document, "keydown", onKeyDown);
    }
}

//function to enter fixed number of characters in a textbox control
   function InputCount(text,long) 		
	{		
	   var maxlength = new Number(long); // Change number to your max length.	
	   if (text.value.length > maxlength)	
		{	
			text.value = text.value.substring(0,maxlength);
			alert(" Only " + long + " chars allowed");
			//return false;
		}	
			
	}	 
    
//function ValidateSpecialChar(text,long) 				
//	{				
//	   var string = text.value.length;				
//	    var SpeChars = "~^*|,\":<>[]{}`\';()@&$#%!";				
//	    for (var i = 0; i < text.value.length; i++) 				
//	    {				
//	        if (SpeChars.indexOf(text.value.charAt(i)) != -1)		
//	        {		
//	        text.value = text.value.substring(0,text.value.length-1);		
//	        alert('No Special Characters Allowed'); 		
//	        return false;		
//	        } 		
//	    }		
//	    var maxlength = new Number(long); // Change number to your max length.		
//		if (text.value.length > maxlength)	
//		{	
//			text.value = text.value.substring(0,maxlength);
//			alert(" Only " + long + " chars allowed");
//			//return false;
//		}	
//	} 		
			    
    
    


function ShowProduct_test(evnt,ctrl)
{
	var str="";

	str = "toolbar=no,location=no,status=no,menubar=no,scrollbars=no,resizable=yes,width=500,height=500,top=" + evnt.screenY + ", left=" + evnt.screenX;
	Search_window = window.open("../Common/Product_finder.aspx?products_id="+ctrl,'Search_window', str);
	Search_window.focus();
	return true;
}

function ShowSearchDialog(evnt,tab_name,tab_header,ctrl,ctrl1)
{
	var str="";
	str = "toolbar=no,location=no,status=no,menubar=no,scrollbars=no,resizable=no,width=380,height=360,top=" + 110 + ", left=" + 270;
	Search_window = window.open("../Common/Product_finder.aspx?tab_name="+tab_name+"&tab_header="+tab_header+"&products_id="+ctrl+"&product_name="+ctrl1,"Search_window", str);
	Search_window.focus();
    return true;
}
function ShowProduct(evnt,tab_name,tab_header,ctrl,ctrl1,ctrl2,ctrl3)
{
	var str="";
	str = "toolbar=no,location=no,status=no,menubar=no,scrollbars=no,resizable=yes,width=380,height=360,top=" + 110 + ", left=" + 270;
	Search_window = window.open("../Common/Product_finder.aspx?tab_name="+tab_name+"&tab_header="+tab_header+"&products_id="+ctrl+"&product_name="+ctrl1+"&product_batch_tracking="+ctrl2+"&txtExpiry="+ctrl3,"Search_window", str);
	Search_window.focus();
    return true;
}


//Only numbers input.   //Characters are not allowed
function varifyNumber(e)
{

    if (event.keyCode < 44 || event.keyCode > 57 || event.keyCode==47 || event.keyCode==45 || event.keyCode==44 )
    {
        alert("Characters are not allowed.");
        event.returnValue = false;
    }
   
}  
//Only Characters input.   //numbers & Special characters are not allowed
function varifychar(e)
{
	if ( (event.keyCode >= 33 && event.keyCode <= 64)||(event.keyCode >= 91 && event.keyCode <= 96)||(event.keyCode >= 123 && event.keyCode <= 126) )
	{
		alert("Numbers & Special characters are not allowed.");
		event.returnValue = false;
	}
}
 //Only Special input      // numbers are not allowed 
function OnlySpecChar(e)
{
    if (event.keyCode >= 48 && event.keyCode <= 57 )
    {
        alert("Numbers are not allowed.");
        event.returnValue = false;
    }
} 
//Only Characters & numbers  //Special characters not allowed.
function NoSpecChar(e)
{
    if ( (event.keyCode >= 33 && event.keyCode <= 47) || (event.keyCode >= 58 && event.keyCode <= 64) ||(event.keyCode >= 91 && event.keyCode <= 96) || (event.keyCode >= 123 && event.keyCode <= 126) )
    {
        alert("Special characters are not allowed.");
        event.returnValue = false;
    }
} 


//added by sameer on 05/12/08 
function varifyDoubles(controlname,getNumber)//Function use to validate textbox so that user can input only intEger value.
{
    if (((event.keyCode > 47 && event.keyCode < 58) || event.keyCode==46))
    { 
        
        var number = getNumber.value;        
        var code = event.keyCode;        
        var character = String.fromCharCode(code);
        number = number + character;               
        var count = 0.0;        
        for( i=0; i< number.length;i++)
        {   
                
            var charAt = number.charAt(i);
            if(charAt=='.')
            {                
                count = count + 1;            
                if(count > 1)
                {                
                   alert(number + "is not a valid number.");
                   count = 0.0;                   
                   var numArray = number.split('.');
                   var newNum = numArray[0];              
                   event.returnValue = false; 
                }
             }
        
        } 
        
	    return true;
	}
	else
	{
	    alert("Please enter numeric or decimal value.");
		event.returnValue = false;
	}   
 }

//Only numbers input.   //Characters are not total allowed
function varifyCheque(e)
{

    if (event.keyCode < 44 || event.keyCode > 57 || event.keyCode==47 || event.keyCode==45 || event.keyCode==44 || event.keyCode==46)
    {
        alert("Characters are not allowed.");
        event.returnValue = false;
    }
   
} 

function SearchText()
{
    if (document.getElementById("ctl00_ContentPlaceHolder_txtSearchText").value == '')
    {
    alert("Enter your requirement and click search.");
    document.getElementById("ctl00_ContentPlaceHolder_txtSearchText").focus();
    return false;
    }
}



function fnClickUpdate(sender, e) 
{ 
   __doPostBack(sender,e); 
    HideModalPopup();
}
            
function HideModalPopup() 
{ 
  var modal = $find("ctl00_ContentPlaceHolder_ModalPopupExtender");
  modal.hide();
}

function onKeyDown(e)
{
    if(e && e.keyCode == Sys.UI.Key.esc)
    {
     
     var conf = confirm("Do you want to exit ?");
     if (conf)
     {
        var modal = $find("ctl00_ContentPlaceHolder_ModalPopupExtender");
        modal.hide();
     }
     
    }
} 

function ConfirmDelete(parameterValue,parameterName)
{

    var conf = confirm("Do you want to delete " + parameterName + " : " + parameterValue + "?");
    
    if (conf)
    {
        return true;
    }
    else
    {
        return false;
    }
}
function ConfirmEdit(parameterValue,parameterName)
{

    var conf = confirm("Do you want to Edit " + parameterName + " : " + parameterValue + "?");
    
    if (conf)
    {
        return true;
    }
    else
    {
        return false;
    }
}
function ConfirmChange(parameterValue)
{

    var conf = confirm("Do you want to change " + parameterValue + "?");
    
    if (conf)
    {
        return true;
    }
    else
    {
        return false;
    }
}


function ConfirmBack()
{

    var conf = confirm("Do you want to back this page?");
    
    if (conf)
    {
        return true;
    }
    else
    {
        return false;
    }
}


function ClearSearchText()
{
   document.getElementById ("ctl00_ContentPlaceHolder1_txtSearchText").value="";
 }
//function SearchText()
//{
//   if(document.getElementById("ctl00_ContentPlaceHolder_txtSearchText").value=='')
//   {
//     alert("Please Enter Empolyee code or Employee Name");
//     document.getElementById("ctl00_ContentPlaceHolder_txtSearchText").focus();
//     return false;
//   }
//}

//****************************  from date check 

function isInteger(s){
	var i;
    for (i = 0; i < s.length; i++){   
        var c = s.charAt(i);
        if (((c < "0") || (c > "9"))) return false;
    }
    return true;
}

function stripCharsInBag(s, bag){
	var i;
    var returnString = "";
    // Search through string's characters one by one.
    // If character is not in bag, append to returnString.
    for (i = 0; i < s.length; i++){   
        var c = s.charAt(i);
        if (bag.indexOf(c) == -1) returnString += c;
    }
    return returnString;
}

function daysInFebruary (year){
	// February has 29 days in any year evenly divisible by four,
    // EXCEPT for centurial years which are not also divisible by 400.
    return (((year % 4 == 0) && ( (!(year % 100 == 0)) || (year % 400 == 0))) ? 29 : 28 );
}
function DaysArray(n) {
	for (var i = 1; i <= n; i++) {
		this[i] = 31
		if (i==4 || i==6 || i==9 || i==11) {this[i] = 30}
		if (i==2) {this[i] = 29}
   } 
   return this
}

function isDate(dtStr)
{
	var daysInMonth = DaysArray(12);
	
	var pos1=dtStr.indexOf(dtCh);
	var pos2=dtStr.indexOf(dtCh,pos1+1);
	
	var strDay=dtStr.substring(0,pos1);
	var strMonth=dtStr.substring(pos1+1,pos2);
	var strYear=dtStr.substring(pos2+1);
	
	var month;
	var day;
	var year;
	
	strYr=strYear;
	
	if (strDay.charAt(0)=="0" && strDay.length>1) 
	{
	    strDay = strDay.substring(1);
	}    
	if (strMonth.charAt(0)=="0" && strMonth.length>1) 
    {   
	    strMonth=strMonth.substring(1);
	}
	
	for (var i = 1; i <= 3; i++) 
	{
		if (strYr.charAt(0)=="0" && strYr.length>1) 
		{
		    strYr=strYr.substring(1);
		}
	}
	
	day=parseInt(strDay);
	month=parseInt(strMonth);
	year=parseInt(strYr);

	if (pos1==-1 || pos2==-1)
	{
		alert("The date format should be : dd/mm/yyyy");
		return false;
	}
	
    if (strMonth.length<1 || month<1 || month>12)
	{
		alert("Enter a valid month.");
		return false;
	}
	if (strDay.length<1 || day<1 || day>31 || (month==2 && day>daysInFebruary(year)) || day > daysInMonth[month])
	{
		alert("Enter a valid day.");
		return false;
	}
	
	if (strYear.length != 4 || year==0 || year<minYear || year>maxYear)
	{
		alert("Enter a valid 4 digit year between "+minYear+" and "+maxYear+ ".");
		return false;
	}
	if (dtStr.indexOf(dtCh,pos2+1)!=-1 || isInteger(stripCharsInBag(dtStr, dtCh))==false)
	{
		alert("Enter a valid date.");
		return false;
	}

    return true;
}

function ValidateDate(txtdate){
    	
	if (isDate(txtdate.value)==false)
	{
		return false;
	}
    return true;
 }

function GetDateMonth(thisMonth)
{
   var myMonths=new Array( 
    "January","February","March","April","May","June","July","August",
    "September","October","November","December");
    return(myMonths[thisMonth-1]);
}

function ParseDate(str1)
 {
      var arr = str1.split('/');
      return  new Date(GetDateMonth(arr[1]) + "," + arr[0] + "," + arr[2]);
 }



function echeck(txtEmail) 
{
    var emailStr;
    //emailStr=document.getElementById ("ctl00_ContentPlaceHolder_txtEmail").value
    
    emailStr=txtEmail.value
    
    var emailPat=/^(.+)@(.+)$/

    var specialChars="\\(\\)<>@,;:\\\\\\\"\\.\\[\\]"

    var validChars="\[^\\s" + specialChars + "\]"

    var quotedUser="(\"[^\"]*\")"

    var ipDomainPat=/^\[(\d{1,3})\.(\d{1,3})\.(\d{1,3})\.(\d{1,3})\]$/

    var atom=validChars + '+'

    var word="(" + atom + "|" + quotedUser + ")"

    var userPat=new RegExp("^" + word + "(\\." + word + ")*$")

    var domainPat=new RegExp("^" + atom + "(\\." + atom +")*$")
    var matchArray=emailStr.match(emailPat)
    if (matchArray==null) {
        
        alert("Email address seems incorrect (check @ and .'s).")
       // txtEmail.focus();
        return false
    }
    var user=matchArray[1]
    var domain=matchArray[2]

    if (user.match(userPat)==null) {
       
        alert("The username doesn't seem to be valid.")
        return false
    }

    var IPArray=domain.match(ipDomainPat)
    if (IPArray!=null) {

          for (var i=1;i<=4;i++) {
            if (IPArray[i]>255) {
                alert("Destination IP address is invalid!")
	        return false
            }
        }
        return true
    }

    var domainArray=domain.match(domainPat)
    if (domainArray==null) {
        alert("The domain name doesn't seem to be valid.")
        return false
    }

    var atomPat=new RegExp(atom,"g")
    var domArr=domain.match(atomPat)
    var len=domArr.length
    if (domArr[domArr.length-1].length<2 || 
        domArr[domArr.length-1].length>3) {

       alert("The address must end in a three-letter domain, or two letter country.")
       return false
    }

    if (len<2) {
       var errStr="This address is missing a hostname!"
       alert(errStr)
       return false
    }

}

function SpecialChars(e)			
{
    var Alphabet;
    Alphabet =/^[A-Za-z]*$/;
    //var name = document.getElementById('ctl00_ContentPlaceHolder_txtDepartFrom').value;
    
    if ((event.keyCode >= 65 && event.keyCode <= 90) || (event.keyCode >= 97 && event.keyCode <= 122))
    {
        event.returnValue = true;
    }
    else
    {
        alert ("Special Characters are not allowed.");
        event.returnValue = false;
    }
}
function SpecialCharswithAlphaNum(e)			
{
    var Alphabet;
    Alphabet =/^[A-Za-z]*$/;
    //var name = document.getElementById('ctl00_ContentPlaceHolder_txtDepartFrom').value;
    
    if ((event.keyCode >= 65 && event.keyCode <= 90) || (event.keyCode >= 97 && event.keyCode <= 122) || (event.keyCode >= 48 && event.keyCode <= 57))
    {
        event.returnValue = true;
    }
    else
    {
        alert ("Characters are not allowed.");
        event.returnValue = false;
    }
}


    function trim(str, chars) {
    return ltrim(rtrim(str, chars), chars);
}

function ltrim(str, chars) {
    chars = chars || "\\s";
    return str.replace(new RegExp("^[" + chars + "]+", "g"), "");
}

function rtrim(str, chars) {
    chars = chars || "\\s";
    return str.replace(new RegExp("[" + chars + "]+$", "g"), "");
}	
 function VarifySpace(controlname,getText)
{

	if (event.keyCode==32 )
	{
		var text = getText.value;        
        var code = event.keyCode;        
        var character = String.fromCharCode(code);        
        text = text + character; 
        var count = 0.0;        
        for( i=0; i < text.length; i++)
        {       
            var charAt = text.charAt(i);
            if(i == 0)
            {
                 if(charAt==' ')
                 {
                    alert("First character will not be blank space.");
                    event.returnValue = false; 
                 }
            }           
        
        } 
        
	    return true;
	}
	 
}

function addTitleAttributes(drpObj)
{   
   numOptions = drpObj.options.length; 
   for (i = 0; i < numOptions; i++)  
    
   drpObj.options[i].title =drpObj.options[i].text; 
//    MyToolTip= document.getElementById(objtool);
//    MyToolTip.innerHTML=drpObj.value;
//    
//    var curX=event.clientX;
//    var curY=event.clientY;
//    var offsetX=-60;
//    var offsetY=20; 
//    MyToolTip.style.left=(curX+offsetX) + "px";
//    MyToolTip.style.top=(curY+offsetY) + "px";
//    MyToolTip.style.visibility="visible";

return true;
}

function ShowToolTip(txtObj)
{   
   txtObj.title =txtObj.value; 
   return true;

}

function OpenModelPopup()
    { 
        document.getElementById ('tdDisplayName').innerHTML='';
        document.getElementById ('txtName').value='';
        document.getElementById ('ModalPopupDiv').style.visibility='visible';
        document.getElementById ('ModalPopupDiv').style.display='';
        document.getElementById ('ModalPopupDiv').style.top= Math.round ((document.documentElement.clientHeight/2)+ document.documentElement.scrollTop)-100 + 'px';
        document.getElementById ('ModalPopupDiv').style.left='400px';
        
        document.getElementById ('MaskedDiv').style.display='';
        document.getElementById ('MaskedDiv').style.visibility='visible';
        document.getElementById ('MaskedDiv').style.top='0px';
        document.getElementById ('MaskedDiv').style.left='0px';
        document.getElementById ('MaskedDiv').style.width=  document.documentElement.clientWidth + 'px';
        document.getElementById ('MaskedDiv').style.height= document.documentElement.clientHeight+ 'px';
    }
