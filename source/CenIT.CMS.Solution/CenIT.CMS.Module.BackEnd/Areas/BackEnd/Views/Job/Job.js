
var _JobActionURLs = {
    Job_GetData: "/BackEnd/Job/Get"
};
var _tableJob;

$(document).ready(function () {
    initTableJob();
});

function initTableJob() {
    _tableJob = $("#DSJob").DataTable({
        "Responsive": true,
        "language": {
            "processing":
                "<div class='overlay'><i class='fas fa-cog fa-spin'></i></div>"
        },
        "columnDefs": [
            { targets: [0, 1, 4, 5, 6], visible: true },
            { targets: "_all", visible: false }
        ],
        "lengthChange": true,
        "processing": true,
        "serverSide": true,
        "ajax":
        {
            "url": _JobActionURLs.Job_GetData,
            "type": "POST",
            "dataType": "JSON"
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
                "data": "JobName",
                "defaultContent": ""
            },
            {
                "data": "JobDescription",
                "defaultContent": ""
            },
            {
                "data": "CronExpression",
                "defaultContent": ""
            },
            {
                "data": "JobLibrary",
                "defaultContent": ""
            },
            {
                "data": "IsActive",
                "class": "text-center",
                "defaultContent": "",
                "render": function (data, type, row, meta) {
                    var html = '<h4><span class="label label-danger">Tạm dừng</span></h4>';
                    if (data) {
                        //html = '<i class="fa fa-check text-green"></i>'
                        html = '<h4><span class="label label-success">Hoạt động</span></h4>';
                    }
                    return html;
                }
            },
            {
                "data": "JobId",
                "style": "width:100px;",
                "orderable": false,
                "render": function (data, type, row, meta) {
                    var html = '<span class="d-none d-lg-inline">';
                    if (type === "display") {
                        var text = row.IsActive ? "Ngưng hoạt động" : "Kích hoạt lại";
                        var iconButton = row.IsActive
                            ? '<i class="far fa-ban text-warning text-120"></i>'
                            : '<i class="far fa-ban text-primary text-120"></i>';
                        var classButton = row.IsActive
                            ? "btn px-4 btn-lighter-warning mr-1 v-hover"
                            : "btn px-4 btn-lighter-primary mr-1 v-hover";

                        html += _renderButton(true,
                            "ChangeStatusJob",
                            classButton,
                            "/BackEnd/Job/ChangeStatus/" + data,
                            iconButton,
                            text,
                            800);

                        html += _renderButton(true,
                            "EditJob",
                            "btn px-4 btn-lighter-primary mr-1 v-hover",
                            "/BackEnd/Job/Edit/" + data,
                            '<i class="far fa-edit text-primary text-120"></i>',
                            "Cập nhật",
                            800);

                        html += _renderButton(true,
                            "DeleteJob",
                            "btn px-4 btn-lighter-danger mr-1 v-hover",
                            "/BackEnd/Job/Delete/" + data,
                            '<i class="far fa-trash-alt text-danger text-120"></i>',
                            "Xoá",
                            800);
                    }
                    html += "</span>";
                    return html;
                }
            }
        ]
    });
}

function Job_OnProcessSuccess(response, formId) {
    if (response.status != undefined) {
        if ($("#ModalContent #modal_" + formId + " #chkNotDismissModal").is(":checked")) {
            if (response.status != undefined) {
                eval(response.message);
                _tableJob.ajax.reload(null, false);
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
                        _tableJob.ajax.reload(null, false);
                        response.status = undefined;
                    }
                });
        }
    } else {
        $("#ModalContent #modal_" + formId + " #bodyForm").html(response);
    }
}