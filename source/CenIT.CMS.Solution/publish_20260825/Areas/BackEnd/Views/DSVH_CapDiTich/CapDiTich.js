var _CapDiTichActionURLs = {
    CapDiTich_GetData: "/BackEnd/DSVH_CapDiTich/Get"
};
var _tableCapDiTich;
$(document).ready(function () {
    initTableCapDiTich();
});

function initTableCapDiTich() {
    _tableCapDiTich = $("#DSCapDiTich").DataTable({
        "Responsive": true,
        "language": {
            "processing":
                "<div class='overlay'><i class='fas fa-cog fa-spin'></i></div>"
        },
        "lengthChange": true,
        "processing": true,
        "serverSide": true,
        "ajax":
        {
            "url": _CapDiTichActionURLs.CapDiTich_GetData,
            "type": "POST",
            "dataType": "JSON",
            "data": {
                "TuKhoa": function () {
                    return $("#Search #TuKhoa").val();
                }
            }
        },
        "columns": [
            {
                "data": "",
                "defaultContent": "1",
                "render": function (data, type, row, meta) {
                    return meta.settings._iDisplayStart + meta.row + 1;
                }
            },
            {
                "data": "MaCapDiTich",
                "defaultContent": ""
            },
            {
                "data": "TenCapDiTich",
                "defaultContent": ""
            },
            {
                "data": "ThuTu",
                "defaultContent": ""
            },
            {
                "data": "SuDung",
                "defaultContent": "",
                "render": function (data, type, row, meta) {
                    return data ? `<span class="text-success">Đang sử dụng</span>` : `<span class="text-warning">Đang không sử dụng</span>`;
                }
            },
            {
                "data": "CapDiTich_ID",
                "style": "width:100px;",
                "orderable": false,
                "render": function (data, type, row, meta) {
                    var html = '<span class="">';

                    if (type === "display") {
                        html += _renderButton(true,
                            "EditCapDiTich",
                            "btn btn-lighter-primary mr-1",
                            "/BackEnd/DSVH_CapDiTich/Edit/" + data,
                            '<i class="far fa-edit text-primary text-120"></i>',
                            "Cập nhật");

                        html += _renderButton(true,
                            "DeleteCapDiTich",
                            "btn btn-lighter-danger mr-1",
                            "/BackEnd/DSVH_CapDiTich/Delete/" + data,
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


function CapDiTich_OnProcessSuccess(response, formId) {
    if (response.status != undefined) {
        if ($("#ModalContent #modal_" + formId + " #chkNotDismissModal").is(":checked")) {
            if (response.status != undefined) {
                eval(response.message);
                _tableCapDiTich.ajax.reload(null, false);
                response.status = undefined;
                //$("#ModalContent #modal_" + formId + " form")[0].reset();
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
                        _tableCapDiTich.ajax.reload(null, false);
                        response.status = undefined;
                    }
                });
        }
    } else {
        $("#ModalContent #modal_" + formId + " #bodyForm").html(response);
    }
}
