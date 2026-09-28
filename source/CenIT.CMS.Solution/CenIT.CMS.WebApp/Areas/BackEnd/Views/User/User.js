var _UserActionURLs = {
    User_GetData: "/BackEnd/User/Get"
};
var _tableUser;

$(document).ready(function () {
    initTableUser();
});

function initTableUser() {
    _tableUser = $("#DSUser").DataTable({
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
            "url": _UserActionURLs.User_GetData,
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
                "data": "FullName",
                "defaultContent": "",
                "className": "pl-2 pl-lg-4 d-flex",
                "render": function (data, type, row, meta) {
                    var avatarPath = row["AvatarPath"] == null ? "/Contents/Base/imgs/avatar-default.png" : row["AvatarPath"];
                    var html = "";
                    if (type === "display") {
                        html =
                            ' {2}<div class="mx-2 text-grey-d1 my-auto"><div class="text-600 text-blue-d1"><span class="text-95 btn-text-dark btn-h-text-primary">{0}</span></div><span class="text-95 text-secondary-d1"><i class="fas fa-envelope"></i>&nbsp;{1}</span></div>'
                            .format(data, row["Email"], '<img alt="{0}" src="{1}" class="radius-round mr-2 w-5 h-5 my-auto">'.format(data, avatarPath));
                        return html;
                    }
                    return data;
                }
            },
            {
                "data": "Roles",
                "orderable": false,
                "defaultContent": ""
            },
            {
                "data": "UserName",
                "defaultContent": ""
            },
            {
                "data": "UserId",
                "style": "width:100px;",
                "orderable": false,
                "render": function (data, type, row, meta) {
                    var html = '<span class="d-none d-lg-inline">';
                    if (type === "display") {
                        html += _renderButton(true,
                            "EditUser",
                            "p-1",
                            "/BackEnd/User/Edit/" + data,
                            '<i class="fa fa-edit text-success text-120"></i>',
                            "Cập nhật", 1024);

                        html += _renderButton(true,
                            "PermitUser",
                            "p-1",
                            "/BackEnd/User/Permit/" + data,
                            '<i class="fa fa-shield-alt text-warning text-120"></i>',
                            "Quyền");

                        html += _renderButton(true,
                            "ChangePassword",
                            "p-1",
                            "/BackEnd/User/ChangePassword/" + data,
                            '<i class="fa fa-key text-primary text-120"></i>',
                            "Đổi mật khẩu");

                        html += _renderButton(true,
                            "ResetPassword",
                            "p-1",
                            "/BackEnd/User/ResetPassword/" + data,
                            '<i class="fa fa-paper-plane text-purple text-120"></i>',
                            "Reset mật khẩu");

                        if (row.IsActive) {                     
                            html += _renderButton(true,
                                "DeActiveUser",
                                "p-1",
                                "/BackEnd/User/DeActive/" + data,
                                '<i class="fas fa-user-lock text-danger text-120"></i>',
                                "Ngưng hoạt động");
                        }
                        else {
                            html += _renderButton(true,
                                "ActiveUser",
                                "p-1",
                                "/BackEnd/User/Active/" + data,
                                '<i class="fa fa-check-square text-primary text-120"></i>',
                                "Kích hoạt");
                        }

                        html += _renderButton(true,
                            "DeleteUser",
                            "p-1",
                            "/BackEnd/User/Delete/" + data,
                            '<i class="far fa-trash-alt text-danger text-120"></i>',
                            "Xoá");

                    }
                    html += "</span>";
                    return html;
                }
            }
        ],
        "createdRow": function (row, data, dataIndex) {
            $(row).addClass("d-style bgc-h-default-l4");
        }
    });
}

function User_OnProcessSuccess(response, formId) {
    if (response.status != undefined) {
        if ($("#ModalContent #modal_" + formId + " #chkNotDismissModal").is(":checked")) {
            if (response.status != undefined) {
                eval(response.message);
                _tableUser.ajax.reload(null, false);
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
                        _tableUser.ajax.reload(null, false);
                        response.status = undefined;
                    }
                });
        }
    } else if ($(response).hasClass("modal-header")) {
        $("#ModalContent #modal_" + formId + " #modal-content").html(response);
    } else {
        $("#ModalContent #modal_" + formId + " #bodyForm").html(response);
    }
}