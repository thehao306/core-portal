var _TinTaiChinhActionURLs = {
    TinTaiChinh_GetData: "/BackEnd/DSVH_TinTaiChinh/Get"
};
var _tableTinTaiChinh;
$(document).ready(function () {
    initTableTinTaiChinh();
});

function initTableTinTaiChinh() {
    _tableTinTaiChinh = $("#DSTinTaiChinh").DataTable({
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
            "url": _TinTaiChinhActionURLs.TinTaiChinh_GetData,
            "type": "POST",
            "dataType": "JSON",
            "data": {
                "TuKhoa": function () {
                    return $("#Search #TuKhoa").val();
                },
                "LanguageKey": function () { return $("#Search #LanguageKey").val(); }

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
                "data": "TieuDe",
                "defaultContent": ""
            },
            {
                "data": "TrichDan",
                "defaultContent": ""
            },
            {
                "data": "TuKhoa",
                "defaultContent": ""
            },
            {
                "data": "TenLoaiTaiChinh",
                "defaultContent": ""
            },
            //{
            //    "data": "FileOrLink",
            //    "defaultContent": "",
            //    "render": function (data, type, row, meta) {
            //        return data == 1 ? `<span>File</span>` : `<span>Link</span>`;
            //    }
            //},
            {
                data: "UrlFileOrLink",
                defaultContent: "",
                render: function (data, type, row) {

                    if (!data) return "";

                    // Lấy tên file từ full path
                    var fileName = data.split('/').pop();

                    if (row.FileOrLink === 1) {
                        return `<a href="${data}" download>${fileName}</a>`;
                    }

                    if (row.FileOrLink === 2) {
                        return `<a href="${data}" target="_blank">${fileName}</a>`;
                    }

                    return "";
                }
            },
            {
                "data": "HideFileOrLink",
                "defaultContent": "",
                "render": function (data, type, row, meta) {
                    return data ? `<span class="text-secondary">Ẩn</span>` : `<span class="text-success">Hiển thị</span>`;
                }
            },
            {
                "data": "TinTaiChinh_ID",
                "style": "width:100px;",
                "orderable": false,
                "render": function (data, type, row, meta) {
                    var html = '<span class="">';

                    if (type === "display") {
                        html += _renderButton(true,
                            "EditTinTaiChinh",
                            "btn btn-lighter-primary mr-1",
                            "/BackEnd/DSVH_TinTaiChinh/Edit/" + data,
                            '<i class="far fa-edit text-primary text-120"></i>',
                            "Cập nhật", 1024);

                        html += _renderButton(true,
                            "DeleteTinTaiChinh",
                            "btn btn-lighter-danger mr-1",
                            "/BackEnd/DSVH_TinTaiChinh/Delete/" + data,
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


function TinTaiChinh_OnProcessSuccess(response, formId) {
    if (response.status != undefined) {
        if ($("#ModalContent #modal_" + formId + " #chkNotDismissModal").is(":checked")) {
            if (response.status != undefined) {
                eval(response.message);
                _tableTinTaiChinh.ajax.reload(null, false);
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
                        _tableTinTaiChinh.ajax.reload(null, false);
                        response.status = undefined;
                    }
                });
        }
    } else {
        $("#ModalContent #modal_" + formId + " #bodyForm").html(response);
    }
}
