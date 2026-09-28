var _tableChuyenMuc;

$(document).ready(function () {
    InitTableChuyenMuc();
});

function InitTableChuyenMuc() {
    if (_tableChuyenMuc != null) {
        _tableChuyenMuc.destroy();
    }
    _tableChuyenMuc = $("#DSChuyenMuc").DataTable({
        "responsive": false,
        "ordering": false,
        "language": { "processing": "<div class='overlay'><i class='fas fa-cog fa-spin'></i></div>" },
        "lengthChange": false,
        "lengthMenu": [[-1], ['Tất cả'], ],
        "processing": true,
        "serverSide": true,
        "ajax": {
            "url": "/BackEnd/TB_QuanLyChuyenMuc/Get",
            "type": "POST",
            "dataType": "JSON"
        },
        "columns": [
            {
                "data": "",
                "orderable": false,
                "defaultContent": "1",
                "className": "text-center",
                "render": function (data, type, row, meta) { return meta.row + meta.settings._iDisplayStart + 1; }
            },
            {
                "data": "CatID",
                "orderable": false,
                "defaultContent": ""
            },
            {
                "data": "CatView",
                "orderable": false,
                "defaultContent": "",
                //"render": function (data, type, row, meta) {
                //    return "{0}. {1}".format(row['PreIdx'], data)
                //}
            },
            {
                "data": "OrderNumber",
                "orderable": false,
                "defaultContent": "",
            },
            {
                "data": "TotalNews",
                "orderable": false,
                "defaultContent": ""
            },
            {
                "data": "CatID",
                "orderable": false,
                "render": function (data, type, row, meta) {
                    var html = '<span class="d-none d-lg-inline">';
                    if (type === "display") {

                        html += _renderButton(true,
                            "EditChuyenMuc",
                            "p-1",
                            "/BackEnd/TB_QuanLyChuyenMuc/Edit/" + data,
                            '<i class="fa fa-edit text-success text-120"></i>',
                            "Sửa",
                            "1024px");

                        html += _renderButton(true,
                            "DeleteChuyenMuc",
                            "p-1",
                            "/BackEnd/TB_QuanLyChuyenMuc/Delete/" + data,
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

function ChuyenMuc_OnProcessSuccess(response, formId) {
    if (response.status != undefined) {
        if ($("#ModalContent #modal_" + formId + " #chkNotDismissModal").is(":checked")) {
            if (response.status != undefined) {
                eval(response.message);
                _tableChuyenMuc.ajax.reload(null, false);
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
                        _tableChuyenMuc.ajax.reload(null, false);
                        response.status = undefined;
                    }
                });
        }
    } else {
        $("#ModalContent #modal_" + formId + " #bodyForm").html(response);
    }
}