var _tableLanhDao;

$(document).ready(function () {
    initTableLanhDao();
});

function initTableLanhDao() {
    _tableLanhDao = $("#DSLanhDao").DataTable({
        "responsive": false,
        "language": {
            "processing":
                "<div class='overlay'><i class='fas fa-cog fa-spin'></i></div>"
        },
        "lengthChange": true,
        "processing": true,
        "serverSide": true,
        "ajax":
        {
            "url": "/BackEnd/LCT_QuanLyLanhDao/Get",
            "type": "POST",
            "dataType": "JSON"
        },
        "columns": [
            {
                "data": "",
                "className": "text-center",
                "width": "1%",
                "render": function (data, type, row, meta) { return meta.settings._iDisplayStart + meta.row + 1; }
            },
            {
                "data": "Ten",
                "defaultContent": ""
            },
            {
                "data": "HienThi",
                "className": "text-center text-nowrap",
                "width": "1%",
                "defaultContent": "",
                "render": function (data, type, row, meta) {
                    var html = (data == true ? '<i class="fa fa-check text-success"></i>' : '');
                    return html;
                }
            },
            {
                "data": "LanhDaoId",
                "className": "text-nowrap",
                "width": "1%",
                "orderable": false,
                "render": function (data, type, row, meta) {
                    var html = '<span class="d-none d-lg-inline">';
                    if (type === "display") {
                        html += _renderButton(true,
                            "EditLanhDao", "p-1", "/BackEnd/LCT_QuanLyLanhDao/Edit/" + data,
                            '<i class="fa fa-edit text-success text-120"></i>', "Sửa", "800px");

                        html += _renderButton(true,
                            "DeleteLanhDao", "p-1", "/BackEnd/LCT_QuanLyLanhDao/Delete/" + data,
                            '<i class="far fa-trash-alt text-danger text-120"></i>', "Xoá");
                    }
                    html += "</span>";
                    return html;
                }
            }
        ]
    });
}

function LanhDao_OnProcessSuccess(response, formId) {
    if (response.status != undefined) {
        if ($("#ModalContent #modal_" + formId + " #chkNotDismissModal").is(":checked")) {
            if (response.status != undefined) {
                eval(response.message);
                _tableLanhDao.ajax.reload(null, false);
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
                        _tableLanhDao.ajax.reload(null, false);
                        response.status = undefined;
                    }
                });
        }
    } else {
        $("#ModalContent #modal_" + formId + " #bodyForm").html(response);
    }
}