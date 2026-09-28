
var _HeaderActionURLs = {
    Header_GetData: "/BackEnd/ManagerMenuHeader/Get"
};
var _tableHeader;

$(document).ready(function () {
    initTableHeader();
});

function initTableHeader() {
    _tableHeader = $("#DSHeader").DataTable({
        "paging": false,
        "ordering": false,
        "responsive": true,
        "language": { "processing": "<div class='overlay'><i class='fas fa-cog fa-spin'></i></div>" },
        "lengthChange": true,
        "processing": true,
        "serverSide": true,
        lengthMenu: [
            [-1],
            ['Tất cả'],
        ],
        "pageLength": -1,
        "columnDefs": [
            { "className": "text-nowrap", "targets": [-1, 3] },
        ],
        "ajax":
        {
            "url": _HeaderActionURLs.Header_GetData,
            "type": "POST",
            "dataType": "JSON",
            "data": {
                "UseFor": function () {
                    return $("#Search select#UseFor").val() != null &&
                        $("#Search select#UseFor").val().length > 0
                        ? $("#Search select#UseFor").val()
                        : "";
                },
                "ParentId": function () {
                    return $("#Search select#ParentId").val() != null &&
                        $("#Search select#ParentId").val().length > 0
                        ? $("#Search select#ParentId").val()
                        : "";
                },
                "StatusShow": function () {
                    return $("#Search select#StatusShow").val() != null &&
                        $("#Search select#StatusShow").val().length > 0
                        ? $("#Search select#StatusShow").val()
                        : "";
                }
            }
        },
        "columns": [
            {
                "data": "",
                "className": "text-center",
                "defaultContent": "1",
                "render": function (data, type, row, meta) {
                    return meta.row + 1;
                }
            },
            {
                "data": "NameView",
                "defaultContent": "",
                "orderable": false,
                "render": function (data, type, row, meta) {
                    var html = "";
                    if (type === "display") {
                        if (row.IsShowIcon == 2) {
                            html = data;
                        } else {
                            html = ' <i class="{1} text-150"></i>&nbsp;{0}'.format(data, row["Icon"]); 
                        }
                        return html;
                    }
                    return data;
                }
            },
            {
                "data": "Position",
                "className":"text-center",
                "defaultContent": ""
            },
            {
                "data": "LinkURL",
                "defaultContent": ""
            },
            {
                "data": "UseFor",
                "defaultContent": "",
                "render": function (data, type, row, meta) {
                    if (data == "HORIZONTAL") {
                        return "Menu Ngang";
                    } else {
                        return "Menu Dọc";
                    }
                }
            },
            {
                "data": "Menu_ID",
                "orderable": false,
                "render": function (data, type, row, meta) {
                    var html = '<span class="d-none d-lg-inline">';
                    if (type === "display") {

                        html += _renderButton(true,
                            "EditHeader",
                            "p-1",
                            "/BackEnd/ManagerMenuHeader/Edit/" + data,
                            '<i class="fa fa-pencil-alt text-success text-120"></i>',
                            "Sửa",
                            "1024px");

                        html += _renderButton(true,
                            "DeleteHeader",
                            "p-1",
                            "/BackEnd/ManagerMenuHeader/Delete/" + data,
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

function Header_OnProcessSuccess(response, formId) {
    if (response.status != undefined) {
        if ($("#ModalContent #modal_" + formId + " #chkNotDismissModal").is(":checked")) {
            if (response.status != undefined) {
                eval(response.message);
                _tableHeader.ajax.reload(null, false);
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
                        _tableHeader.ajax.reload(null, false);
                        response.status = undefined;
                    }
                });
        }
    } else {
        $("#ModalContent #modal_" + formId + " #bodyForm").html(response);
    }
}