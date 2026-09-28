var _tableRegisterNews;

$(document).ready(function () {
    initTableRegisterNews();
});

function initTableRegisterNews() {
    _tableRegisterNews = $("#TableRegisterNews").DataTable({
        "responsive": false,
        "language": { "processing": "<div class='overlay'><i class='fas fa-cog fa-spin'></i></div>" },
        "processing": true,
        "serverSide": true,
        "lengthChange": true,
        "pageLength": 100,
        "ajax": {
            "url": "/BackEnd/RegisterNews/Get",
            "type": "POST",
            "dataType": "JSON"
        },
        "columns": [
            {
                "data": "",
                "className": "text-center",
                "width": "1%",
                "render": function (data, type, row, meta) { return meta.settings._iDisplayStart + meta.row + 1; }
            },
            {
                "data": "Email",
                "defaultContent": ""
            },
            {
                "data": "CreatedDate",
                "defaultContent": "",
                "className": "text-nowrap",
                "width": "1%",
                "render": function (data, type, row, meta) {
                    return moment(data).format("DD/MM/YYYY");
                }
            },
            {
                "data": "ID",
                "orderable": false,
                "className": "text-nowrap",
                "width": "1%",
                "render": function (data, type, row, meta) {
                    var html = '<span class="d-none d-lg-inline">';
                    if (type === "display") {
                        html += _renderButton(true, "EditRegisterNews", "p-1", "/BackEnd/RegisterNews/Edit/" + data, '<i class="far fa-edit text-primary text-120"></i>', "Sửa");
                        html += _renderButton(true, "DeleteRegisterNews", "p-1", "/BackEnd/RegisterNews/Delete/" + data, '<i class="far fa-trash-alt text-danger text-120"></i>', "Xoá");
                    }
                    html += "</span>";
                    return html;
                }
            }
        ]
    });
}

function RegisterNews_OnProcessSuccess(response, formId) {
    if (response.status != undefined) {
        if ($("#ModalContent #modal_" + formId + " #chkNotDismissModal").is(":checked")) {
            if (response.status != undefined) {
                eval(response.message);
                response.status = undefined;
                _tableRegisterNews.ajax.reload(null, false);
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
                        response.status = undefined;
                        _tableRegisterNews.ajax.reload(null, false);
                    }
                });
        }
    } else {
        $("#ModalContent #modal_" + formId + " #bodyForm").html(response);
    }
}