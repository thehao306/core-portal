var _LoaiTaiChinhActionURLs = {
    LoaiTaiChinh_GetData: "/BackEnd/DSVH_LoaiTaiChinh/Get"
};
var _tableLoaiTaiChinh;
$(document).ready(function () {
    initTableLoaiTaiChinh();
});

function escapeHtmlLoaiTaiChinh(str) {
    if (str === null || str === undefined) return "";
    return String(str)
        .replace(/&/g, "&amp;")
        .replace(/</g, "&lt;")
        .replace(/>/g, "&gt;")
        .replace(/"/g, "&quot;")
        .replace(/'/g, "&#39;");
}

function initTableLoaiTaiChinh() {
    _tableLoaiTaiChinh = $("#DSLoaiTaiChinh").DataTable({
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
            "url": _LoaiTaiChinhActionURLs.LoaiTaiChinh_GetData,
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
                "data": "MaLoaiTaiChinh",
                "defaultContent": "",
                "render": function (data) {
                    return escapeHtmlLoaiTaiChinh(data);
                }
            },
            {
                "data": "TenLoaiTaiChinh",
                "defaultContent": "",
                "render": function (data) {
                    return escapeHtmlLoaiTaiChinh(data);
                }
            },
            {
                "data": "ThuTu",
                "defaultContent": ""
            },
            {
                "data": "HienThi",
                "defaultContent": "",
                "render": function (data, type, row, meta) {
                    return data ? `<span class="text-success">Hiển thị</span>` : `<span class="text-secondary">Không hiển thị</span>`;
                }
            },
            {
                "data": "LoaiTaiChinh_ID",
                "style": "width:100px;",
                "orderable": false,
                "render": function (data, type, row, meta) {
                    var html = '<span class="">';

                    if (type === "display") {
                        html += _renderButton(true,
                            "EditLoaiTaiChinh",
                            "btn btn-lighter-primary mr-1",
                            "/BackEnd/DSVH_LoaiTaiChinh/Edit/" + data,
                            '<i class="far fa-edit text-primary text-120"></i>',
                            "Cập nhật");

                        html += _renderButton(true,
                            "DeleteLoaiTaiChinh",
                            "btn btn-lighter-danger mr-1",
                            "/BackEnd/DSVH_LoaiTaiChinh/Delete/" + data,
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


function LoaiTaiChinh_OnProcessSuccess(response, formId) {
    if (response.status != undefined) {
        if ($("#ModalContent #modal_" + formId + " #chkNotDismissModal").is(":checked")) {
            if (response.status != undefined) {
                eval(response.message);
                _tableLoaiTaiChinh.ajax.reload(null, false);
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
                        _tableLoaiTaiChinh.ajax.reload(null, false);
                        response.status = undefined;
                    }
                });
        }
    } else {
        $("#ModalContent #modal_" + formId + " #bodyForm").html(response);
    }
}
