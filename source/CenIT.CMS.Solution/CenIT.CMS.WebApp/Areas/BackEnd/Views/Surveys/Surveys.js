
$.fn.dataTable.ext.errMode = 'throw';
var _SurveyActionURLs = {
    Survey_GetData: "/BackEnd/Surveys/Get"
};
var _tableSurveys;

$(document).ready(function () {
    initTableSurveys();
});

function initTableSurveys() {
    _tableSurveys = $("#DSSurveys").DataTable({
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
            "url": _SurveyActionURLs.Survey_GetData,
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
                "data": "Question",
                "defaultContent": "",
            },
            {
                "data": "OptionType",
                "defaultContent": "",
                   "render": function (data, type, row, meta) {
                       if (data == "T") {
                           return "Được chọn nhiều đáp án";
                       } else if (data == "R") {
                           return "Chỉ được chọn 1 đáp án";
                       }
                }
            },
            {
                "data": "ViewOrder",
                "defaultContent": ""
            },
            {
                "data": "StartDate",
                "defaultContent": "",
                "render": function (data, type, row, meta) {
                    if (data != null) {
                        return moment(row.StartDate).format("HH:mm DD/MM/YYYY");
                    } else {
                        return "";
                    }
                }
            },
            {
                "data": "EndDate",
                "defaultContent": "",
                "render": function (data, type, row, meta) {
                    if (data != null) {
                        return moment(row.EndDate).format("HH:mm DD/MM/YYYY");
                    } else {
                        return "";
                    }
                }
            },
            {
                "data": "SurveyID",
                "style": "width:100px;",
                "orderable": false,
                "render": function (data, type, row, meta) {
                    var html = '<span class="d-none d-lg-inline">';
                    if (type === "display") {
                        html += _renderButton(true,
                            "ChartSurveys",
                            "p-1",
                            "/BackEnd/Surveys/ShowChartSurvey/" + data,
                            '<i class="fas fa-chart-line text-secondary text-120"></i>',
                            "Thống kê", 1024);
                        html += _renderButton(true,
                            "ShowSurveys",
                            "p-1",
                            "/BackEnd/Surveys/ShowFormSurvey/" + data,
                            '<i class="fas fa-eye text-success text-120"></i>',
                            "Xem trước");

                        html += _renderButton(true,
                            "EditOption",
                            "p-1",
                            "/BackEnd/Surveys/IndexOptions/" + data,
                            '<i class="fas fa-question text-warning text-120"></i>',
                            "Câu trả lời", 1024);

                        html += _renderButton(true,
                            "EditSurveys",
                            "p-1",
                            "/BackEnd/Surveys/Edit/" + data,
                            '<i class="far fa-edit text-primary text-120"></i>',
                            "Cập nhật");

                        html += _renderButton(true,
                            "DeleteSurveys",
                            "p-1",
                            "/BackEnd/Surveys/Delete/" + data,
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


function Surveys_OnProcessSuccess(response, formId) {
    if (response.status != undefined) {
        if ($("#ModalContent #modal_" + formId + " #chkNotDismissModal").is(":checked")) {
            if (response.status != undefined) {
                eval(response.message);
                _tableSurveys.ajax.reload(null, false);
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
                        _tableSurveys.ajax.reload(null, false);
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