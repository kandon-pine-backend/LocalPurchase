function validatePayment(ctrlCash, ctrlCredit, ctrltxtCredit, ctrlIns) {
    if (document.getElementById(ctrlCash).checked == true) {
        document.getElementById(ctrltxtCredit).value = 0;
        document.getElementById(ctrltxtCredit).disabled = true;
    }
    else if (document.getElementById(ctrlIns).checked == true) {
        document.getElementById(ctrltxtCredit).value = 0;
        document.getElementById(ctrltxtCredit).disabled = true;
    }
    else if (document.getElementById(ctrlCredit).checked == true) {
        document.getElementById(ctrltxtCredit).disabled = false;
    }
}

function popup_supplier(ctrlId, ctrlName, contact, tel) {
    document.getElementById('FramePopup').src = "PopupSupplier.aspx?supplierId=" + ctrlId + "&supplierName=" + ctrlName
                                                + "&contact=" + contact + "&tel=" + tel;
    popup_show('popup', 'popup_drag', 'popup_exit', 'screen-center', 10, -10);
}

function popup_request(month, year, KPIDay, KPIStatus) {
    document.getElementById('FramePopup').src = "../PopupRequest.aspx?Month=" + month + "&Year=" + year + "&KPIDay=" + KPIDay + "&KPIStatus=" + KPIStatus;
    popup_show('popup', 'popup_drag', 'popup_exit', 'screen-center', 10, -10);
}

function popup_Evaluation() {
    popup_show('popup', 'popup_drag', 'popup_exit', 'screen-center', 10, -10);
}

function popup_product(ctrProductID, ctrlProduct, ctrlSProduct, ctrlUnit) {
    //var supplierId = document.getElementById(ctrlsupplierId).value;
    document.getElementById('FramePopup_Product').src = "PopupProducts.aspx?productId=" + ctrProductID + "&product=" + ctrlProduct
                                                       + "&sproduct=" + ctrlSProduct + "&unit=" + ctrlUnit;
    popup_show('popup_product', 'popup_product_drag', 'popup_product_exit', 'screen-center', 10, -10);
}

function isNumberKey(evt) {
    var charCode = (evt.which) ? evt.which : event.keyCode
    //alert(charCode)
    //if ()
    if (charCode > 31 && (charCode != 45 && charCode != 46 && charCode < 48 || charCode > 57))
        return false;
    return true;
}

function chkdel(textconfirm) {
    if (confirm(textconfirm) == true) {
        return true; // ถ้าตกลง OK โปรแกรมก็จะทำงานต่อไป 
    } else {
        return false; // ถ้าตอบ Cancel ก็คือไม่ต้องทำอะไร 
    }
}

function closepopup() {
    document.getElementById('FramePopup').src = "";
    document.getElementById('popup').style.display = "none";
    return false;
}

function closepopup_product() {
    document.getElementById('FramePopup_Product').src = "";
    document.getElementById('popup_product').style.display = "none";
    return false;
}

function calulateAmount(ctrlquantity, ctrlunitprice, ctrlamount, count, ctrltotal, ctrlvat, ctrlVatrate, ctrlGrandTotal, hidamount, ctrlDiscount,ctrlDiscountAll) {
    var quantity = document.getElementById(ctrlquantity).value;
    var unitprice = document.getElementById(ctrlunitprice).value;
    var discount = document.getElementById(ctrlDiscount).value;
    var discountAll = document.getElementById(ctrlDiscountAll).value;
    var amount = parseFloat(quantity) * (parseFloat(unitprice) - parseFloat(discount));
    document.getElementById(ctrlamount).value = amount;
    document.getElementById(hidamount).value = amount;
    var length = "";
    var sumary = 0.0;
    for (i = 0; i < count; i++) {
        var control = 1;
        control += parseFloat(i);
        if (control < 10)
            length = "0" + control;
        else length = control;

        sumary += parseFloat(document.getElementById("repeaterProduct_ctl" + length + "_txtAmount").value);
    }
    document.getElementById(ctrltotal).value = sumary;
    var vatrate = document.getElementById(ctrlVatrate).value;
    var vat = (sumary - discountAll) * (parseFloat(vatrate) / 100)
    var newnumber = new Number(vat + '').toFixed(parseInt(2));
    document.getElementById(ctrlvat).value = newnumber
    var grandtotal = parseFloat(newnumber) + (sumary - discountAll);
    document.getElementById(ctrlGrandTotal).value = grandtotal;
}

function isNumberKey(evt) {
    var charCode = (evt.which) ? evt.which : event.keyCode
    if (charCode > 31 && (charCode != 45 && charCode != 46 && charCode < 48 || charCode > 57))
        return false;
    return true;
}

function ValidationUpdateStock(ctrlDateArrive, textconfirm) {
    if (document.getElementById(ctrlDateArrive).innerText == "") {
        alert("(ต้องไส่ DateArrive ถึงจะ UpdateStock )");
        return false;
    } else {
        chkdel(textconfirm);
    }
}

function Discount(ctrlTotal, ctrlDiscount, ctrlVatRate, ctrlVat, ctrlGrandTotal) {
    var total = document.getElementById(ctrlTotal).value;
    var discount = document.getElementById(ctrlDiscount).value;
    var vatrate = document.getElementById(ctrlVatRate).value;
    var vat = 0.0;
    var grandtotal = 0.0;
    vat = (parseFloat(total) - parseFloat(discount)) * (vatrate / 100);
    grandtotal = parseFloat(total) - parseFloat(discount) + vat;
    document.getElementById(ctrlVat).value = vat.toFixed(2);
    document.getElementById(ctrlGrandTotal).value = grandtotal;
}