var _tableNews;
var _UserId = $("#UserId").val();
var _checkQuyenChinhSua = $('#checkQuyenChinhSua').val();

$(document).ready(function () {
    search();
    ChooseCategory();
});

// chon Chuyen muc thay doi duong dan
function ChooseCategory() {
    var catID = $("#SearchData #CatID").val();
    if (catID == "") {
        catID = "All";
    }
    document.getElementById("btnAdd").href = "/BackEnd/DetailNews/" + catID + "/0";
}

function search() {
    if (_tableNews != null) {
        _tableNews.destroy();
    }
    _tableNews = $("#DSNews").DataTable({
        "order": [[0, "desc"]],
        "responsive": false,
        "language": { "processing": "<div class='overlay'><i class='fas fa-cog fa-spin'></i></div>" },
        "lengthChange": true,
        "processing": true,
        "serverSide": true,
        "ajax":
        {
            "url": "/BackEnd/ManagerNews/Get",
            "type": "POST",
            "dataType": "JSON",
            "data": {
                "CatID": function () { return $("#SearchData #CatID").val(); },
                "TrangThai": function () { return $("#SearchData #TrangThai").val(); },
                "TuKhoa": function () { return $("#SearchData #TuKhoa").val(); },
                "TieuDe": function () { return $("#SearchData #TieuDe").val(); },
                "FromNgayTao": function () { return $("#SearchData #FromNgayTao").val(); },
                "ToNgayTao": function () { return $("#SearchData #ToNgayTao").val(); },
                "FromNgayDang": function () { return $("#SearchData #FromNgayDang").val(); },
                "ToNgayDang": function () { return $("#SearchData #ToNgayDang").val(); },
                "LanguageKey": function () { return $("#SearchData #LanguageKey").val(); },
                "NewsType": function () { return $("#SearchData #NewsType").val(); }
            }
        },
        "columnDefs": [
            { "visible": false, "targets": [6, 7, 8] },
            { "width": '1%', "targets": [-1, 0, 4, 5, 6, 7, 8] },
            { "width": '18%', "targets": [1] },
            { "width": '36%', "targets": [2] },
            { "width": '16%', "targets": [3] },
        ],
        "columns": [
            {
                "data": "",
                "defaultContent": "1",
                "className": "text-center",
                "orderable": false,
                "render": function (data, type, row, meta) {
                    return meta.row + meta.settings._iDisplayStart + 1;
                }
            },
            {
                "data": "CatName",
                "defaultContent": "",
                "render": function (data, type, row, meta) {
                    var html = '';
                    if (row.CatName) {
                        var cats = row.CatName.split(',');
                        for (var i = 0; i < cats.length; i++) {
                            var c = $.trim(cats[i]);
                            if (c) html += '<span class="badge badge-info mr-1 mb-1"><i class="fa fa-folder-open mr-1"></i>' + c + '</span>';
                        }
                    }
                    if (row.TheLoai_Name) {
                        var tls = row.TheLoai_Name.split(',');
                        for (var j = 0; j < tls.length; j++) {
                            var t = $.trim(tls[j]);
                            if (t) html += '<span class="badge badge-secondary mr-1 mb-1"><i class="fa fa-tag mr-1"></i>' + t + '</span>';
                        }
                    }
                    return html || (data || '');
                }
            },
            {
                "data": "Headline",
                "defaultContent": ""
            },
            {
                "data": "PortalNames",
                "defaultContent": "",
                "orderable": false,
                "render": function (data, type, row, meta) {
                    var pNames = (row && row.PortalNames) ? row.PortalNames : (data || '');
                    if (!pNames) {
                        return '<span class="badge badge-light-primary border-1 brc-primary-m2"><i class="fa fa-globe mr-1"></i>Portal #0</span>';
                    }
                    var arr = pNames.split(',');
                    var badges = '';
                    for (var k = 0; k < arr.length; k++) {
                        var p = $.trim(arr[k]);
                        if (p) {
                            badges += '<span class="badge badge-success mr-1 mb-1"><i class="fa fa-globe mr-1"></i>' + p + '</span>';
                        }
                    }
                    return badges;
                }
            },
            {
                "data": "StatusType",
                "className": "text-nowrap",
                "defaultContent": "",
                //"orderable": false,
                "render": function (data, type, row, meta) {
                    switch (data) {
                        case 0:
                            return "Chờ duyệt";
                            break;
                        case 1:
                            return "Đã duyệt";
                            break;
                        case 2:
                            return "Không duyệt";
                            break;
                    }
                }
            },
            {
                "data": "CreatedDate",
                "defaultContent": "",
                "className": "text-center",
                //"orderable": false,
                "render": function (data, type, row, meta) {
                    if (data != null) {
                        return moment(row.CreatedDate).format("DD/MM/YYYY");
                    } else {
                        return "";
                    }
                }
            },
            {
                "data": "ScheduleDate",
                "defaultContent": "",
                "className": "text-center",
                //"orderable": false,
                "render": function (data, type, row, meta) {
                    if (data != null) {
                        return moment(row.ScheduleDate).format("DD/MM/YYYY HH:mm:ss");
                    } else {
                        return "";
                    }
                }
            },
            {
                "data": "Feature",
                "defaultContent": "",
                "className": "text-center",
                "orderable": false,
                "render": function (data, type, row, meta) {
                    if (data == 1) {
                        return '<span class="icon_new"></span>';
                    }
                }
            },
            {
                "data": "Infographic",
                "className": "text-center",
                "orderable": false,
                "defaultContent": "",
                "render": function (data, type, row, meta) {
                    if (data == 1) {
                        return '<i class="fa fa-check text-success"></i>';
                    }
                }
            },
            {
                "data": "ID",
                "className": "text-center",
                "orderable": false,
                "render": function (data, type, row, meta) {
                    var html = '<span class="text-nowrap table-actions">';
                    if (type === "display") {
                        // btn xem
                        html += _renderButton(true,
                            "DetailNews",
                            "p-1",
                            "/BackEnd/ManagerNews/Detail/" + data,
                            '<i class="fa fa-eye text-primary text-120"></i>',
                            "Xem",
                            "1024px");

                        if ((_UserId == row.CreateID) || (_checkQuyenChinhSua)) {
                            // btn Sua
                            html += '<a href="/BackEnd/DetailNews/' + row.CatID + '/' + data + '" class="p-1" data-original-title="Sửa" data-rel="tooltip" target="_blank"><i class="fa fa-edit text-success text-120"></i></a>';

                            // btn xóa
                            html += _renderButton(true,
                                "DeleteNews",
                                "p-1",
                                "/BackEnd/ManagerNews/Delete/" + data,
                                '<i class="far fa-trash-alt text-danger text-120"></i>',
                                "Xoá");
                        }

                    }
                    html += "</span>";
                    return html;
                }
            }
        ]
    });
}

function News_OnProcessSuccess(response, formId) {
    if (response.status != undefined) {
        $("#ModalContent #modal_" + formId).modal("hide");
        $("#ModalContent #modal_" + formId).on("hidden.bs.modal",
            function () {
                if (response.status != undefined) {
                    eval(response.message);
                    _tableNews.ajax.reload(null, false);
                    response.status = undefined;
                }
            }
        );
    } else {
        $("#ModalContent #modal_" + formId + " #bodyForm").html(response);
    }
}

// các form duyệt
function News_OnApproveSuccess(response, formId) {
    if (response.status != undefined) {
        console.log(formId);
        $("#ModalContent #modal_" + formId).modal("hide");
        $("#ModalContent #modal_" + formId).on("hidden.bs.modal",
            function () {
                if (response.status != undefined) {
                    eval(response.message);
                    _tableNews.ajax.reload(null, false);
                    // xử lý đổi trạng thái duyệt trên tab [Thông tin cơ bản]
                    if (response.status == true && formId == "DuyetTin") $("#status_type span").text("Đã duyệt");
                    if (response.status == true && formId == "ChoDuyetTin") $("#status_type span").text("Chờ duyệt");
                    if (response.status == true && formId == "KhongDuyetTin") $("#status_type span").text("Không duyệt");

                    $("#ModalContent #modal_DetailNews").modal("hide"); // tắt form [Xem chi tiết bài viết]

                    response.status = undefined;
                }
            }
        );
    } else {
        $("#ModalContent #modal_" + formId + " #bodyForm").html(response);
    }
}