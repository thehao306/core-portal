
var _RSSActionURLs = {
    RSS_GetData: "/BackEnd/TB_QuanLyRSS/Get"
};
var _tableRSS;

$(document).ready(function () {
    initTableRSS();
});

function initTableRSS() {
    _tableRSS = $("#DSRSS").DataTable({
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
            "url": _RSSActionURLs.RSS_GetData,
            "type": "POST",
            "dataType": "JSON"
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
                "data": "News_Category_ID",
                "defaultContent": ""
            },
            {
                "data": "URL_RSS",
                "defaultContent": ""
            },
            {
                "data": "CatName",
                "defaultContent": ""
            },
            {
                "data": "RSS_ID",
                "orderable": false,
                "render": function (data, type, row, meta) {
                    var html = '<span class="d-none d-lg-inline">';
                    if (type === "display") {
                        html += _renderButton(true,
                            "ViewRSS",
                            "btn px-4 btn-lighter-primary mr-1 v-hover",
                            "/BackEnd/TB_QuanLyRSS/ViewRSS/" + data,
                            '<i class="fa fa-eye text-primary text-120"></i>',
                            "Xem");

                        html += _renderButton(true,
                            "EditRSS",
                            "btn px-4 btn-lighter-purple mr-1 v-hover",
                            "/BackEnd/TB_QuanLyRSS/Edit/" + data,
                            '<i class="fa fa-edit text-success text-120"></i>',
                            "Sửa",
                            "1024px");

                        html += _renderButton(true,
                            "DeleteRSS",
                            "btn px-4 btn-lighter-danger mr-1 v-hover",
                            "/BackEnd/TB_QuanLyRSS/Delete/" + data,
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

function RSS_OnProcessSuccess(response, formId) {
    if (response.status != undefined) {
        if ($("#ModalContent #modal_" + formId + " #chkNotDismissModal").is(":checked")) {
            if (response.status != undefined) {
                eval(response.message);
                _tableRSS.ajax.reload(null, false);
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
                        _tableRSS.ajax.reload(null, false);
                        response.status = undefined;
                    }
                });
        }
    } else {
        $("#ModalContent #modal_" + formId + " #bodyForm").html(response);
    }
}