
var _VideoActionURLs = {
    V_GetData: "/BackEnd/ManagerVideo/Get"
};
var _tableVideo;

$(document).ready(function () {
    initTableVideo();

    // nếu thay đổi album thì reload 
    $('#Album_ID').on('change', function (e) {
        console.log($("#Album_ID :selected").val());
        _tableVideo.ajax.reload(null, false);
    });
});

function initTableVideo() {
    _tableVideo = $("#DSVideo").DataTable({
        "Responsive": true,
        "language": {
            "processing":
                "<div class='overlay'><i class='fas fa-cog fa-spin'></i></div>"
        },
        "lengthChange": true,
        "processing": true,
        "serverSide": true,
        "order": [[0, 'desc']], // sắp xếp theo Video_ID mới nhất
        "ajax":
        {
            "url": _VideoActionURLs.V_GetData,
            "type": "POST",
            "data": {
                Album_ID: function () { return $("#Album_ID :selected").val(); },
            },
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
                "data": "ThumbVideo",
                "defaultContent": "",
                "render": function (data, type, row, meta) {
                    var urlImageThumb = row.PathURL + "/" + row.ThumbVideo;
                    var html = '<img src ="' + urlImageThumb + '" style="width:100px;height:auto;">';
                    return html;
                }
            },
            {
                "data": "TitleVideo",
                "defaultContent": ""
            },
            {
                "data": "Video_ID",
                "orderable": false,
                "render": function (data, type, row, meta) {
                    var html = '<span class="d-none d-lg-inline">';
                    if (type === "display") {
                        html += _renderButton(true,
                            "EditVideo",
                            "p-1",
                            "/BackEnd/ManagerVideo/Edit/" + data,
                            '<i class="fa fa-edit text-success text-120"></i>',
                            "Sửa",
                            "1024px");

                        html += _renderButton(true,
                            "DeleteVideo",
                            "p-1",
                            "/BackEnd/ManagerVideo/Delete/" + data,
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

function Video_OnProcessSuccess(response, formId) {
    if (response.status != undefined) {
        if ($("#ModalContent #modal_" + formId + " #chkNotDismissModal").is(":checked")) {
            if (response.status != undefined) {
                eval(response.message);
                _tableVideo.ajax.reload(null, false);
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
                        _tableVideo.ajax.reload(null, false);
                        response.status = undefined;
                    }
                });
        }
    } else {
        $("#ModalContent #modal_" + formId + " #bodyForm").html(response);
    }
}