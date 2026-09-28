var _tableVanBan;
var dateBegin = '';
var dateEnd = '';

$(document).ready(function () {
    InitDateRangePicker();
    search();
});

function search() {
    if (_tableVanBan != null) {
        _tableVanBan.destroy();
    }
    _tableVanBan = $("#DSVanBan").DataTable({
        "responsive": true,
        "columnDefs": [
            { "className": 'text-nowrap', "targets": [1, 2] },
            { "width": '1%', "targets": [0, 1, 2] },
        ],
        "order": [[0, 'desc']],
        "language": { "processing": "<div class='overlay'><i class='fas fa-cog fa-spin'></i></div>" },
        "lengthChange": true,
        "processing": true,
        "serverSide": true,
        "ajax": {
            "url": "/BackEnd/ExportVanBan/GetExport",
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
                "className": "text-center",
                "defaultContent": "1",
                "render": function (data, type, row, meta) { return meta.row + 1; }
            },
            {
                "data": "VBID",
                "defaultContent": "",
            },
            {
                "data": "SoKyHieu",
                "defaultContent": ""
            },
            {
                "data": "NgayPhatHanh",
                "defaultContent": "",
                "render": function (data, type, row, meta) { return (data != null ? moment(row.NgayPhatHanh).format("DD/MM/YYYY") : ""); }
            },
            {
                "data": "TieuDe",
                "defaultContent": ""
            },
        ],
        "createdRow": function (row, data, dataIndex) {
            $(row).addClass("d-style");
        }
    });
}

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

function ExportData() {
    $.ajax({
        type: 'POST',
        url: "/ExportVanBan/ExportData",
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
    });    
}
