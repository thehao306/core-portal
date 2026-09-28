var _VanBanActionURLs = {
    VanBan_GetData: "/BackEnd/VB_VanBan/Get"
};
var _tableVanBan;

$(document).ready(function () {
    search();
});

function search() {
    if (_tableVanBan != null) {
        _tableVanBan.destroy();
    }
    _tableVanBan = $("#DSVanBan").DataTable({
        "responsive": true,
        "columnDefs": [
            { "className": 'text-nowrap', "targets": [1, 2, 4, 5, 6] }
        ],
        "order": [[0, 'desc']],
        "language": { "processing": "<div class='overlay'><i class='fas fa-cog fa-spin'></i></div>" },
        "lengthChange": true,
        "processing": true,
        "serverSide": true,
        "ajax": {
            "url": _VanBanActionURLs.VanBan_GetData,
            "type": "POST",
            "dataType": "JSON",
            "data": {
                "LoaiVanBanID": function () { return $("#SearchData #LoaiVanBanID").val(); },
                "ChuyenMucID": function () { return $("#SearchData #ChuyenMucID").val(); },
                "Nam": function () { return $("#SearchData #Nam").val(); },
                "LinhVucID": function () { return $("#SearchData #LinhVucID").val(); },
                "NoiBanHanhID": function () { return $("#SearchData #NoiBanHanhID").val(); },
                "LanguageKey": function () { return $("#SearchData #LanguageKey").val(); },
            }
        },
        "columns": [
            {
                "data": "",
                "defaultContent": "1",
                "render": function (data, type, row, meta) { return meta.row + 1; }
            },
            {
                "data": "SoKyHieu",
                "defaultContent": ""
            },
            {
                "data": "NgayPhatHanh",
                "defaultContent": "",
                "render": function (data, type, row, meta) { return (data != null ? moment(row.NgayPhatHanh).format("DD/MM/YYYY") : ""); }
            },
            {
                "data": "TieuDe",
                "defaultContent": ""
            },
            {
                "data": "TenLoaiVanBan",
                "defaultContent": ""
            },
            {
                "data": "TenChuyenMuc",
                "defaultContent": ""
            },
            {
                "data": "VBID",
                //"style": "width:100px;",
                "orderable": false,
                "render": function (data, type, row, meta) {
                    var html = '<span class="d-none d-lg-inline">';
                    if (type === "display") {
                        html += _renderButton(true,
                            "EditVanBan",
                            "p-1",
                            "/BackEnd/VB_VanBan/Edit/" + data,
                            '<i class="far fa-edit text-primary text-120"></i>',
                            "Cập nhật", 1020);

                        html += _renderButton(true,
                            "DeleteVanBan",
                            "p-1",
                            "/BackEnd/VB_VanBan/Delete/" + data,
                            '<i class="far fa-trash-alt text-danger text-120"></i>',
                            "Xoá");

                        html += _renderButton(true,
                            "ManageFileUpload",
                            "p-1",
                            "/BackEnd/VB_VanBan/ManageFileUpload/" + data,
                            '<i class="far fa-file text-success text-120"></i>',
                            "Quản lý tập tin đính kèm", 1020);

                    }
                    html += "</span>";
                    return html;
                }
            }
        ]
    });
}

function VanBan_OnProcessSuccess(response, formId) {
    if (response.status != undefined) {
        if ($("#ModalContent #modal_" + formId + " #chkNotDismissModal").is(":checked")) {
            if (response.status != undefined) {
                eval(response.message);
                _tableVanBan.ajax.reload(null, false);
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
                        _tableVanBan.ajax.reload(null, false);
                        response.status = undefined;
                    }
                });
        }
    } else {
        $("#ModalContent #modal_" + formId + " #bodyForm").html(response);
    }
}

