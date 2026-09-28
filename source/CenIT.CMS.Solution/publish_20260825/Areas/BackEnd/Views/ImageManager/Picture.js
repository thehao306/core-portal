var _PictureActionURLs = {
    Picture_GetData: "/BackEnd/ImageManager/Get"
};
var _tablePicture;

$(document).ready(function () {
    InitTablePicture();
    // nếu thay đổi album thì reload 
    $('#Album_ID').on('change', function (e) {
        //console.log($("#Album_ID :selected").val());
        _tablePicture.ajax.reload(null, false);
    });

});

function InitTablePicture() {
    _tablePicture = $("#DSPicture").DataTable({
        "responsive": true,
        "language": { "processing": "<div class='overlay'><i class='fas fa-cog fa-spin'></i></div>" },
        "lengthChange": true,
        "processing": true,
        "serverSide": true,
        "columnDefs": [
            { className: 'text-center', targets: [1] },
        ],
        "order": [[0, 'desc']], // sắp xếp theo Picture_ID mới nhất
        "ajax": {
            "url": _PictureActionURLs.Picture_GetData,
            "data": {
                Album_ID: function () { return $("#Album_ID :selected").val(); },
            },
            "type": "POST",
            "dataType": "JSON"
        },
        "columns": [
            {
                "data": "",
                "defaultContent": "1",
                "render": function (data, type, row, meta) { return meta.row + 1; }
            },
            {
                "data": "PathURL",
                "defaultContent": "",
                "orderable": false,
                "render": function (data, type, row, meta) {
                    if (data == "" || data.length == 0) {
                        data = "/Contents/imgs/albums/default.jpg";
                    }
                    var html = '<img src ="' + data + '" style="height:100px;width:auto;">';
                    return html;
                }
            },
            {
                "data": "TitlePicture",
                "defaultContent": ""
            },
            {
                "data": "Album_Name",
                "defaultContent": ""
            },
            {
                "data": "Picture_ID",
                "orderable": false,
                "render": function (data, type, row, meta) {
                    var html = '<span class="d-none d-lg-inline">';
                    if (type === "display") {
                        html += _renderButton(true,
                            "EditPicture",
                            "p-1",
                            "/BackEnd/ImageManager/Edit/" + data,
                            '<i class="far fa-edit text-primary text-120"></i>',
                            "Cập nhật");

                        html += _renderButton(true,
                            "DeletePicture",
                            "p-1",
                            "/BackEnd/ImageManager/Delete/" + data,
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

function Picture_OnProcessSuccess(response, formId) {
    if (response.status != undefined) {
        if ($("#ModalContent #modal_" + formId + " #chkNotDismissModal").is(":checked")) {
            if (response.status != undefined) {
                eval(response.message);
                _tablePicture.ajax.reload(null, false);
                response.status = undefined;
                $('span[data-valmsg-for="FileName"]').hide(); // ẩn thông báo lỗi nếu có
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
                        _tablePicture.ajax.reload(null, false);
                        response.status = undefined;
                    }
                });
        }
    } else {
        $("#ModalContent #modal_" + formId + " #bodyForm").html(response);
    }
}
