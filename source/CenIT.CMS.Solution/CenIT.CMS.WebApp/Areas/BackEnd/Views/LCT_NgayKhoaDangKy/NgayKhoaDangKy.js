var _NgayKhoaDangKyActionURLs = {
    NgayKhoaDangKy_GetData: "/BackEnd/LCT_NgayKhoaDangKy/Get"
};
var _tableNgayKhoaDangKy;
$(document).ready(function () {
    initTableNgayKhoaDangKy();
});

function initTableNgayKhoaDangKy() {
    _tableNgayKhoaDangKy = $("#DSNgayKhoaDangKy").DataTable({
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
            "url": _NgayKhoaDangKyActionURLs.NgayKhoaDangKy_GetData,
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
                "data": "Date",
                "defaultContent": "",
                "render": function (data, type, row, meta) {
                    return moment(data).format("DD/MM/YYYY");
                }
            },
            {
                "data": "TenCacDiaDiemBiKhoa",
                "defaultContent": "",
                "render": function (data, type, row, meta) {
                    if (!data) {
                        return '<span class="text-muted"><i class="fas fa-minus"></i></span>';
                    }

                    if (data === "ALL") {
                        return '<span class="badge badge-danger badge-pill px-3 py-1 font-weight-bold" style="font-size: 0.85rem;">' +
                            '<i class="fas fa-lock mr-1"></i> Khóa toàn bộ' +
                            '</span>';
                    }

                    var html = '<div style="display: flex; flex-wrap: wrap; gap: 5px;">'; 
                    var arrLocations = data.split(',');

                    $.each(arrLocations, function (index, item) {
                        if (item.trim() !== "") {
                            html += '<span class="badge badge-light border border-primary text-primary badge-pill px-2 py-1">' +
                                '<i class="fas fa-map-marker-alt mr-1"></i>' + item.trim() +
                                '</span>';
                        }
                    });

                    html += '</div>';
                    return html;
                }
            },
            {
                "data": "Reason",
                "defaultContent": ""
            },
            {
                "data": "ID",
                "style": "width:100px;",
                "orderable": false,
                "render": function (data, type, row, meta) {
                    var html = '<span class="">';

                    if (type === "display") {
                        html += _renderButton(true,
                            "EditNgayKhoaDangKy",
                            "btn btn-lighter-primary mr-1",
                            "/BackEnd/LCT_NgayKhoaDangKy/Edit/" + data,
                            '<i class="far fa-edit text-primary text-120"></i>',
                            "Cập nhật");

                        html += _renderButton(true,
                            "DeleteNgayKhoaDangKy",
                            "btn btn-lighter-danger mr-1",
                            "/BackEnd/LCT_NgayKhoaDangKy/Delete/" + data,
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


function NgayKhoaDangKy_OnProcessSuccess(response, formId) {
    if (response.status != undefined) {
        if ($("#ModalContent #modal_" + formId + " #chkNotDismissModal").is(":checked")) {
            if (response.status != undefined) {
                eval(response.message);
                _tableNgayKhoaDangKy.ajax.reload(null, false);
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
                        _tableNgayKhoaDangKy.ajax.reload(null, false);
                        response.status = undefined;
                    }
                });
        }
    } else {
        $("#ModalContent #modal_" + formId + " #bodyForm").html(response);
    }
}
