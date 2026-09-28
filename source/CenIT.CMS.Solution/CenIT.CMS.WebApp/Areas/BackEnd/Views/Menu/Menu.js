var _MenuActionURLs = {
    Menu_GetData: "/BackEnd/Menu/Get"
};
var _tableMenu;

$(document).ready(function () {
    initTableMenu();
});

function initTableMenu() {
    _tableMenu = $("#TableMenu").DataTable({
        "Responsive": true,
        "language": { "processing": "<div class='overlay'><i class='fas fa-cog fa-spin'></i></div>" },
        "lengthChange": true,
        "processing": true,
        "serverSide": true,
        "colReorder": true,
        "info": true,
        "autoWidth": false,
        "pageLength": 100,
        "ajax":
        {
            "url": _MenuActionURLs.Menu_GetData,
            "type": "POST",
            "dataType": "JSON"
        },
        "columns": [
            {
                "data": "",
                "defaultContent": "1",
                "orderable": false,
                "render": function (data, type, row, meta) { return meta.settings._iDisplayStart + meta.row + 1; }
            },
            {
                "data": "Name",
                "defaultContent": "",
                "orderable": false,
                "render": function (data, type, row, meta) {
                    var html = "";
                    if (type === "display") {
                        html = ' <i class="{1} text-120"></i>&nbsp;<span class="text-120">{0}</span>'.format(data, row["Icon"]);
                        return html;
                    }
                    return data;
                }
            },
            {
                "data": "Link",
                "defaultContent": "",
                "orderable": false
            },
            {
                "data": "FunctionName",
                "defaultContent": "",
                "orderable": false
            },
            {
                "data": "MenuId",
                "style": "width:100px;",
                "className": "align-middle",
                "orderable": false,
                "render": function (data, type, row, meta) {
                    var html = '<span class="d-none d-lg-inline">';
                    if (type === "display") {

                        html += _renderButton(true,
                            "EditMenu",
                            "p-1",
                            "/BackEnd/Menu/Edit/" + data,
                            '<i class="far fa-edit text-primary text-120"></i>',
                            "Cập nhật");

                        html += _renderButton(true,
                            "DeleteMenu",
                            "p-1",
                            "/BackEnd/Menu/Delete/" + data,
                            '<i class="far fa-trash-alt text-danger text-120"></i>',
                            "Xoá");
                    }
                    html += "</span>";
                    return html;
                }
            }
        ],
        "createdRow": function (row, data, dataIndex) {
            $(row).addClass("d-style");
        }
    });
}

function Menu_OnProcessSuccess(response, formId) {
    if (response.status != undefined) {
        if ($("#ModalContent #modal_" + formId + " #chkNotDismissModal").is(":checked")) {
            if (response.status != undefined) {
                eval(response.message);
                _tableMenu.ajax.reload(null, false);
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
                        _tableMenu.ajax.reload(null, false);
                        response.status = undefined;
                    }
                });
        }
    } else {
        $("#ModalContent #modal_" + formId + " #bodyForm").html(response);
    }
}