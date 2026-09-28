
var _NewsRelatedActionURLs = {
    NewsRelated_GetData: "/BackEnd/TB_NewsRelated/GetNewsSelect"
};
var _tableNewsRelated;
//var _NewsID = $("#HiddenFor #ID").val();
$(document).ready(function () {
    initTableNewsRelated();
});

function initTableNewsRelated() {
    if (_tableNewsRelated != null) {
        _tableNewsRelated.destroy();
    }
    _tableNewsRelated = $("#DSNewsRelated").DataTable({
        "Responsive": true,
        "columnDefs": [
            //{ targets: [1], visible: false }
            { "className": 'text-nowrap', "targets": [4] },
            { "width": '1%', "targets": [3, 4] }
        ],
        "language": {
            "processing":
                "<div class='overlay'><i class='fas fa-cog fa-spin'></i></div>"
        },
        "lengthChange": false,
        "processing": true,
        "serverSide": true,
        "searching": false,
        "info": false,
        "ajax":
        {
            "url": _NewsRelatedActionURLs.NewsRelated_GetData,
            "type": "POST",
            "dataType": "JSON",
            "data": {
                "NewsID": function () { return $('#thongtincoban #ID').val() },
            }
        },
        "columns": [
            {
                "data": "",
                "className": "text-center",
                "orderable": false,
                "defaultContent": "1",
                "render": function (data, type, row, meta) {
                    return meta.row + 1;
                }
            },
            {
                "data": "CatName",
                "defaultContent": ""
            },
            {
                "data": "Headline",
                "defaultContent": ""
            },
            {
                "data": "CreatedDate",
                "defaultContent": "",
                "orderable": false,
                "render": function (data, type, row, meta) {
                    if (data != null) {
                        return moment(row.CreatedDate).format("DD/MM/YYYY");
                    } else {
                        return "";
                    }
                }
            },
            {
                "data": "ScheduleDate",
                "defaultContent": "",
                "orderable": false,
                "render": function (data, type, row, meta) {
                    if (data != null) {
                        return moment(row.ScheduleDate).format("DD/MM/YYYY HH:mm:ss");
                    } else {
                        return "";
                    }
                }
            },
            {
                "data": "ID",
                "orderable": false,
                "render": function (data, type, row, meta) {
                    var html = '<span class="d-none d-lg-inline">';
                    if (type === "display") {

                        html += _renderButton(true,
                            "DeleteNewsRelated",
                            //"btn px-4 btn-lighter-danger mr-1 v-hover",
                            "p-1",
                            "/BackEnd/TB_NewsRelated/DeleteNewsRelated/" + data,
                            '<i class="far fa-trash-alt text-danger text-120"></i>',
                            "Xóa khỏi danh sách",
                            "400px");
                    }
                    html += "</span>";
                    return html;
                }
            }
        ]
    });
}

function NewsRelated_OnProcessSuccess(response, formId) {
    if (response.status != undefined) {
        if ($("#ModalContent #modal_" + formId + " #chkNotDismissModal").is(":checked")) {
            if (response.status != undefined) {
                eval(response.message);
                _tableNewsRelated.ajax.reload(null, false);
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
                        _tableNewsRelated.ajax.reload(null, false);
                        _tableNews.ajax.reload(null, false);
                        response.status = undefined;
                    }
                });
        }
    } else {
        $("#ModalContent #modal_" + formId + " #bodyForm").html(response);
    }
}

function OnEventActionChecked(chk) {
    var selectedActions = $('input[type="hidden"][id$="SelectedActions"]').val().split(",");

    if ($(chk)[0].checked) {
        selectedActions.push($(chk).val());
    } else {
        var index = selectedActions.indexOf(($(chk).val()));
        selectedActions.splice(index, 1);
    }
    $('input[type="hidden"][id$="SelectedActions"]').val(selectedActions);
}