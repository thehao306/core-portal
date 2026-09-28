var _DangKyThamQuanActionURLs = {
    DangKyThamQuan_GetData: "/BackEnd/DSVH_DangKyThamQuan/Get"
};
var _tableDangKyThamQuan;
$(document).ready(function () {
    initTableDangKyThamQuan();
});

//function initTableDangKyThamQuan() {
//    _tableDangKyThamQuan = $("#DSDangKyThamQuan").DataTable({
//        "Responsive": true,
//        "language": {
//            "processing":
//                "<div class='overlay'><i class='fas fa-cog fa-spin'></i></div>"
//        },
//        "lengthChange": true,
//        "processing": true,
//        "serverSide": true,
//        "ajax":
//        {
//            "url": _DangKyThamQuanActionURLs.DangKyThamQuan_GetData,
//            "type": "POST",
//            "dataType": "JSON",
//            "data": {
//                "TuKhoa": function () {
//                    return $("#SearchDangKyThamQuan #TuKhoa").val();
//                },
//                "Status": function () { return $("#SearchDangKyThamQuan #Status").val(); }

//            }
//        },
//        "columns": [
//            {
//                "data": "",
//                "defaultContent": "1",
//                "render": function (data, type, row, meta) {
//                    return meta.settings._iDisplayStart + meta.row + 1;
//                }
//            },
//            {
//                "data": "TenTruong",
//                "defaultContent": ""
//            },
//            {
//                "data": "TenNguoiLienHe",
//                "defaultContent": ""
//            },
//            {
//                "data": "SdtNguoiLienHe",
//                "defaultContent": ""
//            },
//            {
//                "data": "SoLuong",
//                "defaultContent": ""
//            },
//            {
//                "data": "NgayDangKy",
//                "defaultContent": "",
//                "render": function (data, type, row, meta) {
//                    return moment(data).format("DD/MM/YYYY");
//                }
//            },
//            {
//                "data": "ThoiGian",
//                "defaultContent": ""
//            },
//            {
//                "data": "DiaDiemThamQuanTexts",
//                "defaultContent": ""
//            },
//            {
//                data: "UrlCongVan",
//                defaultContent: "",
//                render: function (data, type, row) {

//                    if (!data) return "";
//                    return `<a href="${data}" class="btn btn-sm btn-primary" download title="Tải xuống">Tải xuống <i class="fa fa-download"></i></a>`;
//                }
//            },
//            {
//                "data": "DaDuyet",
//                "defaultContent": "",
//                "render": function (data, type, row, meta) {
//                    return data ? `<span class="badge bgc-success text-white mr-1">Đã duyệt</span>` : `<span class="badge bgc-secondary text-white mr-1">Chưa duyệt</span>`;
//                }
//            },
//            {
//                "data": "DangKyThamQuan_ID",
//                "style": "width:100px;",
//                "orderable": false,
//                "render": function (data, type, row, meta) {
//                    var html = '<span class="">';

//                    if (type === "display") {
//                        if (!row.DaDuyet) {
//                            html += _renderButton(true,
//                                "ApproveDangKyThamQuan",
//                                "p-1",
//                                "/BackEnd/DSVH_DangKyThamQuan/Approve/" + data,
//                                '<i class="far fa-check-circle text-success text-120"></i>',
//                                "Duyệt");
//                        }

//                        html += _renderButton(true,
//                            "EditDangKyThamQuan",
//                            "p-1",
//                            "/BackEnd/DSVH_DangKyThamQuan/Edit/" + data,
//                            '<i class="far fa-edit text-primary text-120"></i>',
//                            "Cập nhật");

//                        html += _renderButton(true,
//                            "DeleteDangKyThamQuan",
//                            "p-1",
//                            "/BackEnd/DSVH_DangKyThamQuan/Delete/" + data,
//                            '<i class="far fa-trash-alt text-danger text-120"></i>',
//                            "Xoá");
//                    }
//                    html += "</span>";

//                    return html;
//                }
//            }
//        ]
//    });
//}
function initTableDangKyThamQuan() {
    _tableDangKyThamQuan = $("#DSDangKyThamQuan").DataTable({
        "Responsive": true,
        "language": {
            "processing":
                "<div class='overlay'><i class='fas fa-cog fa-spin'></i></div>"
        },
        "lengthChange": true,
        "processing": true,
        "serverSide": true,
        "ajax": {
            "url": _DangKyThamQuanActionURLs.DangKyThamQuan_GetData,
            "type": "POST",
            "dataType": "JSON",
            "data": {
                "TuKhoa": function () {
                    return $("#SearchDangKyThamQuan #TuKhoa").val();
                },
                "Status": function () {
                    return $("#SearchDangKyThamQuan #Status").val();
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
                "data": null,
                "defaultContent": "",
                "render": function (data, type, row, meta) {
                    // Gộp: Tên trường, Người liên hệ, SĐT
                    return `
                        <div class="text-dark-m1 text-600">${row.TenTruong || ''}</div>
                        <div class="text-secondary-m1 text-90 mt-1">
                            <i class="fa fa-user mr-1"></i>${row.TenNguoiLienHe || ''}
                        </div>
                        <div class="text-secondary-m1 text-90">
                            <i class="fa fa-phone mr-1"></i>${row.SdtNguoiLienHe || ''}
                        </div>
                    `;
                }
            },
            {
                "data": null,
                "defaultContent": "",
                "render": function (data, type, row, meta) {
                    // Gộp: Ngày đăng ký, Thời gian, Số lượng
                    return `
                        <div class="text-dark-m1">
                            <i class="far fa-calendar mr-1"></i>${moment(row.NgayDangKy).format("DD/MM/YYYY")}
                        </div>
                        <div class="text-secondary-m1 text-90 mt-1">
                            <i class="far fa-clock mr-1"></i>${row.ThoiGian || ''}
                        </div>
                        <div class="text-secondary-m1 text-90">
                            <i class="fa fa-users mr-1"></i>SL: ${row.SoLuong || 0}
                        </div>
                        <div class="text-secondary-m1 text-90">
                            <i class="fas fa-headset"></i> Đăng ký thuyết minh: ${row.DangKyThuyetMinh ? 'Có' : 'Không'}
                        </div>
                    `;
                }
            },
            {
                "data": "DiaDiemThamQuanTexts",
                "defaultContent": ""
            },
            {
                data: "UrlCongVan",
                defaultContent: "",
                render: function (data, type, row) {
                    if (!data) return "";
                    return `<a href="${data}" class="btn btn-sm btn-primary" download title="Tải xuống">
                        Tải xuống <i class="fa fa-download"></i>
                    </a>`;
                }
            },
            {
                "data": "DaDuyet",
                "defaultContent": "",
                "render": function (data, type, row, meta) {
                    return data ?
                        `<span class="badge bgc-success text-white">Đã duyệt</span>` :
                        `<span class="badge bgc-secondary text-white">Chưa duyệt</span>`;
                }
            },
            {
                "data": "DangKyThamQuan_ID",
                "orderable": false,
                "render": function (data, type, row, meta) {
                    var html = '<span class="d-flex">';

                    if (type === "display") {
                        if (!row.DaDuyet) {
                            html += _renderButton(true,
                                "ApproveDangKyThamQuan",
                                "p-1",
                                "/BackEnd/DSVH_DangKyThamQuan/Approve/" + data,
                                '<i class="far fa-check-circle text-success text-120"></i>',
                                "Duyệt");
                        }

                        html += _renderButton(true,
                            "EditDangKyThamQuan",
                            "p-1",
                            "/BackEnd/DSVH_DangKyThamQuan/Edit/" + data,
                            '<i class="far fa-edit text-primary text-120"></i>',
                            "Cập nhật");

                        html += _renderButton(true,
                            "DeleteDangKyThamQuan",
                            "p-1",
                            "/BackEnd/DSVH_DangKyThamQuan/Delete/" + data,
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

function DangKyThamQuan_OnProcessSuccess(response, formId) {
    if (response.status != undefined) {
        if ($("#ModalContent #modal_" + formId + " #chkNotDismissModal").is(":checked")) {
            if (response.status != undefined) {
                eval(response.message);
                _tableDangKyThamQuan.ajax.reload(null, false);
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
                        _tableDangKyThamQuan.ajax.reload(null, false);
                        response.status = undefined;
                    }
                });
        }
    } else {
        $("#ModalContent #modal_" + formId + " #bodyForm").html(response);
    }
}

function CauHinhDangKy_OnProcessSuccess(response, formId) {
    if (response.status != undefined) {
        if ($("#ModalContent #modal_" + formId + " #chkNotDismissModal").is(":checked")) {
            if (response.status != undefined) {
                eval(response.message);
                _tableCauHinhDangKy.ajax.reload(null, false);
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
                        _tableCauHinhDangKy.ajax.reload(null, false);
                        response.status = undefined;
                    }
                });
        }
    } else {
        $("#ModalContent #modal_" + formId + " #bodyForm").html(response);
    }
}