 

function hideDiv(ShowControl,HideControl) { 
if (document.getElementById)
						{ // DOM3 = IE5, NS6 
						document.getElementById(HideControl).style.visibility = 'hidden'; 
						document.getElementById(ShowControl).style.visibility = 'visible'; 
						}  
						
}


function OnlyOneCheck(tbname, idcheked1, idcheked2) {


   // for (var tbls = document.getElementsByTagName("table"), i = tbls.length; i--; ) {
    for (var tbls = document.getElementById(tbname).rows, i = tbls.length; i--; ) {
        for (var bxs = tbls[i].getElementsByTagName("input"), j = bxs.length; j--; ) {
            if (bxs[j].type == "checkbox") {
                bxs[j].checked = false;
            }
        }
    }
  
   // var frm = document.forms[0];
//    var rows = document.getElementById(tbname).rows;
//    for (i = 0; i < rows.length; i++) {
//        if (rows[i].type == "checkbox") {
//            rows[i].checked = false;
//        }
//    }
    document.getElementById(idcheked1).checked = true;
    document.getElementById(idcheked2).checked = true;
}

//function SumVal(tbname, lblSum, prefixTextBox) {

//    var sum;
//    // for (var tbls = document.getElementsByTagName("table"), i = tbls.length; i--; ) {
//    for (var tbls = document.getElementById(tbname).rows, i = tbls.length; i--; ) {
//        for (var bxs = tbls[i].getElementsByTagName("input"), j = bxs.length; j--; ) {
//            if (bxs[j].type == "textbox") {
//                if (bxs[j].substr(0, 2) = "") {
//                    sum = sum + bxs[j].value;
//                 
//                }
//            
//                
//            }
//        }
//    }

//    document.getElementById(lblSum).innerHTML = sum;
//}


function SumVal(ArrObj,lblsum) {
    var sumval = 0;
    //var thisval;
    var mySplitResult = ArrObj.split(",");

    for (i = 0; i < mySplitResult.length; i++) {
        if (mySplitResult[i] != '') {
            var thisval = document.getElementById(mySplitResult[i]).value;
            if (thisval != '') {
             if (isNaN(thisval) == false) {
                sumval = sumval + parseFloat(thisval);
            }
            }
           
          }
        
       // document.write("<br /> Element " + i + " = " + mySplitResult[i]);
    }
    document.getElementById(lblsum).innerHTML = sumval;

}

function setDropDownList(elementRef, valueToSetTo) {
    var isFound = false;


    for (var i = 0; i < elementRef.options.length; i++) {
        if (elementRef.options[i].value == valueToSetTo) {
            elementRef.options[i].selected = true;
            isFound = true;
        }
    }


    if (isFound == false)
        elementRef.options[0].selected = true;
}

/**** ทำให้ตัวหนังสือกระพริบ ***/
function blinkIt() {
    if (!document.all) return;
    else {
        for (i = 0; i < document.all.tags('blink').length; i++) {
            s = document.all.tags('blink')[i];
            s.style.visibility = (s.style.visibility == 'visible') ? 'hidden' : 'visible';
        }
    }
}

/**************ใช้ ทำให้ CheckBox เลือกเพียงช่องเดียว*******************************/
/** ตัวอย่าง ค่าที่ส่งมา แต่ละ Items ตอน onclick จะต้อง Add --> SingleSelect('" & cb.ID & "',this); ***/
/** ส่งชื่อ ID ของ Control มา  แล้ว function test จะดูชื่อที่คล้ายๆ  ID ที่ส่งมา ถ้ามีคล้ายมันจะ return true  **/
function SingleSelect(regex, current) {
     
    re = new RegExp(regex);

    for (i = 0; i < document.forms[0].elements.length; i++) {

        elm = document.forms[0].elements[i];

        if (elm.type == 'checkbox') {

            if (re.test(elm.name)) {

                elm.checked = false;

            }
        }
    }

    current.checked = true;

}

/*********************** เปรียบ เทียบวัน เริ่มต้นและสิ้นสุด  ว่า วันที่สิ้นสุด ห้ามน้อยกว่าเริ่ม******************************************************************/
//function CompareDateAndDowntime(   firstDate, firstTime, endDate, endTime                   
//                     ,DTfirstDate, DTfirstTime, DTendDate, DTendTime, DToutput) {
//    var firstDateVal = document.getElementById(firstDate).value;
//    var firstTimeVal = document.getElementById(firstTime).value;
//    var endDateVal = document.getElementById(endDate).value;
//    var endTimeVal = document.getElementById(endTime).value;
//    if (firstDateVal != '' && firstTimeVal != '' && endDateVal != '' && endTimeVal != '') {
//        var FDate = getDateFromString(firstDateVal, firstTimeVal);
//        var EDate = getDateFromString(endDateVal, endTimeVal);
//        if (FDate != null && EDate != null) {
//            //ถ้าเป็นเวลาทั้งคู่ ก็เอามาเปรียบเทียบกันได้
//            if (EDate < FDate) {
//                alert('End Date is less than Start Date.');
//                return false;
//            }
//            else {
//            // ถ้าเวลาถูกต้อง เอามาเข้า Function เพื่อเอาวันเวลาไปทำ Default ในช่อง Downtime
//                DownTimeHrs(firstDate, firstTime, 'S', DTfirstDate, DTfirstTime, DTendDate, DTendTime, DToutput);
//                DownTimeHrs(endDate, endTime, 'E', DTfirstDate, DTfirstTime, DTendDate, DTendTime, DToutput);   
//            } // END if (EDate < FDate)
//        } else {
//            alert('Date OR Time is not correct.');
//            return false;
//        }  // END if (FDate.getMonth = true
//    } // END  if  (firstDateVal != '' && firstTimeVal != '' &&
//} // END Fucntion



function getDateFromString(myDate, myTime) {
    var date
    var FTime
    var FDate = myDate.split("/");
    var myFTime = myTime.split(":");
    // เพราะบางคนอาจใสเวลาเป็น "." บางคนก็ใส่ ":"
    if (myFTime.length != 2) {
        FTime = myTime.split(".");
    } else {
        FTime = myFTime;
    }
     
    if (FDate.length > 0 && FTime.length > 0) {
        var startYear = parseInt(FDate[2], 10);
        var startMonth = parseInt(FDate[1], 10) - 1; // as per Residuum's comment
        var startDay = parseInt(FDate[0], 10);
        var startHr = parseInt(FTime[0], 10);
        var startMin = parseInt(FTime[1], 10);
        date = new Date(startYear, startMonth, startDay, startHr, startMin);
    }
    return date
}

function ReformatDate(myDate) {
    var Fdate = new Date(myDate);
     //DTStart.getDate() + '/' + ( DTStart.getMonth() + 1 ) + '/' + DTStart.getFullYear();
    var Fdd = '';
    var Fmm = '';
    var Fyyyy = '';
    if (parseInt(Fdate.getDate(), 10) < 10) { Fdd = '0' + Fdate.getDate(); } else { Fdd =  Fdate.getDate(); }
    if (parseInt((Fdate.getMonth() + 1), 10) < 10) { Fmm = '0' + (Fdate.getMonth() + 1); } else { Fmm = (Fdate.getMonth() + 1); }
    if (parseInt(Fdate.getFullYear(), 10) < 10) { Fyyyy = '0' + Fdate.getFullYear(); } else { Fyyyy = Fdate.getFullYear(); }
    return Fdd + '/' + Fmm + '/' + Fyyyy;
    
}
function ReformatTime(myTime,splitOutput) {
    var myFTime = myTime.split(':');
    // ถ้า Split ด้วย :ไม่ได้    ให้ Slipt ด้วย . (ทำเผื่อไว้)
    if (myFTime.length == 1) {
        myFTime = myTime.split('.');
    }
    var FHr = '';
    var FMin = '';
    if (parseInt(myFTime[0], 10) < 10) { FHr = '0' + myFTime[0]; } else { FHr =   myFTime[0]; }
    if (parseInt(myFTime[1], 10) < 10) { FMin = '0' + myFTime[1]; } else { FMin = myFTime[1]; }
    return FHr + splitOutput + FMin;
}