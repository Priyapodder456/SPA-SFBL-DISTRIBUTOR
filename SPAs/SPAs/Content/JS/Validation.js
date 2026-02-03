

function InputValidation(InputID) {
    var Cnt = 0;
    if (jQuery.trim($('#' + InputID).val()).length == 0) {
        $('#' + InputID).css("border", "1px solid red");
        Cnt = 1;
    }
    return Cnt;
};
function InputValidationMaxLth(InputID, length) {
    var Cnt = 0;
    if ((jQuery.trim($('#' + InputID).val()).length == 0) || (jQuery.trim($('#' + InputID).val()).length > length)) {
        $('#' + InputID).css("border", "1px solid red");
        Cnt = 1;
    }
    return Cnt;
}

function ClearBorderRequiredMsg() {
    $(".RequiredField").css("border", "1px Solid black"); //Clear Red Color     
    $("#MessageText").html(""); //Clear operation Message  
}
function EmailValidation(val) {
    //var emailFormat = /^[A-Z0-9._%+-]+@@[A-Z0-9.-]+\.[A-Z]{2,4}$/i;
    var pattern = new RegExp(/^[+a-zA-Z0-9._-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,4}$/i);
    if (val == null) {
        return true; //if input is empty.
    }
    else if (pattern.test(val) == false) {
        return false;
    }
    return true;
}



