var _tableNews;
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
    if (_tableNews != null) {
        _tableNews.destroy();
    }
    _tableNews = $("#DSNews").DataTable({
        "responsive": true,
        "columnDefs": [
            { visible: false, "targets": [4, 5] },
            { "width": '1%', "targets": [2, 4, 5] },
        ],
        "order": [[0, "desc"]],
        "language": { "processing": "<div class='overlay'><i class='fas fa-cog fa-spin'></i></div>" },
        "lengthChange": true,
        "processing": true,
        "serverSide": true,
        "ajax":
        {
            "url": "/BackEnd/ExportNews/GetExport",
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
                "data": "Headline",
                "orderable": false,
                "defaultContent": ""
            },
            {
                "data": "CreatedDate",
                "defaultContent": "",
                "className": "text-center",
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
                "className": "text-center",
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
                "data": "Feature",
                "orderable": false,
                "className": "text-center",
                "defaultContent": "",
                "render": function (data, type, row, meta) {
                    if (data == 1) {
                        return '<span class="icon_new"></span>';
                    }
                }
            },
            {
                "data": "Infographic",
                "className": "text-center",
                "orderable": false,
                "defaultContent": "",
                "render": function (data, type, row, meta) {
                    if (data == 1) {
                        return '<i class="fa fa-check text-success"></i>';
                    }
                }
            }
        ]
    });
}

function ExportData() {
    $.ajax({
        type: 'POST',
        url: "/ExportNews/ExportData",
        data: {
            DateStart: function () { return $('#dpThoiGian').data('daterangepicker').startDate.format('DD/MM/YYYY'); },
            DateEnd: function () { return $('#dpThoiGian').data('daterangepicker').endDate.format('DD/MM/YYYY'); },
        },
        success: function (response) {
            var link = document.createElement('a');
            link.href = response.pathFile;
            link.click();
        },
        error: function (xhr, ajaxOptions, thrownError) {
            console.log('error: ' + thrownError);
        }
    }).done(function (data) {

    });
}