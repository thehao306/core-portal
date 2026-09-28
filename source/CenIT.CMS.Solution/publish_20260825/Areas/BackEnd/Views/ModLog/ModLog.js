var _tableLog;

$(document).ready(function () {
    search();
    ChooseAction();
});

function ChooseAction() {
    var Action = $("#SearchData #Action").val();
    if (Action == null) {
        Action = "";
    }
}

function search() {
    if (_tableLog != null) {
        _tableLog.destroy();
    }
    _tableLog = $("#TableLog").DataTable({
        "responsive": true,
        "language": { "processing": "<div class='overlay'><i class='fas fa-cog fa-spin'></i></div>" },
        "lengthChange": true,
        "processing": true,
        "serverSide": true,
        "ajax": {
            "url": "/BackEnd/ModLog/Get",
            "type": "POST",
            "dataType": "JSON",
            "data": {
                "Action": function () { return $("#SearchData #Action").val(); },
                "NgayBatDau": function () { return $("#SearchData #NgayBatDau").val(); },
                "NgayKetThuc": function () { return $("#SearchData #NgayKetThuc").val(); }
            }
        },
        "columns": [
            {
                "data": "",
                "defaultContent": "1",
                "width": "1%",
                "render": function (data, type, row, meta) { return meta.settings._iDisplayStart + meta.row + 1; }
            },
            {
                "data": "Action",
                "className": "text-center",
                "defaultContent": "",
                "width": "7%",
                "render": function (data, type, row, meta) {
                    if (data == 'Created') {
                        return '<div style="height: 20px; width: 20px; background-color: #33FF33; margin: 0 auto"></div>';
                    }
                    else if (data == 'Updated') {
                        return '<div style="height: 20px; width: 20px; background-color: #339900; margin: 0 auto"></div>';
                    }
                    else if (data == 'Deleted') {
                        return '<div style="height: 20px; width: 20px; background-color: #DD0000; margin: 0 auto"></div>';
                    }
                    else if (data == 'Exported') {
                        return '<div style="height: 20px; width: 20px; background-color: #33CCFF; margin: 0 auto"></div>';
                    }
                    else if (data == 'Success') {
                        return '<div style="height: 20px; width: 20px; background-color: #FF66FF; margin: 0 auto"></div>';
                    }
                    else if (data == 'Failure') {
                        return '<div style="height: 20px; width: 20px; background-color: #696969; margin: 0 auto"></div>';
                    }
                    else {
                        return '<div style="height: 20px; width: 20px; background-color: #FFFFFF; margin: 0 auto"></div>';
                    }
                }
            },
            {
                "data": "LogDate",
                "defaultContent": "",
                "orderable": false,
                "className": "text-nowrap",
                "width": "1%",
                "render": function (data, type, row, meta) {
                    return moment(data).format("DD/MM/YYYY hh:mm:ss");
                }
            },
            {
                "data": "LogUser",
                "defaultContent": "",
                "width": "1%",
            },
            {
                "data": "Action",
                "defaultContent": "",
                "width": "1%",
            },
            {
                "data": "Message",
                "defaultContent": ""
            }
        ]
    });
}

function ModLog_OnProcessSuccess(response, formId) {
    if (response.status != undefined) {
        if ($("#ModalContent #modal_" + formId + " #chkNotDismissModal").is(":checked")) {
            if (response.status != undefined) {
                eval(response.message);
                _tableLog.ajax.reload(null, false);
                response.status = undefined;
                var urlAction = $("#ModalContent #modal_" + formId + " form").attr("action");
                $("#ModalContent #modal_" + formId + " #modal-content").load(urlAction, function (data, textStatus, xhr) {
                    _initElement();
                });
            }
        } else {
            $("#ModalContent #modal_" + formId).modal("hide");
            $("#ModalContent #modal_" + formId).on("hidden.bs.modal",
                function () {
                    if (response.status != undefined) {
                        eval(response.message);
                        _tableLog.ajax.reload(null, false);
                        response.status = undefined;
                    }
                });
        }
    } else {
        $("#ModalContent #modal_" + formId + " #bodyForm").html(response);
    }
}