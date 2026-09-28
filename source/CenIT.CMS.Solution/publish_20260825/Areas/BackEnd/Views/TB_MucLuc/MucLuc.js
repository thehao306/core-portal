
var _MucLucActionURLs = {
    MucLuc_GetData: "/BackEnd/TB_MucLuc/Get"
};
var _tableMucLuc;

$(document).ready(function () {
    initTableMucLuc();
});

function initTableMucLuc() {
    _tableMucLuc = $("#DSMucLuc").DataTable({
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
            "url": _MucLucActionURLs.MucLuc_GetData,
            "type": "POST",
            "dataType": "JSON",
            "data": {
                "UniqueKey": function () { return $("#thongtincoban #UniqueKey").val(); }
            }
        },
        "columns": [
            {
                "data": "MaMucLuc",
                "defaultContent": "",
                "className": "text-center"
            },
            {
                "data": "TenMucLuc",
                "defaultContent": ""
            },
            {
                "data": "NoiDungLuaChon",
                "defaultContent": ""
            },
            {
                "data": "MucLuc_ID",
                "orderable": false,
                "render": function (data, type, row, meta) {
                    var html = '<span class="d-none d-lg-inline">';
                    if (type === "display") {

                        html += _renderButton(true,
                            "EditMucLuc",
                            "btn px-4 btn-lighter-purple mr-1 v-hover",
                            "/BackEnd/TB_MucLuc/Edit/" + data,
                            '<i class="fa fa-edit text-success text-120"></i>',
                            "Sửa",
                            "1024px");

                        html += _renderButton(true,
                            "DeleteMucLuc",
                            "btn px-4 btn-lighter-danger mr-1 v-hover",
                            "/BackEnd/TB_MucLuc/Delete/" + data,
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

function MucLuc_OnProcessSuccess(response, formId) {
    if (response.status != undefined) {
        if ($("#ModalContent #modal_" + formId + " #chkNotDismissModal").is(":checked")) {
            if (response.status != undefined) {
                eval(response.message);
                _tableMucLuc.ajax.reload(null, false);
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
                        _tableMucLuc.ajax.reload(null, false);
                        response.status = undefined;
                    }
                });
        }
    } else {
        $("#ModalContent #modal_" + formId + " #bodyForm").html(response);
    }
}