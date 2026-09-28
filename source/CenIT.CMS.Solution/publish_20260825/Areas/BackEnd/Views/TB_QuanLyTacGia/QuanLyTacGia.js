var _tableTacGia;

$(document).ready(function () {
    initTableTacGia();
});

function initTableTacGia() {
    _tableTacGia = $("#DSTacGia").DataTable({
        "responsive": false,
        "language": { "processing": "<div class='overlay'><i class='fas fa-cog fa-spin'></i></div>" },
        "lengthChange": true,
        "processing": true,
        "serverSide": true,
        "ajax": {
            "url": "/BackEnd/TB_QuanLyTacGia/Get",
            "type": "POST",
            "dataType": "JSON"
        },
        "columnDefs": [
            { "width": '1%', "targets": [-1, 0, 4, 5] },
        ],
        "columns": [
            {
                "data": "",
                "className": "text-center",
                "width": "1%",
                "render": function (data, type, row, meta) { return meta.settings._iDisplayStart + meta.row + 1; }
            },
            {
                "data": "TenTacGia",
                "defaultContent": ""
            },
            {
                "data": "ButDanh",
                "defaultContent": ""
            },
            {
                "data": "GhiChu",
                "defaultContent": ""
            },
            {
                "data": "IsCalMoney",
                "className": "text-center text-nowrap",
                "width": "1%",
                "defaultContent": "",
                "render": function (data, type, row, meta) {
                    return (data == true ? '<i class="fa fa-check text-info"></i>' : '');
                }
            },
            {
                "data": "IsLock",
                "className": "text-center text-nowrap",
                "width": "1%",
                "defaultContent": "",
                "render": function (data, type, row, meta) {
                    return (data == true ? '<i class="fa fa-check text-danger"></i>' : '');
                }
            },
            {
                "data": "TacGia_ID",
                "className": "text-center",
                "orderable": false,
                "width": "1%",
                "render": function (data, type, row, meta) {
                    var html = '<span class="d-none d-inline text-nowrap">';
                    if (type === "display") {
                        html += _renderButton(true,
                            "EditTacGia",
                            "p-1",
                            "/BackEnd/TB_QuanLyTacGia/Edit/" + data,
                            '<i class="fa fa-edit text-success text-120"></i>',
                            "Sửa",
                            "800px");

                        html += _renderButton(true,
                            "DeleteTacGia",
                            "p-1",
                            "/BackEnd/TB_QuanLyTacGia/Delete/" + data,
                            '<i class="far fa-trash-alt text-danger text-120"></i>',
                            "Xoá");
                    }
                    html += "</span>";
                    return html;
                }
            }
        ]
    });
}

function TacGia_OnProcessSuccess(response, formId) {
    if (response.status != undefined) {
        if ($("#ModalContent #modal_" + formId + " #chkNotDismissModal").is(":checked")) {
            if (response.status != undefined) {
                eval(response.message);
                _tableTacGia.ajax.reload(null, false);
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
                        _tableTacGia.ajax.reload(null, false);
                        response.status = undefined;
                    }
                });
        }
    } else {
        $("#ModalContent #modal_" + formId + " #bodyForm").html(response);
    }
}