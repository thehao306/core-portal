function SysLog_OnProcessSuccess(response, formId) {
    if (response.status != undefined) {
        $("#ModalContent #modal_" + formId).modal("hide");
        $("#ModalContent #modal_" + formId).on("hidden.bs.modal",
            function() {
                if (response.status != undefined) {
                    eval(response.message);
                    if (response.fileName != undefined) {
                        $("tr#" + response.fileName).remove();
                    } else {
                        window.location.reload();
                    }
                    response.status = undefined;
                }
            });
    } else {
        $("#ModalContent #modal_" + formId + " #bodyForm").html(response);
    }
}

function OnSearchFile() {
    var fromMonth = $("#SearchFile #FromMonth").val();
    var toMonth = $("#SearchFile #ToMonth").val();

    $("#CardLogs #LogErr").load("/SysLog/ErrFile?fromMonth=" +
        moment(fromMonth, "MM/YYYY").format("YYYY-MM-DD") +
        "&toMonth=" +
        moment(toMonth, "MM/YYYY").format("YYYY-MM-DD"));
    $("#CardLogs #LogInv").load("/SysLog/InvLogFile?fromMonth=" +
        moment(fromMonth, "MM/YYYY").format("YYYY-MM-DD") +
        "&toMonth=" +
        moment(toMonth, "MM/YYYY").format("YYYY-MM-DD"));
    $("#CardLogs #LogJob").load("/SysLog/JobLogFile?fromMonth=" +
        moment(fromMonth, "MM/YYYY").format("YYYY-MM-DD") +
        "&toMonth=" +
        moment(toMonth, "MM/YYYY").format("YYYY-MM-DD"));
}