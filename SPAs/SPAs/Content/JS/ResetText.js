

// Reset Data
function ResetData() {
    $(":text").val("");
    //$(":textarea").val("");
    //$(".hiddenField").val(""); 
    //$(".SetFocus").focus();
    //$(":select").val("");
    $(".RequiredField").val("");
}

function RemoveTxtChk() {
    $('.chk').remove();
    $('.txt').remove();

}
//For removing operational & required message after triggering other event
function ClearBorderRequiredMsg() {   
    $(".RequiredField").css("border", "1px Solid black"); //Clear Red Color     
     $("#MessageText").html(""); //Clear operation Message  
}

