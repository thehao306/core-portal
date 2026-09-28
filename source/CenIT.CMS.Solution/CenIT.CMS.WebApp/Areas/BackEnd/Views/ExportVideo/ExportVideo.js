var _tableVideo;
var dateBegin = '';
var dateEnd = '';

$(document).ready(function () {
    InitDateRangePicker();
    search();
});

function InitDateRangePicker() {
    // init date value
    let temp = new Date();
    dateEnd = moment(temp).format("DD/MM/YYYY");
    temp.setMonth(temp.getMonth() - 1);
    dateBegin = moment(temp).format("DD/MM/YYYY");

    // config Date Range Picker
    $('#dpThoiGian').daterangepicker({
        //timePicker: true,
        //timePicker24Hour: true,
        maxDate: new Date(),
        //maxSpan: { "days": 365 },  // giới hạn khoảng thời gian
        autoApply: true,
        locale: {
            format: "DD/MM/YYYY",
            separator: " - ",
            applyLabel: "Chọn",
            cancelLabel: "Đóng",
            fromLabel: "Từ lúc",
            toLabel: "Đến lúc",
            customRangeLabel: "Tùy chọn",
            weekLabel: "T",
            daysOfWeek: ["CN", "Hai", "Ba", "Tư", "Năm", "Sáu", "Bảy"],
            monthNames: ["Tháng 1", "Tháng 2", "Tháng 3", "Tháng 4", "Tháng 5", "Tháng 6", "Tháng 7", "Tháng 8", "Tháng 9", "Tháng 10", "Tháng 11", "Tháng 12"],
            firstDay: 1
        },
        startDate: dateBegin,
        endDate: dateEnd,
        opens: "center"
    }, function (start, end, label) {
        dateBegin = start;
        dateEnd = end;
    });
}

function search() {
    if (_tableVideo != null) {
        _tableVideo.destroy();
    }
    _tableVideo = $("#DSVideo").DataTable({
        "responsive": true,
        "columnDefs": [
            { "className": 'text-nowrap', "targets": [0] },
            { "className": 'text-center', "targets": [5, -1] },
            { "width": '1%', "targets": [0, 5, -1] }
        ],
        //"order": [[0, "desc"]],
        "language": { "processing": "<div class='overlay'><i class='fas fa-cog fa-spin'></i></div>" },
        "lengthChange": true,
        "pageLength": 50,
        "processing": true,
        "serverSide": true,
        "ajax": {
            "url": "/BackEnd/ExportVideo/GetExport",
            "type": "POST",
            "dataType": "JSON",
            "data": {
                DateStart: function () { return $('#dpThoiGian').data('daterangepicker').startDate.format('DD/MM/YYYY'); },
                DateEnd: function () { return $('#dpThoiGian').data('daterangepicker').endDate.format('DD/MM/YYYY'); },
            }
        },
        "columns": [
            {
                "data": "",
                "defaultContent": "1",
                "render": function (data, type, row, meta) { return meta.row + 1; }
            },
            {
                "data": "Album_Name",
                "orderable": true,
                "defaultContent": ""
            },
            {
                "data": "TitleVideo",
                "orderable": true,
                "defaultContent": ""
            },
            {
                "data": "FileName",
                "orderable": true,
                "defaultContent": ""
            },
            {
                "data": "ThumbVideo",
                "orderable": true,
                "defaultContent": ""
            },
            {
                "data": "DateUpdated",
                "orderable": true,
                "defaultContent": "",
                "render": function (data, type, row, meta) { return (data == null || data == undefined ? "" : moment(data).format("DD/MM/YYYY HH:mm:ss")); }
            },
            {
                "visible": false,
                "data": "Video_ID",
                "orderable": true,
                "defaultContent": ""
            },
        ]
    });
}

function ExportData() {
    $.ajax({
        type: 'POST',
        url: "/ExportVideo/ExportData",
        data: {
            DateStart: function () { return $('#dpThoiGian').data('daterangepicker').startDate.format('DD/MM/YYYY'); },
            DateEnd: function () { return $('#dpThoiGian').data('daterangepicker').endDate.format('DD/MM/YYYY'); },
        },
        success: function (response) {
            if (response.status == true) {
                eval(response.message);
                var link = document.createElement('a');
                link.href = response.pathFile;
                link.click();
            }
        },
        error: function (xhr, ajaxOptions, thrownError) {
            console.log('error: ' + thrownError);
        }
    }).done(function (data) {

    });
}