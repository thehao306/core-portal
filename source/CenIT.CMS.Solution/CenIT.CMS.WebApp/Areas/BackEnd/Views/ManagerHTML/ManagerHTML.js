var _HTMLActionURLs = {
    HTML_GetData: "/BackEnd/ManagerHTML/Get"
};
var _tableHTML;

$(document).ready(function () {
    initTableHTML();
});

function initTableHTML() {
    _tableHTML = $("#DSHTML").DataTable({
        "Responsive": true,
        "language": { "processing": "<div class='overlay'><i class='fas fa-cog fa-spin'></i></div>" },
        "lengthChange": true,
        "processing": true,
        "serverSide": true,
        "ajax": {
            "url": _HTMLActionURLs.HTML_GetData,
            "type": "POST",
            "dataType": "JSON"
        },
        "columns": [
            {
                "data": "",
                "defaultContent": "1",
                "className": "text-center",
                "width": "1%",
                "render": function (data, type, row, meta) { return meta.settings._iDisplayStart + meta.row + 1; }
            },
            {
                "data": "KeyHTML",
                "defaultContent": ""
            },
            {
                "data": "LanguageKey",
                "defaultContent": "",
                "className": "text-nowrap",
                "width": "1%",
            },
            {
                "data": "HTML_ID",
                "orderable": false,
                "className": "text-nowrap",
                "width": "1%",
                "render": function (data, type, row, meta) {
                    var html = '<span class="d-none d-lg-inline">';
                    if (type === "display") {
                        html += _renderButton(true,
                            "EditHTML",
                            "p-1",
                            "/BackEnd/ManagerHTML/Edit/" + data,
                            '<i class="fa fa-edit text-success text-120"></i>',
                            "Sửa",
                            "1024px");

                        html += _renderButton(true,
                            "DeleteHTML",
                            "p-1",
                            "/BackEnd/ManagerHTML/Delete/" + data,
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

function HTML_OnProcessSuccess(response, formId) {
    if (response.status != undefined) {
        if ($("#ModalContent #modal_" + formId + " #chkNotDismissModal").is(":checked")) {
            if (response.status != undefined) {
                eval(response.message);
                _tableHTML.ajax.reload(null, false);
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
                        _tableHTML.ajax.reload(null, false);
                        response.status = undefined;
                    }
                });
        }
    } else {
        $("#ModalContent #modal_" + formId + " #bodyForm").html(response);
    }
}