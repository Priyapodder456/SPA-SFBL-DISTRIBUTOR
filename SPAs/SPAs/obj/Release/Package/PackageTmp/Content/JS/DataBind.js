
function SetMasterData(data) {
    $.each(data, function (key, value) {
        $('#' + key).val(value);
    
    });
    
}



function SetSubDetailsDataForBonus(data){  
    $.each(data, function (key, value) {
        $('#' + key).val(value);
    });
    $("#SubGridBonus").data("kendoGrid").dataSource.data(data.dtSubDetailsList4);

}

