
$.fn.dataTable.ext.errMode = 'throw';
var _OptionsActionURLs = {
    Chart_GetData: "/BackEnd/Surveys/IndexChartSurvey"
};
var _tableChart;
var SumVote = document.getElementById("sumVote").value;
var widthVote = 0;
var maxWidth = 400;
var dataVote = 0;
var initVote = 0;
var initWith = 0;
$(document).ready(function () {
    initTableChart();
});

function initTableChart() {
    _tableChart = $("#ChartOptions").DataTable({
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
            "url": _OptionsActionURLs.Chart_GetData,
            "type": "POST",
            "data": {
                SurveyID: function () { return $("#hidden_view_surveyOtion #SurveyID").val(); }
            },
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
                "data": "OptionName",
                "defaultContent": "",
            },
            {
                "data": "Votes",
                "defaultContent": "",
            },
            {
                "data": "Votes",
                "defaultContent": "0",
                "render": function (data, type, row, meta) {
                    var html = "<div></div><h4>0%</h4>";
           
                    if (data > 0) {
                        initVote = (data / SumVote) * 100;
                        dataVote = initVote.toFixed(2);
                        //console.log('%Vote',dataVote);
                        initWith = (maxWidth * dataVote) / 100;

                        widthVote = Math.round(initWith).toString();
                        //console.log('widthVote', widthVote);
                      
                        html = '<div class="container_swap" style="width:470px"><div style="background: rgba(44, 135, 211, 0.925);width:' + widthVote + 'px;height:25px;float:left"></div><h5 style="margin-right:15px">' + dataVote + '%</h5></div>'
                    }
                    return html;
                }
            },
        ]
    });
}
