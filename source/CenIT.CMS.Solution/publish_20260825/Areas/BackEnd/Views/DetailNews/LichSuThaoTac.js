
var _NewsLogActionURLs = {
    NewsLog_GetData: "/BackEnd/TB_NewsLog/Get"
};
var _tableNewsLog;

$(document).ready(function () {
    initTableNewsLog();
});

function initTableNewsLog() {
    _tableNewsLog = $("#DSLog").DataTable({
        "Responsive": true,
        "language": {
            "processing":
                "<div class='overlay'><i class='fas fa-cog fa-spin'></i></div>"
        },
        "lengthChange": false,
        "processing": true,
        "serverSide": true,
        "searching": false,
        "info": false,
        "ajax":
        {
            "url": _NewsLogActionURLs.NewsLog_GetData,
            "type": "POST",
            "dataType": "JSON",
            "data": {
                "newsID": function () { return $("#thongtincoban #ID").val(); }
            }
        },
        "columns": [
            {
                "data": "",
                "defaultContent": "1",
                "render": function (data, type, row, meta) { return meta.row + 1; },
                "className": "text-center",
                "orderable": true
            },
            {
                "data": "ActionName",
                "defaultContent": "",
                "orderable": true,
                "className": "text-center"
            },
            {
                "data": "KetQuaThaoTac",
                "defaultContent": "",
                "orderable": true,
                //,"render": function (data, type, row, meta) {
                //    return "Bài viết được " + row.KetQuaThaoTac + " bởi " + row.Username + " lúc " + moment(row.ThoiGianThucHien).format("DD/MM/YYYY HH:mm:ss");
                //}
                "className": "text-center"
            },
            {
                "data": "IPThucHien",
                "defaultContent": "",
                "orderable": true,
                "className": "text-center"
            },
            {
                "data": "Username",
                "orderable": true,
                "defaultContent": "",
                "className": "text-center"
            },
            {
                "data": "ThoiGianThucHien",
                "defaultContent": "",
                "orderable": true,
                "className": "text-center",
                "render": function (data, type, row, meta) {
                    return moment(row.ThoiGianThucHien).format("DD/MM/YYYY HH:mm:ss");
                }
            }
        ]
    });
}