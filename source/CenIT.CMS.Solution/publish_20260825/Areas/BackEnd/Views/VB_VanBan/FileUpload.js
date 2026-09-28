var _tableFileUpload;

$(document).ready(function () {
    search();
});

function search() {
    if (_tableFileUpload != null) {
        _tableFileUpload.destroy();
    }
    _tableFileUpload = $("#DSFileUpload").DataTable({
        "responsive": true,
        "columnDefs": [
            { "className": 'text-nowrap', "targets": [-1] },
            { "width": '10%', "targets": [-1] }
        ],
        "language": { "processing": "<div class='overlay'><i class='fas fa-cog fa-spin'></i></div>" },
        "lengthChange": true,
        "processing": true,
        "serverSide": true,
        "ajax": {
            "url": '/BackEnd/VB_VanBan/GetFileUploadByVBID',
            "type": "POST",
            "dataType": "JSON",
            "data": {
                VBID: function () { return $("#VBID").val(); },
            }
        },
        "columns": [
            {
                "data": "",
                "defaultContent": "1",
                "render": function (data, type, row, meta) { return meta.row + 1; }
            },
            {
                "data": "Ten",
                "defaultContent": "",
                "render": function (data, type, row, meta) {
                    return `<a href="/BackEnd/VB_VanBan/DownloadFileUpload/${row.FileID}" title="">${data}</a>`;
                }
            },
            {
                "data": "FileID",
                "orderable": false,
                "render": function (data, type, row, meta) {
                    var html = '<span class="d-none d-lg-inline">';
                    if (type === "display") {
                        html += _renderButton(true,
                            "DeleteFileUpload",
                            "p-1",
                            "/BackEnd/VB_VanBan/DeleteFileUpload/" + data,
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

function FileUpload_OnProcessSuccess(response, formId) {
    if (response.status != undefined) {
        if ($("#ModalContent #modal_" + formId + " #chkNotDismissModal").is(":checked")) {
            if (response.status != undefined) {
                eval(response.message);
                _tableFileUpload.ajax.reload(null, false);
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
                        _tableFileUpload.ajax.reload(null, false);
                        response.status = undefined;
                    }
                });
        }
    } else {
        $("#ModalContent #modal_" + formId + " #bodyForm").html(response);
    }
}
