
var _QLThongBaoActionURLs = {
    QLThongBao_GetData: "/BackEnd/QLTBThongBao/Get"
};
var _tableQLThongBao;

$(document).ready(function () {
    initTableQLThongBao();
});

function initTableQLThongBao() {
    _tableQLThongBao = $("#TBThongBaos").DataTable({
        "Responsive": true,
        "language": {
            "processing":
                "<div class='overlay'><i class='fas fa-cog fa-spin'></i></div>"
        },
        "lengthChange": true,
        "processing": true,
        "serverSide": true,
        "columnDefs": [
            { targets: [3, 4], visible: false },
            { "className": 'text-nowrap', "targets": [6] }
        ],
        "ajax":
        {
            "url": _QLThongBaoActionURLs.QLThongBao_GetData,
            "type": "POST",
            "dataType": "JSON"
        },
        "columns": [
            {
                "data": "",
                "className": "text-center",
                "defaultContent": "1",
                "render": function (data, type, row, meta) {
                    return meta.row + 1;
                }
            },
            {
                "data": "TieuDe",
                "defaultContent": ""
            },
            {
                "data": "TrichDan",
                "defaultContent": ""
            },
            {
                "data": "NgayTao",
                "defaultContent": "",
                "className": "text-center",
                "render": function (data, type, row, meta) {
                    if (data != null) {
                        return moment(row.NgayTao).format("DD/MM/YYYY HH:mm:ss");
                    } else {
                        return "";
                    }
                }
            },
            {
                "data": "NgayCapNhat",
                "defaultContent": "",
                "className": "text-center",
                "render": function (data, type, row, meta) {
                    if (data != null) {
                        return moment(row.NgayCapNhat).format("DD/MM/YYYY HH:mm:ss");
                    } else {
                        return "";
                    }
                }
            },
            {
                "data": "KichHoat",
                "defaultContent": "",
                "className": "text-center",
                "render": function (data, type, row, meta) {
                    if (data) {
                        return '<i class="fa fa-check-circle" style="color:green"></i>'
                    }
                }
            },
            {
                "data": "ThongBaoId",
                "style": "width:100px;",
                "className": "text-center",
                "orderable": false,
                "render": function (data, type, row, meta) {
                    var html = '<span class="d-none d-lg-inline">';
                    if (type === "display") {
                        html += _renderButton(true,
                            "EditQLThongBao",
                            "p-1",
                            "/BackEnd/QLTBThongBao/Edit/" + data,
                            '<i class="far fa-edit text-primary text-120"></i>',
                            "Cập nhật",
                            1024);

                        html += _renderButton(true,
                            "ManageFileUpload",
                            "p-1",
                            "/BackEnd/QLTBThongBao/ManageFileUpload/" + data,
                            '<i class="far fa-file text-success text-120"></i>',
                            "Quản lý tập tin đính kèm",
                            1024);

                        html += _renderButton(true,
                            "DeleteQLThongBao",
                            "p-1",
                            "/BackEnd/QLTBThongBao/Delete/" + data,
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

function QLThongBao_OnProcessSuccess(response, formId) {
    if (response.status != undefined) {
        if ($("#ModalContent #modal_" + formId + " #chkNotDismissModal").is(":checked")) {
            if (response.status != undefined) {
                eval(response.message);
                _tableQLThongBao.ajax.reload(null, false);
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
                        _tableQLThongBao.ajax.reload(null, false);
                        response.status = undefined;
                    }
                });
        }
    } else {
        $("#ModalContent #modal_" + formId + " #bodyForm").html(response);
    }
}