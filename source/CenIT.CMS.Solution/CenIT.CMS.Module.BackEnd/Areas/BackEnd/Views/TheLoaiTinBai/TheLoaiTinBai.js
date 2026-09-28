var _tableTheloaiTinBai;

$(document).ready(function () {
    initTableTheloaiTinBai();
});

function initTableTheloaiTinBai() {
    _tableTheloaiTinBai = $("#DSTheloaiTinBai").DataTable({
        "responsive": false,
        "language": { "processing": "<div class='overlay'><i class='fas fa-cog fa-spin'></i></div>" },
        "lengthChange": true,
        "processing": true,
        "serverSide": true,
        "ajax": {
            "url": "/BackEnd/TheloaiTinBai/Get",
            "type": "POST",
            "dataType": "JSON"
        },
        "columns": [
            {
                "data": "",
                "defaultContent": "1",
                "render": function (data, type, row, meta) { return meta.row + meta.settings._iDisplayStart + 1; }
            },
            {
                "data": "TenTheLoai",
                "defaultContent": ""
            },
            {
                "data": "KyHieu",
                "defaultContent": ""
            },
            {
                "data": "NhuanBut",
                "defaultContent": ""
            },
            {
                "data": "NgayApDung",
                "defaultContent": "",
                "render": function (data, type, row, meta) { return (data != null ? moment(row.NgayApDung).format("DD/MM/YYYY") : ""); }
            },
            {
                "data": "TheLoai_ID",
                "orderable": false,
                "render": function (data, type, row, meta) {
                    var html = '<span class="d-none d-lg-inline">';
                    if (type === "display") {
                        html += _renderButton(true,
                            "EditTheLoaiTinBai",
                            "p-1",
                            "/BackEnd/TheLoaiTinBai/Edit/" + data,
                            '<i class="far fa-edit text-primary text-120"></i>',
                            "Sửa");

                        html += _renderButton(true,
                            "DeleteTheLoaiTinBai",
                            "p-1",
                            "/BackEnd/TheLoaiTinBai/Delete/" + data,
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

function TheLoaiTinBai_OnProcessSuccess(response, formId) {
    if (response.status != undefined) {
        if ($("#ModalContent #modal_" + formId + " #chkNotDismissModal").is(":checked")) {
            if (response.status != undefined) {
                eval(response.message);
                _tableTheloaiTinBai.ajax.reload(null, false);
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
                        _tableTheloaiTinBai.ajax.reload(null, false);
                        response.status = undefined;
                    }
                });
        }
    } else {
        $("#ModalContent #modal_" + formId + " #bodyForm").html(response);
    }
}

/*function OnEventActionChecked(chk) {
    var selectedActions = $('input[type="hidden"][id$="SelectedActions"]').val().split(",");

    if ($(chk)[0].checked) {
        selectedActions.push($(chk).val());
    } else {
        var index = selectedActions.indexOf(($(chk).val()));
        selectedActions.splice(index, 1);
    }
    $('input[type="hidden"][id$="SelectedActions"]').val(selectedActions);
}*/