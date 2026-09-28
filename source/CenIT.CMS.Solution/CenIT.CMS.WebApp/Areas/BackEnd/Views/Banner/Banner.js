
$.fn.dataTable.ext.errMode = 'throw';
var _BannerActionURLs = {
    Banner_GetData: "/BackEnd/Banner/Get"
};
var _tableBanner;

$(document).ready(function () {
    initTableBanner();
});

function initTableBanner() {
    _tableBanner = $("#DSBanner").DataTable({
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
            "url": _BannerActionURLs.Banner_GetData,
            "type": "POST",
            "dataType": "JSON",
            "data": {
                "LanguageKey": function () { return $("#Search #LanguageKey").val(); }
            }
        },
        "columns": [
            {
                "data": "",
                "defaultContent": "1",
                "render": function (data, type, row, meta) {
                    return meta.row + 1;
                }
            },
            {
                "data": "URL_Image",
                "defaultContent": "",
                "render": function (data, type, row, meta) {
                    var html = '<img src ="' + data + '" style="width:200px;height:auto;">';
                    return html;
                }
            },
            {
                "data": "TagName",
                "defaultContent": ""
            },
            {
                "data": "Link_Banner",
                "defaultContent": ""
            },
            {
                "data": "DescriptionBanner",
                "defaultContent": ""
            },
            {
                "data": "Is_Show",
                "defaultContent": "",
                "render": function (data, type, row, meta) {
                    var html;
                    if (data ==1) {
                        html = '<i style=" font-size: 20px;color: green;" class="fas fa-check"></i>'
                    } else {
                        html = '<i style=" font-size: 25px;color: red;" class="fas fa-times"></i>'
                    }
                    return html;
                }
            },
            {
                "data": "Banner_ID",
                "style": "width:100px;",
                "orderable": false,
                "render": function (data, type, row, meta) {
                    var html = '<span class="d-none d-lg-inline">';
                    if (type === "display") {
                        html += _renderButton(true,
                            "EditBanner",
                            "p-1",
                            "/BackEnd/Banner/Edit/" + data,
                            '<i class="far fa-edit text-primary text-120"></i>',
                            "Cập nhật");

                        html += _renderButton(true,
                            "DeleteBanner",
                            "p-1",
                            "/BackEnd/Banner/Delete/" + data,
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


function Banner_OnProcessSuccess(response, formId) {
    if (response.status != undefined) {
        if ($("#ModalContent #modal_" + formId + " #chkNotDismissModal").is(":checked")) {
            if (response.status != undefined) {
                eval(response.message);
                _tableBanner.ajax.reload(null, false);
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
                        _tableBanner.ajax.reload(null, false);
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