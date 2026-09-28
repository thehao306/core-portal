var _tableGroup;

$(document).ready(function () {
    initTableGroup();
});

function initTableGroup() {
    _tableGroup = $("#DSGroup").DataTable({
        "responsive": false,
        "language": { "processing": "<div class='overlay'><i class='fas fa-cog fa-spin'></i></div>" },
        "lengthChange": true,
        "processing": true,
        "serverSide": true,
        "ajax": {
            "url": "/BackEnd/ManagerMenuLink/Get",
            "type": "POST",
            "dataType": "JSON"
        },
        "columns": [
            {
                "data": "",
                "className": "text-center",
                "defaultContent": "1",
                "width": "1%",
                "render": function (data, type, row, meta) { return meta.settings._iDisplayStart + meta.row + 1; }
            },
            {
                "data": "NameGroup",
                "defaultContent": "",
                "orderable": false,
                "render": function (data, type, row, meta) {
                    var html = data;
                    if (type === "display") {
                        html = ' <i class="{1} text-120"></i>&nbsp;<b>{0}</b>'.format(data, row["Icon"]);
                    }
                    return html;
                }
            },
            {
                "data": "MenuGroup_ID",
                "orderable": false,
                "width": "1%",
                "render": function (data, type, row, meta) {
                    var html = '<span class="d-none d-inline text-nowrap">';
                    if (type === "display") {
                        html += _renderButton(true,
                            "LinkMenu",
                            "p-1",
                            "/BackEnd/ManagerMenuLink/LinkMenu/" + data,
                            '<i class="fas fa-list-ol text-purple text-120"></i>',
                            "Link Menu",
                            "1024px");

                        html += _renderButton(true,
                            "EditGroup",
                            "p-1",
                            "/BackEnd/ManagerMenuLink/Edit/" + data,
                            '<i class="fa fa-edit text-success text-120"></i>',
                            "Sửa",
                            "1024px");

                        html += _renderButton(true,
                            "DeleteGroup",
                            "p-1",
                            "/BackEnd/ManagerMenuLink/Delete/" + data,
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

function Group_OnProcessSuccess(response, formId) {
    if (response.status != undefined) {
        if ($("#ModalContent #modal_" + formId + " #chkNotDismissModal").is(":checked")) {
            if (response.status != undefined) {
                eval(response.message);
                _tableGroup.ajax.reload(null, false);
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
                        _tableGroup.ajax.reload(null, false);
                        response.status = undefined;
                    }
                });
        }
    } else {
        $("#ModalContent #modal_" + formId + " #bodyForm").html(response);
    }
}